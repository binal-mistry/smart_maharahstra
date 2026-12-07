using CBOModule.Areas.CBO.Interface;
using CBOModule.Areas.CBO.Models;
using MasterMS.Areas.Shared.Services;
using Newtonsoft.Json;
using Npgsql;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Service
{
    public class MnEReportsService : IMnEReports
    {
        string page = "MnE Reports Services";
        ICustomLogger _customLogger;

        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;
        public readonly IHttpClientFactory _httpClientFactory;
        public HttpClient _httpClient;
        string token = string.Empty;
        string refresh_token = string.Empty;

        public MnEReportsService(ICustomLogger customLogger, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList)
        {
            _customLogger = customLogger;
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
        }
        
        public Result<string> GetMAHACOTPMFReportData(MnEMahacotReportModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));
                param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));

                resultList = _resultListDI.SelectResult("mne.fngetmahacotreport", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<string> GetMAHACOTPMF2ReportData(MnEMahacotReportModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));
                param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));


                resultList = _resultListDI.SelectResult("MnE.fngetmahacotreport", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetOperationalIntegratedFacilityReport(MnEReportSearchDataModel obj)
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
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));
                //if (obj.year != null)
                //    param.Add(_baseRepository.PrepareCommand("@p_selectyear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                //if (obj.halfyearly != null)
                //    param.Add(_baseRepository.PrepareCommand("@p_selectquateryearly", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.halfyearly));

                resultList = _resultListDI.SelectResult("MnE.crudoperationalintegratedfacilitytomsambdetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        #region Creation of Livestock Masterpan
        public Result<string> GetLivestockMasterPlanDetails(MnEReportSearchDataModel obj)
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
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fncreationlivestockmasterplanreportdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Knowledge Partner on Interventions of AHD
        public Result<string> GetKnowledgePartnerInterventionDetails(MnEReportSearchDataModel obj)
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
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fnknowledgepartnerinterventionreportdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Service Training for AHD Staff on GAHP
        public Result<string> GetServiceTrainingStaffGAHPReportData(MnEReportSearchDataModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if(obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if(obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fnservicetrainingahdstaffdetailsreportdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Capability Assesment Report Data
        public Result<string> GetCapabilityAssessmentdoaSubmittedReportData(MnEReportSearchDataModel obj)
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
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fncapabilityassessmentdoasubmittedreportdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Capability Assesment Van Rame Report Search Data
        public Result<string> GetCapabilityAssessmentVanRameReportSearchData(MnEReportSearchDataModel obj)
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
                if(obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null) 
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fncapabilityassessmentvanramereportdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Activity Scheduled Assessment Report Search Data
        public Result<string> GetActivityScheduledAssessmentReportSearchData(MnEReportSearchDataModel obj)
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
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fnactivityschduledassessmentreportdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Field Horticulture Crops Report Search Data
        public Result<string> GetFieldHorticultureCropsReportSearchData(MnEReportSearchDataModel obj)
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
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                if (obj.frommonth != null)
                    param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                if (obj.tomonth != null)
                    param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fnfieldandhorticulturecropsreportdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Field Horticulture Crops Report Search Data
        public Result<string> GetMarketLedCropDemosTrainingsReportSearchData(MnEReportSearchDataModel obj)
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
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fnmarketledcropdemostrainingsreportdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Beneficiaries Reached Price Report Search Data
        public Result<string> GetBeneficiariesReachedPriceReportSearchData(MnEReportSearchDataModel obj)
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
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fnbeneficiariesreachedpriceforecastreportdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Risk Mitigation Advisories For Gov Report Search Data
        public Result<string> GetRiskMitigationAdvisoriesForGovReportSearchData(MnEReportSearchDataModel obj)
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
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fnriskmitigationadvisoriesforgovreportdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Study Rpt Constraints Development Strategy Report Search Data
        public Result<string> GetStudyRptConstraintsDevelopmentStrategyReportSearchData(MnEReportSearchDataModel obj)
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
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fnstudyrptconstraintsdevelopmentstrategyreportdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Capability Assessment DoM Report Search Data
        public Result<string> GetCapabilityAssessment_DoMReportSearchData(MnEReportSearchDataModel obj)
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
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fncapabilityassessmentdomreportdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Activity Schduled Assessment DOM Report Search Data
        public Result<string> GetActivityScheduledAssessment_DoMReportSearchData(MnEReportSearchDataModel obj)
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
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fnActivitySchduledAssessmentDOMreportdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Workshops Market Regulations DoM
        public Result<string> GetWorkshopsMarketRegulationsDoMReportSearchData(MnEReportSearchDataModel obj)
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
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fnworkshopsmarketregulationsdomreportdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Workshops Market Regulations DoM
        public Result<string> GetDisseminationMarketInformationReportDoMSearchData(MnEReportSearchDataModel obj)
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
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fndisseminationmarketinformationdomsearchreportdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Trainings Conducted APMC DoM
        public Result<string> GetTrainingsConductedAPMCDoMReportSearchData(MnEReportSearchDataModel obj)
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
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fntrainingsconductedapmcdomreportdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Dispute Resolutions To Field Officers
        public Result<string> GetDisputeResolutionsToFieldOfficersDOMReportSearchData(MnEReportSearchDataModel obj)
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
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fndisputeresolutionstofieldofficersdomsearchreportdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Research Studies Initiated
        public Result<string> GetResearchStudiesInitiatedReportSearchData(MnEReportSearchDataModel obj)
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
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fnresearchstudiesinitiateddomsearchreportdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Output Indicator
        public Result<string> GetOutputIndicatorData(MnEReportModel obj, string authToken)
        {
            var userDistrictList = GetDistrictListByUserId(authToken, obj.UserId).Data.AsEnumerable().ToList();

            var userList = new List<string>();
            string userIds = string.Empty;

            var districtList = new List<string>();
            foreach (var r in userDistrictList)
            {
                districtList.Add(r.ItemArray[0].ToString());
            }

            string districts = string.Join(",", districtList);
            if (districts != null)
            {
                var param = new List<NpgsqlParameter>();
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, districts));
                var resultListOfCBOUser = _resultListDI.SelectResult("cbo.fngetapprovedproposalformuserdetail", param);


                var resultData = JsonConvert.DeserializeObject<List<dynamic>>(resultListOfCBOUser.Data);
                for (int i = 0; i < resultData.Count; i++)
                {
                    string userid = resultData[i].userid;
                    userList.Add(userid);
                }
                userIds = string.Join(",", userList);
            }

            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param1 = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param1.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param1.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, userIds));
                if(obj.year != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                if (obj.month != null)
                    param1.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
                resultList = _resultListDI.SelectResult("MnE.FnGetOutputIndicatorData", param1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Bridge Technical Support
        public Result<string> GetBridgeTechnicalSupportReportSearchData(MnEReportSearchDataModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fnbridgetechnicalsupporttrainingexposurecrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Entrepreneurs Training Issues
        public Result<string> GetEntrepreneursTrainingIssuesReportSearchData(MnEReportSearchDataModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                //resultList = _resultListDI.SelectResult("MnE.FnGetOutputIndicatorData", param); //Static
                resultList = _resultListDI.SelectResult("MnE.fnentrepreneurtrainingissuescrud", param); //Dynamic
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region GetWeeklyMarketFoodPilotDetails
        public Result<string> GetWeeklyMarketFoodPilotDetails(MnEReportSearchDataModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fnweeklymarketfoodpilotinterventioncrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region GetAgricultureStewardshipCouncilReportSearchData
        public Result<string> GetAgricultureStewardshipCouncilReportSearchData(MnEReportSearchDataModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fnestablishmentstewardshipcouncilcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region GetInstitutionalRealignmentStregtheningReportSearchData
        public Result<string> GetInstitutionalRealignmentStregtheningReportSearchData(MnEReportSearchDataModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fninstitutionalrealignmentstregtheningcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region GetStaffTrainingManagementReportSearchData
        public Result<string> GetStaffTrainingManagementReportSearchData(MnEReportSearchDataModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fnstafftrainingmanagementplancrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region GetSchemeImplementationFinancingReportSearchData
        public Result<string> GetSchemeImplementationFinancingReportSearchData(MnEReportSearchDataModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fnschemeimplementationfinancingcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region GetOutcomeGoalsTrackedReportSearchData
        public Result<string> GetOutcomeGoalsTrackedReportSearchData(MnEReportSearchDataModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fnprocessoutcomegoaltrackedandreportedcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region State Warehousing Grid Integration
        public Result<string> GetStateWarehousingGridIntegrationReportSearchData(MnEReportSearchDataModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fnstatewarehousingintegrationcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetStateWarehousingGridIntegrationReportSearchDataNew(MnEReportSearchDataModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));

                resultList = _resultListDI.SelectResult("MnE.fnstatewarehousingintegrationcrud_new", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        #endregion

        #region Compiling and disseminating information on market regulations measured through number of publications released
        public Result<string> GetMarketRegulationsPublicationsReportSearchData(MnEReportSearchDataModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fnmarketregulationpublicationreleasedcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Staff Management Plan developed and instituted
        public Result<string> GetStaffManagementDevelopedInstitutedReportSearchData(MnEReportSearchDataModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fnstaffmanagementplandevelopedinstitutedcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region IT based MIS System implemented
        public Result<string> GetITbasedMisSystemReportSearchData(MnEReportSearchDataModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fnitbasedmissystemcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Staff performance appraisals against outcome goals of department being conducted annually
        public Result<string> GetStaffPerformanceAppraisalReportSearchData(MnEReportSearchDataModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fnstaffperformanceappraisalscrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Staff trained using upgraded modules
        public Result<string> GetStaffTrainedUpgradedModulesReportSearchData(MnEReportSearchDataModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fnstafftrainedupgradedmodulecrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Increase in area under Ind GAP Standards
        public Result<string> GetIncreaseAreaGapStandardReportSearchData(MnEReportSearchDataModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fnincreaseindgapstandardcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Annual ranking of markets in Maharashtra and publication of the same
        public Result<string> GetAnnualRankingMarketsMaharastraReportSearchData(MnEReportSearchDataModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fnannualrankingmarketsmaharastracrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Enhanced dispute resolution capacity through setting up of online reporting and tracking system for disputes
        public Result<string> GetDisputsReportingTrackingSystemReportSearchData(MnEReportSearchDataModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fndisputereportingandtrackingsystemcrudfinal", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Initiation of Research Studies for Reform Units
        public Result<string> GetResearchStudiesReformUnitReportSearchData(MnEReportSearchDataModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fninitiationresearchstudiesreformunitcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Grievance Monitoring
        public Result<string> GetGrievanceMonitoringDetails(MnEReportSearchDataModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fngrievancemonitoringcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Partner Financial Institution
        public Result<string> GetPartnerFinancialInstitutionDetails(MnEReportSearchDataModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fnpartnerfinancialinstitutioncrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region CBO Rated Agency
        public Result<string> GetCboRatedAgencyDetails(MnEReportSearchDataModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fncboratedagencycrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Feasibility Study Evaluating
        public Result<string> GetFeasibilityStudyEvaluatingDetails(MnEReportSearchDataModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fnfeasibilitystudyevaluatingcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Cloud Tools Digitization Cbo
        public Result<string> GetCloudToolsDigitizationCboDetails(MnEReportSearchDataModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fncloudtoolsdigitizationcbocrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Small Ruminants Backyard Poultry
        public Result<string> GetSmallRuminantsBackyardPoultryDetails(MnEReportSearchDataModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                if (obj.frommonth != null)
                    param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                if (obj.tomonth != null)
                    param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fnsmallruminantsbackyardpoultrycrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Independent Institutional Mechanism
        public Result<string> GetIndependentInstitutionalMechanismDetails(MnEReportSearchDataModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fnindependentinstitutionalmechanismcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Transactions Emarket Platform
        public Result<string> GetTransactionsEmarketPlatformDetails(MnEReportSearchDataModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fntransactionsemarketplatformcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Price Differential Farmers
        public Result<string> GetPriceDifferentialFarmersDetails(MnEReportSearchDataModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fnpricedifferentialfarmerscrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Project Enterprises & Incremental Investments Details
        public Result<string> GetProjectIncrementalInvestmentDetails(MnEReportSearchDataModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fnprojectenterpriseincrementalinvenstmentcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Access To Finance
        public Result<string> GetAccessToFinanceDataDetails(MnEReportSearchDataModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fnaccesstofinancecrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Awareness Campaign Monitoring
        public Result<string> GetAwarenessCampaignMonitoringDataDetails(MnEReportSearchDataModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fnawarenesscampaignmonitoringcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Outcome Indicator
        public Result<string> GetOutcomeIndicatorData(MnEReportModel obj, string authToken)
        {

            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param1 = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param1.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if(obj.year != null)
                {
                    param1.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt64(obj.year)));
                }

                resultList = _resultListDI.SelectResult("MnE.fngetoutcomeindicatordata", param1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        public Result<DataTable> GetDistrictListByUserId(string authToken, string userId)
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

        #region MCDC/PMF,RMF/C2/1
        public Result<string> GetMCDCpmfcReportDataDetails(MCDCpmfc21Model obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));
                resultList = _resultListDI.SelectResult("mne.fnmcdcrmfc2report", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }


        #endregion

        #region Functional Agriculture Stewardship Councils established (number)
        public Result<string> GetEstablishmentAgricultureStewardshipDetails(MnEReportSearchDataModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fnestablishmentagriculturestewardshiprmfcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        public Result<string> GetFarmerTrainedReportData(MnEReportSearchDataModel obj)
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
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fnfarmersreachedcottonvcdsreportdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetGHGEmissionReportData(MnEReportSearchDataModel obj)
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
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                if (obj.frommonth != null)
                    param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                if (obj.tomonth != null)
                    param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fnghgemissionreportdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetMarketLedCropDemosTrainingsNewReportData(MnEReportSearchDataModel obj)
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
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                    param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                    param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fnmarketledcropdemostrainingsnewreportdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        #region Mavim Bridge Technical Support
        public Result<string> GetMavimBridgeTechnicalSupportReportSearchData(MnEReportSearchDataModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fnmavimbridgetechnicalsupporttrainingexposurecrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetOutReachActivitiesForPPMapReportSearchData(MnEReportSearchDataModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                
                resultList = _resultListDI.SelectResult("mne.fncomponentboutreachactivitiesppmapcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        public Result<string> GetCommodityStewardshipCouncilReportDetails(MnEReportSearchDataModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (obj.fromyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromyear));
                param.Add(_baseRepository.PrepareCommand("@p_frommonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.frommonth));
                if (obj.toyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_toyearid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.toyear));
                param.Add(_baseRepository.PrepareCommand("@p_tomonthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tomonth));

                resultList = _resultListDI.SelectResult("MnE.fncomoditystewardshipcouncilreport", param);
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
