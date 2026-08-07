using FinanceModule.Interface;
using FinanceModule.Models;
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
using System.Threading.Tasks;
using static GrievanceMS.Areas.GrievanceLodge.Models.GrievanceModel;

namespace FinanceModule.Service
{
    public class BudgetModuleService : IBudgetModule
    {
        string page = "Finance Module Services";
        ICustomLogger _customLogger;

        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;
        public readonly IHttpClientFactory _httpClientFactory;
        public HttpClient _httpClient;
        string token = string.Empty;
        string refresh_token = string.Empty;
        //private string KeycloakConnectionString = "Server=10.10.250.2;Port=2433;User Id=postgres;Password=postgres;Database=smart_ms_keycloak;ApplicationName=SmartMaharastra";
        private string KeycloakConnectionString = "Server=10.195.202.66;Port=2433;User Id=postgres;Password=postgres;Database=smart_ms_keycloak;ApplicationName=SmartMaharastra";

        private readonly string _baseUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl;

        public BudgetModuleService(ICustomLogger customLogger, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList,
            IOptions<SMSSettings> smsSettings, IOptions<EmailSettings> emailsettings)
        {
            _customLogger = customLogger;
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
            Constant.smsSettings = smsSettings.Value;
            Constant.EmailSettings = emailsettings.Value;
        }

