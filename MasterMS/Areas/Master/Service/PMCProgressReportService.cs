using MasterMS.Areas.Master.Interface;
using MasterMS.Areas.Master.Models;
using MasterMS.Areas.Shared.Services;
using Microsoft.AspNetCore.Hosting;
using Newtonsoft.Json;
using Npgsql;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Service
{
    public class PMCProgressReportService : IPMCProgressReport
    {
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;
        private IHostingEnvironment _hostingEnvironment;
        ICustomLogger _customLogger;
        string page = "IPMCProgressReportAPIListServices";
        public PMCProgressReportService(IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList, IHostingEnvironment environment, ICustomLogger customLogger)
        {
            _baseRepository = baseRepository.ElementAt(0);
            _resultListDI = resultList.ElementAt(0);
            _hostingEnvironment = environment;
            _customLogger = customLogger;
        }

        public Result<DataTable> DeletePMCProgressReport(PMCProgressReportModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 6));
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
                param.Add(_baseRepository.PrepareCommand("@p_activityid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.activityid));
                param.Add(_baseRepository.PrepareCommand("@p_workcompleteid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.workcompleteid));
                
                resultList = _resultListDI.InsertUpdateResult("masterms.fnpmcprogressreportcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> GetPMCActvityList()
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            
            var resultList = _resultListDI.SelectResult("masterms.fnpmcprogressreportcrud", param);
            return resultList;
        }

        public Result<string> GetPMCActvityWiseWorkCompletionDetail(PMCProgressReportModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_activityid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.activityid));

            var resultList = _resultListDI.SelectResult("masterms.fnpmcprogressreportcrud", param);
            return resultList;
        }

        public Result<string> GetPMCProgressReportList(PMCProgressReportModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 5));
            //param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.activityid));

            var resultList = _resultListDI.SelectResult("masterms.fnpmcprogressreportcrud", param);
            return resultList;
        }
       
        public Result<string> GetPMCWorkTypeList()
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));

            var resultList = _resultListDI.SelectResult("masterms.fnpmcprogressreportcrud", param);
            return resultList;
        }

        public Result<DataTable> SavePMCActvityWiseWorkCompletionDetail(PMCProgressReportModel obj)
        {
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_activityid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.activityid));
            param.Add(_baseRepository.PrepareCommand("@p_activitybudget", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.activitybudget.ToString()));
            param.Add(_baseRepository.PrepareCommand("@p_expensedate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.expensedate));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@datajson_workcompletiondetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.WorkCompletionDetail)));

            resultList = _resultListDI.InsertUpdateResult("masterms.fnpmcprogressreportcrud", param);
            return resultList;
        }

        public Result<string> GetPMCWeeklyMarketList()
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));

            var resultList = _resultListDI.SelectResult("masterms.fnpmcweeklymarketcrud", param);
            return resultList;
        }

        public Result<string> GetWeeklyMarketWorkCompletionDetails()
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));

            var resultList = _resultListDI.SelectResult("masterms.fnpmcweeklymarketcrud", param);
            return resultList; throw new NotImplementedException();
        }


        public Result<DataTable> SavePMCWeeklyMarketDetails(PMCWeeklyMarketModel obj)
        {
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@datajson_weeklymarketdetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.PMCWeeklyMarketDetail)));

            resultList = _resultListDI.InsertUpdateResult("masterms.fnpmcweeklymarketcrud", param);
            return resultList;
        }

        public Result<string> GetPMCWeeklyMarketReportList(PMCWeeklyMarketModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 5));
            
            var resultList = _resultListDI.SelectResult("masterms.fnpmcweeklymarketcrud", param);
            return resultList;
        }

        public Result<DataTable> DeletePMCWeeklyMarketDetail(PMCWeeklyMarketModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 6));
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
                //param.Add(_baseRepository.PrepareCommand("@p_activityid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.activityid));
                param.Add(_baseRepository.PrepareCommand("@p_workcompleteid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.workcompleteid));

                resultList = _resultListDI.InsertUpdateResult("masterms.fnpmcweeklymarketcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> GetCBOList()
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));

            var resultList = _resultListDI.SelectResult("masterms.fnpmcweeklymarketcrud", param);
            return resultList;
        }

        public Result<DataTable> SaveCBoWiseWeeklyMarketDetails(PMCWeeklyMarketModel obj)
        {
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 7));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_marketname", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.marketname));
            param.Add(_baseRepository.PrepareCommand("@p_marketdate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.marketdate));            
            param.Add(_baseRepository.PrepareCommand("@datajson_cbowiseweeklymarketdetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.CBOWiseWeeklyMarketDetail)));

            resultList = _resultListDI.InsertUpdateResult("masterms.fnpmcweeklymarketcrud", param);
            return resultList;
        }

        public Result<string> GetCBOWiseWeeklyMarketReportData(PMCWeeklyMarketModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));
            if(obj.marketname > 0)
            param.Add(_baseRepository.PrepareCommand("@p_marketname", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.marketname));
            if(!string.IsNullOrEmpty(obj.marketdate))
                param.Add(_baseRepository.PrepareCommand("@p_marketdate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.marketdate));
            if(!string.IsNullOrEmpty(obj.fromdate))
                param.Add(_baseRepository.PrepareCommand("@p_fromdate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromdate));
            if(!string.IsNullOrEmpty(obj.todate))
                param.Add(_baseRepository.PrepareCommand("@p_todate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.todate));
            var resultList = _resultListDI.SelectResult("masterms.fnpmcweeklymarketcrud", param);
            return resultList;
        }

        public Result<DataTable> DeleteCBOWiseWeeklyMarketDetail(PMCWeeklyMarketModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 10));
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                param.Add(_baseRepository.PrepareCommand("@p_marketname", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.marketname));
                param.Add(_baseRepository.PrepareCommand("@p_marketdate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.marketdate));

                resultList = _resultListDI.InsertUpdateResult("masterms.fnpmcweeklymarketcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> GetMRLTestingCBOList()
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));

            var resultList = _resultListDI.SelectResult("masterms.fnpmcmrltestingcrud", param);
            return resultList;
        }

        public Result<DataTable> SaveMRLTestingData(MRLTestingModel obj)
        {
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@datajson_mrltestingdetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.MRLTestingDetail)));

            resultList = _resultListDI.InsertUpdateResult("masterms.fnpmcmrltestingcrud", param);
            return resultList;
        }

        public Result<string> GetMRLTestingData(MRLTestingModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));

            var resultList = _resultListDI.SelectResult("masterms.fnpmcmrltestingcrud", param);
            return resultList;
        }

        public Result<DataTable> DeleteMRLTestingData(MRLTestingModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                
                resultList = _resultListDI.InsertUpdateResult("masterms.fnpmcmrltestingcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> GetMRLTestingReportData(MRLTestingModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));
            if(!string.IsNullOrEmpty(obj.cbocode))
                param.Add(_baseRepository.PrepareCommand("@p_cbocode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbocode));
            if (!string.IsNullOrEmpty(obj.farmername))
                param.Add(_baseRepository.PrepareCommand("@p_farmername", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.farmername));
            if (obj.cropid > 0)
                param.Add(_baseRepository.PrepareCommand("@p_cropid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.cropid));
            var resultList = _resultListDI.SelectResult("masterms.fnpmcmrltestingcrud", param);
            return resultList;
        }
    }
}
