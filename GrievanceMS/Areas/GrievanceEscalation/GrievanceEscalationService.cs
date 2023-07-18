using GrievanceMS.Areas.GrievanceLodge.Models;
using MasterMS.Areas.Shared.Services;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Npgsql;
using SmartMaharashtra.Business.Common;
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
using System.Threading;
using System.Threading.Tasks;
using static GrievanceMS.Areas.GrievanceLodge.Models.GrievanceModel;

namespace GrievanceMS.Areas.GrievanceEscalation
{
    public class GrievanceEscalationService : BackgroundService
    {
        //private readonly ILogger<GrievanceEscalationService> _logger;
        System.Timers.Timer lowTimer;
        double lowProcessTime = 1;
        public int startPoint = 0;

        //private string KeycloakConnectionString = "Server=10.195.202.66;Port=2433;User Id=postgres;Password=postgres;Database=smart_ms_keycloak;ApplicationName=SmartMaharastra";
        private string KeycloakConnectionString = "Server=10.45.30.101;Port=2433;User Id=postgres;Password=postgres;Database=smart_ms_keycloak;ApplicationName=SmartMaharastra";

        private readonly EscalationService _EscalationService;
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;

        string token = string.Empty;
        string refresh_token = string.Empty;
        private readonly string _baseUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl;

        public GrievanceEscalationService(IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList,
            IOptions<SMSSettings> smsSettings, IOptions<EmailSettings> emailsettings)
        {
            //_logger = logger;
            //_EscalationService = escalationService;

            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database

            Constant.smsSettings = smsSettings.Value;
            Constant.EmailSettings = emailsettings.Value;

            SetIncidentTypeWiseEscalationTime();
            InitializeTimer();
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {                
                await Task.Delay(1000, stoppingToken);
            }
        }

        public void InitializeTimer()
        {
            // 1 - Low
            if (lowProcessTime != 0)
            {
                lowTimer = new System.Timers.Timer(lowProcessTime);
                lowTimer.Elapsed += (sender, e) => EscalateToNextLevel();
                lowTimer.AutoReset = false;
                lowTimer.Start();
            }
        }

        private void EscalateToNextLevel()
        {
            Console.WriteLine("\nLow - Escalation Worker Timer Call At : " + DateTime.Now);
            GetGrievanceReportData();
            lowTimer.Start();
        }


        public void SetIncidentTypeWiseEscalationTime()
        {
            if(startPoint == 0)
            {
                lowProcessTime = (600 * 1000); //interval in milli seconds
                startPoint = 1;
            }
            else
            {
                lowProcessTime = (600 * 1000); //interval in milli seconds
            }
        }

