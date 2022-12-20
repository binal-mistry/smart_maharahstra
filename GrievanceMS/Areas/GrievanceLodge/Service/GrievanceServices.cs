using GrievanceMS.Areas.GrievanceLodge.Interface;
using GrievanceMS.Areas.GrievanceLodge.Models;
using MasterMS.Areas.Shared.Services;
using Npgsql;
using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static GrievanceMS.Areas.Classes.CommonModels;
using static GrievanceMS.Areas.GrievanceLodge.Models.GrievanceModel;
using System.Net.Http;
using Newtonsoft.Json;
using SmartMaharashtra.Business.Common;

namespace GrievanceMS.Areas.GrievanceLodge.Service
{
    public class GrievanceServices : IGrievanceLodge
    {
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;
        string token = string.Empty;
        string refresh_token = string.Empty;
        private readonly string _baseUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl;
        public GrievanceServices(IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList)
        {
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
        }

        public Result<DataTable> AddRaisedGrievance(LodgeGrievanceModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, "1"));
            param.Add(_baseRepository.PrepareCommand("@p_grievancesubject", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.GrievanceSubject));
            param.Add(_baseRepository.PrepareCommand("@p_grievancedesc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.GrievanceDescription));
            param.Add(_baseRepository.PrepareCommand("@p_raisedusername", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RaisedUserName));
            param.Add(_baseRepository.PrepareCommand("@p_address", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Address));
            param.Add(_baseRepository.PrepareCommand("@p_correspondenceaddress", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CorrespondenceAddress));
            param.Add(_baseRepository.PrepareCommand("@p_phoneno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.MobileNo));
            param.Add(_baseRepository.PrepareCommand("@p_emailid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.EmailId));
            param.Add(_baseRepository.PrepareCommand("@p_natureid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.GrievanceNature));
            param.Add(_baseRepository.PrepareCommand("@p_stateid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.StateId));
            param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.DistrictId));
            param.Add(_baseRepository.PrepareCommand("@p_talukaid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.TalukaId));
            param.Add(_baseRepository.PrepareCommand("@p_villageid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.VillageId));
            param.Add(_baseRepository.PrepareCommand("@p_pincode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.PinCode));
            param.Add(_baseRepository.PrepareCommand("@p_isresidence", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isResidenceMH));

            if (!string.IsNullOrEmpty(obj.Attachement))
                param.Add(_baseRepository.PrepareCommand("@p_attachment", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Attachement));

            var resultList = _resultListDI.InsertUpdateResult("Grievance.FnInsertGrievance", param);
            return resultList;

        }

        public Result<DataTable> GetOTPCode(OTPVerificationModel obj)
        {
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
                throw;
            }
            return resultList;
        }

        public Result<DataTable> GetVerifyOTPCode(OTPVerificationModel obj)
        {
            GenerateProductAdminToken();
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
                throw;
            }
            return resultList;
        }
        //GenerateProductAdminToken for Generate token externally and use it when it is require for idam API.
        string GenerateProductAdminToken()
        {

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

                    //AddAPIErrorLog(1, "Call GenerateProductAdminToken", "Method calling GenerateProductAdminToken", ex.Message);
                }

            }
            //}
            return null;
        }
    }
}
