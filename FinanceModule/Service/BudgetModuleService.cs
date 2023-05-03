using FinanceModule.Interface;
using FinanceModule.Models;
using MasterMS.Areas.Shared.Services;
using Newtonsoft.Json;
using Npgsql;
using SmartMaharashtra.Business.Common;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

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

        private readonly string _baseUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl;

        public BudgetModuleService(ICustomLogger customLogger, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList)
        {
            _customLogger = customLogger;
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
        }

        public Result<string> GetDashboardTotalFigureFYWise(BudgetModuleModel obj)
        {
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
                param.Add(_baseRepository.PrepareCommand("@p_currfinancialyear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CurrentFinancalYear));

                param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RoleId));
                
                if (!string.IsNullOrEmpty(obj.SelectedRoleId))
                    param.Add(_baseRepository.PrepareCommand("@p_selectedroleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.SelectedRoleId));
                if(!string.IsNullOrEmpty(obj.OrgId))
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
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                param.Add(_baseRepository.PrepareCommand("@p_financialyear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.financeyear));
                //param.Add(_baseRepository.PrepareCommand("@p_selectedmonth", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));

                param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RoleId));
                if(!string.IsNullOrEmpty(obj.OrgId))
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

            var SPName = "";
            if(obj.check == 1 || obj.check == 2 || obj.check == 3)
                SPName = "MasterMs.FnInsertPhyFinEstimateBudgetData";
            else if(obj.check == 4 || obj.check == 5 || obj.check == 6)
                SPName = "MasterMs.FnInsertPhyFinFourMonthBudgetDemandData";
            else if (obj.check == 7 || obj.check == 8 || obj.check == 9)
                SPName = "MasterMs.FnInsertPhyFinEightMonthBudgetDemandData";
            else if (obj.check == 10 || obj.check == 11 || obj.check == 12)
                SPName = "MasterMs.FnInsertPhyFinElevenMonthBudgetDemandData";
            else if (obj.check == 13 || obj.check == 14 || obj.check == 15)
                SPName = "MasterMs.FnInsertPhyFinSupplementaryMonthBudgetDemandData";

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

                param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RoleId));
                if (obj.OrgId != null)
                    param.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.OrgId));

                if (!string.IsNullOrEmpty(obj.MonthArr))
                    param.Add(_baseRepository.PrepareCommand("@p_selectedmonth", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.MonthArr));

                resultList = _resultListDI.InsertUpdateResult(SPName, param);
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
                if (obj.OrgId != null)
                    param.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.OrgId));

                resultList = _resultListDI.SelectResult(SPName, param);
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

        public Result<DataTable> GetEightMonthBudgetDemandData(BudgetModuleModel obj)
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
    }
}
