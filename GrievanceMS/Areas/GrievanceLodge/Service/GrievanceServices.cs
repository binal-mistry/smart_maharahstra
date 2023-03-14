using GrievanceMS.Areas.GrievanceLodge.Interface;
using GrievanceMS.Areas.GrievanceLodge.Models;
using MasterMS.Areas.Shared.Services;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Npgsql;
using SmartMaharashtra.Business.Common;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Database.Domain;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using static GrievanceMS.Areas.Classes.CommonModels;
using static GrievanceMS.Areas.GrievanceLodge.Models.GrievanceModel;

namespace GrievanceMS.Areas.GrievanceLodge.Service
{
    public class GrievanceServices : IGrievanceLodge
    {
        string page = "Grievance Services";
        ICustomLogger _customLogger;

        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;
        public readonly IHttpClientFactory _httpClientFactory;
        public HttpClient _httpClient;

        string token = string.Empty;
        string refresh_token = string.Empty;
        private readonly string _baseUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl;
        public GrievanceServices(ICustomLogger customLogger, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList, IOptions<SMSSettings> smsSettings)
        {
            _customLogger = customLogger;
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
            Constant.smsSettings = smsSettings.Value;
        }

        public Result<DataTable> AddRaisedGrievance(LodgeGrievanceModel obj, string authToken, string refreshTokens)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var requestUrl = "";
            var RoleName = "";

            if (obj.isResidenceMH)
                RoleName = Constant.RoleNames.DIURedressal;     //"DIU Appellate";
            else
                RoleName = Constant.RoleNames.PCMURedressal;    //"PCMU Appellate";

            var RealmID = "Smart_Maharashtra";

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                authToken = GenerateProductAdminToken();
                requestUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl + "api/RoleMenu/FetchUsersinRole?Rolename=" + RoleName + "&RealmID=" + RealmID;

                var httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUrl);

                httpWebRequest.Headers.Add("Authorization", "Bearer " + authToken);
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "GET";

