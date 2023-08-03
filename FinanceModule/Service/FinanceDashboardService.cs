using FinanceModule.Interface;
using FinanceModule.Models;
using GrievanceMS.Areas.GrievanceLodge.Models;
using MasterMS.Areas.Shared.Services;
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
using System.Threading.Tasks;
using static GrievanceMS.Areas.GrievanceLodge.Models.GrievanceModel;

namespace FinanceModule.Service
{
    public class FinanceDashboardService : IFinanceDashboard
    {
        string page = "FinanceDashboardService";
        ICustomLogger _customLogger;

        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;
        public readonly IHttpClientFactory _httpClientFactory;
        public HttpClient _httpClient;

        private readonly string _baseUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl;
        string token = string.Empty;
        string refresh_token = string.Empty;

        public FinanceDashboardService(ICustomLogger customLogger, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList)
        {
            _customLogger = customLogger;
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
        }

        public Result<DataTable> GetCategoryWiseData(FinanceDashboardModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Check));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                if(!string.IsNullOrEmpty(obj.ImplementingUnit))
                    param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ImplementingUnit));

                if (!string.IsNullOrEmpty(obj.OrgId_New))
                    param.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.OrgId_New));

                resultList = _resultListDI.InsertUpdateResult("MasterMs.FnGetCategoryWiseData_Chart_V1", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> GetCategoryWiseData_BarChart(FinanceDashboardModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Check));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                if (!string.IsNullOrEmpty(obj.ImplementingUnit))
                    param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ImplementingUnit));
                if (!string.IsNullOrEmpty(obj.OrgId_New))
                    param.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.OrgId_New));

                resultList = _resultListDI.InsertUpdateResult("MasterMs.FnGetComponentWiseData_BarChart_V1", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> GetComponentWiseData_HoriBarChart(FinanceDashboardModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Check));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                if (!string.IsNullOrEmpty(obj.ImplementingUnit))
                    param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ImplementingUnit));
                if (!string.IsNullOrEmpty(obj.OrgId_New))
                    param.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.OrgId_New));

                resultList = _resultListDI.InsertUpdateResult("MasterMs.FnGetComponentWiseData_BarChart_V1", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> GetImplementingUnitWiseData_Chart(FinanceDashboardModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Check));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                if (!string.IsNullOrEmpty(obj.ImplementingUnit))
                    param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ImplementingUnit));
                if (!string.IsNullOrEmpty(obj.OrgId_New))
                    param.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.OrgId_New));
                if (!string.IsNullOrEmpty(obj.FinancialYear))
                    param.Add(_baseRepository.PrepareCommand("@p_financialyear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.FinancialYear));

                resultList = _resultListDI.InsertUpdateResult("MasterMs.FnGetImplementingUnitWiseData", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> GetAccountingCenterList(FinanceDashboardModel obj, string authToken)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            string selectedRoleId = "";

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();

            if (obj.ImplementingUnit == "65b7f452-aab1-4c04-a7f8-d0def8c4aafb" || obj.ImplementingUnit == "7a50dd2a-cba7-4196-bb83-c83a15b1ec63")
            {
                obj.ImplementingUnit = "Other PIU";
            }

            //Find OrgId From UserId for RIU Nodel Officer For Budget
            if(obj.ImplementingUnit == "565455f8-6a62-4863-9523-7fb8fc06527d" || obj.ImplementingUnit == "11354b88-3879-45a1-b316-6c49d4c5adbe" ||
               obj.ImplementingUnit == "64cc8894-4ce9-47e8-af1f-8ca25323dbe8" || obj.ImplementingUnit == "bfbca053-7626-4346-9b6c-b5246cd409c1" || 
               obj.ImplementingUnit == "9f065a13-f9b8-46b1-ab7b-e33d189cf68c" || obj.ImplementingUnit == "0c2f8ad6-4826-4bf3-a926-ac85a88698ea" ||
               obj.ImplementingUnit == "f664d6d9-cda9-4e94-9c0d-ad9b376a5e99" || obj.ImplementingUnit == "dd29b42d-6c81-4f9a-bea1-daa00af850b3")
            {
                var param2 = new List<NpgsqlParameter>();
                var resultList2 = new Result<DataTable>();

                param2.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param2.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Check));
                param2.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

                resultList2 = _resultListDI.InsertUpdateResult("MasterMs.FnFineOrgIdFromUserId", param2);

                var orgid = Convert.ToInt32(resultList2.Data.Rows[0]["orgid"]);
                if (orgid == 7)
                    //selectedRoleId = "7a50dd2a-cba7-4196-bb83-c83a15b1ec63"; 
                      selectedRoleId = "565455f8-6a62-4863-9523-7fb8fc06527d";
                else if(orgid == 8)
                    //selectedRoleId = "7a50dd2a-cba7-4196-bb83-c83a15b1ec63"; 
                    selectedRoleId = "11354b88-3879-45a1-b316-6c49d4c5adbe";
                else if(orgid == 19)
                   // selectedRoleId = "7a50dd2a-cba7-4196-bb83-c83a15b1ec63";
                    selectedRoleId = "f664d6d9-cda9-4e94-9c0d-ad9b376a5e99";
                else if(orgid == 20)
                    //selectedRoleId = "7a50dd2a-cba7-4196-bb83-c83a15b1ec63"; 
                    selectedRoleId = "64cc8894-4ce9-47e8-af1f-8ca25323dbe8";
                else if(orgid == 22)
                   // selectedRoleId = "7a50dd2a-cba7-4196-bb83-c83a15b1ec63"; 
                    selectedRoleId =  "bfbca053-7626-4346-9b6c-b5246cd409c1";
                else if (orgid == 25)
                   // selectedRoleId = "7a50dd2a-cba7-4196-bb83-c83a15b1ec63";
                    selectedRoleId ="9f065a13-f9b8-46b1-ab7b-e33d189cf68c";
                else if (orgid == 4)
                  //  selectedRoleId = "7a50dd2a-cba7-4196-bb83-c83a15b1ec63";
                    selectedRoleId =  "0c2f8ad6-4826-4bf3-a926-ac85a88698ea";
                else if(orgid == 3)
                   // selectedRoleId = "7a50dd2a-cba7-4196-bb83-c83a15b1ec63"; 
                    selectedRoleId =  "dd29b42d-6c81-4f9a-bea1-daa00af850b3";
            }
            //Find OrgId From UserId for RIU Nodel Officer For Budget

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Check));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                if (!string.IsNullOrEmpty(obj.ImplementingUnit))
                    param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ImplementingUnit));
                if (obj.OrgId != null)
                    param.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.OrgId));
                if(!string.IsNullOrEmpty(selectedRoleId))
                    param.Add(_baseRepository.PrepareCommand("@p_selectedroleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, selectedRoleId));

                resultList = _resultListDI.InsertUpdateResult("MasterMs.FnGetAllDropdownList", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetGetWebfromDashboardFinancialData(FinanceDashboardModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ImplementingUnit));
                if (!string.IsNullOrEmpty(obj.OrgId_New))
                    param.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.OrgId_New));

                resultList = _resultListDI.SelectResult("MasterMs.FnGetWebfromDashboardCount", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        string GetUserList(string RoleName, string authToken)
        {
            string v_AssignUsers = "";

            var requestUrl = "";
            var RealmID = "Smart_Maharashtra";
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

                        var properties = new List<string>();
                        for (int i = 0; i < menus.Count; i++)
                        {
                            properties.Add(menus[i].id);
                        }
                        v_AssignUsers = string.Join(",", properties);
                    }
                }
            }
            return v_AssignUsers;
        }

        string GenerateProductAdminToken()
        {
            var jString = "";
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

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
            return null;
        }
    }
}