        public int GetGrievanceReportData()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            string RoleName = "";
            string requestUrl = "";
            var RealmID = "Smart_Maharashtra";

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));

                resultList = _resultListDI.InsertUpdateResult("Grievance.FnAutoEscalateGrievance", param);

                if(resultList.Data.Rows.Count > 0)
                {
                    for(var i = 0;i < resultList.Data.Rows.Count; i++)
                    {
                        if(Convert.ToBoolean(resultList.Data.Rows[i]["reopned"]))
                        {
                            if (resultList.Data.Rows[i]["levelid"].ToString() == "1")
                                RoleName = Constant.RoleNames.RIUAppellate;
                            else if (resultList.Data.Rows[i]["levelid"].ToString() == "2")
                                RoleName = Constant.RoleNames.PIUAppellate;
                            else if (resultList.Data.Rows[i]["levelid"].ToString() == "3")
                                RoleName = Constant.RoleNames.PCMUAppellate;
                        }
                        else
                        {
                            if (resultList.Data.Rows[i]["levelid"].ToString() == "1")
                                RoleName = Constant.RoleNames.RIURedressal;
                            else if (resultList.Data.Rows[i]["levelid"].ToString() == "2")
                                RoleName = Constant.RoleNames.PIURedressal;
                            else if (resultList.Data.Rows[i]["levelid"].ToString() == "3")
                                RoleName = Constant.RoleNames.PCMURedressal;
                        }
                        

                        var authToken = GenerateProductAdminToken();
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
                                    for (int j = 0; j < menus.Count; j++)
                                    {
                                        properties.Add(menus[j].id);
                                    }
                                    v_AssignUsers = string.Join(",", properties);

                                    var param2 = new List<NpgsqlParameter>();
                                    var resultList2 = new Result<DataTable>();

                                    param2.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                                    param2.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
                                    param2.Add(_baseRepository.PrepareCommand("@p_grievanceid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, resultList.Data.Rows[i]["id"]));
                                    param2.Add(_baseRepository.PrepareCommand("@p_nextlevelid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, resultList.Data.Rows[i]["nextlevel"]));
                                    param2.Add(_baseRepository.PrepareCommand("@p_nextlevelusers", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, v_AssignUsers));

                                    resultList2 = _resultListDI.InsertUpdateResult("Grievance.FnAutoEscalateGrievance", param2);

                                    if(resultList2.RowCount > 0)
                                    {
                                        var param3 = new List<NpgsqlParameter>();
                                        var resultList3 = new Result<DataTable>();
                                        var NextLevelUserIds = resultList2.Data.Rows[0]["p_nextlevelusers"].ToString();
                                        
                                        param3.Add(_baseRepository.PrepareCommand("@ref2", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref2"));
                                        param3.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, resultList2.Data.Rows[0]["p_nextlevelusers"].ToString()));

                                        resultList3 = _resultListDI.InsertUpdateResultCustom("Public.FnGetUserAttribute", param3, KeycloakConnectionString);

                                        var GrievanceCode = resultList2.Data.Rows[0]["grievancecode"].ToString() + " Auto";
                                        string strMessage = "Grievance Id- " + GrievanceCode + " Forwarded to Next " + resultList2.Data.Rows[0]["levelname"].ToString() + " level.SMART_AMNEX";
                                        if(resultList3.RowCount > 0)
                                        {
                                            //for (var k = 0; k < resultList3.RowCount; k++)
                                            //{
                                            //    var d = Constant.smsSettings.SendSMS(strMessage, resultList3.Data.Rows[k]["value"].ToString());
                                            //}
                                        }                                        

                                        var emailids = string.Join(",", resultList3.Data.Rows.OfType<DataRow>().Select(r => r[2].ToString()));
                                        var usernames = string.Join(",", resultList3.Data.Rows.OfType<DataRow>().Select(r => r[1].ToString()));
                                        
                                        resultList2.Data.Rows[0]["nextlevelusername"] = usernames;
                                        //var email = SendEmailNotification(resultList2.Data, emailids.ToString());
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return 0;
            }
            return 1;
        }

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
                    //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                }
            }
            return null;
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

            EmailContent = "<HTML><BODY>Dear <b>" + data.Rows[0]["nextlevelusername"] + ",</b>";

            EmailSubject = "Grievance Id-" + data.Rows[0]["grievancecode"] + " Auto Forwarded to Next " + data.Rows[0]["levelname"] + " level ";
            EmailContent = EmailContent + "<p>Grievance Id:" + data.Rows[0]["grievancecode"] + " has been auto forwarded to you.";
            EmailContent = EmailContent + "<p>Grievance Details :</p>";
            EmailContent = EmailContent + "<table border=" + 1 + " cellpadding=" + 0 + " cellspacing=" + 0 + " width = " + 500 + "><tr><th>Sr.No</th><th>Grievance Id</th><th>Nature of Grievance</th><th>Grievance Description</th></tr>" +
                "<tr><td>" + 1 + "</td><td>" + data.Rows[0]["grievancecode"] + "</td><td>" + data.Rows[0]["grievancenaturename"] + "</td><td>" + data.Rows[0]["grievancedescription"] + "</td></tr></table>";

            EmailContent = EmailContent + "<p>Thanks & Regards,</p>";
            EmailContent = EmailContent + "<p>Administrator.</p>";
            EmailContent = EmailContent + "</BODY></HTML>";

            try
            {
                isSent = Constant.EmailSettings.SendEmail("shubham8@amnex.com", "", "maharshi@amnex.com", EmailContent, EmailSubject);
            }
            catch (Exception ex)
            {
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), "SendEmailNotification", "");
                return 0;
            }
            return isSent;
        }
    }
}
