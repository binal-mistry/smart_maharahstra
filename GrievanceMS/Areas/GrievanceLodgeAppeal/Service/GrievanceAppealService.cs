using GrievanceMS.Areas.AdminGrievance.Models;
using GrievanceMS.Areas.GrievanceLodgeAppeal.Interface;
using GrievanceMS.Areas.GrievanceLodgeAppeal.Models;
using GrievanceMS.Areas.GrievanceLodgeStatus.Models;
using GrievanceMS.Areas.Shared.Models;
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
using System.Threading.Tasks;
using static GrievanceMS.Areas.Classes.CommonModels;
using static GrievanceMS.Areas.GrievanceLodge.Models.GrievanceModel;

namespace GrievanceMS.Areas.GrievanceLodgeAppeal.Service
{
    public class GrievanceAppealService : IGrievanceAppeal
    {
        string page = "GrievanceAppealService";
        ICustomLogger _customLogger;
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;

        //private string KeycloakConnectionString = "Server=10.195.202.66;Port=2433;User Id=postgres;Password=postgres;Database=smart_ms_keycloak;ApplicationName=SmartMaharastra";
        private string KeycloakConnectionString = "Server=10.45.30.101;Port=2433;User Id=postgres;Password=postgres;Database=smart_ms_keycloak;ApplicationName=SmartMaharastra";

        public GrievanceAppealService(ICustomLogger customLogger, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList, 
            IOptions<SMSSettings> smsSettings, IOptions<EmailSettings> emailsettings)
        {
            _customLogger = customLogger;
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
            Constant.smsSettings = smsSettings.Value;
            Constant.EmailSettings = emailsettings.Value;
        }

