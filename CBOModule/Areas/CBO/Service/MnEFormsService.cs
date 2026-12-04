using CBOModule.Areas.CBO.Interface;
using CBOModule.Areas.CBO.Models;
using MasterMS.Areas.Shared.Models;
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
    public class MnEFormsService : IMnEForms
    {
        private string agricoopConnectionString = "Server=10.195.202.66;Port=2433;User Id=postgres;Password=postgres;Database=agricoop_mh";
        string page = "MnE Forms Services";
        ICustomLogger _customLogger;

        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;
        public readonly IHttpClientFactory _httpClientFactory;
        public HttpClient _httpClient;
        string token = string.Empty;
        string refresh_token = string.Empty;

        public MnEFormsService(ICustomLogger customLogger, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList)
        {
            _customLogger = customLogger;
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
        }

        public Result<string> GetAllDropdownData_MnE(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                if (obj.districtid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.districtid));

                resultList = _resultListDI.SelectResult("MnE.GetAllDropdownData_MnEForms", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetCapabilityAssessmentDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.fnGetCapabilityAssessmentDoASubmittedDetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> AddUpdateCapabilityAssessmentDetails(CapabilityAssessmentModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_halfyearly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.HalfYearly));
                param.Add(_baseRepository.PrepareCommand("@p_externaltechagnhired", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ExternalTechAgnHired));
                param.Add(_baseRepository.PrepareCommand("@p_externaltechagnname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ExternalTechAgnName));
                param.Add(_baseRepository.PrepareCommand("@p_capaasdoaprepared", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CapaAsDoAPrepared));
                if (!string.IsNullOrEmpty(obj.InPlanningEffTrackingSys))
                    param.Add(_baseRepository.PrepareCommand("@p_inplanningefftrackingsys", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.InPlanningEffTrackingSys));
                if (!string.IsNullOrEmpty(obj.StrengthCapFunctionalAreas))
                    param.Add(_baseRepository.PrepareCommand("@p_strengthcapfunctionalareas", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.StrengthCapFunctionalAreas));
                if (!string.IsNullOrEmpty(obj.StaffCapacityEnhancementPlan))
                    param.Add(_baseRepository.PrepareCommand("@p_staffcapacityenhancementplan", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.StaffCapacityEnhancementPlan));
                if (!string.IsNullOrEmpty(obj.AdminAspectsDoA))
                    param.Add(_baseRepository.PrepareCommand("@p_adminaspectsdoa", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AdminAspectsDoA));
                if (!string.IsNullOrEmpty(obj.RptCapaAssessmentSharedDoA))
                    param.Add(_baseRepository.PrepareCommand("@p_rptcapaassessmentshareddoa", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RptCapaAssessmentSharedDoA));
                if (!string.IsNullOrEmpty(obj.DateSubmissionOfDoA))
                    param.Add(_baseRepository.PrepareCommand("@p_datesubmissionofdoa", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.DateSubmissionOfDoA));
                if (!string.IsNullOrEmpty(obj.Expenditure))
                    param.Add(_baseRepository.PrepareCommand("@p_expenditure", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Expenditure));
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnGetCapabilityAssessmentDoASubmittedDetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> DeleteCapabilityAssessmentDetails(CapabilityAssessmentModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnGetCapabilityAssessmentDoASubmittedDetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetCapabilityAssessmentVanaRametiDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.CRUDCapabilityAssessmentVanRameDetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> AddUpdateCapabilityAssessmentVanRameDetails(CapabilityAssessmentModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_halfyearly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.HalfYearly));
                param.Add(_baseRepository.PrepareCommand("@p_externaltechagnhired", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ExternalTechAgnHired));
                param.Add(_baseRepository.PrepareCommand("@p_externaltechagnname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ExternalTechAgnName));
                param.Add(_baseRepository.PrepareCommand("@p_capaasdoaprepared", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CapaAsDoAPrepared));
                if (!string.IsNullOrEmpty(obj.InPlanningEffTrackingSys))
                    param.Add(_baseRepository.PrepareCommand("@p_inplanningefftrackingsys", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.InPlanningEffTrackingSys));
                if (!string.IsNullOrEmpty(obj.StrengthCapFunctionalAreas))
                    param.Add(_baseRepository.PrepareCommand("@p_strengthcapfunctionalareas", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.StrengthCapFunctionalAreas));
                if (!string.IsNullOrEmpty(obj.StaffCapacityEnhancementPlan))
                    param.Add(_baseRepository.PrepareCommand("@p_staffcapacityenhancementplan", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.StaffCapacityEnhancementPlan));
                if (!string.IsNullOrEmpty(obj.AdminAspectsDoA))
                    param.Add(_baseRepository.PrepareCommand("@p_adminaspectsdoa", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AdminAspectsDoA));
                if (!string.IsNullOrEmpty(obj.RptCapaAssessmentSharedDoA))
                    param.Add(_baseRepository.PrepareCommand("@p_rptcapaassessmentshareddoa", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RptCapaAssessmentSharedDoA));
                if (!string.IsNullOrEmpty(obj.DateSubmissionOfDoA))
                    param.Add(_baseRepository.PrepareCommand("@p_datesubmissionofdoa", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.DateSubmissionOfDoA));
                if (!string.IsNullOrEmpty(obj.Expenditure))
                    param.Add(_baseRepository.PrepareCommand("@p_expenditure", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Expenditure));
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.CRUDCapabilityAssessmentVanRameDetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> DeleteCapabilityAssessmentVanRameDetails(CapabilityAssessmentModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.CRUDCapabilityAssessmentVanRameDetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetActivitySchAssessmentDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.CRUDActivitySchduledAssessmentDetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> AddUpdateActivitySchAssessmentDetails(ActivitiesSchAssessment obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_halfyearly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.HalfYearly));
                param.Add(_baseRepository.PrepareCommand("@p_activity", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Activities));
                param.Add(_baseRepository.PrepareCommand("@p_activitiesmajorrec", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ActivitiesMajorRec));
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.CRUDActivitySchduledAssessmentDetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> DeleteActivitySchAssessmentDetails(ActivitiesSchAssessment obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.CRUDActivitySchduledAssessmentDetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetFieldHorticultureCropsDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.CRUDFieldAndHorticultureCropsDetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> AddUpdateFieldHorticultureCropsDetails(FieldHorticultureCropsModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_district", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.District));
                param.Add(_baseRepository.PrepareCommand("@p_nofarmers", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.nofarmers));
                param.Add(_baseRepository.PrepareCommand("@p_noofffs", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.noofffs));
                param.Add(_baseRepository.PrepareCommand("@p_noofattendinginstate", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.noofattendinginstate));
                param.Add(_baseRepository.PrepareCommand("@p_noofattendingoutstate", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.noofattendingoutstate));
                
                resultList = _resultListDI.InsertUpdateResult("MnE.CRUDFieldAndHorticultureCropsDetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> DeleteFieldHorticultureCropsDetails(FieldHorticultureCropsModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.CRUDFieldAndHorticultureCropsDetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetMarketLedCropDemosTrainingsDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.CRUDMarketLedCropDemosTrainingsDetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> AddUpdateMarketLedCropDemosTrainingsDetails(MarketLedCropDemosTrainingsModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_quarter", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Quarter));
                param.Add(_baseRepository.PrepareCommand("@p_district", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.District));
                param.Add(_baseRepository.PrepareCommand("@p_taluka", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Taluka));
                param.Add(_baseRepository.PrepareCommand("@p_cboname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBOName));
                param.Add(_baseRepository.PrepareCommand("@p_marketledcropdemos", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.MarketLedCropDemos));
                param.Add(_baseRepository.PrepareCommand("@p_placemarketledcropdemo", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.PlaceMarketLedCropDemo));
                param.Add(_baseRepository.PrepareCommand("@p_areamarketledcropdemo", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AreaMarketLedCropDemo));
                param.Add(_baseRepository.PrepareCommand("@p_nofarmers", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.NoFarmers));
                param.Add(_baseRepository.PrepareCommand("@p_conductiontraininggap", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ConductionTrainingGAP));
                param.Add(_baseRepository.PrepareCommand("@p_triningdate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.TriningDate));
                param.Add(_baseRepository.PrepareCommand("@p_triningplace", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.TriningPlace));
                param.Add(_baseRepository.PrepareCommand("@p_nofarmerscertifiedgap", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.NoFarmersCertifiedGAP));
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.CRUDMarketLedCropDemosTrainingsDetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> DeleteMarketLedCropDemosTrainingsDetails(MarketLedCropDemosTrainingsModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.CRUDMarketLedCropDemosTrainingsDetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetBeneficiariesReachedPriceDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.CRUDBeneficiariesReachedPriceForecastDetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetSurveyYearList(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.CRUDBeneficiariesReachedPriceForecastDetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> AddUpdateBeneficiariesReachedPriceDetails(BeneficiariesReachedPriceModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_quarter", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Quarter));
                param.Add(_baseRepository.PrepareCommand("@p_modedis", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ModeDis));
                param.Add(_baseRepository.PrepareCommand("@p_nobeneficiaries", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.NoBeneficiaries));
                param.Add(_baseRepository.PrepareCommand("@p_surveyname", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.surveyname));
                param.Add(_baseRepository.PrepareCommand("@p_femalebeneficiariesprice", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.femalebeneficiariesprice));
                param.Add(_baseRepository.PrepareCommand("@p_scstbeneficiariesprice", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.scstbeneficiariesprice));
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.CRUDBeneficiariesReachedPriceForecastDetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> DeleteBeneficiariesReachedPriceDetails(BeneficiariesReachedPriceModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.CRUDBeneficiariesReachedPriceForecastDetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetRiskMitigationAdvisoriesForGovDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.CRUDRiskMitigationAdvisoriesForGovDetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> AddUpdateRiskMitigationAdvisoriesForGovDetails(RiskMitigationAdvisoriesForGovModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_quarter", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Quarter));
                param.Add(_baseRepository.PrepareCommand("@p_conductedname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ConductedName));
                param.Add(_baseRepository.PrepareCommand("@p_conductedtheme", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ConductedTheme));
                param.Add(_baseRepository.PrepareCommand("@p_conducteddate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ConductedDate));
                param.Add(_baseRepository.PrepareCommand("@p_reportprepared", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ReportPrepared));
                if (!string.IsNullOrEmpty(obj.ReportShared))
                    param.Add(_baseRepository.PrepareCommand("@p_reportshared", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ReportShared));
                if (!string.IsNullOrEmpty(obj.SharingReportDate))
                    param.Add(_baseRepository.PrepareCommand("@p_sharingreportdate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.SharingReportDate));
                if (!string.IsNullOrEmpty(obj.AdvisoryProGov))
                    param.Add(_baseRepository.PrepareCommand("@p_advisoryprogov", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AdvisoryProGov));
                if (!string.IsNullOrEmpty(obj.SharingAdvisoryDate))
                    param.Add(_baseRepository.PrepareCommand("@p_sharingadvisorydate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.SharingAdvisoryDate));
                if (!string.IsNullOrEmpty(obj.Expenditure))
                    param.Add(_baseRepository.PrepareCommand("@p_expenditure", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Expenditure));
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.CRUDRiskMitigationAdvisoriesForGovDetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> DeleteRiskMitigationAdvisoriesForGovDetails(RiskMitigationAdvisoriesForGovModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.CRUDRiskMitigationAdvisoriesForGovDetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetStudyRptConstraintsDevelopmentStrategyDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.CRUDStudyRptConstraintsDevelopmentStrategyDetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> AddUpdateStudyRptConstraintsDevelopmentStrategyDetails(StudyRptConstraintsDevelopmentStrategyModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_halfyearly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.HalfYearly));
                param.Add(_baseRepository.PrepareCommand("@p_externalconsultantname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ExternalConsultantName));
                param.Add(_baseRepository.PrepareCommand("@p_consultantname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ConsultantName));
                param.Add(_baseRepository.PrepareCommand("@p_conductedstudy", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ConductedStudy));
                param.Add(_baseRepository.PrepareCommand("@p_conductedstudytheme", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ConductedStudyTheme));
                param.Add(_baseRepository.PrepareCommand("@p_conductedstudydate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ConductedStudyDate));
                param.Add(_baseRepository.PrepareCommand("@p_reportprepared", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ReportPrepared));
                if (!string.IsNullOrEmpty(obj.ReportShared))
                    param.Add(_baseRepository.PrepareCommand("@p_reportshared", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ReportShared));
                if (!string.IsNullOrEmpty(obj.ReportSharingDate))
                    param.Add(_baseRepository.PrepareCommand("@p_reportsharingdate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ReportSharingDate));
                if (!string.IsNullOrEmpty(obj.Expenditure))
                    param.Add(_baseRepository.PrepareCommand("@p_expenditure", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Expenditure));
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.CRUDStudyRptConstraintsDevelopmentStrategyDetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> DeleteStudyRptConstraintsDevelopmentStrategyDetails(StudyRptConstraintsDevelopmentStrategyModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.CRUDStudyRptConstraintsDevelopmentStrategyDetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        #region DoM Forms
        public Result<string> GetCapabilityAssessmentDetails_DoM(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.fnGetCapabilityAssessmentDoMDetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> AddUpdateCapabilityAssessmentDetails_DoM(CapabilityAssessmentModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_halfyearly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.HalfYearly));
                param.Add(_baseRepository.PrepareCommand("@p_externaltechagnhired", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ExternalTechAgnHired));
                if (!string.IsNullOrEmpty(obj.ExternalTechAgnName))
                    param.Add(_baseRepository.PrepareCommand("@p_externaltechagnname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ExternalTechAgnName));
                if (!string.IsNullOrEmpty(obj.CapaAsDoMPrepared))
                    param.Add(_baseRepository.PrepareCommand("@p_capaasdomprepared", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CapaAsDoMPrepared));
                if (!string.IsNullOrEmpty(obj.CapaAsDoMShared))
                    param.Add(_baseRepository.PrepareCommand("@p_capaasdomshared", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CapaAsDoMShared));
                if (!string.IsNullOrEmpty(obj.Expenditure))
                    param.Add(_baseRepository.PrepareCommand("@p_expenditure", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Expenditure));
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnGetCapabilityAssessmentDoMDetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> DeleteCapabilityAssessmentDetails_DoM(CapabilityAssessmentModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnGetCapabilityAssessmentDoMDetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetActivitySchAssessmentDetails_DoM(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.CRUDActivitySchduledAssessmentDetails_DoM", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> AddUpdateActivitySchAssessmentDetails_DoM(ActivitiesSchAssessment obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_halfyearly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.HalfYearly));
                param.Add(_baseRepository.PrepareCommand("@p_activity", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Activities));
                param.Add(_baseRepository.PrepareCommand("@p_activitiesmajorrec", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ActivitiesMajorRec));
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.CRUDActivitySchduledAssessmentDetails_DoM", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> DeleteActivitySchAssessmentDetails_DoM(ActivitiesSchAssessment obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.CRUDActivitySchduledAssessmentDetails_DoM", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetWorkshopsMarketRegulationsDoM(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.CRUFWorkshopsMarketRegulationsDoM", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> AddUpdateWorkshopsMarketRegulationsDoM(WorkshopsMarketRegulationsModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Month));
                if(obj.WorkshopType > 0)
                param.Add(_baseRepository.PrepareCommand("@p_workshoptype", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.WorkshopType));
                param.Add(_baseRepository.PrepareCommand("@p_workshoptheme", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.WorkshopTheme));
                param.Add(_baseRepository.PrepareCommand("@p_workshopdate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.WorkshopDate));
                param.Add(_baseRepository.PrepareCommand("@p_workshopplace", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.WorkshopPlace));
                param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.DistrictId));
                param.Add(_baseRepository.PrepareCommand("@p_staffattworkshopno", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.StaffAttWorkshopNo));
                param.Add(_baseRepository.PrepareCommand("@p_expenditure", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Expenditure));
                param.Add(_baseRepository.PrepareCommand("@p_activitytype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ActivityType));
                
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.CRUFWorkshopsMarketRegulationsDoM", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> DeleteWorkshopsMarketRegulationsDoM(WorkshopsMarketRegulationsModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.CRUFWorkshopsMarketRegulationsDoM", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetDisseminationMarketInformationDoM(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.CRUFDisseminationMarketInformationDoM", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> AddUpdateDisseminationMarketInformationDoM(DisseminationMarketInformationModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_halfyearly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.HalfYearly));
                param.Add(_baseRepository.PrepareCommand("@p_callcentreestablished", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CallCentreEstablished));
                if (!string.IsNullOrEmpty(obj.DisbursementInfoMode))
                    param.Add(_baseRepository.PrepareCommand("@p_disbursementinfomode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.DisbursementInfoMode));
                if (!string.IsNullOrEmpty(obj.CallCentreTimings))
                    param.Add(_baseRepository.PrepareCommand("@p_callcentretimings", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CallCentreTimings));
                if (!string.IsNullOrEmpty(obj.ToTiming))
                    param.Add(_baseRepository.PrepareCommand("@p_totiming", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ToTiming));
                if (!string.IsNullOrEmpty(obj.AvailableLang))
                    param.Add(_baseRepository.PrepareCommand("@p_availablelang", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AvailableLang));
                if (!string.IsNullOrEmpty(obj.ServicStartDate))
                    param.Add(_baseRepository.PrepareCommand("@p_servicstartdate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ServicStartDate));
                if (!string.IsNullOrEmpty(obj.Expenditure))
                    param.Add(_baseRepository.PrepareCommand("@p_expenditure", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Expenditure));
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.CRUFDisseminationMarketInformationDoM", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> DeleteDisseminationMarketInformationDoM(DisseminationMarketInformationModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.CRUFDisseminationMarketInformationDoM", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetTrainingsConductedAPMCDoM(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.CRUFTrainingsConductedAPMCDoM", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> AddUpdateTrainingsConductedAPMCDoM(TrainingsConductedAPMCModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Month));
                param.Add(_baseRepository.PrepareCommand("@p_trainingtheme", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.TrainingTheme));
                param.Add(_baseRepository.PrepareCommand("@p_trainingdate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.TrainingDate));
                param.Add(_baseRepository.PrepareCommand("@p_traningplace", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.TraningPlace));
                param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.DistrictId));
                param.Add(_baseRepository.PrepareCommand("@p_trainingatteno", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.TrainingAtteNo));
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.CRUFTrainingsConductedAPMCDoM", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> DeleteTrainingsConductedAPMCDoM(TrainingsConductedAPMCModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.CRUFTrainingsConductedAPMCDoM", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetDisputeResolutionsToFieldOfficersDOM(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.CRUFDisputeResolutionsToFieldOfficersDOM", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> AddUpdateDisputeResolutionsToFieldOfficersDOM(DisputeResolutionsToFieldOfficersModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_halfyearly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.HalfYearly));
                param.Add(_baseRepository.PrepareCommand("@p_trainingtheme", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.TrainingTheme));
                param.Add(_baseRepository.PrepareCommand("@p_trainingdate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.TrainingDate));
                param.Add(_baseRepository.PrepareCommand("@p_traningplace", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.TraningPlace));
                param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.DistrictId));
                param.Add(_baseRepository.PrepareCommand("@p_trainingatteno", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.TrainingAtteNo));
                param.Add(_baseRepository.PrepareCommand("@p_disputeres", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.DisputeRes));
                param.Add(_baseRepository.PrepareCommand("@p_expenditure", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Expenditure));
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.CRUFDisputeResolutionsToFieldOfficersDOM", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> DeleteDisputeResolutionsToFieldOfficersDOM(DisputeResolutionsToFieldOfficersModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.CRUFDisputeResolutionsToFieldOfficersDOM", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetResearchStudiesInitiatedDoM(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.CRUFResearchStudiesInitiatedDoM", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> AddUpdateResearchStudiesInitiatedDoM(ResearchStudiesInitiatedModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_halfyearly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.HalfYearly));
                param.Add(_baseRepository.PrepareCommand("@p_technicalcellest", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.TechnicalCellEst));
                param.Add(_baseRepository.PrepareCommand("@p_serviceproapp", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ServiceProApp));
                param.Add(_baseRepository.PrepareCommand("@p_initiationres", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.InitiationRes));
                param.Add(_baseRepository.PrepareCommand("@p_researchtheme", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ResearchTheme));
                param.Add(_baseRepository.PrepareCommand("@p_status", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Status));
                param.Add(_baseRepository.PrepareCommand("@p_researchstudypub", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ResearchStudyPub));
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.CRUFResearchStudiesInitiatedDoM", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> DeleteResearchStudiesInitiatedDoM(ResearchStudiesInitiatedModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.CRUFResearchStudiesInitiatedDoM", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Creation of Livestock Masterpan
        public Result<string> GetLivestockMasterPlanDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.fngetcreationlivestockmasterplandetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> AddUpdateLivestockMasterPlanDetails(LivestockMasterPlanModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_halfyearly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.HalfYearly));
                param.Add(_baseRepository.PrepareCommand("@p_livestockmasterplan", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.DevlopmentLivestockMasterplan));
                if (!string.IsNullOrEmpty(obj.EffectiveStartDateofImplementation))
                    param.Add(_baseRepository.PrepareCommand("@p_effectivestartdate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.EffectiveStartDateofImplementation));
                if (!string.IsNullOrEmpty(obj.Expenditure))
                    param.Add(_baseRepository.PrepareCommand("@p_expenditure", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Expenditure));
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.fngetcreationlivestockmasterplandetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> DeleteLivestockMasterPlanDetails(LivestockMasterPlanModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fngetcreationlivestockmasterplandetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region MAHACOT PMF B.1.4(i) 1
        public Result<string> Getmahacotpmfb14Details(Mahacotpmfb14Model obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));

                resultList = _resultListDI.SelectResult("mne.fnmahacotpmfb14crud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> AddUpdatemahacotpmfb14Details(Mahacotpmfb14Model obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                if (obj.id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
                param.Add(_baseRepository.PrepareCommand("@p_yearid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.yearid));
                param.Add(_baseRepository.PrepareCommand("@p_monthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.monthid));
                param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.districtid));
                param.Add(_baseRepository.PrepareCommand("@p_talukaid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.talukaid));
                param.Add(_baseRepository.PrepareCommand("@p_ginnername", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.ginnername));
                param.Add(_baseRepository.PrepareCommand("@p_empanelmentplatformid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.empanelmentplatformid));
                param.Add(_baseRepository.PrepareCommand("@p_totalnobalesprocessed", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.totalnobalesprocessed));
                param.Add(_baseRepository.PrepareCommand("@p_noofsmartcottonbalesprocessed", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.noofsmartcottonbalesprocessed));
                param.Add(_baseRepository.PrepareCommand("@p_noofsmartcottonbalessold", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.noofsmartcottonbalessold));
                param.Add(_baseRepository.PrepareCommand("@p_ginnergetregistered", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.ginnergetregistered));
                param.Add(_baseRepository.PrepareCommand("@p_noofbalessoldbyregisteredginners", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.noofbalessoldbyregisteredginners));
                param.Add(_baseRepository.PrepareCommand("@p_quantityofbalessoldbyginner", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.quantityofbalessoldbyginner));
                if (!string.IsNullOrEmpty(obj.remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.remarks));
                param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
                param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
                param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));
                param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
                param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));

                resultList = _resultListDI.InsertUpdateResult("mne.fnmahacotpmfb14crud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> Deletemahacotpmfb14Details(Mahacotpmfb14Model obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
                if (obj.id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
                param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
                param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
                param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));


                resultList = _resultListDI.InsertUpdateResult("mne.fnmahacotpmfb14crud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region MAHACOT PMF B.1.4(i) 2
        public Result<string> Getmahacotpmfb142Details(Mahacotpmfb142Model obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));

                resultList = _resultListDI.SelectResult("mne.fnmahacotpmfb142crud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> AddUpdatemahacotpmfb142Details(Mahacotpmfb142Model obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                if (obj.id != null && obj.id != 0)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
                param.Add(_baseRepository.PrepareCommand("@p_yearid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.yearid));
                param.Add(_baseRepository.PrepareCommand("@p_monthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.monthid));
                param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.districtid));
                param.Add(_baseRepository.PrepareCommand("@p_talukaid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.talukaid));
                param.Add(_baseRepository.PrepareCommand("@p_numberoffarmerssellingcotton", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.numberoffarmerssellingcotton));
                param.Add(_baseRepository.PrepareCommand("@p_numberofginnersempanelled", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.numberofginnersempanelled));
                param.Add(_baseRepository.PrepareCommand("@p_numberofempanelledginnersselling", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.numberofempanelledginnersselling));
                param.Add(_baseRepository.PrepareCommand("@p_noofginnersregisteredtosellself", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.noofginnersregisteredtosellself));
                param.Add(_baseRepository.PrepareCommand("@p_noofregisteredginnerssellingself", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.noofregisteredginnerssellingself));
                param.Add(_baseRepository.PrepareCommand("@p_numberofbuyers", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.numberofbuyers));
                param.Add(_baseRepository.PrepareCommand("@p_averagemonthlypriceonine", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.averagemonthlypriceonine));
                param.Add(_baseRepository.PrepareCommand("@p_averagemonthlypricenearbygov", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.averagemonthlypricenearbygov));
                param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.remarks));
                param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
                param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
                param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));
                param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
                param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));

                resultList = _resultListDI.InsertUpdateResult("mne.fnmahacotpmfb142crud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> Deletemahacotpmfb142Details(Mahacotpmfb142Model obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
                if (obj.id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
                param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
                param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
                param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));


                resultList = _resultListDI.InsertUpdateResult("mne.fnmahacotpmfb142crud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region operational integrated facility to msamb
        public Result<string> GetOperationalIntegratedFacilityToMSAMBDetails(OperationalIntegratedFacilityTOMSAMB obj)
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

                resultList = _resultListDI.SelectResult("MnE.CRUDOperationalIntegratedFacilityToMSAMBDetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> AddUpdateOperationalIntegratedFacilityDetails(OperationalIntegratedFacilityTOMSAMB obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_quateryearly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.quateryearly));
                param.Add(_baseRepository.PrepareCommand("@p_isengagementagencyundertakestudy", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.isengagementagencyundertakestudy));
                if (!string.IsNullOrEmpty(obj.studystartdate))
                    param.Add(_baseRepository.PrepareCommand("@p_studystartdate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.studystartdate));
                if (!string.IsNullOrEmpty(obj.studyenddate))
                    param.Add(_baseRepository.PrepareCommand("@p_studyenddate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.studyenddate));
                if (!string.IsNullOrEmpty(obj.completionstatus))
                    param.Add(_baseRepository.PrepareCommand("@p_completionstatus", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.completionstatus));
                if (!string.IsNullOrEmpty(obj.isreportsubmitted))
                    param.Add(_baseRepository.PrepareCommand("@p_isreportsubmitted", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.isreportsubmitted));
                if (!string.IsNullOrEmpty(obj.remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.crudoperationalintegratedfacilitytomsambdetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> DeleteOperationalIntegratedFacilityDetails(OperationalIntegratedFacilityTOMSAMB obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.crudoperationalintegratedfacilitytomsambdetails", param);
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
        public Result<string> GetKnowledgePartnerInterventionDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.fnknowledgepartnerinterventioncrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> AddUpdateKnowledgePartnerInterventionDetails(KnowledgePartnerInterventionModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_halfyearly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.HalfYearly));
                param.Add(_baseRepository.PrepareCommand("@p_engagementknowledgepartner", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.EngagementKnowledgePartner));
                if (!string.IsNullOrEmpty(obj.ReportStartDate))
                    param.Add(_baseRepository.PrepareCommand("@p_startdate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ReportStartDate));
                if (!string.IsNullOrEmpty(obj.ReportEndDate))
                    param.Add(_baseRepository.PrepareCommand("@p_enddate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ReportEndDate));
                if (!string.IsNullOrEmpty(obj.ReportStatus))
                    param.Add(_baseRepository.PrepareCommand("@p_reportstatus", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ReportStatus));
                if (!string.IsNullOrEmpty(obj.SubmissionTo))
                    param.Add(_baseRepository.PrepareCommand("@p_submissionto", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.SubmissionTo));
                if (!string.IsNullOrEmpty(obj.Expenditure))
                    param.Add(_baseRepository.PrepareCommand("@p_expenditure", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Expenditure));
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnknowledgepartnerinterventioncrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> DeleteKnowledgePartnerInterventionDetails(KnowledgePartnerInterventionModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnknowledgepartnerinterventioncrud", param);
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
        public Result<string> GetServiceTrainingStaffGAHPDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.fnservicetrainingahdstaffdetailscrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> AddUpdateServiceTrainingStaffGAHPDetails(ServiceTrainingAHDStaffGAHPModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_quaterly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Quaterly));
                param.Add(_baseRepository.PrepareCommand("@p_appointmenttsa", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AppointmentofTSA));
                param.Add(_baseRepository.PrepareCommand("@p_startdate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.TrainingStartDate));
                param.Add(_baseRepository.PrepareCommand("@p_enddate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.TrainingEndDate));
                param.Add(_baseRepository.PrepareCommand("@p_tsaname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.NameofTSA));
                param.Add(_baseRepository.PrepareCommand("@p_trainingtheme", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ThemeofTraining));
                param.Add(_baseRepository.PrepareCommand("@p_trainingplace", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.PlaceofTraining));
                param.Add(_baseRepository.PrepareCommand("@p_district", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.District));
                param.Add(_baseRepository.PrepareCommand("@p_staffattendedtraining", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.StaffAttendedTraining));
                if (!string.IsNullOrEmpty(obj.Expenditure))
                    param.Add(_baseRepository.PrepareCommand("@p_expenditure", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Expenditure));
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));
                if(obj.NoOfCboAttendTraining > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_noofcboattendtraining", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.NoOfCboAttendTraining));
                resultList = _resultListDI.InsertUpdateResult("MnE.fnservicetrainingahdstaffdetailscrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> DeleteServiceTrainingStaffGAHPDetails(ServiceTrainingAHDStaffGAHPModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnservicetrainingahdstaffdetailscrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Bridge Technical Support Training and Exposure Visits
        public Result<string> GetBridgeTechnicalSupportDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.fnbridgetechnicalsupporttrainingexposurecrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> AddBridgeTechnicalSupportUpdateDetails(CLFCMRCBridgeTechnicalSupportModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_quaterly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Quaterly));
                param.Add(_baseRepository.PrepareCommand("@p_trainingtheme", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ThemeofTraining));
                param.Add(_baseRepository.PrepareCommand("@p_trainingdate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.TrainingDate));
                param.Add(_baseRepository.PrepareCommand("@p_trainingplace", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.PlaceofTraining));
                param.Add(_baseRepository.PrepareCommand("@p_district", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.District));
                param.Add(_baseRepository.PrepareCommand("@p_memberattendtraining", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.MemberAttendedTraining));
                param.Add(_baseRepository.PrepareCommand("@p_clfcmrcattendtraining", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.CLFCMRCAttendedTraining));
                param.Add(_baseRepository.PrepareCommand("@p_trainedentitytype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.TrainedEntityType));
                param.Add(_baseRepository.PrepareCommand("@p_noofbodstrained", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.NoOfBODsTrained));
                param.Add(_baseRepository.PrepareCommand("@p_noofshareholderstrained", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.NoOfShareHoldersTrained));
                
                if (!string.IsNullOrEmpty(obj.Expenditure))
                    param.Add(_baseRepository.PrepareCommand("@p_expenditure", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Expenditure));
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnbridgetechnicalsupporttrainingexposurecrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> DeleteBridgeTechnicalSupportDetails(CLFCMRCBridgeTechnicalSupportModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnbridgetechnicalsupporttrainingexposurecrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Mentoring, Hand held support and Training of entrepreneurs on issues of quality, food certification and traceability
        public Result<string> GetEntrepreneursTrainingIssuesDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.fnentrepreneurtrainingissuescrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> AddUpdateEntrepreneursTrainingIssuesDetails(EntrepreneursTrainingIssuesModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_quaterly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Quaterly));
                param.Add(_baseRepository.PrepareCommand("@p_trainingtheme", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ThemeofTraining));
                param.Add(_baseRepository.PrepareCommand("@p_trainingdate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.TrainingDate));
                param.Add(_baseRepository.PrepareCommand("@p_trainingplace", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.PlaceofTraining));
                param.Add(_baseRepository.PrepareCommand("@p_district", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.District));
                param.Add(_baseRepository.PrepareCommand("@p_entrepreneurattendedtraining", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.EntrepreneursAttendedTraining));
                param.Add(_baseRepository.PrepareCommand("@p_numberofmale", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.NoofMale));
                param.Add(_baseRepository.PrepareCommand("@p_numberoffemale", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.NoofFemale));
                param.Add(_baseRepository.PrepareCommand("@p_numberofscst", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.NoofScst));
                param.Add(_baseRepository.PrepareCommand("@p_numberofothers", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.NoofOthers));
                if (!string.IsNullOrEmpty(obj.Expenditure))
                    param.Add(_baseRepository.PrepareCommand("@p_expenditure", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Expenditure));
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnentrepreneurtrainingissuescrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> DeleteEntrepreneursTrainingIssuesDetails(EntrepreneursTrainingIssuesModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnentrepreneurtrainingissuescrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Mentoring, Hand held support and Training of entrepreneurs on issues of quality, food certification and traceability
        public Result<string> GetWeeklyMarketFoodPilotDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.fnweeklymarketfoodpilotinterventioncrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> AddUpdateWeeklyMarketFoodPilotDetails(WeeklyMarketFoodInterventionModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_quaterly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Quaterly));
                param.Add(_baseRepository.PrepareCommand("@p_farmermarketname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.FarmerMarketName));
                param.Add(_baseRepository.PrepareCommand("@p_facilitiesdeveloped", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.FacilitiesDeveloped));
                param.Add(_baseRepository.PrepareCommand("@p_establishmenetdate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.EstablishmentDate));
                param.Add(_baseRepository.PrepareCommand("@p_placeofestablishment", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.PlaceofEstablishment));
                param.Add(_baseRepository.PrepareCommand("@p_organizername", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.FarmerMarketOrganizerName));
                param.Add(_baseRepository.PrepareCommand("@p_noofparticipants", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.NoOfCBOParticipants));
                param.Add(_baseRepository.PrepareCommand("@p_nooffarmerparticipants", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.nooffarmerparticipants));
                param.Add(_baseRepository.PrepareCommand("@p_volumeoffpo", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.volumeoffpo));
                param.Add(_baseRepository.PrepareCommand("@p_volumeofmrl", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.volumeofmrl));
                param.Add(_baseRepository.PrepareCommand("@p_valueoftraded", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.valueoftraded));
                if (!string.IsNullOrEmpty(obj.Expenditure))
                    param.Add(_baseRepository.PrepareCommand("@p_expenditure", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Expenditure));
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnweeklymarketfoodpilotinterventioncrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> DeleteWeeklyMarketFoodPilotDetails(WeeklyMarketFoodInterventionModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnweeklymarketfoodpilotinterventioncrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Establishment of functioning Agriculture Stewardship Councils, CBOs members and non-CBO members of the ASCs
        public Result<string> GetAgricultureStewardshipCouncilDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.fnestablishmentstewardshipcouncilcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> AddUpdateAgricultureStewardshipCouncilDetails(AgricultureStewardshipCouncilModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_quaterly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Quaterly));
                param.Add(_baseRepository.PrepareCommand("@p_nameofcsc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.NameOfCSC));
                param.Add(_baseRepository.PrepareCommand("@p_focuscrop", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.FocusCrop));
                param.Add(_baseRepository.PrepareCommand("@p_contributedpolicy", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ContributedPolicy));
                param.Add(_baseRepository.PrepareCommand("@p_registrationstatus", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RegistrationStatus));
                param.Add(_baseRepository.PrepareCommand("@p_totalcboassociated", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.TotalCBOAssociated));
                param.Add(_baseRepository.PrepareCommand("@p_totalcbomember", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.NoOfCBOMember));
                param.Add(_baseRepository.PrepareCommand("@p_totalcivilsociety", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.NoOfCivilSociety));
                param.Add(_baseRepository.PrepareCommand("@p_totalnoncbomember", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.NoOfNonCBOMember));
                param.Add(_baseRepository.PrepareCommand("@p_totalprivatesector", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.NoOfPrivateSector));
                param.Add(_baseRepository.PrepareCommand("@p_totalresearchinstitute", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.NoOfResearchInstitute));
                param.Add(_baseRepository.PrepareCommand("@p_totalserviceprovider", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.NoOfServiceProvider));
                param.Add(_baseRepository.PrepareCommand("@p_totalmembersinasc", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.TotalMembersASC));
                param.Add(_baseRepository.PrepareCommand("@p_totalfinancebycsc", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.TotalFinanceByCSC));
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnestablishmentstewardshipcouncilcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> DeleteAgricultureStewardshipCouncilDetails(AgricultureStewardshipCouncilModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnestablishmentstewardshipcouncilcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Institutional re-alignment and stregthening of Department of Agriculture and allied departments towards outcomes
        public Result<string> GetInstitutionalRealignmentStregtheningDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.fninstitutionalrealignmentstregtheningcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> AddUpdateInstitutionalRealignmentStregtheningDetails(InstitutionalRealignmentStregtheningModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_quaterly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Quaterly));
                param.Add(_baseRepository.PrepareCommand("@p_reportsuggestionhr", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ReportSuggestiontoHR));
                if (!string.IsNullOrEmpty(obj.NameofHR))
                    param.Add(_baseRepository.PrepareCommand("@p_nameofhr", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.NameofHR));
                if (!string.IsNullOrEmpty(obj.StatusofAdoption))
                    param.Add(_baseRepository.PrepareCommand("@p_statusofadoption", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.StatusofAdoption));
                if (!string.IsNullOrEmpty(obj.Expenditure))
                    param.Add(_baseRepository.PrepareCommand("@p_expenditure", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Expenditure));
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.fninstitutionalrealignmentstregtheningcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> DeleteInstitutionalRealignmentStregtheningDetails(InstitutionalRealignmentStregtheningModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fninstitutionalrealignmentstregtheningcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Staff training management plan developed
        public Result<string> GetStaffTrainingManagementDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.fnstafftrainingmanagementplancrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> AddUpdateStaffTrainingManagementDetails(StaffTrainingManagementPlanModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_quaterly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Quaterly));
                param.Add(_baseRepository.PrepareCommand("@p_plandeveloped", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.PlanDeveloped));
                if (!string.IsNullOrEmpty(obj.DevelopmentProcessAppraisal))
                    param.Add(_baseRepository.PrepareCommand("@p_developmentprocessappraisal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.DevelopmentProcessAppraisal));
                if (!string.IsNullOrEmpty(obj.DevelopmentSystemTracking))
                    param.Add(_baseRepository.PrepareCommand("@p_developmentsystemtracking", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.DevelopmentSystemTracking));
                if (!string.IsNullOrEmpty(obj.PlanSharedWorldBank))
                    param.Add(_baseRepository.PrepareCommand("@p_plansharedworldbank", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.PlanSharedWorldBank));
                if (!string.IsNullOrEmpty(obj.Expenditure))
                    param.Add(_baseRepository.PrepareCommand("@p_expenditure", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Expenditure));
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnstafftrainingmanagementplancrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> DeleteStaffTrainingManagementDetails(StaffTrainingManagementPlanModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnstafftrainingmanagementplancrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Scheme implementation and financing converged on basis of cluster/commodity plans developed
        public Result<string> GetSchemeImplementationFinancingDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.fnschemeimplementationfinancingcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> AddUpdateSchemeImplementationFinancingDetails(SchemeImplementationFinancingModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_quaterly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Quaterly));
                param.Add(_baseRepository.PrepareCommand("@p_developmentclusterplan", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.DevelopmentClusterPlan));
                param.Add(_baseRepository.PrepareCommand("@p_convergenceofschemes", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ConvergenceOfSchemes));
                param.Add(_baseRepository.PrepareCommand("@p_clustersharedworldbank", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ClusterSharedWorldBank));
                param.Add(_baseRepository.PrepareCommand("@p_schemeconvergenceplanobjectives", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.SchemeConvergencePlanObjectives));
                param.Add(_baseRepository.PrepareCommand("@p_reportsofactivities", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ReportsOfActivities));
                if (!string.IsNullOrEmpty(obj.Expenditure))
                    param.Add(_baseRepository.PrepareCommand("@p_expenditure", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Expenditure));
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnschemeimplementationfinancingcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> DeleteSchemeImplementationFinancingDetails(SchemeImplementationFinancingModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnschemeimplementationfinancingcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Progress against outcome goals tracked and reported annually
        public Result<string> GetOutcomeGoalsTrackedReporedDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.fnprocessoutcomegoaltrackedandreportedcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> AddUpdateOutcomeGoalsTrackedReporedDetails(ProcessOutcomeGoalsTrackedReportedModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_quaterly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Quaterly));
                param.Add(_baseRepository.PrepareCommand("@p_outgoals", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.OutcomeGoals));
                param.Add(_baseRepository.PrepareCommand("@p_status", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Status));
                if (!string.IsNullOrEmpty(obj.WorldBankReported))
                    param.Add(_baseRepository.PrepareCommand("@p_worldbankreported", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.WorldBankReported));
                if (!string.IsNullOrEmpty(obj.ReportingDate))
                    param.Add(_baseRepository.PrepareCommand("@p_reportingdate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ReportingDate));
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnprocessoutcomegoaltrackedandreportedcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> DeleteOutcomeGoalsTrackedReporedDetails(ProcessOutcomeGoalsTrackedReportedModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnprocessoutcomegoaltrackedandreportedcrud", param);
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
        public Result<string> GetStateWarehousingGridIntegrationDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.fnstatewarehousingintegrationcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetStateWarehousingGridIntegrationDetailsNew(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.fnstatewarehousingintegrationcrud_new", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> AddUpdateStateWarehousingGridIntegrationDetails(StateWarehousingIntegrationModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_quaterly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Quaterly));
                param.Add(_baseRepository.PrepareCommand("@p_infrastructureestablish", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ITInfrastructureEstablish));
                if (!string.IsNullOrEmpty(obj.StateWarehousingGrid))
                    param.Add(_baseRepository.PrepareCommand("@p_statewarehouse", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.StateWarehousingGrid));
                if (!string.IsNullOrEmpty(obj.IntegrationDate))
                    param.Add(_baseRepository.PrepareCommand("@p_integrationdate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.IntegrationDate));
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));
                if (!string.IsNullOrEmpty(obj.enwrsoperational))
                    param.Add(_baseRepository.PrepareCommand("@p_enwrsoperational", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.enwrsoperational));
                if (!string.IsNullOrEmpty(obj.male))
                    param.Add(_baseRepository.PrepareCommand("@p_male", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, Convert.ToInt32(obj.male)));
                if (!string.IsNullOrEmpty(obj.female))
                    param.Add(_baseRepository.PrepareCommand("@p_female", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, Convert.ToInt32(obj.female)));
                if (!string.IsNullOrEmpty(obj.scst))
                    param.Add(_baseRepository.PrepareCommand("@p_scst", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, Convert.ToInt32(obj.scst)));
                if (!string.IsNullOrEmpty(obj.nooffarmerpladgeloan))
                    param.Add(_baseRepository.PrepareCommand("@p_nooffarmerpladgeloan", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, Convert.ToInt32(obj.nooffarmerpladgeloan)));
                if (!string.IsNullOrEmpty(obj.amountofpledgeloan))
                    param.Add(_baseRepository.PrepareCommand("@p_amountofpledgeloan", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, Convert.ToDecimal(obj.amountofpledgeloan)));
                
                if (!string.IsNullOrEmpty(obj.nooffarmerwarehousetaken))
                    param.Add(_baseRepository.PrepareCommand("@p_nooffarmerwarehousetaken", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, Convert.ToInt32(obj.nooffarmerwarehousetaken)));
                if (!string.IsNullOrEmpty(obj.nooffarmerwarehousereceipts))
                    param.Add(_baseRepository.PrepareCommand("@p_nooffarmerwarehousereceipts", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, Convert.ToInt32(obj.nooffarmerwarehousereceipts)));
                if (!string.IsNullOrEmpty(obj.nooffarmerloanagainstreceipts))
                    param.Add(_baseRepository.PrepareCommand("@p_nooffarmerloanagainstreceipts", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, Convert.ToInt32(obj.nooffarmerloanagainstreceipts)));
                if (!string.IsNullOrEmpty(obj.farmeramountofpledgeloan))
                    param.Add(_baseRepository.PrepareCommand("@p_farmeramountofpledgeloan", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, Convert.ToDecimal(obj.farmeramountofpledgeloan)));
                if (!string.IsNullOrEmpty(obj.nooffirmwarehousetaken))
                    param.Add(_baseRepository.PrepareCommand("@p_nooffirmwarehousetaken", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, Convert.ToInt32(obj.nooffirmwarehousetaken)));
                if (!string.IsNullOrEmpty(obj.nooffirmwarehousereceipts))
                    param.Add(_baseRepository.PrepareCommand("@p_nooffirmwarehousereceipts", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, Convert.ToInt32(obj.nooffirmwarehousereceipts)));
                if (!string.IsNullOrEmpty(obj.nooffirmloanagainstreceipts))
                    param.Add(_baseRepository.PrepareCommand("@p_nooffirmloanagainstreceipts", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, Convert.ToInt32(obj.nooffirmloanagainstreceipts)));
                if (!string.IsNullOrEmpty(obj.firmamountofpledgeloan))
                    param.Add(_baseRepository.PrepareCommand("@p_firmamountofpledgeloan", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, Convert.ToDecimal(obj.firmamountofpledgeloan)));


                resultList = _resultListDI.InsertUpdateResult("MnE.fnstatewarehousingintegrationcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> AddUpdateStateWarehousingGridIntegrationDetailsNew(StateWarehousingIntegrationModelNew obj)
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
                param.Add(_baseRepository.PrepareCommand("@datajson_statewarehousingintegrationdetails", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, obj.stateWarehousingIntegrationDetails));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnstatewarehousingintegrationcrud_new", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> DeleteStateWarehousingGridIntegrationDetails(StateWarehousingIntegrationModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnstatewarehousingintegrationcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> DeleteStateWarehousingGridIntegrationDetailsNew(StateWarehousingIntegrationModelNew obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnstatewarehousingintegrationcrud_new", param);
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
        public Result<string> GetMarketRegulationsPublicationsDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.fnmarketregulationpublicationreleasedcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> AddUpdateMarketRegulationsPublicationsDetails(MarketRegulationsPublicationReleasedModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_quaterly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Quaterly));
                param.Add(_baseRepository.PrepareCommand("@p_publicationname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.PublicationName));
                param.Add(_baseRepository.PrepareCommand("@p_publicationtheme", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.PublicationTheme));
                param.Add(_baseRepository.PrepareCommand("@p_publicationdate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.PublicationDate));
                if (!string.IsNullOrEmpty(obj.Expenditure))
                    param.Add(_baseRepository.PrepareCommand("@p_expenditure", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Expenditure));
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnmarketregulationpublicationreleasedcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> DeleteMarketRegulationsPublicationsDetails(MarketRegulationsPublicationReleasedModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnmarketregulationpublicationreleasedcrud", param);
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
        public Result<string> GetAnnualRankingMarketsMaharastraDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.fnannualrankingmarketsmaharastracrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> AddUpdateAnnualRankingMarketsMaharastraDetails(AnnualRankingMarketMaharastraPublicationModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_quaterly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Quaterly));
                param.Add(_baseRepository.PrepareCommand("@p_markethealthindicator", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.MarketHealthIndicator));
                param.Add(_baseRepository.PrepareCommand("@p_disseminationannualrankings", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.DisseminationAnnualRankings));
                if (!string.IsNullOrEmpty(obj.FromMonth))
                    param.Add(_baseRepository.PrepareCommand("@p_frommonth", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.FromMonth));
                if (!string.IsNullOrEmpty(obj.ToMonth))
                    param.Add(_baseRepository.PrepareCommand("@p_tomonth", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ToMonth));
                if (!string.IsNullOrEmpty(obj.MarketPublishedAnnualRankings))
                    param.Add(_baseRepository.PrepareCommand("@p_annualrankingsofmarketpublished", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.MarketPublishedAnnualRankings));
                if (!string.IsNullOrEmpty(obj.Expenditure))
                    param.Add(_baseRepository.PrepareCommand("@p_expenditure", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Expenditure));
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnannualrankingmarketsmaharastracrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> DeleteAnnualRankingMarketsMaharastraDetails(AnnualRankingMarketMaharastraPublicationModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnannualrankingmarketsmaharastracrud", param);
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
        public Result<string> GetStaffManagementDevelopedInstitutedDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.fnstaffmanagementplandevelopedinstitutedcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> AddUpdateStaffManagementDevelopedInstitutedDetails(StaffManagementDevelopedInstitutedModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_quaterly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Quaterly));
                param.Add(_baseRepository.PrepareCommand("@p_staffmanagementplandeveloped", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.StaffManagementPlanDeveloped));
                if (!string.IsNullOrEmpty(obj.PerformanceManagementSystem))
                    param.Add(_baseRepository.PrepareCommand("@p_performancemanagementsystem", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.PerformanceManagementSystem));
                if (!string.IsNullOrEmpty(obj.SharedWithWorldBank))
                    param.Add(_baseRepository.PrepareCommand("@p_sharedwithworldbank", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.SharedWithWorldBank));
                if (!string.IsNullOrEmpty(obj.Expenditure))
                    param.Add(_baseRepository.PrepareCommand("@p_expenditure", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Expenditure));
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnstaffmanagementplandevelopedinstitutedcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> DeleteStaffManagementDevelopedInstitutedDetails(StaffManagementDevelopedInstitutedModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnstaffmanagementplandevelopedinstitutedcrud", param);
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
        public Result<string> GetITbasedMisSystemDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.fnitbasedmissystemcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> AddUpdateITbasedMisSystemDetails(ITBasedMISSystemModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_quaterly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Quaterly));
                param.Add(_baseRepository.PrepareCommand("@p_trackingoutcomegoal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.TrackingOutcomeGoal));
                param.Add(_baseRepository.PrepareCommand("@p_issystemimplemented", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.IsSystemImplmented));
                if (!string.IsNullOrEmpty(obj.IsSystemFunctional))
                    param.Add(_baseRepository.PrepareCommand("@p_issystemfunctional", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.IsSystemFunctional));
                if (!string.IsNullOrEmpty(obj.MonthlyReviewReportByMIS))
                    param.Add(_baseRepository.PrepareCommand("@p_monthlyreviewreportbymis", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.MonthlyReviewReportByMIS));
                if (!string.IsNullOrEmpty(obj.Expenditure))
                    param.Add(_baseRepository.PrepareCommand("@p_expenditure", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Expenditure));
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnitbasedmissystemcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> DeleteITbasedMisSystemDetails(ITBasedMISSystemModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnitbasedmissystemcrud", param);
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
        public Result<string> GetStaffPerformanceAppraisalDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.fnstaffperformanceappraisalscrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> AddUpdateStaffPerformanceAppraisalDetails(StaffPerformanceAppraisalModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_quaterly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Quaterly));
                param.Add(_baseRepository.PrepareCommand("@p_developmentannualappraisal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.DevelopmentAnnualAppraisal));
                param.Add(_baseRepository.PrepareCommand("@p_developmentprogressappraisal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.DevelopmentProgressAppraisal));
                param.Add(_baseRepository.PrepareCommand("@p_conductionannualappraisal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ConductionAnnualAppraisal));
                if (!string.IsNullOrEmpty(obj.AnnualReviewStaffAppraisal))
                    param.Add(_baseRepository.PrepareCommand("@p_annualreviewstaffappraisal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AnnualReviewStaffAppraisal));
                if (!string.IsNullOrEmpty(obj.Expenditure))
                    param.Add(_baseRepository.PrepareCommand("@p_expenditure", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Expenditure));
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnstaffperformanceappraisalscrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> DeleteStaffPerformanceAppraisalDetails(StaffPerformanceAppraisalModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnstaffperformanceappraisalscrud", param);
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
        public Result<string> GetStaffTrainedUpgradedDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.fnstafftrainedupgradedmodulecrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> AddUpdateStaffTrainedUpgradedDetails(StaffTrainedUpgradedModulesModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_quaterly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Quaterly));
                param.Add(_baseRepository.PrepareCommand("@p_stafftrainingconducted", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.StaffTrainingConducted));
                param.Add(_baseRepository.PrepareCommand("@p_trainingtheme", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.TrainingTheme));
                param.Add(_baseRepository.PrepareCommand("@p_trainingplace", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.TrainingPlace));
                param.Add(_baseRepository.PrepareCommand("@p_noofstaffattended", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.NoOfStaffAttended));
                param.Add(_baseRepository.PrepareCommand("@p_trainingcompletionreport", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.TrainingCompletionReport));
                param.Add(_baseRepository.PrepareCommand("@p_isdetailssenttoworldbank", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.IsDetailsSentToWorldBank));
                if (!string.IsNullOrEmpty(obj.Expenditure))
                    param.Add(_baseRepository.PrepareCommand("@p_expenditure", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Expenditure));
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnstafftrainedupgradedmodulecrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> DeleteStaffTrainedUpgradedDetails(StaffTrainedUpgradedModulesModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnstafftrainedupgradedmodulecrud", param);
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
        public Result<string> GetIncreaseAreaGapStandardDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.fnincreaseindgapstandardcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> AddUpdatetIncreaseAreaGapStandardDetails(IncreaseAreaGapStandardModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_quaterly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Quaterly));
                param.Add(_baseRepository.PrepareCommand("@p_baselineareagapfinancing", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.BaselineAreaGAPFinancing));
                param.Add(_baseRepository.PrepareCommand("@p_cboname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBOName));
                param.Add(_baseRepository.PrepareCommand("@p_marketledcropdemo", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.MarketLedCropDemo));
                param.Add(_baseRepository.PrepareCommand("@p_nooffarmertrained", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.NoOfFarmerTrained));
                param.Add(_baseRepository.PrepareCommand("@p_areacovered", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.AreaCovered));
                if (!string.IsNullOrEmpty(obj.Expenditure))
                    param.Add(_baseRepository.PrepareCommand("@p_expenditure", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Expenditure));
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnincreaseindgapstandardcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> DeletetIncreaseAreaGapStandardDetails(IncreaseAreaGapStandardModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnincreaseindgapstandardcrud", param);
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
        public Result<string> GetDisputsReportingTrackingSystemDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.fndisputereportingandtrackingsystemcrudfinalcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> AddUpdateDisputsReportingTrackingSystemDetails(DisputsReportingTrackingSystemModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_quaterly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Quaterly));
                param.Add(_baseRepository.PrepareCommand("@p_disputeresolutioncentreestablish", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.DisputeResolutionCentreEstablish));
                if (!string.IsNullOrEmpty(obj.DisputeCentreOperational))
                    param.Add(_baseRepository.PrepareCommand("@p_disputecentreoperational", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.DisputeCentreOperational));
                if (!string.IsNullOrEmpty(obj.CallCentreTiming))
                    param.Add(_baseRepository.PrepareCommand("@p_callcentretiming", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CallCentreTiming));
                if (!string.IsNullOrEmpty(obj.ToTiming))
                     param.Add(_baseRepository.PrepareCommand("@p_totiming", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ToTiming)); //
                if (obj.LanguageAvailable!= null)
                    param.Add(_baseRepository.PrepareCommand("@p_languageavailable", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.LanguageAvailable));
                if (!string.IsNullOrEmpty(obj.ServiceStartDate))
                    param.Add(_baseRepository.PrepareCommand("@p_servicestartdate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ServiceStartDate));
                //if (!string.IsNullOrEmpty(obj.NoOfDisputeReported))
                param.Add(_baseRepository.PrepareCommand("@p_noofdisputereported", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.NoOfDisputeReported));
                //if (!string.IsNullOrEmpty(obj.NoOfDisputeResolved))
                param.Add(_baseRepository.PrepareCommand("@p_noofdisputeresolved", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.NoOfDisputeResolved));
                if (!string.IsNullOrEmpty(obj.Expenditure))
                    param.Add(_baseRepository.PrepareCommand("@p_expenditure", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Expenditure));
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.fndisputereportingandtrackingsystemcrudfinalcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> DeleteDisputsReportingTrackingSystemDetails(DisputsReportingTrackingSystemModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fndisputereportingandtrackingsystemcrudfinal", param);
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
        public Result<string> GetResearchStudiesReformUnitDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.fninitiationresearchstudiesreformunitcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> AddUpdatetResearchStudiesReformUnitDetails(InitiationResearchStudiesReformUnitModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_quaterly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Quaterly));
                param.Add(_baseRepository.PrepareCommand("@p_technicalcellestablish", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.TechnicalCellEstablish));
                param.Add(_baseRepository.PrepareCommand("@p_serviceproviderappoint", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ServiceProviderAppoint));
                param.Add(_baseRepository.PrepareCommand("@p_researchstudiesinitiation", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ResearchStudiesInitiation));
                if (!string.IsNullOrEmpty(obj.ResearchStudyTheme))
                    param.Add(_baseRepository.PrepareCommand("@p_researchstudytheme", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ResearchStudyTheme));
                if (!string.IsNullOrEmpty(obj.StudyStatus))
                    param.Add(_baseRepository.PrepareCommand("@p_studystatus", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.StudyStatus));
                if (!string.IsNullOrEmpty(obj.ResearchStudyPublish))
                    param.Add(_baseRepository.PrepareCommand("@p_researchstudypublish", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ResearchStudyPublish));
                if (!string.IsNullOrEmpty(obj.Expenditure))
                    param.Add(_baseRepository.PrepareCommand("@p_expenditure", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Expenditure));
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.fninitiationresearchstudiesreformunitcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> DeletetResearchStudiesReformUnitDetails(InitiationResearchStudiesReformUnitModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fninitiationresearchstudiesreformunitcrud", param);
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
        public Result<string> GetGrievanceMonitoringDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.fngrievancemonitoringcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> AddUpdateGrievanceMonitoringDetails(GrievanceMonitoringModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_quaterly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Quaterly));
                param.Add(_baseRepository.PrepareCommand("@p_piu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.PIU));
                param.Add(_baseRepository.PrepareCommand("@p_district", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.District));
                param.Add(_baseRepository.PrepareCommand("@p_complaintreceiveddate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ComplaintReceivedDate));
                param.Add(_baseRepository.PrepareCommand("@p_redressalexpecteddate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RedressalExpectedDate));
                param.Add(_baseRepository.PrepareCommand("@p_complaintmode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ComplaintMode));
                param.Add(_baseRepository.PrepareCommand("@p_complainttype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ComplaintType));
                param.Add(_baseRepository.PrepareCommand("@p_complaintsubject", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ComplaintSubject));
                param.Add(_baseRepository.PrepareCommand("@p_acknowledgethreeday", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AcknowledgeThreeDay));
                param.Add(_baseRepository.PrepareCommand("@p_actualredressalgivendate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ActualRedressalGivenDate));
                param.Add(_baseRepository.PrepareCommand("@p_acknowledgesevenday", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AcknowledgeSevenDay));
                param.Add(_baseRepository.PrepareCommand("@p_assignto", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AssignTo));
                param.Add(_baseRepository.PrepareCommand("@p_currentstatus", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CurrentStatus));
                param.Add(_baseRepository.PrepareCommand("@p_closecomplaintrequireday", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.CloseComplaintRequireDay));
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.fngrievancemonitoringcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> DeleteGrievanceMonitoringDetails(GrievanceMonitoringModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fngrievancemonitoringcrud", param);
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
        public Result<string> GetPartnerFinancialInstitutionDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.fnpartnerfinancialinstitutioncrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> AddUpdatePartnerFinancialInstitutionDetails(PartnerFinancialInstitutionModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_quaterly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Quaterly));
                param.Add(_baseRepository.PrepareCommand("@p_financialinstitutionname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.FinancialInstitutionName));
                param.Add(_baseRepository.PrepareCommand("@p_financialinstitutiontype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.FinancialInstitutionType));
                param.Add(_baseRepository.PrepareCommand("@p_mousignaspfi", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.MOUSignedAsPFI));
                param.Add(_baseRepository.PrepareCommand("@p_noofcborecievedcredit", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.NoOfCBORecievedCredit));
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnpartnerfinancialinstitutioncrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> DeletePartnerFinancialInstitutionDetails(PartnerFinancialInstitutionModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnpartnerfinancialinstitutioncrud", param);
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
        public Result<string> GetCboRatedAgencyDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.fncboratedagencycrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> AddUpdateCboRatedAgencyDetails(CboRatedAgencyModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_quaterly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Quaterly));
                param.Add(_baseRepository.PrepareCommand("@p_cboname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CboName));
                param.Add(_baseRepository.PrepareCommand("@p_piuname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.PiuType));
                param.Add(_baseRepository.PrepareCommand("@p_cborating", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CboRating));
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.fncboratedagencycrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> DeleteCboRatedAgencyDetails(CboRatedAgencyModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fncboratedagencycrud", param);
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
        public Result<string> GetFeasibilityStudyEvaluatingDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.fnfeasibilitystudyevaluatingcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> AddUpdateFeasibilityStudyEvaluatingDetails(FeasibilityStudyEvaluatingPcgfModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_quaterly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Quaterly));
                param.Add(_baseRepository.PrepareCommand("@p_appointmentserviceprovider", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AppointmentServiceProvider));
                param.Add(_baseRepository.PrepareCommand("@p_serviceprovidername", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ServiceProviderName));
                if (!string.IsNullOrEmpty(obj.FeasibilityStudyConducted))
                    param.Add(_baseRepository.PrepareCommand("@p_feasibilitystudyconduct", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.FeasibilityStudyConducted));
                if (!string.IsNullOrEmpty(obj.StartDate))
                    param.Add(_baseRepository.PrepareCommand("@p_startdate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.StartDate));
                if (!string.IsNullOrEmpty(obj.EndDate))
                    param.Add(_baseRepository.PrepareCommand("@p_enddate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.EndDate));
                if (!string.IsNullOrEmpty(obj.FeasibilityReportPCMU))
                    param.Add(_baseRepository.PrepareCommand("@p_feasibilityreportpcmu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.FeasibilityReportPCMU));
                if (!string.IsNullOrEmpty(obj.Expenditure))
                    param.Add(_baseRepository.PrepareCommand("@p_expenditure", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, Convert.ToDecimal(obj.Expenditure)));
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnfeasibilitystudyevaluatingcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> DeleteFeasibilityStudyEvaluatingDetails(FeasibilityStudyEvaluatingPcgfModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnfeasibilitystudyevaluatingcrud", param);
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
        public Result<string> GetCloudToolsDigitizationCboDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.fncloudtoolsdigitizationcbocrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> AddUpdateCloudToolsDigitizationCboDetails(CloudToolsDigitizationCboModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_quaterly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Quaterly));
                param.Add(_baseRepository.PrepareCommand("@p_cloudtoolscboestablish", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CloudToolsCboEstablish));
                if (!string.IsNullOrEmpty(obj.OperationalisedDepartment))
                    param.Add(_baseRepository.PrepareCommand("@p_operationaliseddepartment", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.OperationalisedDepartment));
                if (!string.IsNullOrEmpty(obj.StartDate))
                    param.Add(_baseRepository.PrepareCommand("@p_startdate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.StartDate));
                if (!string.IsNullOrEmpty(obj.Expenditure))
                    param.Add(_baseRepository.PrepareCommand("@p_expenditure", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Expenditure));
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.fncloudtoolsdigitizationcbocrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> DeleteCloudToolsDigitizationCboDetails(CloudToolsDigitizationCboModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fncloudtoolsdigitizationcbocrud", param);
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
        public Result<string> GetSmallRuminantsBackyardPoultryDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.fnsmallruminantsbackyardpoultrycrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> AddUpdateSmallRuminantsBackyardPoultryDetails(SmallRuminantsBackyardPoultryModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_quaterly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Quaterly));
                param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.District));
                param.Add(_baseRepository.PrepareCommand("@p_talukaid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Taluka));
                param.Add(_baseRepository.PrepareCommand("@p_activitydate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ActivityDate));
                param.Add(_baseRepository.PrepareCommand("@p_activitytype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ActivityType));
                param.Add(_baseRepository.PrepareCommand("@p_farmerattendtrained", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.FarmerAttendTrained));
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnsmallruminantsbackyardpoultrycrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> DeleteSmallRuminantsBackyardPoultryDetails(SmallRuminantsBackyardPoultryModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnsmallruminantsbackyardpoultrycrud", param);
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
        public Result<string> GetIndependentInstitutionalMechanismDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.fnindependentinstitutionalmechanismcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> AddUpdateIndependentInstitutionalMechanismDetails(IndependentInstitutionalMechanismModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_quaterly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Quaterly));
                param.Add(_baseRepository.PrepareCommand("@p_independentinstitutionalmechanism", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.IndependentInstitutionalMechanism));
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnindependentinstitutionalmechanismcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> DeleteIndependentInstitutionalMechanismDetails(IndependentInstitutionalMechanismModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnindependentinstitutionalmechanismcrud", param);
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
        public Result<string> GetTransactionsEmarketPlatformDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.fntransactionsemarketplatformcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> AddUpdateTransactionsEmarketPlatformDetails(TransactionsEmarketPlatformModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_quaterly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Quaterly));
                param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.District));
                param.Add(_baseRepository.PrepareCommand("@p_talukaid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Taluka));
                param.Add(_baseRepository.PrepareCommand("@p_nooffarmer", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.NoOfFarmer));
                param.Add(_baseRepository.PrepareCommand("@p_noofginners", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.NoOfGinners));
                param.Add(_baseRepository.PrepareCommand("@p_noofempanelledginners", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.NoOfEmpanelledGinners));
                param.Add(_baseRepository.PrepareCommand("@p_noofginnerregistered", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.NoOfGinnerRegistered));
                param.Add(_baseRepository.PrepareCommand("@p_noofregisteredginners", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.NoOfRegisteredGinners));
                param.Add(_baseRepository.PrepareCommand("@p_noofbuyers", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.NoOfBuyers));

                resultList = _resultListDI.InsertUpdateResult("MnE.fntransactionsemarketplatformcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> DeleteTransactionsEmarketPlatformDetails(TransactionsEmarketPlatformModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fntransactionsemarketplatformcrud", param);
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
        public Result<string> GetPriceDifferentialFarmersDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.fnpricedifferentialfarmerscrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> AddUpdatePriceDifferentialFarmersDetails(PriceDifferentialFarmersModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_quaterly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Quaterly));
                param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.District));
                param.Add(_baseRepository.PrepareCommand("@p_talukaid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Taluka));
                param.Add(_baseRepository.PrepareCommand("@p_cboname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CboName));
                param.Add(_baseRepository.PrepareCommand("@p_cbosmartcottoninterventions", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CboSmartCottonInterventions));
                param.Add(_baseRepository.PrepareCommand("@p_cottonpriceyearone", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.CottonPriceYearOne));
                param.Add(_baseRepository.PrepareCommand("@p_cottonpriceyearthree", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.CottonPriceYearThree));
                param.Add(_baseRepository.PrepareCommand("@p_midtermpricedifference", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.MidTermPriceDifference));
                param.Add(_baseRepository.PrepareCommand("@p_cottonpriceyearfour", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.CottonPriceYearFour));
                param.Add(_baseRepository.PrepareCommand("@p_cottonpriceyearseven", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.CottonPriceYearSeven));
                param.Add(_baseRepository.PrepareCommand("@p_endtermpricedifference", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.EndTermPriceDifference));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnpricedifferentialfarmerscrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> DeletePriceDifferentialFarmersDetails(PriceDifferentialFarmersModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnpricedifferentialfarmerscrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region Volume Credit Cbo Enterprises
        public Result<string> GetVolumeCreditCboEnterprisesDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.fnvolumecreditcboenterprisescrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> AddUpdateVolumeCreditCboEnterprisesDetails(VolumeCreditCboEnterprisesModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_quaterly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Quaterly));
                param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.District));
                param.Add(_baseRepository.PrepareCommand("@p_talukaid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Taluka));
                param.Add(_baseRepository.PrepareCommand("@p_cboenterprisename", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CboEnterpriseName));
                param.Add(_baseRepository.PrepareCommand("@p_cbotype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CboType));
                if (obj.Gender != null)
                    param.Add(_baseRepository.PrepareCommand("@p_gender", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Gender));
                if (obj.SocialStatus != null)
                    param.Add(_baseRepository.PrepareCommand("@p_socialstatus", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.SocialStatus));
                param.Add(_baseRepository.PrepareCommand("@p_registrationno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RegistrationNo));
                param.Add(_baseRepository.PrepareCommand("@p_registrationdate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RegistrationDate));
                param.Add(_baseRepository.PrepareCommand("@p_contactpersonname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ContactPersonName));
                param.Add(_baseRepository.PrepareCommand("@p_designatedofficer", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.DesignatedOfficer));
                param.Add(_baseRepository.PrepareCommand("@p_shareholderstotal", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.ShareholdersTotal));
                param.Add(_baseRepository.PrepareCommand("@p_beneficiaryopenedreceived", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.BeneficiaryOpenedReceived));
                param.Add(_baseRepository.PrepareCommand("@p_projectgrantrelease", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ProjectGrantRelease));
                param.Add(_baseRepository.PrepareCommand("@p_creditratingcbo", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CreditRatingCbo));
                param.Add(_baseRepository.PrepareCommand("@p_pfiunderproject", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.PfiUnderProject));
                param.Add(_baseRepository.PrepareCommand("@p_partnerfinancialinstitutename", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.PartnerFinancialInstituteName));
                param.Add(_baseRepository.PrepareCommand("@p_volumeofcreditaccess", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.VolumeOfCreditAccess));
                param.Add(_baseRepository.PrepareCommand("@p_cboenterpriseaccesscredit", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CboEnterpriseAccessCredit));
                param.Add(_baseRepository.PrepareCommand("@p_namefibankcreditaccess", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.NameFiBankCreditAccess));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnvolumecreditcboenterprisescrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> DeleteVolumeCreditCboEnterprisesDetails(VolumeCreditCboEnterprisesModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnvolumecreditcboenterprisescrud", param);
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
        public Result<string> GetAwarenessCampaignMonitoringDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.fnawarenesscampaignmonitoringcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> AddUpdateAwarenessCampaignMonitoringDetails(AwarenessCampaignBeneficiariesMonitoringModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_quaterly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Quaterly));
                param.Add(_baseRepository.PrepareCommand("@p_awarenessprogramname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AwarenessProgramName));
                param.Add(_baseRepository.PrepareCommand("@p_date", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Date));
                param.Add(_baseRepository.PrepareCommand("@p_location", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Location));
                param.Add(_baseRepository.PrepareCommand("@p_noofcitizenmale", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.NoOfCitizenMale));
                param.Add(_baseRepository.PrepareCommand("@p_noofcitizenfemale", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.NoOfCitizenFemale));
                param.Add(_baseRepository.PrepareCommand("@p_noofvendormale", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.NoOfVendorMale));
                param.Add(_baseRepository.PrepareCommand("@p_noofvendorfemale", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.NoOfVendorFemale));
                param.Add(_baseRepository.PrepareCommand("@p_participantmaleno", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.NoOfParticipantMale));
                param.Add(_baseRepository.PrepareCommand("@p_participantfemaleno", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.NoOfParticipantFemale));
                param.Add(_baseRepository.PrepareCommand("@p_totalbeneficiaries", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.TotalBeneficiaries));
                param.Add(_baseRepository.PrepareCommand("@p_totalfemalesbeneficiaries", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.TotalFemalesBeneficiaries));
                if (!string.IsNullOrEmpty(obj.Expenditure))
                    param.Add(_baseRepository.PrepareCommand("@p_expenditure", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, Convert.ToDecimal(obj.Expenditure)));
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnawarenesscampaignmonitoringcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> DeleteAwarenessCampaignMonitoringDetails(AwarenessCampaignBeneficiariesMonitoringModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnawarenesscampaignmonitoringcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region E-Parwana License Type District Level Dashboard Data
        public Result<string> GetLicenseTypeStateReportData(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                //param.Add(_baseRepository.PrepareCommand("@p_district", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.district));

                resultList = _resultListDI.SelectResultCustom("eparwana.licensetypereportstatelevel", param, agricoopConnectionString);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region E-Parwana License Type Taluka Level Dashboard Data
        public Result<string> GetLicenseTypeTalukaReportData(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (!string.IsNullOrEmpty(obj.district))
                    param.Add(_baseRepository.PrepareCommand("@p_district", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.district));
                if (!string.IsNullOrEmpty(obj.taluka))
                    param.Add(_baseRepository.PrepareCommand("@p_taluka", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.taluka));

                resultList = _resultListDI.SelectResultCustom("eparwana.licensetypereporttalukalevel", param, agricoopConnectionString);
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
        public Result<string> GetProjectEnterpriseIncrementalInvestmentDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.fnprojectenterpriseincrementalinvenstmentcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> AddUpdateProjectEnterpriseIncrementalInvestmentDetails(ProjectEnterpriseIncrementalInvestmentModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_quaterly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Quaterly));
                param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.District));
                param.Add(_baseRepository.PrepareCommand("@p_talukaid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Taluka));
                param.Add(_baseRepository.PrepareCommand("@p_entreprenuername", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.EntreprenuerName));
                if (obj.Gender != null)
                    param.Add(_baseRepository.PrepareCommand("@p_gender", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Gender));
                if (obj.SocialStatus != null)
                    param.Add(_baseRepository.PrepareCommand("@p_socialstatus", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.SocialStatus));
                param.Add(_baseRepository.PrepareCommand("@p_businessserviceprovider", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.BusinessServiceProvider));
                param.Add(_baseRepository.PrepareCommand("@p_businesdevelopmentsservice", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.BusinesDevelopmentsService));
                param.Add(_baseRepository.PrepareCommand("@p_mentoringsupport", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.MentoringSupport));
                if (obj.Remarks != null)
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnprojectenterpriseincrementalinvenstmentcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> DeleteProjectEnterpriseIncrementalInvestmentDetails(ProjectEnterpriseIncrementalInvestmentModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnprojectenterpriseincrementalinvenstmentcrud", param);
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
        public Result<string> GetAccessToFinanceDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.fnaccesstofinancecrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> AddUpdateAccessToFinanceDetails(AccessToFinanceModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_quaterly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Quaterly));
                param.Add(_baseRepository.PrepareCommand("@p_financialinstitutionname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.FinancialInstitutionName));
                param.Add(_baseRepository.PrepareCommand("@p_financialinstitutiontype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.FinancialInstitutionType));
                param.Add(_baseRepository.PrepareCommand("@p_mousignaspfi", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.MOUSignedAsPFI));
                param.Add(_baseRepository.PrepareCommand("@p_noofcborecievedcredit", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.NoOfCBORecievedCredit));
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnaccesstofinancecrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> DeleteAccessToFinanceDetails(AccessToFinanceModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnaccesstofinancecrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region E-Parwana Fertilizer Grade Dropdown Data
        public Result<string> GetFertilizerGradeListData(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));

                resultList = _resultListDI.SelectResultCustom("eparwana.fngetalldropdownlist", param, agricoopConnectionString);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetFertilizerGradeLicenseData(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (!string.IsNullOrEmpty(obj.fertilizergradename))
                    param.Add(_baseRepository.PrepareCommand("@p_fertilizergrade", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fertilizergradename));

                resultList = _resultListDI.SelectResultCustom("eparwana.fertilizergradestatelevel", param, agricoopConnectionString);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetCompanyNameListData(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));

                resultList = _resultListDI.SelectResultCustom("eparwana.fngetalldropdownlist", param, agricoopConnectionString);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetMarketerCompanyData(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (!string.IsNullOrEmpty(obj.companyName))
                    param.Add(_baseRepository.PrepareCommand("@p_companyname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.companyName));
                if (!string.IsNullOrEmpty(obj.marketerFertilizerName))
                    param.Add(_baseRepository.PrepareCommand("@p_marketerfertilizername", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.marketerFertilizerName));

                resultList = _resultListDI.SelectResultCustom("eparwana.marketercompanystatelevel", param, agricoopConnectionString);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetLicenseCountByTalukaData(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (!string.IsNullOrEmpty(obj.taluka))
                    param.Add(_baseRepository.PrepareCommand("@p_taluka", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.taluka));

                resultList = _resultListDI.SelectResultCustom("eparwana.licensedatatalukalevel", param, agricoopConnectionString);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

       

        #region MCDC/PMF/C2/1
        public Result<string> GetMCDCpmfc21Details(MCDCpmfc21Model obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

                resultList = _resultListDI.SelectResult("mne.fnmcdcrmfc21crud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> AddUpdateMCDCpmfc21Details(MCDCpmfc21Model obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_quertlyid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.quertlyid));
                param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.districtid));
                param.Add(_baseRepository.PrepareCommand("@p_pacsname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.pacsname));
                param.Add(_baseRepository.PrepareCommand("@p_totalnumberofshareholder", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.totalnumberofshareholder));
                param.Add(_baseRepository.PrepareCommand("@p_nameofcrop", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.nameofcrop));
                param.Add(_baseRepository.PrepareCommand("@p_hasmoubeensigned", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.hasmoubeensigned));
                param.Add(_baseRepository.PrepareCommand("@p_cmaname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cmaname));
                param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.remarks));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

                resultList = _resultListDI.InsertUpdateResult("mne.fnmcdcrmfc21crud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> DeleteMCDCpmfc21Details(MCDCpmfc21Model obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));

                resultList = _resultListDI.InsertUpdateResult("mne.fnmcdcrmfc21crud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region MCDC/PMF/C2/2
        public Result<string> GetMCDCpmfc22Details(MCDCpmfc22Model obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

                resultList = _resultListDI.SelectResult("mne.fnmcdcrmfc22crud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> AddUpdateMCDCpmfc22Details(MCDCpmfc22Model obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_quertlyid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.quertlyid));
                param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.districtid));
                param.Add(_baseRepository.PrepareCommand("@p_pacsname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.pacsname));
                param.Add(_baseRepository.PrepareCommand("@p_existingstoragecapacity", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.existingstoragecapacity));
                param.Add(_baseRepository.PrepareCommand("@p_warehousingcapacity", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.warehousingcapacity));
                param.Add(_baseRepository.PrepareCommand("@p_newlyconstructed", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.newlyconstructed));
                param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.remarks));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

                resultList = _resultListDI.InsertUpdateResult("mne.fnmcdcrmfc22crud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> DeleteMCDCpmfc22Details(MCDCpmfc22Model obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));

                resultList = _resultListDI.InsertUpdateResult("mne.fnmcdcrmfc22crud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        #region MCDC/PMF/C2/3
        public Result<string> GetMCDCpmfc23Details(MCDCpmfc23Model obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                param.Add(_baseRepository.PrepareCommand("@p_ispmf", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.ispmf));

                resultList = _resultListDI.SelectResult("mne.fnmcdcrmfc23crud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> AddUpdateMCDCpmfc23Details(MCDCpmfc23Model obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_quertlyid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.quertlyid));
                param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.districtid));
                param.Add(_baseRepository.PrepareCommand("@p_pacsname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.pacsname));
                param.Add(_baseRepository.PrepareCommand("@p_nooffarmer", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.nooffarmer));
                param.Add(_baseRepository.PrepareCommand("@p_nooffemalebeneficiries", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.nooffemalebeneficiries));
                param.Add(_baseRepository.PrepareCommand("@p_noofbeneficiariesbelongingtoscstsocialcategory", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.noofbeneficiariesbelongingtoscstsocialcategory));
                param.Add(_baseRepository.PrepareCommand("@p_totalnoofbeneficiaries", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.totalnoofbeneficiaries));
                param.Add(_baseRepository.PrepareCommand("@p_numberoffarmersgettingpledgefinanceusingnwr", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.numberoffarmersgettingpledgefinanceusingnwr));
                param.Add(_baseRepository.PrepareCommand("@p_numberoffarmerswhosold", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.numberoffarmerswhosold));
                param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.remarks));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                param.Add(_baseRepository.PrepareCommand("@p_ispmf", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.ispmf));

                resultList = _resultListDI.InsertUpdateResult("mne.fnmcdcrmfc23crud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> DeleteMCDCpmfc23Details(MCDCpmfc23Model obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
                param.Add(_baseRepository.PrepareCommand("@p_ispmf", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.ispmf));

                resultList = _resultListDI.InsertUpdateResult("mne.fnmcdcrmfc23crud", param);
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
        public Result<string> GetEstablishmentAgricultureStewardshipDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.fnestablishmentagriculturestewardshiprmfcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> AddUpdateEstablishmentAgricultureStewardshipDetails(AgricultureStewardshipCouncilModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_quaterly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Quaterly));
                param.Add(_baseRepository.PrepareCommand("@p_nameofcsc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.NameOfCSC));
                param.Add(_baseRepository.PrepareCommand("@p_focuscrop", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.FocusCrop));
                param.Add(_baseRepository.PrepareCommand("@p_contributedpolicy", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ContributedPolicy));
                param.Add(_baseRepository.PrepareCommand("@p_registrationstatus", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RegistrationStatus));
                param.Add(_baseRepository.PrepareCommand("@p_totalcboassociated", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.TotalCBOAssociated));
                param.Add(_baseRepository.PrepareCommand("@p_totalcbomember", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.NoOfCBOMember));
                param.Add(_baseRepository.PrepareCommand("@p_totalcivilsociety", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.NoOfCivilSociety));
                param.Add(_baseRepository.PrepareCommand("@p_totalnoncbomember", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.NoOfNonCBOMember));
                param.Add(_baseRepository.PrepareCommand("@p_totalprivatesector", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.NoOfPrivateSector));
                param.Add(_baseRepository.PrepareCommand("@p_totalresearchinstitute", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.NoOfResearchInstitute));
                param.Add(_baseRepository.PrepareCommand("@p_totalserviceprovider", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.NoOfServiceProvider));
                param.Add(_baseRepository.PrepareCommand("@p_totalmembersinasc", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.TotalMembersASC));
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnestablishmentagriculturestewardshiprmfcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> DeleteEstablishmentAgricultureStewardshipDetails(AgricultureStewardshipCouncilModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnestablishmentagriculturestewardshiprmfcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetMneDashboardData(MneDashboardModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                if (obj.year != 0)
                    param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.year));
                if (obj.month != 0)
                    param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
                resultList = _resultListDI.SelectResult("MnE.getmnedashboardfinaldata_new", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetFrdDashboardData(frddashboardModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                if(obj.year != null && obj.year != 0)
                    param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.year));
                resultList = _resultListDI.SelectResult("MnE.getfrddashboarddata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetPrivateSectorFDashboardData(frddashboardModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                if (obj.year != null && obj.year != 0)
                    param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.year));
                resultList = _resultListDI.SelectResult("MnE.getprivatesectorfdashboarddata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetWrsDashboardData(frddashboardModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                if (obj.year != null && obj.year != 0)
                    param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.year));
                if(!string.IsNullOrEmpty(obj.district))
                    param.Add(_baseRepository.PrepareCommand("@p_district", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.district));
                if (!string.IsNullOrEmpty(obj.implementingagencyid))
                    param.Add(_baseRepository.PrepareCommand("@p_implementingagencyid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.implementingagencyid));
                resultList = _resultListDI.SelectResult("MnE.getwrsdashboarddata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<string> GetMneDashboardComponentbData(MneDashboardModelCompb obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                if (obj.year != null && obj.year != 0)
                    param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.year));
                if (obj.month != 0)
                    param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
                resultList = _resultListDI.SelectResult("MnE.mnecomponentdata_b_new", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }


        public Result<string> GetMneDashboardComponentcData(MneDashboardModelCompc obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                if (obj.year != 0 && obj.year != null)
                    param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.year));
                if (obj.month != 0)
                    param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
                resultList = _resultListDI.SelectResult("MnE.mnecomponentdata_c_new", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }



        public Result<string> GetMneDashboardComponentdData(MneDashboardModelCompd obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                if (obj.year != null)
                    param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.year));
                if (obj.month != 0)
                    param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
                resultList = _resultListDI.SelectResult("MnE.mnecomponentdata_d_new", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetMneDashboardComponentaData(MneDashboardModelCompa obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                if (obj.year != 0 && obj.year != null)
                    param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.year));
                if (obj.month != 0)
                    param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
                resultList = _resultListDI.SelectResult("MnE.mnecomponentdata_a_new", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        #endregion

        public Result<DataTable> saveFarmersReachedCottonVCDS(FarmersReachedCottonVCDSModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.Input, "ref1"));
            if(obj.ID > 0)
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            else
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@datajson_fermersreacheddetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj)));

            var resultList = ResultList.InsertUpdateResult("MnE.fnfarmersreachedcottonvcds", param);

            return resultList;
        }

        public Result<string> GetFarmersReachedCottonVCDSDetails(FarmersReachedCottonVCDSModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

                resultList = _resultListDI.SelectResult("MnE.fnfarmersreachedcottonvcds", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> DeleteFarmersReachedCottonVCDSDetails(FarmersReachedCottonVCDSModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.ID));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnfarmersreachedcottonvcds", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        #region GHG Emission
        public Result<string> GetGHGEmissionDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.fnghgemissioncrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> AddUpdateGHGEmissionDetails(GHGEmissionModel obj)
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
                if (obj.id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_quater", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.quater));
                if (obj.ghgemissionreduceper != null)
                    param.Add(_baseRepository.PrepareCommand("@p_ghgemissionreduceper", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ghgemissionreduceper));
                if (obj.cotton != null)
                    param.Add(_baseRepository.PrepareCommand("@p_cotton", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.cotton));
                if (obj.turmeric != null)
                    param.Add(_baseRepository.PrepareCommand("@p_turmeric", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.turmeric));
                if (obj.soybean != null)
                    param.Add(_baseRepository.PrepareCommand("@p_soybean", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.soybean));
                if (obj.okra != null)
                    param.Add(_baseRepository.PrepareCommand("@p_okra", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.okra));
                if (obj.banana != null)
                    param.Add(_baseRepository.PrepareCommand("@p_banana", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.banana));
                if (obj.goat != null)
                    param.Add(_baseRepository.PrepareCommand("@p_goat", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.goat));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnghgemissioncrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> DeleteGHGEmissionDetails(GHGEmissionModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnghgemissioncrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
            
        }
        #endregion

        public Result<string> GetMarketLedCropDemosTrainingsNewDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.crudmarketledcropdemostrainingsNewdetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> AddUpdateMarketLedCropDemosTrainingsNewDetails(MarketLedCropDemosTrainingsNewModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_quarter", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Quarter));
                param.Add(_baseRepository.PrepareCommand("@p_district", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.District));
                param.Add(_baseRepository.PrepareCommand("@p_crop", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.crop));
                param.Add(_baseRepository.PrepareCommand("@p_samplecollectiondate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.samplecollectiondate));
                param.Add(_baseRepository.PrepareCommand("@p_samplecollectionplace", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.samplecollectionplace));
                param.Add(_baseRepository.PrepareCommand("@p_noofsmaplecollected", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.noofsmaplecollected));
                param.Add(_baseRepository.PrepareCommand("@p_noofsampletested", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.noofsampletested));
                param.Add(_baseRepository.PrepareCommand("@p_expenditure", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.expenditure));
                param.Add(_baseRepository.PrepareCommand("@p_remark", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.remark));
                
                resultList = _resultListDI.InsertUpdateResult("MnE.crudmarketledcropdemostrainingsNewdetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> DeleteMarketLedCropDemosTrainingsNewDetails(MarketLedCropDemosTrainingsNewModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.crudmarketledcropdemostrainingsNewdetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        #region Mavim Bridge Technical Support
        public Result<DataTable> AddMavimBridgeTechnicalSupportUpdateDetails(MavimCLFCMRCBridgeTechnicalSupportModel obj)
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
                if (obj.Id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                param.Add(_baseRepository.PrepareCommand("@p_quaterly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Quaterly));
                param.Add(_baseRepository.PrepareCommand("@p_trainingtheme", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ThemeofTraining));
                param.Add(_baseRepository.PrepareCommand("@p_trainingdate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.TrainingDate));
                param.Add(_baseRepository.PrepareCommand("@p_trainingplace", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.PlaceofTraining));
                param.Add(_baseRepository.PrepareCommand("@p_district", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.District));
                param.Add(_baseRepository.PrepareCommand("@p_clfcmrcattendtraining", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.CLFCMRCAttendedTraining));
                param.Add(_baseRepository.PrepareCommand("@p_trainedentitytype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.TrainedEntityType));
                param.Add(_baseRepository.PrepareCommand("@p_noofbodstrained", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.NoOfBODsTrained));
                param.Add(_baseRepository.PrepareCommand("@p_noofshareholderstrained", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.NoOfShareHoldersTrained));

                if (!string.IsNullOrEmpty(obj.Expenditure))
                    param.Add(_baseRepository.PrepareCommand("@p_expenditure", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Expenditure));
                if (!string.IsNullOrEmpty(obj.Remarks))
                    param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnmavimbridgetechnicalsupporttrainingexposurecrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetMavimBridgeTechnicalSupportDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.fnmavimbridgetechnicalsupporttrainingexposurecrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> DeleteMavimBridgeTechnicalSupportDetails(MavimCLFCMRCBridgeTechnicalSupportModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fnmavimbridgetechnicalsupporttrainingexposurecrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
            #endregion

        }

        #region Outreach activity PP MAP
        public Result<string> GetOutreachActivitiesPPMapDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.fncomponentboutreachactivitiesppmapcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> AddOutReachActivityPPMAPDetails(OUTreachActivityPPMAPDetail obj)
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
                if (obj.id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                //param.Add(_baseRepository.PrepareCommand("@p_quaterly", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Quaterly));
                param.Add(_baseRepository.PrepareCommand("@p_activityid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.activityid));
                param.Add(_baseRepository.PrepareCommand("@p_date", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.date));
                param.Add(_baseRepository.PrepareCommand("@p_totaldays", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.totaldays));
                param.Add(_baseRepository.PrepareCommand("@p_place", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.place));
                param.Add(_baseRepository.PrepareCommand("@p_subject", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.subject));
                param.Add(_baseRepository.PrepareCommand("@p_participants", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.participants));
                param.Add(_baseRepository.PrepareCommand("@p_cboparticipant", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.cboparticipant));
                param.Add(_baseRepository.PrepareCommand("@p_noncboparticipant", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.noncboparticipant));
                param.Add(_baseRepository.PrepareCommand("@p_totalparticipant", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.totalparticipant));
                param.Add(_baseRepository.PrepareCommand("@p_costallocation", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.costallocation));
                param.Add(_baseRepository.PrepareCommand("@p_actualexpenditure", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.actualexpenditure));
                param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.remarks));
                param.Add(_baseRepository.PrepareCommand("@p_uploadfile", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.uploadfile));
                param.Add(_baseRepository.PrepareCommand("@p_uploadphoto", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.uploadphoto));

                resultList = _resultListDI.InsertUpdateResult("MnE.fncomponentboutreachactivitiesppmapcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> DeleteOutReachActivityPPMapDetails(OUTreachActivityPPMAPDetail obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fncomponentboutreachactivitiesppmapcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        #endregion

        #region Outreach activity PP MAP

        public Result<string> GetCommodityStewardshipCouncilDropdownData(MnEFormsModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));

                resultList = _resultListDI.SelectResult("MnE.fncomoditystewardshipcouncilcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<string> GetCommodityStewardshipCouncilDetails(MnEFormsModel obj)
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

                resultList = _resultListDI.SelectResult("MnE.fncomoditystewardshipcouncilcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> AddUpdateCommodityStewardshipCouncilDetails(CommodityStewardshipCouncilDetail obj)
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
                param.Add(_baseRepository.PrepareCommand("@datajson_cscformdetails", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(obj.cscformdetails)));
                param.Add(_baseRepository.PrepareCommand("@datajson_cscmemberdetails", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(obj.cscmemberdetails)));
                param.Add(_baseRepository.PrepareCommand("@datajson_owncontributiondetails", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(obj.owncontributiondetails)));
                param.Add(_baseRepository.PrepareCommand("@datajson_immediateidpdetails", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(obj.immediateidpdetails)));
                param.Add(_baseRepository.PrepareCommand("@datajson_outreachactivitydetails", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(obj.outreachactivitydetails)));
                param.Add(_baseRepository.PrepareCommand("@datajson_cscpublicationdetails", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(obj.cscpublicationdetails)));


                resultList = _resultListDI.InsertUpdateResult("MnE.fncomoditystewardshipcouncilcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> SaveCSCMemberData(cscmemberdetails obj)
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
                param.Add(_baseRepository.PrepareCommand("@datajson_cscmemberdetails", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(obj)));


                resultList = _resultListDI.InsertUpdateResult("MnE.fncomoditystewardshipcouncilcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> SaveCSCContributionData(owncontributiondetails obj)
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
                param.Add(_baseRepository.PrepareCommand("@datajson_owncontributiondetails", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(obj)));


                resultList = _resultListDI.InsertUpdateResult("MnE.fncomoditystewardshipcouncilcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> SaveImmediateIDPData(immediateidpdetails obj)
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
                param.Add(_baseRepository.PrepareCommand("@datajson_immediateidpdetails", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(obj)));


                resultList = _resultListDI.InsertUpdateResult("MnE.fncomoditystewardshipcouncilcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> SaveCSCPublicationData(cscpublicationdetails obj)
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
                param.Add(_baseRepository.PrepareCommand("@datajson_cscpublicationdetails", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(obj)));


                resultList = _resultListDI.InsertUpdateResult("MnE.fncomoditystewardshipcouncilcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> SaveOutreachActivitiesData(outreachactivitydetails obj)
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
                param.Add(_baseRepository.PrepareCommand("@datajson_outreachactivitydetails", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(obj)));


                resultList = _resultListDI.InsertUpdateResult("MnE.fncomoditystewardshipcouncilcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> DeleteCommodityStewardshipCouncilDetails(CommodityStewardshipCouncilDetail obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_cscmasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fncomoditystewardshipcouncilcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> DeleteCSCMemberDetails(CommodityStewardshipCouncilDetail obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fncomoditystewardshipcouncilcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> DeleteCSCContributionDetails(CommodityStewardshipCouncilDetail obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fncomoditystewardshipcouncilcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> DeleteImmediateIDPDetails(CommodityStewardshipCouncilDetail obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fncomoditystewardshipcouncilcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> DeleteOutreachActivityDetails(CommodityStewardshipCouncilDetail obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fncomoditystewardshipcouncilcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> DeleteCSCPublicationDetails(CommodityStewardshipCouncilDetail obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));

                resultList = _resultListDI.InsertUpdateResult("MnE.fncomoditystewardshipcouncilcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        #endregion

        public Result<string> GetFinanceCboDashboardData(frddashboardModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (obj.year != null && obj.year != 0)
                    param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.year));
                resultList = _resultListDI.SelectResult("MnE.getfinancecbodashboarddata", param);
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