                using (HttpWebResponse httpResponse = (HttpWebResponse)httpWebRequest.GetResponse())
                {
                    if (httpResponse.StatusCode == HttpStatusCode.OK)
                    {
                        using (var reader = new StreamReader(httpResponse.GetResponseStream()))
                        {
                            var apiResponse = reader.ReadToEnd();
                            var menus = Conversion.ConvertJSonToObject<List<UserMenuModelIDAM>>(apiResponse).ToList();

                            string v_AssignUsers = "";
                            var properties = new List<string>();
                            for (int i = 0; i < menus.Count; i++)
                            {
                                properties.Add(menus[i].id);
                            }
                            v_AssignUsers = string.Join(",", properties);

                            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, "1"));

                            if(!string.IsNullOrEmpty(obj.GrievanceSubject))
                                param.Add(_baseRepository.PrepareCommand("@p_grievancesubject", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.GrievanceSubject));

                            param.Add(_baseRepository.PrepareCommand("@p_grievancedesc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.GrievanceDescription));
                            param.Add(_baseRepository.PrepareCommand("@p_raisedusername", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RaisedUserName));
                            
                            if(!string.IsNullOrEmpty(obj.Address))
                                param.Add(_baseRepository.PrepareCommand("@p_address", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Address));

                            //param.Add(_baseRepository.PrepareCommand("@p_correspondenceaddress", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CorrespondenceAddress));
                            param.Add(_baseRepository.PrepareCommand("@p_phoneno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.MobileNo));
                            param.Add(_baseRepository.PrepareCommand("@p_emailid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.EmailId));
                            param.Add(_baseRepository.PrepareCommand("@p_natureid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.GrievanceNature));
                            param.Add(_baseRepository.PrepareCommand("@p_stateid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.StateId));

                            if(obj.DistrictId != null)
                                param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.DistrictId));
                            if (obj.TalukaId != null)
                                param.Add(_baseRepository.PrepareCommand("@p_talukaid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.TalukaId));
                            if (obj.VillageId != null)
                                param.Add(_baseRepository.PrepareCommand("@p_villageid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.VillageId));

                            if(!string.IsNullOrEmpty(obj.PinCode))
                                param.Add(_baseRepository.PrepareCommand("@p_pincode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.PinCode));

                            param.Add(_baseRepository.PrepareCommand("@p_isresidence", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isResidenceMH));
                            param.Add(_baseRepository.PrepareCommand("@p_assignusers", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, v_AssignUsers));

                            if (!string.IsNullOrEmpty(obj.Attachement))
                                param.Add(_baseRepository.PrepareCommand("@p_attachment", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Attachement));

                            resultList = _resultListDI.InsertUpdateResult("Grievance.FnInsertGrievance", param);

                            //Grievance Id-"{#var#}" Generated.SMART_AMNEX
                            string strMessage = "Grievance Id- " + resultList.Data.Rows[0]["grievancecode"].ToString() + " Generated.SMART_AMNEX";
                            var d = Constant.smsSettings.SendSMS(strMessage, obj.MobileNo);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> GetOTPCode(OTPVerificationModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_mobileno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.mobileno));

                if (!string.IsNullOrEmpty(obj.emailid))
                    param.Add(_baseRepository.PrepareCommand("@p_emailid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.emailid));

                resultList = _resultListDI.InsertUpdateResult("Grievance.FnGetVerifyOTP", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> GetVerifyOTPCode(OTPVerificationModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_mobileno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.mobileno));
                param.Add(_baseRepository.PrepareCommand("@p_otpcode", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.otpcode));

                resultList = _resultListDI.InsertUpdateResult("Grievance.FnGetVerifyOTP", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        //GenerateProductAdminToken for Generate token externally and use it when it is require for idam API.
        string GenerateProductAdminToken()
        {
            var jString = "";
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            //DataTable PRoductAdminDetails = GetProductMasterDetails();
            //if (PRoductAdminDetails.Rows.Count > 0)
            //{
            using (System.Net.Http.HttpClient client = new System.Net.Http.HttpClient())
            {
                try
                {
                    byte[] passwordbytes = Convert.FromBase64String(Constant.IDAMConfigurationConfig.password);
                    string password = Encoding.UTF8.GetString(passwordbytes);
                    KeyCloakLoginModel keyCloakLoginModel = new KeyCloakLoginModel();
                    keyCloakLoginModel.realm_id = Convert.ToString(Constant.IDAMConfigurationConfig.MasterRealmId);
                    keyCloakLoginModel.client_id = Convert.ToString(Constant.IDAMConfigurationConfig.idmproductclientid);
                    keyCloakLoginModel.client_secret = Convert.ToString(Constant.IDAMConfigurationConfig.idmproductclientsecret);
                    keyCloakLoginModel.username = Convert.ToString(Constant.IDAMConfigurationConfig.idmusername);
                    keyCloakLoginModel.password = password;
                    keyCloakLoginModel.grant_type = "password";
                    var httpContentGenerateAccess = new StringContent(JsonConvert.SerializeObject(keyCloakLoginModel), Encoding.UTF8, "application/json");
                    var loginresponse = client.PostAsync(_baseUrl + "api/Token/GenerateAccess", httpContentGenerateAccess).Result;
                    if (loginresponse.IsSuccessStatusCode)
                    {
                        var contents = loginresponse.Content.ReadAsStringAsync().Result;
                        KeyCloakLoginResponseModel responseToken = JsonConvert.DeserializeObject<KeyCloakLoginResponseModel>(contents);
                        token = responseToken.accessToken;
                        refresh_token = responseToken.refreshToken;
                        return responseToken.accessToken;
                    }
                }
                catch (Exception ex)
                {
                    _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                }

            }
            //}
            return null;
        }
    }
}