        public Result<DataTable> GetUserwiseGrievanceList(GrievanceStatusModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            var GetGrievanceData = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                param.Add(_baseRepository.PrepareCommand("@p_phoneno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.contactno));
                if(!string.IsNullOrEmpty(obj.grievancecode))
                    param.Add(_baseRepository.PrepareCommand("@p_grievancecode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.grievancecode));

                GetGrievanceData = _resultListDI.SelectResult("Grievance.FnGetUserWiseGrievanceStatus", param);

                if (!string.IsNullOrEmpty(GetGrievanceData.Data))
                {
                    var GetUserResult = new Result<string>();
                    var param2 = new List<NpgsqlParameter>();

                    param2.Add(_baseRepository.PrepareCommand("@ref2", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref2"));

                    GetUserResult = _resultListDI.SelectResultCustom("public.fngetalluserdata", param2, KeycloakConnectionString);

                    var data = JsonConvert.DeserializeObject<List<GrievanceStatusModel>>(GetGrievanceData.Data);
                    var Userdata = JsonConvert.DeserializeObject<List<UserDetailModel>>(GetUserResult.Data);
                    var query = (from dr in data
                                 join UM in Userdata on dr.designatedofficer equals UM.id into gau
                                 from dumResult in gau.DefaultIfEmpty()
                                 select new //List<GrievanceHistoryModel>()
                                 {
                                     srno = dr.srno,
                                     grievanceid = dr.grievanceid,
                                     grievancecode = dr.grievancecode,
                                     name = dr.name,
                                     grievancenature = dr.grievancenature,
                                     naturename = dr.naturename,
                                     grievancedescription = dr.grievancedescription,
                                     createdon = dr.createdon,
                                     levelname = dr.levelname,
                                     levelid = dr.levelid,
                                     statusid = dr.statusid,
                                     statusname = dr.statusname,
                                     mobileno = dr.mobileno,
                                     designatedofficer = dumResult?.name ?? "",
                                     attachement = dr.attachement,
                                     attachementname = dr.attachementname,
                                     remarksbyauthority = dr.remarksbyauthority,
                                     isreopen = dr.isreopen
                                 }).ToList();

                    var fd = Conversion.ToDataTable(query);
                    resultList.Data = fd;
                    resultList.IsSuccess = true;
                }
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<DataTable> LodgeAppealGrievance(GrievanceAppealModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var funobj = new CommonFunctions();
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            var RealmID = "Smart_Maharashtra";
            var RoleName = "";
            var requestUrl = "";
            try
            {
                if(obj.levelid == 1)
                    RoleName = Constant.RoleNames.DIUAppellate;
                else if(obj.levelid == 2)
                    RoleName = Constant.RoleNames.RIUAppellate;
                else if (obj.levelid == 3)
                    RoleName = Constant.RoleNames.PIUAppellate;
                else if (obj.levelid == 4)
                    RoleName = Constant.RoleNames.PCMUAppellate;

                var authToken = funobj.GenerateProductAdminToken();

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
                            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                            param.Add(_baseRepository.PrepareCommand("@p_grievanceid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.grievanceid));
                            param.Add(_baseRepository.PrepareCommand("@p_statusid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.statusid));
                            param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userremarks));
                            if (!string.IsNullOrEmpty(obj.attachment))
                                param.Add(_baseRepository.PrepareCommand("@p_attachment", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.attachment));

                            param.Add(_baseRepository.PrepareCommand("@p_assignusers", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, v_AssignUsers));

                            resultList = _resultListDI.InsertUpdateResult("Grievance.FnUpdateGrievanceStatus", param);

                            if(resultList.Data.Rows.Count > 0)
                            {
                                var param2 = new List<NpgsqlParameter>();
                                var resultList2 = new Result<DataTable>();

                                param2.Add(_baseRepository.PrepareCommand("@ref2", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref2"));
                                param2.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, resultList.Data.Rows[0]["v_assignuserid"].ToString()));

                                resultList2 = _resultListDI.InsertUpdateResultCustom("Public.FnGetUserAttribute", param2, KeycloakConnectionString);

                                string strMessage = "Grievance Id-" + resultList.Data.Rows[0]["grievancecode"].ToString() + " submitted for Appeal. SMART_AMNEX";
                                //var d = Constant.smsSettings.SendSMS(strMessage, resultList.Data.Rows[0]["v_mobileno"].ToString());

                                if(resultList2.Data.Rows.Count > 0)
                                {
                                    //for (var i = 0; i < resultList2.Data.Rows.Count; i++)
                                    //{
                                    //    var d1 = Constant.smsSettings.SendSMS(strMessage, resultList2.Data.Rows[i]["value"].ToString());
                                    //}

                                    var emailids = string.Join(",", resultList2.Data.Rows.OfType<DataRow>().Select(r => r[2].ToString()));
                                    var usernames = string.Join(",", resultList2.Data.Rows.OfType<DataRow>().Select(r => r[1].ToString()));

                                    resultList.Data.Rows[0]["username"] = usernames;
                                    //var email = SendEmailNotification(resultList.Data, emailids);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        private int SendEmailNotification(DataTable data, string EmailIds)
        {
            int isSent = 0;

            var ToEmailIds = "";
            var EmailSubject = "";
            var EmailContent = "";

            if (!string.IsNullOrEmpty(EmailIds))
                ToEmailIds = EmailIds;
            else
                ToEmailIds = data.Rows[0]["useremailid"].ToString();

            EmailContent = "<HTML><BODY>Dear <b>" + data.Rows[0]["username"] + ",</b>";
            EmailSubject = "Grievance Id-" + data.Rows[0]["grievancecode"] + " submitted for Appeal";
            EmailContent = EmailContent + "<p>Grievance Id:" + data.Rows[0]["grievancecode"] + " has been sent for appeal.";
            EmailContent = EmailContent + "<p>Grievance Details :</p>";
            EmailContent = EmailContent + "<table border=" + 1 + " cellpadding=" + 0 + " cellspacing=" + 0 + " width = " + 500 + "><tr><th>Sr.No</th><th>Grievance Id</th><th>Nature of Grievance</th><th>Grievance Description</th></tr>" +
                    "<tr><td>" + 1 + "</td><td>" + data.Rows[0]["grievancecode"] + "</td><td>" + data.Rows[0]["grievancenaturename"] + "</td><td>" + data.Rows[0]["grievancedescription"] + "</td></tr></table>";

            EmailContent = EmailContent + "<p>Thanks & Regards,</p>";
            EmailContent = EmailContent + "<p>Administrator.</p>";
            EmailContent = EmailContent + "</BODY></HTML>";

            try
            {
                isSent = Constant.EmailSettings.SendEmail(ToEmailIds, "", "", EmailContent, EmailSubject);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), "SendEmailNotification", "");
                return 0;
            }
            return isSent;
        }
    }
}