        public Result<string> GetDashboardTotalFigureFYWise(BudgetModuleModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            string districts = null;
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            //NEED TO INSERT ORGID STATIC WHEN RIU IS LOGIN
            //if (obj.RoleId == "7a50dd2a-cba7-4196-bb83-c83a15b1ec63" || obj.SelectedRoleId == "7a50dd2a-cba7-4196-bb83-c83a15b1ec63")
            //{
            //    var userDistrictList = GetDistrictListByUserId(obj.UserId).Data.AsEnumerable().ToList();

            //    var districtList = new List<string>();
            //    foreach (var r in userDistrictList)
            //    {
            //        districtList.Add(r.ItemArray[0].ToString());
            //    }
            //    districts = string.Join(",", districtList);

            //    if (districts.Contains("6,7,11,38,39"))
            //        obj.OrgId = "7"; // WHEN RIU AMRAVATI WILL LOGIN
            //    else if (districts.Contains("13,17,24,25"))
            //        obj.OrgId = "25"; // WHEN RIU NASHIK WILL LOGIN           
            //    else if (districts.Contains("27,30,31,34,3"))
            //        obj.OrgId = "3"; // WHEN RIU THANE WILL LOGIN
            //    else if (districts.Contains("5,4,35"))
            //        obj.OrgId = "4"; // WHEN RIU PUNE WILL LOGIN           
            //    else if (districts.Contains("19,32,33"))
            //        obj.OrgId = "19"; // WHEN RIU KOLHAPUR WILL LOGIN  
            //    else if (districts.Contains("16,20,23,26,28"))
            //        obj.OrgId = "20"; // WHEN RIU LATUR WILL LOGIN
            //    else if (districts.Contains("8,9,18"))
            //        obj.OrgId = "8"; // WHEN RIU AURANGABAD WILL LOGIN         
            //    else if (districts.Contains("10,12,14,15,22,37"))
            //        obj.OrgId = "22"; // WHEN RIU NAGPUR WILL LOGIN    
            //}              
            //NEED TO INSERT ORGID STATIC WHEN RIU IS LOGIN

            //NEED TO INSERT ORGID STATIC WHEN RIU IS LOGIN
            //if (obj.RoleId == "565455f8-6a62-4863-9523-7fb8fc06527d" || obj.SelectedRoleId == "565455f8-6a62-4863-9523-7fb8fc06527d")
            //    obj.OrgId = "7"; // WHEN RIU AMRAVATI WILL LOGIN
            //else if (obj.RoleId == "11354b88-3879-45a1-b316-6c49d4c5adbe" || obj.SelectedRoleId == "11354b88-3879-45a1-b316-6c49d4c5adbe")
            //    obj.OrgId = "8"; // WHEN RIU AURANGABAD WILL LOGIN
            //else if (obj.RoleId == "f664d6d9-cda9-4e94-9c0d-ad9b376a5e99" || obj.SelectedRoleId == "f664d6d9-cda9-4e94-9c0d-ad9b376a5e99")
            //    obj.OrgId = "19"; // WHEN RIU KOLHAPUR WILL LOGIN
            //else if (obj.RoleId == "64cc8894-4ce9-47e8-af1f-8ca25323dbe8" || obj.SelectedRoleId == "64cc8894-4ce9-47e8-af1f-8ca25323dbe8")
            //    obj.OrgId = "20"; // WHEN RIU LATUR WILL LOGIN
            //else if (obj.RoleId == "bfbca053-7626-4346-9b6c-b5246cd409c1" || obj.SelectedRoleId == "bfbca053-7626-4346-9b6c-b5246cd409c1")
            //    obj.OrgId = "22"; // WHEN RIU NAGPUR WILL LOGIN
            //else if (obj.RoleId == "9f065a13-f9b8-46b1-ab7b-e33d189cf68c" || obj.SelectedRoleId == "9f065a13-f9b8-46b1-ab7b-e33d189cf68c")
            //    obj.OrgId = "25"; // WHEN RIU NASHIK WILL LOGIN
            //else if (obj.RoleId == "0c2f8ad6-4826-4bf3-a926-ac85a88698ea" || obj.SelectedRoleId == "0c2f8ad6-4826-4bf3-a926-ac85a88698ea")
            //    obj.OrgId = "4"; // WHEN RIU PUNE WILL LOGIN
            //else if (obj.RoleId == "dd29b42d-6c81-4f9a-bea1-daa00af850b3" || obj.SelectedRoleId == "dd29b42d-6c81-4f9a-bea1-daa00af850b3")
            //    obj.OrgId = "3"; // WHEN RIU THANE WILL LOGIN
            //NEED TO INSERT ORGID STATIC WHEN RIU IS LOGIN

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                param.Add(_baseRepository.PrepareCommand("@p_financialyear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.financeyear));
                param.Add(_baseRepository.PrepareCommand("@p_currfinancialyear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CurrentFinancalYear));

                if (!string.IsNullOrEmpty(obj.RoleId))
                    param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RoleId));
                if (!string.IsNullOrEmpty(obj.LoginUserRoleId))
                    param.Add(_baseRepository.PrepareCommand("@p_loginuserroleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.LoginUserRoleId));

                param.Add(_baseRepository.PrepareCommand("@p_levelid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.LevelId));
                param.Add(_baseRepository.PrepareCommand("@p_isnodellogin", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isNodelOfficer));

                if (!string.IsNullOrEmpty(obj.SelectedRoleId))
                    param.Add(_baseRepository.PrepareCommand("@p_selectedroleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.SelectedRoleId));
                if (!string.IsNullOrEmpty(obj.OrgId))
                    param.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.OrgId));

                if (!string.IsNullOrEmpty(obj.AllOrgIds))
                    param.Add(_baseRepository.PrepareCommand("@p_allorgids", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AllOrgIds));
                if (!string.IsNullOrEmpty(obj.AllRoles))
                    param.Add(_baseRepository.PrepareCommand("@p_allroleids", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AllRoles));

                resultList = _resultListDI.SelectResult("MasterMs.GetDashboardTotalFigureFYWise", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> CheckDataSendToNextLevel(BudgetModuleModel obj)
        {
            string districts = null;

            //NEED TO INSERT ORGID STATIC WHEN RIU IS LOGIN
            //if (obj.RoleId == "7a50dd2a-cba7-4196-bb83-c83a15b1ec63" || obj.SelectedRoleId == "7a50dd2a-cba7-4196-bb83-c83a15b1ec63")
            //{
            //    var userDistrictList = GetDistrictListByUserId(obj.UserId).Data.AsEnumerable().ToList();

            //    var districtList = new List<string>();
            //    foreach (var r in userDistrictList)
            //    {
            //        districtList.Add(r.ItemArray[0].ToString());
            //    }
            //    districts = string.Join(",", districtList);

            //    if (districts.Contains("6,7,11,38,39"))
            //        obj.OrgId = "7"; // WHEN RIU AMRAVATI WILL LOGIN
            //    else if (districts.Contains("13,17,24,25"))
            //        obj.OrgId = "25"; // WHEN RIU NASHIK WILL LOGIN           
            //    else if (districts.Contains("27,30,31,34,3"))
            //        obj.OrgId = "3"; // WHEN RIU THANE WILL LOGIN
            //    else if (districts.Contains("5,4,35"))
            //        obj.OrgId = "4"; // WHEN RIU PUNE WILL LOGIN           
            //    else if (districts.Contains("19,32,33"))
            //        obj.OrgId = "19"; // WHEN RIU KOLHAPUR WILL LOGIN  
            //    else if (districts.Contains("16,20,23,26,28"))
            //        obj.OrgId = "20"; // WHEN RIU LATUR WILL LOGIN
            //    else if (districts.Contains("8,9,18"))
            //        obj.OrgId = "8"; // WHEN RIU AURANGABAD WILL LOGIN         
            //    else if (districts.Contains("10,12,14,15,22,37"))
            //        obj.OrgId = "22"; // WHEN RIU NAGPUR WILL LOGIN     
            //}
            //NEED TO INSERT ORGID STATIC WHEN RIU IS LOGIN

            //NEED TO INSERT ORGID STATIC WHEN RIU IS LOGIN
            if (obj.RoleId == "565455f8-6a62-4863-9523-7fb8fc06527d" || obj.SelectedRoleId == "565455f8-6a62-4863-9523-7fb8fc06527d")
                obj.OrgId = "7"; // WHEN RIU AMRAVATI WILL LOGIN
            else if (obj.RoleId == "11354b88-3879-45a1-b316-6c49d4c5adbe" || obj.SelectedRoleId == "11354b88-3879-45a1-b316-6c49d4c5adbe")
                obj.OrgId = "8"; // WHEN RIU AURANGABAD WILL LOGIN
            else if (obj.RoleId == "f664d6d9-cda9-4e94-9c0d-ad9b376a5e99" || obj.SelectedRoleId == "f664d6d9-cda9-4e94-9c0d-ad9b376a5e99")
                obj.OrgId = "19"; // WHEN RIU KOLHAPUR WILL LOGIN
            else if (obj.RoleId == "64cc8894-4ce9-47e8-af1f-8ca25323dbe8" || obj.SelectedRoleId == "64cc8894-4ce9-47e8-af1f-8ca25323dbe8")
                obj.OrgId = "20"; // WHEN RIU LATUR WILL LOGIN
            else if (obj.RoleId == "bfbca053-7626-4346-9b6c-b5246cd409c1" || obj.SelectedRoleId == "bfbca053-7626-4346-9b6c-b5246cd409c1")
                obj.OrgId = "22"; // WHEN RIU NAGPUR WILL LOGIN
            else if (obj.RoleId == "9f065a13-f9b8-46b1-ab7b-e33d189cf68c" || obj.SelectedRoleId == "9f065a13-f9b8-46b1-ab7b-e33d189cf68c")
                obj.OrgId = "25"; // WHEN RIU NASHIK WILL LOGIN
            else if (obj.RoleId == "0c2f8ad6-4826-4bf3-a926-ac85a88698ea" || obj.SelectedRoleId == "0c2f8ad6-4826-4bf3-a926-ac85a88698ea")
                obj.OrgId = "4"; // WHEN RIU PUNE WILL LOGIN
            else if (obj.RoleId == "dd29b42d-6c81-4f9a-bea1-daa00af850b3" || obj.SelectedRoleId == "dd29b42d-6c81-4f9a-bea1-daa00af850b3" || obj.SelectedRoleId == "7a50dd2a-cba7-4196-bb83-c83a15b1ec63" || obj.RoleId == "7a50dd2a-cba7-4196-bb83-c83a15b1ec63")
                obj.OrgId = "3"; // WHEN RIU THANE WILL LOGIN
            //NEED TO INSERT ORGID STATIC WHEN RIU IS LOGIN

            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                param.Add(_baseRepository.PrepareCommand("@p_financialyear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.financeyear));

                param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RoleId));
                if (!string.IsNullOrEmpty(obj.OrgId))
                    param.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(obj.OrgId)));

                resultList = _resultListDI.SelectResult("MasterMs.CheckDataSentToNextLevelUserWise", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> GetEstimateBudgetDetails(BudgetModuleModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();

            string districts = null;

            //NEED TO INSERT ORGID STATIC WHEN RIU IS LOGIN
            //if (obj.RoleId == "7a50dd2a-cba7-4196-bb83-c83a15b1ec63" || obj.SelectedRoleId == "7a50dd2a-cba7-4196-bb83-c83a15b1ec63")
            //{
            //    var userDistrictList = GetDistrictListByUserId(obj.UserId).Data.AsEnumerable().ToList();

            //    var districtList = new List<string>();
            //    foreach (var r in userDistrictList)
            //    {
            //        districtList.Add(r.ItemArray[0].ToString());
            //    }
            //    districts = string.Join(",", districtList);

            //    if (districts.Contains("6,7,11,38,39"))
            //        obj.OrgId = "7"; // WHEN RIU AMRAVATI WILL LOGIN
            //    else if (districts.Contains("13,17,24,25"))
            //        obj.OrgId = "25"; // WHEN RIU NASHIK WILL LOGIN           
            //    else if (districts.Contains("27,30,31,34,3"))
            //        obj.OrgId = "3"; // WHEN RIU THANE WILL LOGIN
            //    else if (districts.Contains("5,4,35"))
            //        obj.OrgId = "4"; // WHEN RIU PUNE WILL LOGIN           
            //    else if (districts.Contains("19,32,33"))
            //        obj.OrgId = "19"; // WHEN RIU KOLHAPUR WILL LOGIN  
            //    else if (districts.Contains("16,20,23,26,28"))
            //        obj.OrgId = "20"; // WHEN RIU LATUR WILL LOGIN
            //    else if (districts.Contains("8,9,18"))
            //        obj.OrgId = "8"; // WHEN RIU AURANGABAD WILL LOGIN         
            //    else if (districts.Contains("10,12,14,15,22,37"))
            //        obj.OrgId = "22"; // WHEN RIU NAGPUR WILL LOGIN    
            //}
            //NEED TO INSERT ORGID STATIC WHEN RIU IS LOGIN


            //NEED TO INSERT ORGID STATIC WHEN RIU IS LOGIN
            //if (obj.RoleId == "565455f8-6a62-4863-9523-7fb8fc06527d" || obj.SelectedRoleId == "565455f8-6a62-4863-9523-7fb8fc06527d")
            //    obj.OrgId = "7"; // WHEN RIU AMRAVATI WILL LOGIN
            //else if (obj.RoleId == "11354b88-3879-45a1-b316-6c49d4c5adbe" || obj.SelectedRoleId == "11354b88-3879-45a1-b316-6c49d4c5adbe")
            //    obj.OrgId = "8"; // WHEN RIU AURANGABAD WILL LOGIN
            //else if (obj.RoleId == "f664d6d9-cda9-4e94-9c0d-ad9b376a5e99" || obj.SelectedRoleId == "f664d6d9-cda9-4e94-9c0d-ad9b376a5e99")
            //    obj.OrgId = "19"; // WHEN RIU KOLHAPUR WILL LOGIN
            //else if (obj.RoleId == "64cc8894-4ce9-47e8-af1f-8ca25323dbe8" || obj.SelectedRoleId == "64cc8894-4ce9-47e8-af1f-8ca25323dbe8")
            //    obj.OrgId = "20"; // WHEN RIU LATUR WILL LOGIN
            //else if (obj.RoleId == "bfbca053-7626-4346-9b6c-b5246cd409c1" || obj.SelectedRoleId == "bfbca053-7626-4346-9b6c-b5246cd409c1")
            //    obj.OrgId = "22"; // WHEN RIU NAGPUR WILL LOGIN
            //else if (obj.RoleId == "9f065a13-f9b8-46b1-ab7b-e33d189cf68c" || obj.SelectedRoleId == "9f065a13-f9b8-46b1-ab7b-e33d189cf68c")
            //    obj.OrgId = "25"; // WHEN RIU NASHIK WILL LOGIN
            //else if (obj.RoleId == "0c2f8ad6-4826-4bf3-a926-ac85a88698ea" || obj.SelectedRoleId == "0c2f8ad6-4826-4bf3-a926-ac85a88698ea")
            //    obj.OrgId = "4"; // WHEN RIU PUNE WILL LOGIN
            //else if (obj.RoleId == "dd29b42d-6c81-4f9a-bea1-daa00af850b3" || obj.SelectedRoleId == "dd29b42d-6c81-4f9a-bea1-daa00af850b3" || obj.SelectedRoleId == "7a50dd2a-cba7-4196-bb83-c83a15b1ec63" || obj.RoleId == "7a50dd2a-cba7-4196-bb83-c83a15b1ec63")
            //    obj.OrgId = "3"; // WHEN RIU THANE WILL LOGIN
            //NEED TO INSERT ORGID STATIC WHEN RIU IS LOGIN

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                param.Add(_baseRepository.PrepareCommand("@p_financialyear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.financeyear));
                //param.Add(_baseRepository.PrepareCommand("@p_selectedmonth", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));

                param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RoleId));
                if (!string.IsNullOrEmpty(obj.OrgId))
                    param.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.OrgId));

                resultList = _resultListDI.InsertUpdateResult("MasterMs.FnGetEstimateBudgetDetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> UpdatePFBudgetEstimateDetails(EstimateBudgetModelUpdate obj)
        {
            string authToken;
            var requestUrl = "";
            var SPName = "";
            var RealmID = "Smart_Maharashtra";
            if (obj.check == 1 || obj.check == 2 || obj.check == 3)
                SPName = "MasterMs.FnInsertPhyFinEstimateBudgetData";
            else if (obj.check == 4 || obj.check == 5 || obj.check == 6)
                SPName = "MasterMs.FnInsertPhyFinFourMonthBudgetDemandData";
            else if (obj.check == 7 || obj.check == 8 || obj.check == 9)
                SPName = "MasterMs.FnInsertPhyFinEightMonthBudgetDemandData";
            else if (obj.check == 10 || obj.check == 11 || obj.check == 12)
                SPName = "MasterMs.FnInsertPhyFinElevenMonthBudgetDemandData";
            else if (obj.check == 13 || obj.check == 14 || obj.check == 15)
                SPName = "MasterMs.FnInsertPhyFinSupplementaryMonthBudgetDemandData";

            string districts = null;

            //NEED TO INSERT ORGID STATIC WHEN RIU IS LOGIN
            //if (obj.RoleId == "7a50dd2a-cba7-4196-bb83-c83a15b1ec63" || obj.SelectedRoleId == "7a50dd2a-cba7-4196-bb83-c83a15b1ec63")
            //{
            //    var userDistrictList = GetDistrictListByUserId(obj.UserId).Data.AsEnumerable().ToList();

            //    var districtList = new List<string>();
            //    foreach (var r in userDistrictList)
            //    {
            //        districtList.Add(r.ItemArray[0].ToString());
            //    }
            //    districts = string.Join(",", districtList);

            //    if (districts.Contains("6,7,11,38,39"))
            //        obj.OrgId = 7; // WHEN RIU AMRAVATI WILL LOGIN
            //    else if (districts.Contains("13,17,24,25"))
            //        obj.OrgId = 25; // WHEN RIU NASHIK WILL LOGIN           
            //    else if (districts.Contains("27,30,31,34,3"))
            //        obj.OrgId = 3; // WHEN RIU THANE WILL LOGIN
            //    else if (districts.Contains("5,4,35"))
            //        obj.OrgId = 4; // WHEN RIU PUNE WILL LOGIN           
            //    else if (districts.Contains("19,32,33"))
            //        obj.OrgId = 19; // WHEN RIU KOLHAPUR WILL LOGIN  
            //    else if (districts.Contains("16,20,23,26,28"))
            //        obj.OrgId = 20; // WHEN RIU LATUR WILL LOGIN
            //    else if (districts.Contains("8,9,18"))
            //        obj.OrgId = 8; // WHEN RIU AURANGABAD WILL LOGIN         
            //    else if (districts.Contains("10,12,14,15,22,37"))
            //        obj.OrgId = 22; // WHEN RIU NAGPUR WILL LOGIN    
            //}
            //NEED TO INSERT ORGID STATIC WHEN RIU IS LOGIN


            //NEED TO INSERT ORGID STATIC WHEN RIU IS LOGIN
            //if (obj.RoleId == "565455f8-6a62-4863-9523-7fb8fc06527d" || obj.SelectedRoleId == "565455f8-6a62-4863-9523-7fb8fc06527d")
            //    obj.OrgId = 7; // WHEN RIU AMRAVATI WILL LOGIN
            //else if (obj.RoleId == "11354b88-3879-45a1-b316-6c49d4c5adbe" || obj.SelectedRoleId == "11354b88-3879-45a1-b316-6c49d4c5adbe")
            //    obj.OrgId = 8; // WHEN RIU AURANGABAD WILL LOGIN
            //else if (obj.RoleId == "f664d6d9-cda9-4e94-9c0d-ad9b376a5e99" || obj.SelectedRoleId == "f664d6d9-cda9-4e94-9c0d-ad9b376a5e99")
            //    obj.OrgId = 19; // WHEN RIU KOLHAPUR WILL LOGIN
            //else if (obj.RoleId == "64cc8894-4ce9-47e8-af1f-8ca25323dbe8" || obj.SelectedRoleId == "64cc8894-4ce9-47e8-af1f-8ca25323dbe8")
            //    obj.OrgId = 20; // WHEN RIU LATUR WILL LOGIN
            //else if (obj.RoleId == "bfbca053-7626-4346-9b6c-b5246cd409c1" || obj.SelectedRoleId == "bfbca053-7626-4346-9b6c-b5246cd409c1")
            //    obj.OrgId = 22; // WHEN RIU NAGPUR WILL LOGIN
            //else if (obj.RoleId == "9f065a13-f9b8-46b1-ab7b-e33d189cf68c" || obj.SelectedRoleId == "9f065a13-f9b8-46b1-ab7b-e33d189cf68c")
            //    obj.OrgId = 25; // WHEN RIU NASHIK WILL LOGIN
            //else if (obj.RoleId == "0c2f8ad6-4826-4bf3-a926-ac85a88698ea" || obj.SelectedRoleId == "0c2f8ad6-4826-4bf3-a926-ac85a88698ea")
            //    obj.OrgId = 4; // WHEN RIU PUNE WILL LOGIN
            //else if (obj.RoleId == "dd29b42d-6c81-4f9a-bea1-daa00af850b3" || obj.SelectedRoleId == "dd29b42d-6c81-4f9a-bea1-daa00af850b3")
            //    obj.OrgId = 3; // WHEN RIU THANE WILL LOGIN
            //NEED TO INSERT ORGID STATIC WHEN RIU IS LOGIN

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

                var data = JsonConvert.SerializeObject(obj.PhyFinEstBudgetModel);
                param.Add(_baseRepository.PrepareCommand("@p_achievementdata", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, data));
                param.Add(_baseRepository.PrepareCommand("@p_levelid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.LevelId));

                param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RoleId));
                if (obj.OrgId != null && obj.OrgId != 0)
                    param.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.OrgId));

                if (!string.IsNullOrEmpty(obj.MonthArr))
                    param.Add(_baseRepository.PrepareCommand("@p_selectedmonth", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.MonthArr));

                resultList = _resultListDI.InsertUpdateResult(SPName, param);

                if (obj.EditByOtherUser && Convert.ToBoolean(resultList.Data.Rows[0]["issentemail"]) == true)
                {
                    var UserIds = GetUserList(obj.RoleName);

                    var param2 = new List<NpgsqlParameter>();
                    var resultList2 = new Result<DataTable>();

                    param2.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    param2.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 17));
                    param2.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, UserIds));
                    param2.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.OrgId));
                    resultList2 = _resultListDI.InsertUpdateResult("MasterMs.FnGetAllDropdownList", param2);

                    if (resultList2.Data.Rows.Count > 0)
                    {
                        var param3 = new List<NpgsqlParameter>();
                        var resultList3 = new Result<DataTable>();

                        param3.Add(_baseRepository.PrepareCommand("@ref2", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref2"));
                        param3.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, resultList2.Data.Rows[0]["userid"].ToString()));
                        param3.Add(_baseRepository.PrepareCommand("@p_loginuser", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                        resultList3 = _resultListDI.InsertUpdateResultCustom("Public.FnGetUserAttribute", param3, KeycloakConnectionString);

                        var emailids = string.Join(",", resultList3.Data.Rows.OfType<DataRow>().Select(r => r[2].ToString()));
                        var usernames = string.Join(",", resultList3.Data.Rows.OfType<DataRow>().Select(r => r[1].ToString()));

                        resultList.Data.Rows[0]["username"] = usernames;
                        resultList.Data.Rows[0]["officername"] = resultList3.Data.Rows[0]["v_loginusername"];
                        var email = SendEmailNotification(resultList.Data, emailids, obj.check, null, null);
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

        public Result<string> SendToNextLevel(BudgetModuleModel obj)
        {
            var SPName = "";
            if (obj.check == 3)
                SPName = "MasterMs.FnInsertPhyFinEstimateBudgetData";
            else if (obj.check == 6)
                SPName = "MasterMs.FnInsertPhyFinFourMonthBudgetDemandData";
            else if (obj.check == 9)
                SPName = "MasterMs.FnInsertPhyFinEightMonthBudgetDemandData";
            else if (obj.check == 12)
                SPName = "MasterMs.FnInsertPhyFinElevenMonthBudgetDemandData";
            else if (obj.check == 15)
                SPName = "MasterMs.FnInsertPhyFinSupplementaryMonthBudgetDemandData";

            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                param.Add(_baseRepository.PrepareCommand("@p_financialyear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.financeyear));

                param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RoleId));
                param.Add(_baseRepository.PrepareCommand("@p_levelid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.LevelId));
                if (obj.OrgId != null)
                    param.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(obj.OrgId)));

                resultList = _resultListDI.SelectResult(SPName, param);

                if (resultList.RowCount > 0)
                {
                    var UserIds = GetUserList(obj.RoleName);

                    if (!string.IsNullOrEmpty(UserIds))
                    {
                        var param2 = new List<NpgsqlParameter>();
                        var resultList2 = new Result<DataTable>();

                        param2.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                        param2.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 17));
                        param2.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, UserIds));
                        param2.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(obj.OrgId)));
                        resultList2 = _resultListDI.InsertUpdateResult("MasterMs.FnGetAllDropdownList", param2);

                        if (resultList2.Data.Rows.Count > 0)
                        {
                            var param3 = new List<NpgsqlParameter>();
                            var resultList3 = new Result<DataTable>();

                            param3.Add(_baseRepository.PrepareCommand("@ref2", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref2"));
                            param3.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, resultList2.Data.Rows[0]["userid"].ToString()));
                            param3.Add(_baseRepository.PrepareCommand("@p_loginuser", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                            resultList3 = _resultListDI.InsertUpdateResultCustom("Public.FnGetUserAttribute", param3, KeycloakConnectionString);

                            var emailids = string.Join(",", resultList3.Data.Rows.OfType<DataRow>().Select(r => r[2].ToString()));
                            var usernames = string.Join(",", resultList3.Data.Rows.OfType<DataRow>().Select(r => r[1].ToString()));

                            var ResultDT = JsonConvert.DeserializeObject<DataTable>(resultList.Data);
                            ResultDT.Rows[0]["accountantname"] = resultList3.Data.Rows[0]["v_loginusername"];
                            var email = SendEmailNotification(ResultDT, emailids, obj.check, usernames, obj.LoginBy);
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

        public Result<DataTable> GetFourMonthBudgetDemandData(BudgetModuleModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            string districts = null;
            //NEED TO INSERT ORGID STATIC WHEN RIU IS LOGIN
            //if (obj.RoleId == "7a50dd2a-cba7-4196-bb83-c83a15b1ec63" || obj.SelectedRoleId == "7a50dd2a-cba7-4196-bb83-c83a15b1ec63")
            //{
            //    var userDistrictList = GetDistrictListByUserId(obj.UserId).Data.AsEnumerable().ToList();

            //    var districtList = new List<string>();
            //    foreach (var r in userDistrictList)
            //    {
            //        districtList.Add(r.ItemArray[0].ToString());
            //    }
            //    districts = string.Join(",", districtList);

            //    if (districts.Contains("6,7,11,38,39"))
            //        obj.OrgId = "7"; // WHEN RIU AMRAVATI WILL LOGIN
            //    else if (districts.Contains("13,17,24,25"))
            //        obj.OrgId = "25"; // WHEN RIU NASHIK WILL LOGIN           
            //    else if (districts.Contains("27,30,31,34,3"))
            //        obj.OrgId = "3"; // WHEN RIU THANE WILL LOGIN
            //    else if (districts.Contains("5,4,35"))
            //        obj.OrgId = "4"; // WHEN RIU PUNE WILL LOGIN           
            //    else if (districts.Contains("19,32,33"))
            //        obj.OrgId = "19"; // WHEN RIU KOLHAPUR WILL LOGIN  
            //    else if (districts.Contains("16,20,23,26,28"))
            //        obj.OrgId = "20"; // WHEN RIU LATUR WILL LOGIN
            //    else if (districts.Contains("8,9,18"))
            //        obj.OrgId = "8"; // WHEN RIU AURANGABAD WILL LOGIN         
            //    else if (districts.Contains("10,12,14,15,22,37"))
            //        obj.OrgId = "22"; // WHEN RIU NAGPUR WILL LOGIN       
            //}
            //NEED TO INSERT ORGID STATIC WHEN RIU IS LOGIN

            //NEED TO INSERT ORGID STATIC WHEN RIU IS LOGIN
            //if (obj.RoleId == "565455f8-6a62-4863-9523-7fb8fc06527d" || obj.SelectedRoleId == "565455f8-6a62-4863-9523-7fb8fc06527d")
            //    obj.OrgId = "7"; // WHEN RIU AMRAVATI WILL LOGIN
            //else if (obj.RoleId == "11354b88-3879-45a1-b316-6c49d4c5adbe" || obj.SelectedRoleId == "11354b88-3879-45a1-b316-6c49d4c5adbe")
            //    obj.OrgId = "8"; // WHEN RIU AURANGABAD WILL LOGIN
            //else if (obj.RoleId == "f664d6d9-cda9-4e94-9c0d-ad9b376a5e99" || obj.SelectedRoleId == "f664d6d9-cda9-4e94-9c0d-ad9b376a5e99")
            //    obj.OrgId = "19"; // WHEN RIU KOLHAPUR WILL LOGIN
            //else if (obj.RoleId == "64cc8894-4ce9-47e8-af1f-8ca25323dbe8" || obj.SelectedRoleId == "64cc8894-4ce9-47e8-af1f-8ca25323dbe8")
            //    obj.OrgId = "20"; // WHEN RIU LATUR WILL LOGIN
            //else if (obj.RoleId == "bfbca053-7626-4346-9b6c-b5246cd409c1" || obj.SelectedRoleId == "bfbca053-7626-4346-9b6c-b5246cd409c1")
            //    obj.OrgId = "22"; // WHEN RIU NAGPUR WILL LOGIN
            //else if (obj.RoleId == "9f065a13-f9b8-46b1-ab7b-e33d189cf68c" || obj.SelectedRoleId == "9f065a13-f9b8-46b1-ab7b-e33d189cf68c")
            //    obj.OrgId = "25"; // WHEN RIU NASHIK WILL LOGIN
            //else if (obj.RoleId == "0c2f8ad6-4826-4bf3-a926-ac85a88698ea" || obj.SelectedRoleId == "0c2f8ad6-4826-4bf3-a926-ac85a88698ea")
            //    obj.OrgId = "4"; // WHEN RIU PUNE WILL LOGIN
            //else if (obj.RoleId == "dd29b42d-6c81-4f9a-bea1-daa00af850b3" || obj.SelectedRoleId == "dd29b42d-6c81-4f9a-bea1-daa00af850b3")
            //    obj.OrgId = "3"; // WHEN RIU THANE WILL LOGIN
            //NEED TO INSERT ORGID STATIC WHEN RIU IS LOGIN

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                param.Add(_baseRepository.PrepareCommand("@p_financialyear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.financeyear));
                //param.Add(_baseRepository.PrepareCommand("@p_isnodellogin", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isNodelOfficer));
                //if (!string.IsNullOrEmpty(obj.LoginUserRoleId))
                //    param.Add(_baseRepository.PrepareCommand("@p_loginuserroleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.LoginUserRoleId));

                param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RoleId));
                //if (!string.IsNullOrEmpty(obj.OrgId) && obj.OrgId != "undefined")
                //    param.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.OrgId));

                resultList = _resultListDI.InsertUpdateResult("MasterMs.FnGetMonthlyBudgetDemandDetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> GetEightMonthBudgetDemandData(BudgetModuleModel obj)
        {
            string districts = null;
            //NEED TO INSERT ORGID STATIC WHEN RIU IS LOGIN
            //if (obj.RoleId == "7a50dd2a-cba7-4196-bb83-c83a15b1ec63" || obj.SelectedRoleId == "7a50dd2a-cba7-4196-bb83-c83a15b1ec63")
            //{
            //    var userDistrictList = GetDistrictListByUserId(obj.UserId).Data.AsEnumerable().ToList();

            //    var districtList = new List<string>();
            //    foreach (var r in userDistrictList)
            //    {
            //        districtList.Add(r.ItemArray[0].ToString());
            //    }
            //    districts = string.Join(",", districtList);

            //    if (districts.Contains("6,7,11,38,39"))
            //        obj.OrgId = "7"; // WHEN RIU AMRAVATI WILL LOGIN
            //    else if (districts.Contains("13,17,24,25"))
            //        obj.OrgId = "25"; // WHEN RIU NASHIK WILL LOGIN           
            //    else if (districts.Contains("27,30,31,34,3"))
            //        obj.OrgId = "3"; // WHEN RIU THANE WILL LOGIN
            //    else if (districts.Contains("5,4,35"))
            //        obj.OrgId = "4"; // WHEN RIU PUNE WILL LOGIN           
            //    else if (districts.Contains("19,32,33"))
            //        obj.OrgId = "19"; // WHEN RIU KOLHAPUR WILL LOGIN  
            //    else if (districts.Contains("16,20,23,26,28"))
            //        obj.OrgId = "20"; // WHEN RIU LATUR WILL LOGIN
            //    else if (districts.Contains("8,9,18"))
            //        obj.OrgId = "8"; // WHEN RIU AURANGABAD WILL LOGIN         
            //    else if (districts.Contains("10,12,14,15,22,37"))
            //        obj.OrgId = "22"; // WHEN RIU NAGPUR WILL LOGIN      
            //}
            //NEED TO INSERT ORGID STATIC WHEN RIU IS LOGIN

            //NEED TO INSERT ORGID STATIC WHEN RIU IS LOGIN
            //if (obj.RoleId == "565455f8-6a62-4863-9523-7fb8fc06527d" || obj.SelectedRoleId == "565455f8-6a62-4863-9523-7fb8fc06527d")
            //    obj.OrgId = "7"; // WHEN RIU AMRAVATI WILL LOGIN
            //else if (obj.RoleId == "11354b88-3879-45a1-b316-6c49d4c5adbe" || obj.SelectedRoleId == "11354b88-3879-45a1-b316-6c49d4c5adbe")
            //    obj.OrgId = "8"; // WHEN RIU AURANGABAD WILL LOGIN
            //else if (obj.RoleId == "f664d6d9-cda9-4e94-9c0d-ad9b376a5e99" || obj.SelectedRoleId == "f664d6d9-cda9-4e94-9c0d-ad9b376a5e99")
            //    obj.OrgId = "19"; // WHEN RIU KOLHAPUR WILL LOGIN
            //else if (obj.RoleId == "64cc8894-4ce9-47e8-af1f-8ca25323dbe8" || obj.SelectedRoleId == "64cc8894-4ce9-47e8-af1f-8ca25323dbe8")
            //    obj.OrgId = "20"; // WHEN RIU LATUR WILL LOGIN
            //else if (obj.RoleId == "bfbca053-7626-4346-9b6c-b5246cd409c1" || obj.SelectedRoleId == "bfbca053-7626-4346-9b6c-b5246cd409c1")
            //    obj.OrgId = "22"; // WHEN RIU NAGPUR WILL LOGIN
            //else if (obj.RoleId == "9f065a13-f9b8-46b1-ab7b-e33d189cf68c" || obj.SelectedRoleId == "9f065a13-f9b8-46b1-ab7b-e33d189cf68c")
            //    obj.OrgId = "25"; // WHEN RIU NASHIK WILL LOGIN
            //else if (obj.RoleId == "0c2f8ad6-4826-4bf3-a926-ac85a88698ea" || obj.SelectedRoleId == "0c2f8ad6-4826-4bf3-a926-ac85a88698ea")
            //    obj.OrgId = "4"; // WHEN RIU PUNE WILL LOGIN
            //else if (obj.RoleId == "dd29b42d-6c81-4f9a-bea1-daa00af850b3" || obj.SelectedRoleId == "dd29b42d-6c81-4f9a-bea1-daa00af850b3")
            //    obj.OrgId = "3"; // WHEN RIU THANE WILL LOGIN
            //NEED TO INSERT ORGID STATIC WHEN RIU IS LOGIN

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

                param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RoleId));
                if (!string.IsNullOrEmpty(obj.OrgId))
                    param.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.OrgId));

                resultList = _resultListDI.InsertUpdateResult("MasterMs.FnGetMonthlyBudgetDemandDetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> GetElevenMonthBudgetDemandData(BudgetModuleModel obj)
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

                param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RoleId));
                if (!string.IsNullOrEmpty(obj.OrgId))
                    param.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.OrgId));

                resultList = _resultListDI.InsertUpdateResult("MasterMs.FnGetMonthlyBudgetDemandDetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> GetSupplementaryBudgetDetails(BudgetModuleModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_selectedmonth", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.month));

