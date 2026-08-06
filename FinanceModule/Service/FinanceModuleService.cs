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
using static GrievanceMS.Areas.Classes.CommonModels;
using static GrievanceMS.Areas.GrievanceLodge.Models.GrievanceModel;

namespace FinanceModule.Service
{
    public class FinanceModuleService : IFinanceModule
    {
        string page = "Finance Module Services";
        ICustomLogger _customLogger;

        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;
        public readonly IHttpClientFactory _httpClientFactory;
        public HttpClient _httpClient;

        private readonly string _baseUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl;
        string token = string.Empty;
        string refresh_token = string.Empty;

        public FinanceModuleService(ICustomLogger customLogger, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList)
        {
            _customLogger = customLogger;
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
        }

        public Result<DataTable> GetPFAchievementsDetails(FinanceModuleModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                param.Add(_baseRepository.PrepareCommand("@p_financialyear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.financeyear));
                param.Add(_baseRepository.PrepareCommand("@p_selectedmonth", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
                param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RoleId));
                if(obj.OrgId != null && obj.OrgId > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.OrgId));

                resultList = _resultListDI.InsertUpdateResult("MasterMs.FnGetPhysicalFinancialAchievementsForm_V1", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> UpdatePFAchievementsDetails(FinanceModuleModelUpdate obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                param.Add(_baseRepository.PrepareCommand("@p_financialyear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.SelectedFinancialYear));
                param.Add(_baseRepository.PrepareCommand("@p_selectedmonth", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.SelectedMonth));

                var data = JsonConvert.SerializeObject(obj.financeModuleModels);
                param.Add(_baseRepository.PrepareCommand("@p_achievementdata", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, data));

                param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RoleId));
                //param.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.OrgId));

                resultList = _resultListDI.InsertUpdateResult("MasterMs.FnInsertPhysicalFinancialAchievementsData", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> ViewPFAchievementData(ViewPFAchievementModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_financialyear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.FinancialYear));
                //param.Add(_baseRepository.PrepareCommand("@p_selectedmonth", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Month));
                param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RoleId));

                if (!string.IsNullOrEmpty(obj.OrgId_New))
                    param.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.OrgId_New));

                resultList = _resultListDI.InsertUpdateResult("MasterMs.FnGetPhyFinAchievementsForm_YearlyReport_V2", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> PFAchievementDataYearlyReport(ViewPFAchievementModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_financialyear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.FinancialYear));
                //param.Add(_baseRepository.PrepareCommand("@p_selectedmonth", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Month));
                param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RoleId));

                if (!string.IsNullOrEmpty(obj.OrgId_New))
                    param.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.OrgId_New));

                resultList = _resultListDI.InsertUpdateResult("MasterMs.FnGetPhyFinAchievementsForm_Monthly_V1", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> GetOrganizationStructureList(DropdownModel obj, string authToken, string refreshTokens)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();

            var RoleName = "";
            string v_AssignUsers = "";

            if (obj.roleid == "65b7f452-aab1-4c04-a7f8-d0def8c4aafb" || obj.roleid == "565455f8-6a62-4863-9523-7fb8fc06527d" || obj.roleid == "11354b88-3879-45a1-b316-6c49d4c5adbe" ||
                obj.roleid == "64cc8894-4ce9-47e8-af1f-8ca25323dbe8" || obj.roleid == "bfbca053-7626-4346-9b6c-b5246cd409c1" || obj.roleid == "9f065a13-f9b8-46b1-ab7b-e33d189cf68c" ||
                obj.roleid == "0c2f8ad6-4826-4bf3-a926-ac85a88698ea" || obj.roleid == "f664d6d9-cda9-4e94-9c0d-ad9b376a5e99" || obj.roleid == "dd29b42d-6c81-4f9a-bea1-daa00af850b3")
            {
                obj.check = 3;
                RoleName = "DIU-Accountant";
            }
            if (obj.roleid == "da77b70a-a661-406a-8fa6-47b83c0f2580")
            {
                RoleName = "PIU-Accountant";
            }
            try
            {
                v_AssignUsers = GetUserList(RoleName, authToken);

                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, v_AssignUsers));

                resultList = _resultListDI.InsertUpdateResult("MasterMs.FnGetAllDropdownList", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> GetRIURoleList(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

                resultList = _resultListDI.InsertUpdateResult("MasterMs.FnGetAllDropdownList", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        
        public Result<DataTable> GetPIURoleList(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

                resultList = _resultListDI.InsertUpdateResult("MasterMs.FnGetAllDropdownList", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetActiveUsersRIU(DropdownModel obj, string authToken, string refreshTokens)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            var RoleName = "";
            string v_AssignUsers = "";
            try
            {
                v_AssignUsers = GetUserList(obj.roleid, authToken);

                resultList.Data = v_AssignUsers;
                resultList.IsSuccess = true;
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> GetRoleList(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

                resultList = _resultListDI.InsertUpdateResult("Grievance.FnGetAllDropdownList", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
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


        public Result<DataTable> GetCostActivityTrailCount(FinanceModuleModel obj, string authToken)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RoleId));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));


                resultList = _resultListDI.InsertUpdateResult("MasterMs.fngetcostactivitytrailroles", param);
                var role_result = resultList.Data.AsEnumerable().ToList();
                var roleList = new List<string>();
                var activeUserRoleList = new List<string>();
                foreach (var r in role_result)
                {
                    roleList.Add(r.ItemArray[0].ToString());
                }

                List<string> userRoleList = GetActiveUserRoles(authToken);
                
                activeUserRoleList = (roleList.Intersect(userRoleList)).ToList();
                
                string coast_activity_roles = string.Join(",", activeUserRoleList);

                param = new List<NpgsqlParameter>();
                resultList = new Result<DataTable>();

                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                //param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                param.Add(_baseRepository.PrepareCommand("@p_financialyear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.financeyear));
                param.Add(_baseRepository.PrepareCommand("@p_selectedmonth", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
                param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, coast_activity_roles));

                //List<CostActivityTrailModel> cc = new List<CostActivityTrailModel>();
                //cc.Add(new CostActivityTrailModel() { physical = 0, finance = 0, both = 0, level = "PCMU", sequence = 1 });
                //cc.Add(new CostActivityTrailModel() { physical = 0, finance = 0, both = 0, level = "PIU", sequence = 2 });
                //cc.Add(new CostActivityTrailModel() { physical = 0, finance = 0, both = 0, level = "RIU", sequence = 3 });
                //cc.Add(new CostActivityTrailModel() { physical = 0, finance = 0, both = 0, level = "DIU", sequence = 4 });


                //case "pcmu":
                //            obj.roleId = "0e9cc8d3-c73d-4959-b0d4-01bf8c9907c8";
                //chk = 1;
                //break;
                //        case "piu":
                //            obj.roleId = "3c1000cb-21d2-43f2-8be7-0d89c71ad0e4";
                //chk = 1;
                //break;
                //        case "riu":
                //            obj.roleId = "3cbf371e-be2d-4535-a6af-68b6a6672a72";
                //chk = 1;
                //break;
                //        case "diu":
                //            obj.roleId = "868ee6fd-a583-4d7b-8d54-c8f35d5d04c3";
                //chk = 1;
                //break;

                resultList = _resultListDI.InsertUpdateResult("MasterMs.fngetcostactivitytrailcount", param);
                //var costActivityTrailList = (from DataRow dr in resultList.Data.Rows
                //               select new CostActivityTrailModel()
                //               {
                //                   physical = Convert.ToInt32(dr["physical"]),
                //                   finance = Convert.ToInt32(dr["finance"]),
                //                   both = Convert.ToInt32(dr["both"]),
                //                   level = dr["level"].ToString()
                //               }).ToList();
                //if(obj.RoleId == "0e9cc8d3-c73d-4959-b0d4-01bf8c9907c8")
                //{
                //    var result = cc.Where(p => costActivityTrailList.All(p2 => p2.level != p.level));
                //    foreach(var r in result)
                //    {
                //        resultList.Data.Rows.Add(new Object[] { r.physical, r.finance, r.both, r.level, r.sequence });
                //    }
                //}

                

            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> GetCostActivityTrailDetail(ActivityTrailDetailReportModel obj, string authToken)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            int chk = 0;
            try
            {
                if (!string.IsNullOrEmpty(obj.level))
                {
                    switch (obj.level.ToLower())
                    {
                        case "pcmu":
                            obj.roleId = "0e9cc8d3-c73d-4959-b0d4-01bf8c9907c8";
                            chk = 1;
                            break;
                        case "piu":
                            obj.roleId = "3c1000cb-21d2-43f2-8be7-0d89c71ad0e4";
                            chk = 1;
                            break;
                        case "riu":
                            obj.roleId = "3cbf371e-be2d-4535-a6af-68b6a6672a72";
                            chk = 1;
                            break;
                        case "diu":
                            obj.roleId = "868ee6fd-a583-4d7b-8d54-c8f35d5d04c3";
                            chk = 1;
                            break;
                    }

                }

                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.roleId));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, chk));


                resultList = _resultListDI.InsertUpdateResult("MasterMs.fngetcostactivitytrailroles", param);
                var role_result = resultList.Data.AsEnumerable().ToList();
                var roleList = new List<string>();
                var activeUserRoleList = new List<string>();
                foreach (var r in role_result)
                {
                    roleList.Add(r.ItemArray[0].ToString());
                }

                List<string> userRoleList = GetActiveUserRoles(authToken);

                activeUserRoleList = (roleList.Intersect(userRoleList)).ToList();

                string coast_activity_roles = string.Join(",", activeUserRoleList);

                param = new List<NpgsqlParameter>();
                resultList = new Result<DataTable>();

                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, coast_activity_roles));
                param.Add(_baseRepository.PrepareCommand("@p_financialyear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.financeyear));
                param.Add(_baseRepository.PrepareCommand("@p_selectedmonth", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_type", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.type));
                param.Add(_baseRepository.PrepareCommand("@p_componentname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.componentname));
                


                resultList = _resultListDI.InsertUpdateResult("MasterMs.fngetcostactivitytraildetail", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> GetActivityTrailDetail(ActivityTrailReportModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                //if(obj.componentName == "All")
                //{
                //    obj.componentName = "A,B,C,D";
                //}
                
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_financialyear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.financialYear));
                param.Add(_baseRepository.PrepareCommand("@p_accountcenter", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.accountCenter));
                param.Add(_baseRepository.PrepareCommand("@p_componentname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.componentName));

                resultList = _resultListDI.InsertUpdateResult("MasterMs.fngetactivitytraildetailreport", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> GetAccountCenterList()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {

                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));

                resultList = _resultListDI.InsertUpdateResult("UserManagement.fngetaccountcenterlist", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> GetOfficeList()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                resultList = _resultListDI.InsertUpdateResult("MasterMs.fngetofficelist", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get office list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> GetOfficeSectionList()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
                resultList = _resultListDI.InsertUpdateResult("MasterMs.fngetofficelist", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get office list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }


        List<string> GetActiveUserRoles(string authToken)
        {
            var userRoles = new List<string>();

            var requestUrl = "";
            var RealmID = "Smart_Maharashtra";
            authToken = GenerateProductAdminToken();
            requestUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl + "api/Identity/FetchUsers?realmname=" + RealmID;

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

                        var userList = JsonConvert.DeserializeObject<List<FinanceModuleModel>>(apiResponse);// Conversion.ConvertJSonToObject<IDictionary<string, object>>(apiResponse).ToList(); //(IDictionary<string, object>)JsonConvert.DeserializeObject(apiResponse);
                        
                        foreach(var u in userList)
                        {
                            userRoles.Add(u.RoleId);
                        }
                        //userRoles = string.Join(",", properties);
                    }
                }
            }
            return userRoles;
        }


        #region Phy-Fin Ach. Reports APIs
        public Result<DataTable> GetCommulativeReportData(ViewPFAchievementModel obj)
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
                //param.Add(_baseRepository.PrepareCommand("@p_financialyear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.FinancialYear));
                param.Add(_baseRepository.PrepareCommand("@p_financialyear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.TotalFinancialYear));
                param.Add(_baseRepository.PrepareCommand("@p_fromyear", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.FromYear));
                param.Add(_baseRepository.PrepareCommand("@p_toyear", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.ToYear));
                if (!string.IsNullOrEmpty(obj.TotalMonths))
                    param.Add(_baseRepository.PrepareCommand("@p_selectedmonths", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.TotalMonths));

                param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RoleId));

                if (!string.IsNullOrEmpty(obj.OrgId_New))
                    param.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.OrgId_New));
                    //param.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.OrgId));

                resultList = _resultListDI.InsertUpdateResult("MasterMs.FnGetPhyFinAchievementsForm_Report_V2", param);
                //resultList = _resultListDI.InsertUpdateResult("MasterMs.FnGetPhyFinAchievementsForm_Report", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> GetFinancialDataof31And33(ViewPFAchievementModel obj)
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
                //param.Add(_baseRepository.PrepareCommand("@p_financialyear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.FinancialYear));
                param.Add(_baseRepository.PrepareCommand("@p_financialyear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.TotalFinancialYear));
                param.Add(_baseRepository.PrepareCommand("@p_fromyear", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.FromYear));
                param.Add(_baseRepository.PrepareCommand("@p_toyear", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.ToYear));
                if (!string.IsNullOrEmpty(obj.TotalMonths))
                    param.Add(_baseRepository.PrepareCommand("@p_selectedmonths", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.TotalMonths));
                //param.Add(_baseRepository.PrepareCommand("@p_selectedmonths", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.SelectedMonth));

                resultList = _resultListDI.InsertUpdateResult("MasterMs.FnGetFinancialAchievementReport_V1", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> GetCumulativeProgressReport(ViewPFAchievementModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_achievement", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Achievement));

                resultList = _resultListDI.InsertUpdateResult("MasterMs.FnGetCumulativeProgressReport", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> GetHeaderDetails(ViewPFAchievementModel obj)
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

                resultList = _resultListDI.InsertUpdateResult("MasterMs.FnGetHeaderDetailForCumulativeProgressReport", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> GetComponentWiseReport(ViewPFAchievementModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RoleId));
                //param.Add(_baseRepository.PrepareCommand("@p_financialyear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.FinancialYear));
                param.Add(_baseRepository.PrepareCommand("@p_financialyear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.TotalFinancialYear));
                param.Add(_baseRepository.PrepareCommand("@p_fromyear", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.FromYear));
                param.Add(_baseRepository.PrepareCommand("@p_toyear", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.ToYear));

                if (!string.IsNullOrEmpty(obj.TotalMonths))
                    param.Add(_baseRepository.PrepareCommand("@p_selectedmonths", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.TotalMonths));
                //param.Add(_baseRepository.PrepareCommand("@p_selectedmonths", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.SelectedMonth));

                if (!string.IsNullOrEmpty(obj.OrgId_New))
                    param.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.OrgId_New));
                    //param.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.OrgId));

                //resultList = _resultListDI.InsertUpdateResult("MasterMs.FnGetComponentWiseReport_V1", param);
                resultList = _resultListDI.InsertUpdateResult("MasterMs.FnGetComponentWiseReport_V2", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> GetUnitWiseReport(ViewPFAchievementModel obj)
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
                //param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RoleId));
                param.Add(_baseRepository.PrepareCommand("@p_financialyear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.FinancialYear));

                //if (obj.OrgId != null)
                //    param.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.OrgId));

                resultList = _resultListDI.InsertUpdateResult("MasterMs.FnGetUnitWiseReport_V1", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> GetCategoryWiseReport(ViewPFAchievementModel obj)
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
                if(!string.IsNullOrEmpty(obj.RoleId))
                    param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RoleId));

                resultList = _resultListDI.InsertUpdateResult("MasterMs.FnGetCategoryWiseReport", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> GetActivityWiseExpenditureReport(ViewPFAchievementModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_financialyear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.TotalFinancialYear));
                param.Add(_baseRepository.PrepareCommand("@p_fromyear", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.FromYear));
                param.Add(_baseRepository.PrepareCommand("@p_toyear", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.ToYear));
                if (!string.IsNullOrEmpty(obj.TotalMonths))
                    param.Add(_baseRepository.PrepareCommand("@p_selectedmonths", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.TotalMonths));
                //if (!string.IsNullOrEmpty(obj.FinancialYear))
                //param.Add(_baseRepository.PrepareCommand("@p_financialyear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.FinancialYear));

                resultList = _resultListDI.InsertUpdateResult("MasterMs.FnActivityWiseExpenditureReport_V1", param);
                //resultList = _resultListDI.InsertUpdateResult("MasterMs.FnActivityWiseExpenditureReport", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        public Result<DataTable> GetUnitWiseReportTally(ViewPFAchievementModel obj)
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
                //param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RoleId));
                param.Add(_baseRepository.PrepareCommand("@p_financialyear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.FinancialYear));

                //if (obj.OrgId != null)
                //    param.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.OrgId));

                resultList = _resultListDI.InsertUpdateResult("MasterMs.fngetunitwisereporttally", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        #region Insert PFAchievements Details - Telly Integration
        public Result<DataTable> GetSubActivityList(FinanceModuleModel_Telly obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                //param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (!string.IsNullOrEmpty(obj.UserId))
                    param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

                resultList = _resultListDI.InsertUpdateResult("MasterMs.FnGetSubActivityList", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> InsertUpdatePFAchievementsDetails(FinanceModuleModelUpdate_Telly obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            //var token = GenerateProductAdminToken();

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                param.Add(_baseRepository.PrepareCommand("@p_inserteddate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AchDataDate));
                param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RoleId));

                var data = JsonConvert.SerializeObject(obj.financeModuleModels);
                param.Add(_baseRepository.PrepareCommand("@p_achievementdata", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, data));

                resultList = _resultListDI.InsertUpdateResult("MasterMs.FnInsertPhysicalFinancialAchievements_RawData", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> InsertUpdateWebformAchievementsDetails(FinanceModuleModelUpdateTelly obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            //var token = GenerateProductAdminToken();

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                //param.Add(_baseRepository.PrepareCommand("@p_inserteddate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AchDataDate));
                param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RoleId));

                var data = JsonConvert.SerializeObject(obj.financeModuleModels);
                param.Add(_baseRepository.PrepareCommand("@p_achievementdata", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, data));

                resultList = _resultListDI.InsertUpdateResult("masterms.fninsertphysicalfinancialachievements_rawdatanew1", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> GetTallyWebFormData(FinanceModuleModelUpdateTelly obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (!string.IsNullOrEmpty(obj.UserId))
                    param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

                resultList = _resultListDI.InsertUpdateResult("masterms.fninsertphysicalfinancialachievements_rawdatanew1", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> GetViewExpenditureTallyDetails(ViewExpenditureTallyModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                param.Add(_baseRepository.PrepareCommand("@p_loginuseraccountcenterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.loginuseraccountcenterid));
                param.Add(_baseRepository.PrepareCommand("@p_accountcenterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.accountcenterid));
                if (obj.fromdate != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromdate", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, obj.fromdate));
                if (obj.todate != null)
                    param.Add(_baseRepository.PrepareCommand("@p_todate", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, obj.todate));
                //param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RoleId));
                //param.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.OrgId));
                resultList = _resultListDI.InsertUpdateResult("masterms.fngetviewexpendituretallydetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> GetAccountCenterListWebFormTally(AccountCenterListWebFormTallyModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                param.Add(_baseRepository.PrepareCommand("@p_rolename", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.rolename));
                if (obj.loginuseraccountcenterid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_loginuseraccountcenterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.loginuseraccountcenterid));
                resultList = _resultListDI.InsertUpdateResult("masterms.fngetaccountcenterdataforwebformtally", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> GetComponentWiseReportTally(ViewPFAchievementModelTally obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_fromdate", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, obj.fromdate));
                param.Add(_baseRepository.PrepareCommand("@p_todate", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, obj.todate));
                param.Add(_baseRepository.PrepareCommand("@p_accountcenterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.accountcenterid));
                //resultList = _resultListDI.InsertUpdateResult("MasterMs.FnGetComponentWiseReport_V1", param);
                resultList = _resultListDI.InsertUpdateResult("MasterMs.fngetcomponentwisereporttally", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> GetCumulativeProgressReportTally(AccountCenterListWebFormTallyModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                //param.Add(_baseRepository.PrepareCommand("@p_achievement", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Achievement));
                resultList = _resultListDI.InsertUpdateResult("masterms.fngetcumulativeprogressreporttally", param);
                //resultList = _resultListDI.InsertUpdateResult("masterms.fngetcumulativeprogressreporttally_old21112023", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> GetCumulativeReportTally(ViewPFAchievementModelTally obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_fromdate", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, obj.fromdate));
                param.Add(_baseRepository.PrepareCommand("@p_todate", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, obj.todate));
                if(obj.accountcenterid != null && obj.accountcenterid != 0) 
                    param.Add(_baseRepository.PrepareCommand("@p_accountcenterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.accountcenterid));
                //resultList = _resultListDI.InsertUpdateResult("MasterMs.FnGetComponentWiseReport_V1", param);
                resultList = _resultListDI.InsertUpdateResult("masterms.fngetphyfinachievementsformreporttally", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> GetActivityUnitWiseReportTally(ViewActivityUnitWiseReportTally obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                //param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                param.Add(_baseRepository.PrepareCommand("@p_accountcenterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.accountcenterid));
                param.Add(_baseRepository.PrepareCommand("@p_fromdate", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, obj.fromdate));
                param.Add(_baseRepository.PrepareCommand("@p_todate", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, obj.todate));
                param.Add(_baseRepository.PrepareCommand("@p_usertypeids", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.usertypeids));
                param.Add(_baseRepository.PrepareCommand("@p_componenttypeids", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.componenttypeids));
                //resultList = _resultListDI.InsertUpdateResult("MasterMs.FnGetComponentWiseReport_V1", param);
                resultList = _resultListDI.InsertUpdateResult("masterms.tallyactivityunitwisereport_new", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetActivityProgressReport(ViewPFAchievementModelTally obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
            param.Add(_baseRepository.PrepareCommand("@p_fromdate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, obj.fromdate));
            param.Add(_baseRepository.PrepareCommand("@p_todate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, obj.todate));
            if (obj.accountcenterid != null && obj.accountcenterid != 0)
                param.Add(_baseRepository.PrepareCommand("@p_accountcenterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.accountcenterid));
            param.Add(_baseRepository.PrepareCommand("@p_accountcenter", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.accountcentername));
            if(!string.IsNullOrEmpty(obj.roleid))
                param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.roleid));
            var resultList = _resultListDI.SelectResult("masterms.fngetactivityprogressreport", param);
            return resultList;
        }
        public Result<DataTable> SaveActivityProgressReport(ActivityPregressReportData obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
            param.Add(_baseRepository.PrepareCommand("@datajson_activityreportdetails", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.ActivityProgressReportLstData)));
            var resultList = _resultListDI.InsertUpdateResult("masterms.fngetactivityprogressreport", param);
            return resultList;
        }

        public Result<DataTable> GetActivityUnitWiseCombineReportTally(ViewActivityUnitWiseReportTally obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                //param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                param.Add(_baseRepository.PrepareCommand("@p_accountcenterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.accountcenterid));
                param.Add(_baseRepository.PrepareCommand("@p_fromdate", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, obj.fromdate));
                param.Add(_baseRepository.PrepareCommand("@p_todate", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, obj.todate));
                //param.Add(_baseRepository.PrepareCommand("@p_usertypeids", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.usertypeids));
                //param.Add(_baseRepository.PrepareCommand("@p_componenttypeids", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.componenttypeids));
                //resultList = _resultListDI.InsertUpdateResult("MasterMs.FnGetComponentWiseReport_V1", param);
                resultList = _resultListDI.InsertUpdateResult("masterms.tallyactivityunitwisecombineriudiureport", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetTallyAccountCenterUpdatedStatusReport(TallyAccountCenterStatusData obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            if(obj.piu != null && obj.piu > 0)
                param.Add(_baseRepository.PrepareCommand("@p_piu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.piu));
            if (obj.diu != null && obj.diu > 0)
                param.Add(_baseRepository.PrepareCommand("@p_diu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.diu));
            if (obj.riu != null && obj.riu > 0)
                param.Add(_baseRepository.PrepareCommand("@p_riu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riu));
            if (obj.accountcenterid != null && obj.accountcenterid != 0)
                param.Add(_baseRepository.PrepareCommand("@p_accountcenterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.accountcenterid));
            //param.Add(_baseRepository.PrepareCommand("@p_accountcenter", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.accountcentername));
            //if (!string.IsNullOrEmpty(obj.roleid))
            //    param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.roleid));
            var resultList = _resultListDI.SelectResult("masterms.fntallyaccountcenterupdatedstatus", param);
            return resultList;
        }

        public Result<string> GetFinanceReport(FinanceReportData obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            if (obj.accountcenterid != null && obj.accountcenterid > 0)
                param.Add(_baseRepository.PrepareCommand("@p_accountcenterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.accountcenterid));
            if (obj.usertypeid != null && obj.usertypeid > 0)
                param.Add(_baseRepository.PrepareCommand("@p_diu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.usertypeid));
            if (!string.IsNullOrEmpty(obj.financialyear))
                param.Add(_baseRepository.PrepareCommand("@p_financialyear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.financialyear));
            
            var resultList = _resultListDI.SelectResult("masterms.tallyobjectcodewiseunitreport", param);
            return resultList;
        }
        public Result<DataTable> GetActivityUnitWiseCurrentYearTargetReportTally(ViewActivityUnitWiseReportTally obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                param.Add(_baseRepository.PrepareCommand("@p_accountcenterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.accountcenterid));
                param.Add(_baseRepository.PrepareCommand("@p_fromdate", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, obj.fromdate));
                param.Add(_baseRepository.PrepareCommand("@p_todate", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, obj.todate));
               
                resultList = _resultListDI.InsertUpdateResult("masterms.tallyactivityunitwisecurrentyeartargetreport", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetActivityWiseProjectCostVSAchievementReportTally(ViewActivityUnitWiseReportTally obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                //param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                param.Add(_baseRepository.PrepareCommand("@p_accountcenterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.accountcenterid));
                param.Add(_baseRepository.PrepareCommand("@p_fromdate", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, obj.fromdate));
                param.Add(_baseRepository.PrepareCommand("@p_todate", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, obj.todate));
                param.Add(_baseRepository.PrepareCommand("@p_componenttypeids", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.componenttypeids));
                param.Add(_baseRepository.PrepareCommand("@p_usertypeids", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.usertypeids));

                resultList = _resultListDI.SelectResult("masterms.fngetactivitywiseprojectcostvsachievementreporttally", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        #endregion
    }
}