                param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RoleId));
                if (!string.IsNullOrEmpty(obj.OrgId))
                    param.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.OrgId));

                resultList = _resultListDI.InsertUpdateResult("MasterMs.FnGetMonthlyBudgetDemandDetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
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

        private async Task<int> SendEmailNotification(DataTable data, string EmailIds, int? check, string username, string LoginBy)
        {
            var date = DateTime.Now.ToString("dd/MM/yyyy");

            int isSent = 0;
            var ToEmailIds = "";
            var EmailSubject = "";
            var EmailContent = "";

            ToEmailIds = EmailIds;
            var UserName = username == null ? data.Rows[0]["username"] : username;

            EmailContent = "<HTML><BODY>Dear <b>" + UserName + ",</b>";

            //WHEN DATA IS CHANGED BY OTHER USER THEN THIS SECTION WILL CALLED

            if (check == 3 || check == 6 || check == 9 || check == 12 || check == 15)
            {
                #region WHEN CLICK ON SEND TO NEXT USER
                if (LoginBy == "Accountant")
                {
                    if (check == 3)
                    {
                        EmailSubject = "Budget Submitted Successfully";
                        EmailContent = EmailContent + "<p>Budget Estimate for financial year " + data.Rows[0]["financialyear"] + " has been submitted successfully by the accountant " + data.Rows[0]["accountantname"] + "</p>";
                    }
                    else if (check == 6)
                    {
                        EmailSubject = "Accounting Center " + data.Rows[0]["v_accountingcentername"] + " 4 Montly Demand Submitted by Accountant dated " + date;
                        EmailContent = EmailContent + "<p>4 Monthly Demand is prepared and submitted by Accountant " + data.Rows[0]["accountantname"] + " on " + date + ".</p>";
                    }
                    else if (check == 9)
                    {
                        EmailSubject = "Accounting Center " + data.Rows[0]["v_accountingcentername"] + " 8 Montly Demand Submitted by Accountant dated " + date;
                        EmailContent = EmailContent + "<p>8 Monthly Demand is prepared and submitted by Accountant " + data.Rows[0]["accountantname"] + " on " + date + ".</p>";
                    }
                    else if (check == 12)
                    {
                        EmailSubject = "Accounting Center " + data.Rows[0]["v_accountingcentername"] + " 11 Montly Demand Submitted by Accountant dated " + date;
                        EmailContent = EmailContent + "<p>11 Monthly Demand is prepared and submitted by Accountant " + data.Rows[0]["accountantname"] + " on " + date + ".</p>";
                    }
                    else if (check == 15)
                    {
                        EmailSubject = "Accounting Center " + data.Rows[0]["v_accountingcentername"] + " Supplementary Demand Submitted by Accountant dated " + date;
                        EmailContent = EmailContent + "<p>Supplementary Demand is prepared and submitted by Accountant " + data.Rows[0]["accountantname"] + " on " + date + ".</p>";
                    }
                }
                else if (LoginBy == "Nodel")
                {
                    if (check == 3)
                    {
                        EmailSubject = data.Rows[0]["v_accountingcentername"] + " Budget Submitted by Nodal Officer Successfully";
                        EmailContent = EmailContent + "<p>Nodal Officer " + data.Rows[0]["accountantname"] + " of " + data.Rows[0]["v_accountingcentername"] + " has submitted the Budget Estimate for the financial year " + data.Rows[0]["financialyear"] + " successfully.</p>";
                    }
                    else if (check == 6)
                    {
                        EmailSubject = "Accounting Center " + data.Rows[0]["v_accountingcentername"] + " 4 Montly Demand Submitted by Nodal Officer dated " + date;
                        EmailContent = EmailContent + "<p>4 Monthly Demand is submitted by Nodal Officer " + data.Rows[0]["accountantname"] + " for accounting center " + data.Rows[0]["v_accountingcentername"] + " on " + date + ".</p>";
                    }
                    else if (check == 9)
                    {
                        EmailSubject = "Accounting Center " + data.Rows[0]["v_accountingcentername"] + " 8 Montly Demand Submitted by Nodal Officer dated " + date;
                        EmailContent = EmailContent + "<p>8 Monthly Demand is submitted by Nodal Officer " + data.Rows[0]["accountantname"] + " for accounting center " + data.Rows[0]["v_accountingcentername"] + " on " + date + ".</p>";
                    }
                    else if (check == 12)
                    {
                        EmailSubject = "Accounting Center " + data.Rows[0]["v_accountingcentername"] + " 11 Montly Demand Submitted by Nodal Officer dated " + date;
                        EmailContent = EmailContent + "<p>11 Monthly Demand is submitted by Nodal Officer " + data.Rows[0]["accountantname"] + " for accounting center " + data.Rows[0]["v_accountingcentername"] + " on " + date + ".</p>";
                    }
                    else if (check == 15)
                    {
                        EmailSubject = "Accounting Center " + data.Rows[0]["v_accountingcentername"] + " Supplementary Demand Submitted by Nodal Officer dated " + date;
                        EmailContent = EmailContent + "<p>Supplementary Demand is submitted by Nodal Officer " + data.Rows[0]["accountantname"] + " for accounting center " + data.Rows[0]["v_accountingcentername"] + " on " + date + ".</p>";
                    }
                }
                #endregion
            }
            else
            {
                #region wHEN BUDGET CHANGED BY OTHER USERS

                if (check == 1 || check == 2)
                {
                    EmailSubject = "Budget Submitted Successfully";
                    EmailContent = EmailContent + "<p>Budget Estimate for financial year " + data.Rows[0]["p_financialyear"] + " has been updated by Nodal Officer " + data.Rows[0]["officername"] + ".</p>";

                    EmailContent = EmailContent + "<table border=" + 1 + " cellpadding=" + 0 + " cellspacing=" + 0 + " width = " + 500 + "><tr><th>Sr.No</th><th>Sub Activity Name</th><th>Old Physical Budget</th><th>Old Financial Budget</th><th>New Physical Budget</th><th>New Financial Budget</th><th>Month Name</th>";
                    for (int i = 0; i < data.Rows.Count; i++)
                    {
                        EmailContent = EmailContent + "<tr><td>" + data.Rows[i]["id"] + "</td><td>" + data.Rows[i]["subactivityname"] + "</td><td>" + data.Rows[i]["physicalbudget"] + "</td><td>" + data.Rows[i]["financialbudget"] + "</td><td>" + data.Rows[i]["new_physicalbudget"] + "</td><td>" + data.Rows[i]["new_financialbudget"] + "</td><td>" + data.Rows[i]["month"] + "</td></tr>";
                    }
                    EmailContent = EmailContent + "</table>";
                    EmailContent = EmailContent + "<p>In case of any query connect with your Nodal Officer to change or update in physical and financial budget estimate.</p>";
                }
                else if (check == 4 || check == 5)
                {
                    EmailSubject = "4 Monthly Demand Changed";
                    EmailContent = EmailContent + "<p>Your 4 monthly demand is changed.</p>";

                    EmailContent = EmailContent + "<table border=" + 1 + " cellpadding=" + 0 + " cellspacing=" + 0 + " width = " + 500 + "><tr><th>Sr.No</th><th>Sub Activity Name</th><th>Old Physical Budget</th><th>Old Financial Budget</th><th>New Physical Budget</th><th>New Financial Budget</th><th>Month Name</th>";
                    for (int i = 0; i < data.Rows.Count; i++)
                    {
                        EmailContent = EmailContent + "<tr><td>" + data.Rows[i]["id"] + "</td><td>" + data.Rows[0]["subactivityname"] + "</td><td>" + data.Rows[i]["physicalbudget"] + "</td><td>" + data.Rows[i]["financialbudget"] + "</td><td>" + data.Rows[i]["new_physicalbudget"] + "</td><td>" + data.Rows[i]["new_financialbudget"] + "</td><td>" + data.Rows[i]["month"] + "</td></tr>";
                    }
                    EmailContent = EmailContent + "</table>";
                }
                else if (check == 7 || check == 8)
                {
                    EmailSubject = "8 Monthly Demand Changed";
                    EmailContent = EmailContent + "<p>Your 8 monthly demand is changed.</p>";

                    EmailContent = EmailContent + "<table border=" + 1 + " cellpadding=" + 0 + " cellspacing=" + 0 + " width = " + 500 + "><tr><th>Sr.No</th><th>Sub Activity Name</th><th>Old Physical Budget</th><th>Old Financial Budget</th><th>New Physical Budget</th><th>New Financial Budget</th><th>Month Name</th>";
                    for (int i = 0; i < data.Rows.Count; i++)
                    {
                        EmailContent = EmailContent + "<tr><td>" + data.Rows[i]["id"] + "</td><td>" + data.Rows[0]["subactivityname"] + "</td><td>" + data.Rows[i]["physicalbudget"] + "</td><td>" + data.Rows[i]["financialbudget"] + "</td><td>" + data.Rows[i]["new_physicalbudget"] + "</td><td>" + data.Rows[i]["new_financialbudget"] + "</td><td>" + data.Rows[i]["month"] + "</td></tr>";
                    }
                    EmailContent = EmailContent + "</table>";
                }
                else if (check == 10 || check == 11)
                {
                    EmailSubject = "11 Monthly Demand Changed";
                    EmailContent = EmailContent + "<p>Your 11 monthly demand is changed.</p>";

                    EmailContent = EmailContent + "<table border=" + 1 + " cellpadding=" + 0 + " cellspacing=" + 0 + " width = " + 500 + "><tr><th>Sr.No</th><th>Sub Activity Name</th><th>Old Physical Budget</th><th>Old Financial Budget</th><th>New Physical Budget</th><th>New Financial Budget</th><th>Month Name</th>";
                    for (int i = 0; i < data.Rows.Count; i++)
                    {
                        EmailContent = EmailContent + "<tr><td>" + data.Rows[i]["id"] + "</td><td>" + data.Rows[0]["subactivityname"] + "</td><td>" + data.Rows[i]["physicalbudget"] + "</td><td>" + data.Rows[i]["financialbudget"] + "</td><td>" + data.Rows[i]["new_physicalbudget"] + "</td><td>" + data.Rows[i]["new_financialbudget"] + "</td><td>" + data.Rows[i]["month"] + "</td></tr>";
                    }
                    EmailContent = EmailContent + "</table>";
                }
                else if (check == 13 || check == 14)
                {
                    EmailSubject = "Supplementary Demand Changed";
                    EmailContent = EmailContent + "<p>Your Supplementary Demand is changed.</p>";

                    EmailContent = EmailContent + "<table border=" + 1 + " cellpadding=" + 0 + " cellspacing=" + 0 + " width = " + 500 + "><tr><th>Sr.No</th><th>Sub Activity Name</th><th>Old Physical Budget</th><th>Old Financial Budget</th><th>New Physical Budget</th><th>New Financial Budget</th><th>Month Name</th>";
                    for (int i = 0; i < data.Rows.Count; i++)
                    {
                        EmailContent = EmailContent + "<tr><td>" + data.Rows[i]["id"] + "</td><td>" + data.Rows[0]["subactivityname"] + "</td><td>" + data.Rows[i]["physicalbudget"] + "</td><td>" + data.Rows[i]["financialbudget"] + "</td><td>" + data.Rows[i]["new_physicalbudget"] + "</td><td>" + data.Rows[i]["new_financialbudget"] + "</td><td>" + data.Rows[i]["month"] + "</td></tr>";
                    }
                    EmailContent = EmailContent + "</table>";
                }

                #endregion
            }

            EmailContent = EmailContent + "<p>Thanks & Regards,</p>";
            EmailContent = EmailContent + "<p>Administrator.</p>";
            EmailContent = EmailContent + "</BODY></HTML>";

            try
            {
                await Task.Run(() =>
                {
                    isSent = Constant.EmailSettings.SendEmail("maharshi@amnex.com", "", "", EmailContent, EmailSubject);
                });
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), "SendEmailNotification - Budget Module", "");
                return 0;
            }
            return isSent;
        }

        private string GetUserList(string RoleName)
        {
            string authToken;
            var requestUrl = "";
            var RealmID = "Smart_Maharashtra";
            string v_AssignUsers = "";

            authToken = GenerateProductAdminToken();
            requestUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl + "api/RoleMenu/FetchUsersinRole?Rolename=" + RoleName + "&RealmID=" + RealmID;
            var httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUrl);

            httpWebRequest.Headers.Add("Authorization", "Bearer " + authToken);
            httpWebRequest.ContentType = "application/json";
            httpWebRequest.Method = "GET";

            try
            {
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
            }
            catch (Exception ex)
            {
            }
            return v_AssignUsers;
        }

        public Result<DataTable> GetAccountingCenterList_Budget(FinanceDashboardModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            //string v_AssignUsers = "";

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();

            if (obj.ImplementingUnit == "65b7f452-aab1-4c04-a7f8-d0def8c4aafb" || obj.ImplementingUnit == "565455f8-6a62-4863-9523-7fb8fc06527d" || obj.ImplementingUnit == "11354b88-3879-45a1-b316-6c49d4c5adbe" ||
                obj.ImplementingUnit == "64cc8894-4ce9-47e8-af1f-8ca25323dbe8" || obj.ImplementingUnit == "bfbca053-7626-4346-9b6c-b5246cd409c1" || obj.ImplementingUnit == "9f065a13-f9b8-46b1-ab7b-e33d189cf68c" ||
                obj.ImplementingUnit == "0c2f8ad6-4826-4bf3-a926-ac85a88698ea" || obj.ImplementingUnit == "f664d6d9-cda9-4e94-9c0d-ad9b376a5e99" || obj.ImplementingUnit == "dd29b42d-6c81-4f9a-bea1-daa00af850b3")
            {
                obj.ImplementingUnit = "Other PIU";
                //var RoleName = "DIU-Accountant";
                //v_AssignUsers = GetUserList(RoleName, authToken);
            }

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Check));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                if (!string.IsNullOrEmpty(obj.ImplementingUnit))
                    param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ImplementingUnit));
                if (obj.OrgId != null)
                    param.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.OrgId));

                resultList = _resultListDI.InsertUpdateResult("MasterMs.FnGetAccoutingCenterList", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> GetDistrictListByUserId(string userId)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, userId));
                resultList = _resultListDI.InsertUpdateResult("MasterMs.FnGetAllDropdownList", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, userId);
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> GetUnitWiseBudgetReportData(BudgetReportModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                //param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RoleId));
                param.Add(_baseRepository.PrepareCommand("@p_financialyearstart", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.FinancialYearStart));
                param.Add(_baseRepository.PrepareCommand("@p_financialyearend", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.FinancialYearEnd));
                param.Add(_baseRepository.PrepareCommand("@p_reporttype", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.ReportType));
                if (!string.IsNullOrEmpty(obj.OrgId))
                    param.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.OrgId));

                resultList = _resultListDI.InsertUpdateResult("MasterMs.FnGetUnitWiseBudgetReport", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetFourMonthlyBudgetReportData(BudgetReportModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                //param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RoleId));
                param.Add(_baseRepository.PrepareCommand("@p_financialyearstart", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.FinancialYearStart));
                param.Add(_baseRepository.PrepareCommand("@p_financialyearend", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.FinancialYearEnd));
                param.Add(_baseRepository.PrepareCommand("@p_reporttype", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.ReportType));
                param.Add(_baseRepository.PrepareCommand("@p_reportform", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.ReportForm));
                if (!string.IsNullOrEmpty(obj.OrgId))
                    param.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.OrgId));

                resultList = _resultListDI.SelectResult("MasterMs.fngetfourmonthlybudgetreport", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetUnitWiseYearlyBudgetReportData(BudgetReportModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_financialyearstart", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.FinancialYearStart));
                param.Add(_baseRepository.PrepareCommand("@p_financialyearend", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.FinancialYearEnd));

                resultList = _resultListDI.SelectResult("MasterMs.fngetyearlyunitwisebudgetreport", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetObjectWiseYearlyBudgetReportData(BudgetReportModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_financialyearstart", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.FinancialYearStart));
                param.Add(_baseRepository.PrepareCommand("@p_financialyearend", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.FinancialYearEnd));

                resultList = _resultListDI.SelectResult("MasterMs.fngetyearlyobjectwisebudgetreport", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetActivityWiseYearlyBudgetReportData(BudgetReportModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_financialyearstart", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.FinancialYearStart));
                param.Add(_baseRepository.PrepareCommand("@p_financialyearend", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.FinancialYearEnd));

                resultList = _resultListDI.SelectResult("MasterMs.fngetyearlyactivitywisebudgetreport", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }


        public Result<DataTable> GetTallyFourMonthBudgetData(BudgetModuleModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            string districts = null;
            
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                param.Add(_baseRepository.PrepareCommand("@p_financialyear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.financeyear));
                //param.Add(_baseRepository.PrepareCommand("@p_isnodellogin", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isNodelOfficer));
                //if (!string.IsNullOrEmpty(obj.LoginUserRoleId))
                //    param.Add(_baseRepository.PrepareCommand("@p_loginuserroleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.LoginUserRoleId));

                param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RoleId));
                if (!string.IsNullOrEmpty(obj.OrgId))
                    param.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.OrgId));

                resultList = _resultListDI.InsertUpdateResult("MasterMs.FnGetMonthlyBudgetDemandDetails_test", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

    }
}
