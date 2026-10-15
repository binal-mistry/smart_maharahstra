using ExcelDataReader;
using MasterMS.Areas.Shared.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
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
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using TrainingModule.Interface;
using TrainingModule.Models;

namespace TrainingModule.Service
{
    public class TrainingModuleService : ITrainingModule
    {
        string page = "Training Module Services";
        ICustomLogger _customLogger;

        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;
        public readonly IHttpClientFactory _httpClientFactory;
        public HttpClient _httpClient;

        private readonly string _baseUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl;
        private readonly string _basestaginglinkUrl = Constant.siteConfiguration.staginglink;
        private readonly string _baseliveLinkUrl = Constant.siteConfiguration.liveLink;
        string token = string.Empty;
        string refresh_token = string.Empty;
        private IHostingEnvironment _hostingEnvironment;
        public TrainingModuleService(ICustomLogger customLogger, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList, IOptions<EmailSettings> emailsettings, IHostingEnvironment environment, IOptions<SMSSettings> smsSettings)
        {
            _customLogger = customLogger;
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
            Constant.EmailSettings = emailsettings.Value;
            _hostingEnvironment = environment;
            Constant.smsSettings = smsSettings.Value;
        }

        public Result<string> GetAllDropDownForTrainingModule(DropDownModule obj)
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

                resultList = _resultListDI.SelectResult("Training.FnGetAllDropDownForTrainingModule", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetPlanEventDetails(TrainingModuleModel obj)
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
                if (obj.year != null)
                    param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));

                resultList = _resultListDI.SelectResult("Training.FnGetPlanEventDetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> AddUpdatePlanEvent(TrainingModuleModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var param1 = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            var resultList1 = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                if (obj.id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
                param.Add(_baseRepository.PrepareCommand("@p_eventtype", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.eventtype));
                param.Add(_baseRepository.PrepareCommand("@p_eventtitle", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.eventtitle));
                param.Add(_baseRepository.PrepareCommand("@p_implemetingagency", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.implemetingagency));
                param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
                param.Add(_baseRepository.PrepareCommand("@p_institute", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.institute));
                if(obj.institute == 18)
                {
                    param.Add(_baseRepository.PrepareCommand("@p_institutename", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.institutename));
                }
                param.Add(_baseRepository.PrepareCommand("@p_implemetingunit", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.implemetingunit));
                param.Add(_baseRepository.PrepareCommand("@p_participanttype", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.participanttype));
                param.Add(_baseRepository.PrepareCommand("@p_participantdes", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.participantdes));
                param.Add(_baseRepository.PrepareCommand("@p_batchsize", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.batchsize));
                param.Add(_baseRepository.PrepareCommand("@p_duration", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.duration));
                param.Add(_baseRepository.PrepareCommand("@p_norms", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.norms));
                param.Add(_baseRepository.PrepareCommand("@p_amount", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.amount));
                param.Add(_baseRepository.PrepareCommand("@p_scheme", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.scheme));
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));

                param.Add(_baseRepository.PrepareCommand("@p_implemetingunitids", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.implemetingunitids));
                param.Add(_baseRepository.PrepareCommand("@p_participantdesignationids", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.participantdesignationids));
                param.Add(_baseRepository.PrepareCommand("@p_implementunitdesignationid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.implementunitdesignationid));

                resultList = _resultListDI.InsertUpdateResult("Training.FnCRUDPlanEventDetails", param);

                if (Convert.ToInt32(resultList.Data.Rows[0][0]) > 0 && obj.participantdesignationlist != null)
                {
                    int planeventdataid = Convert.ToInt32(resultList.Data.Rows[0][0]);
                    var participantdesignationlistData = JsonConvert.SerializeObject(obj.participantdesignationlist);
                    param1.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                    //param1.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBONumber));
                    param1.Add(_baseRepository.PrepareCommand("@p_participantdesignationlistdata", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, participantdesignationlistData));
                    param1.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                    param1.Add(_baseRepository.PrepareCommand("@p_planeventdataid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, planeventdataid));
                    resultList1 = _resultListDI.InsertUpdateResult("training.fninsertplaneventimplementationunitmapping", param1);
                }
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> DeletePlanEvent(TrainingModuleModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));

                resultList = _resultListDI.InsertUpdateResult("Training.FnCRUDPlanEventDetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> AddScheduleOfPlannedEvent(ViewPlannedEventModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_planeventid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.eventid));
                if (obj.SchPlannedEventId != null)
                    param.Add(_baseRepository.PrepareCommand("@p_schplannedeventid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.SchPlannedEventId));
                param.Add(_baseRepository.PrepareCommand("@p_fromdate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromdate));
                param.Add(_baseRepository.PrepareCommand("@p_todate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.todate));
                param.Add(_baseRepository.PrepareCommand("@p_reportingdate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.reportingdate)));
                param.Add(_baseRepository.PrepareCommand("@p_eventmode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.eventmode));
                if (obj.eventmode == "Online")
                    param.Add(_baseRepository.PrepareCommand("@p_eventlink", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.eventlink));
                else
                    param.Add(_baseRepository.PrepareCommand("@p_trainingvenue", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.trainingvenue));
                if (!string.IsNullOrEmpty(obj.batchno))
                    param.Add(_baseRepository.PrepareCommand("@p_batchno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.batchno));
                param.Add(_baseRepository.PrepareCommand("@p_trainingcorname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.trainingconame));
                param.Add(_baseRepository.PrepareCommand("@p_trainingcornumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.trainingconumber));
                param.Add(_baseRepository.PrepareCommand("@p_trainingcoremailid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.trainingcoemail));
                if (!string.IsNullOrEmpty(obj.daywiseschedule))
                    param.Add(_baseRepository.PrepareCommand("@p_daywiseschedule", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.daywiseschedule));
                if (!string.IsNullOrEmpty(obj.coursematerial))
                    param.Add(_baseRepository.PrepareCommand("@p_coursematerial", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.coursematerial));

                var data = JsonConvert.SerializeObject(obj.facultydetails);
                param.Add(_baseRepository.PrepareCommand("@p_facultydetails", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, data));

                resultList = _resultListDI.InsertUpdateResult("Training.FnAddScheduleOfPlannedEvent", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetScheduledEventDetails(TrainingModuleModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (obj.UserId != null)
                    param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                if (obj.eventtype > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_eventtype", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.eventtype));
                if (obj.month > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
                if (obj.batchno != null)
                    param.Add(_baseRepository.PrepareCommand("@p_batchno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.batchno));
                if (obj.accountcenterid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_accountcenterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.accountcenterid));

                resultList = _resultListDI.SelectResult("Training.FnGetScheduledEventDetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetScheduledEventDashboardCount(TrainingModuleModel obj)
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
                if (obj.eventtype > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_eventtype", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.eventtype));
                if (obj.month > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
                if (obj.batchno != null)
                    param.Add(_baseRepository.PrepareCommand("@p_batchno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.batchno));

                resultList = _resultListDI.SelectResult("Training.FnGetScheduledEventDashboardCount", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> CancelScheduleEvent(ViewPlannedEventModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_planeventid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.eventid));
                param.Add(_baseRepository.PrepareCommand("@p_schplannedeventid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.SchPlannedEventId));

                resultList = _resultListDI.InsertUpdateResult("Training.FnAddScheduleOfPlannedEvent", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        #region Add Nominee
        public Result<DataTable> AddParticipantDetail(Nomination obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                param.Add(_baseRepository.PrepareCommand("@datajson_nominationdetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.participantDetails)));

                resultList = _resultListDI.InsertUpdateResult("training.fncrudnominationdetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> ReplaceParticipantDetail(Nomination obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param.Add(_baseRepository.PrepareCommand("@p_planeventmasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.participantDetails[0].planeventmasterid));
                param.Add(_baseRepository.PrepareCommand("@p_scheduledeventmasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.participantDetails[0].scheduledeventmasterid));
                param.Add(_baseRepository.PrepareCommand("@p_district", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.participantDetails[0].district));
                param.Add(_baseRepository.PrepareCommand("@p_block", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.participantDetails[0].block));
                param.Add(_baseRepository.PrepareCommand("@p_gender", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.participantDetails[0].gender));
                //if (obj.participantDetails[0].employeeid != null)
                //{
                //    param.Add(_baseRepository.PrepareCommand("@p_employeeid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.participantDetails[0].employeeid));
                //}
                param.Add(_baseRepository.PrepareCommand("@p_participantname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.participantDetails[0].participantname));
                param.Add(_baseRepository.PrepareCommand("@p_emailid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.participantDetails[0].emailid));
                param.Add(_baseRepository.PrepareCommand("@p_contactno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.participantDetails[0].contactno));
                param.Add(_baseRepository.PrepareCommand("@p_accountcenterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.participantDetails[0].accountcenterid));
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.participantDetails[0].id));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                param.Add(_baseRepository.PrepareCommand("@p_designationid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.participantDetails[0].designationid));
                param.Add(_baseRepository.PrepareCommand("@p_cbocode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.participantDetails[0].cbocode));

                resultList = _resultListDI.InsertUpdateResult("training.fnreplacenominationdetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetScheduleEventWiseParticipantDetail(Nomination obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_planeventmasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.planeventmasterid));
                param.Add(_baseRepository.PrepareCommand("@p_scheduledeventmasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.scheduledeventmasterid));
                resultList = _resultListDI.SelectResult("training.fncrudnominationdetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetNominationList(Nomination obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                if (obj.eventtype != 0)
                    param.Add(_baseRepository.PrepareCommand("@p_eventtype", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.eventtype));
                if (obj.institute != 0)
                    param.Add(_baseRepository.PrepareCommand("@p_institute", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.institute));
                if (obj.trainingsubject != 0)
                    param.Add(_baseRepository.PrepareCommand("@p_subject", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.trainingsubject));

                resultList = _resultListDI.SelectResult("training.fncrudnominationdetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> RemoveNomination(ParticipantDetail obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
                //param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                param.Add(_baseRepository.PrepareCommand("@p_nominationid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
                param.Add(_baseRepository.PrepareCommand("@p_planeventmasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.planeventmasterid));
                param.Add(_baseRepository.PrepareCommand("@p_scheduledeventmasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.scheduledeventmasterid));

                resultList = _resultListDI.InsertUpdateResult("Training.fncrudnominationdetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetImplementingUnitWiseAccountCenter(Nomination obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));
                if (!string.IsNullOrEmpty(obj.userid))
                    param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                param.Add(_baseRepository.PrepareCommand("@p_implementunit", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.role));
                resultList = _resultListDI.SelectResult("training.fngetaccountcenteridbyuser", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> AddEventImplementUnitAccountCenterMapping(Nomination obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                param.Add(_baseRepository.PrepareCommand("@datajson_eventaccountcenterdetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.eventAccountCeneterDetail)));
                param.Add(_baseRepository.PrepareCommand("@p_scheduledeventmasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.scheduledeventmasterid));

                resultList = _resultListDI.InsertUpdateResult("Training.fngetaccountcenteridbyuser", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }


        #endregion

        public Result<DataTable> GetImplementationUnitList(bool iscbotype)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
                param.Add(_baseRepository.PrepareCommand("@p_iscbotype", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, iscbotype));
                resultList = _resultListDI.InsertUpdateResult("usermanagement.fngetinplementationunitlist", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get office list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> GetImplementAgencyWithEventTitle()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                resultList = _resultListDI.InsertUpdateResult("Training.fngetimplementagencywitheventlist", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get office list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> GetDesignationListBasedonImplementationUnit(ImplementationUnitDetails obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_implementationunitids", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.implementationunitids));
                param.Add(_baseRepository.PrepareCommand("@p_iscbotype", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.iscbotype));
                resultList = _resultListDI.InsertUpdateResult("training.fngetdesignationdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get proposed subject electriccity power connection list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }


        public Result<string> GetTrainingAttedance(AttedanceModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                param.Add(_baseRepository.PrepareCommand("@p_scheduleid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.scheduleid));
                //param.Add(_baseRepository.PrepareCommand("@p_scheduleplandate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, obj.scheduleplandate));
                param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.createdby));


                resultList = _resultListDI.SelectResult("training.fntrainingattedancecrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> AddUpdateTrainingAttedance(AttedanceModel obj)
        {
            foreach (var item in obj.trainingattedancedata)
            {
                //DateTime actualtime = Convert.ToDateTime(item.scheduleplandatestr);
                item.scheduleplandate = item.scheduleplandatestr;
            }
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param.Add(_baseRepository.PrepareCommand("@p_scheduleid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.scheduleid));
                param.Add(_baseRepository.PrepareCommand("@p_scheduleplandate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.scheduleplandate)));
                param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.createdby));
                param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));
                param.Add(_baseRepository.PrepareCommand("@p_trainingattedancedata", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(obj.trainingattedancedata)));


                resultList = _resultListDI.InsertUpdateResult("training.fntrainingattedancecrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get office list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> SaveAndForwardScheduleEvent(saveAndForwardModel obj, string authToken)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            string userDetail = string.Empty;
            string v_AssignUsers = "";
            try
            {
                string role_name = string.Empty;
                if (obj.role == "DIU")
                {
                    role_name = "RIU-Nodel Officer";
                }
                else if(obj.role.StartsWith("RIU"))
                {
                    role_name = "PIU-Nodel Officer";
                }
                else if(obj.role.StartsWith("PIU"))
                {
                    role_name = "PCMU-PD Smart";
                }
                
                userDetail = GetUserList(role_name, authToken, obj.districtid);

                v_AssignUsers = JsonConvert.DeserializeObject<List<OrgatizationWiseUserModel>>(userDetail).Select(x => x.userid).FirstOrDefault();

            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
            }

            var param1 = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            var resultList1 = new Result<DataTable>();
            try
            {
                param1.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                //param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));  
                param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param1.Add(_baseRepository.PrepareCommand("@p_scheduleeventid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.scheduleeventid));
                param1.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                param1.Add(_baseRepository.PrepareCommand("@p_loginuserroleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.loginuserroleid));
                param1.Add(_baseRepository.PrepareCommand("@p_accountcenterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.accountcenterid));
                param1.Add(_baseRepository.PrepareCommand("@p_role", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.role));
                param1.Add(_baseRepository.PrepareCommand("@p_assignuserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, v_AssignUsers));
                resultList1 = _resultListDI.InsertUpdateResult("training.fnsaveandforwardscheduleevent", param1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList1;
            }
            return resultList1;
        }
        public Result<string> GetApprovalScheduledEventDetails(TrainingModuleModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                    param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));

                if(obj.role == "DIU" && obj.check == 1)
                {
                    param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input,3));
                }
                else
                {
                    param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                }
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                if (obj.eventtype > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_eventtype", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.eventtype));
                if (obj.month > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
                if (obj.batchno != null)
                    param.Add(_baseRepository.PrepareCommand("@p_batchno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.batchno));
                if (obj.accountcenterid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_accountcenterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.accountcenterid));

                param.Add(_baseRepository.PrepareCommand("@p_role", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.role));

                resultList = _resultListDI.SelectResult("Training.fngetapprovalscheduledeventdetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<string> GetApprovalScheduleEventWiseParticipantDetail(Nomination obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));
                if (obj.userid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                param.Add(_baseRepository.PrepareCommand("@p_planeventmasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.planeventmasterid));
                param.Add(_baseRepository.PrepareCommand("@p_scheduledeventmasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.scheduledeventmasterid));
                if (obj.accountcenterid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_accountcenterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.accountcenterid));
                if (obj.role != null)
                    param.Add(_baseRepository.PrepareCommand("@p_role", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.role));
                param.Add(_baseRepository.PrepareCommand("@p_iscbotypeparticipant", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.iscbotypeparticipant));

                resultList = _resultListDI.SelectResult("training.fngetapprovalnominationdetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> ChangeParticipantDetailStatus(changestatusnominee obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                param.Add(_baseRepository.PrepareCommand("@p_participantid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.participantid));
                param.Add(_baseRepository.PrepareCommand("@p_role", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.role));
                param.Add(_baseRepository.PrepareCommand("@p_approvestatus", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.approvestatus));
                resultList = _resultListDI.InsertUpdateResult("training.fnupdateparticipantapprovestatus", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetRatingMasterData()
        {
            var jString = JsonConvert.SerializeObject(null);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));

                resultList = _resultListDI.SelectResult("training.fneventfeedbackcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetGeneralRatingMasterData()
        {
            var jString = JsonConvert.SerializeObject(null);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));

                resultList = _resultListDI.SelectResult("training.fneventfeedbackcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<DataTable> AddFeedback(FeedbackModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
                param.Add(_baseRepository.PrepareCommand("@p_scheduleid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.scheduleid));
                param.Add(_baseRepository.PrepareCommand("@p_eventid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.eventid));
                param.Add(_baseRepository.PrepareCommand("@p_participantid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.participantid));
                param.Add(_baseRepository.PrepareCommand("@p_suggestion", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.suggestion));
                param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));
                param.Add(_baseRepository.PrepareCommand("@p_generalfeedbackdata", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(obj.generalfeedbackdata)));
                param.Add(_baseRepository.PrepareCommand("@p_facultywisetrainingfeedbackdata", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(obj.facultywisetrainingfeedbackdata)));

                resultList = _resultListDI.InsertUpdateResult("training.fneventfeedbackcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get office list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> CheckExistsFeedback(FeedbackModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
                param.Add(_baseRepository.PrepareCommand("@p_scheduleid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.scheduleid));
                param.Add(_baseRepository.PrepareCommand("@p_eventid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.eventid));
                param.Add(_baseRepository.PrepareCommand("@p_participantid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.participantid));

                resultList = _resultListDI.InsertUpdateResult("training.fneventfeedbackcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get office list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> Generatefeedbacklink(GeneratefeedbackModel obj)
        {
            obj.schedulelink = _baseliveLinkUrl;
            int emailresponse;
            bool isSent = false;
            var EmailSubject = "Submit Your Feedback";
            var EmailContent = "";
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var param1 = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
                param.Add(_baseRepository.PrepareCommand("@p_scheduleid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.scheduleid));
                param.Add(_baseRepository.PrepareCommand("@p_eventid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.eventid));
                param.Add(_baseRepository.PrepareCommand("@p_schedulelink", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.schedulelink));
                param.Add(_baseRepository.PrepareCommand("@p_feedbackgenerateddate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.feedbackgenerateddate)));
                param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));
                param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.createdby));

                resultList = _resultListDI.InsertUpdateResult("training.fngeneratefeedbacklinkcrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get office list");
                resultList.Message = ex.Message;
            }
            DataTable dt = resultList.Data;
            if (Convert.ToInt16(dt.Rows[0][0]) == 1)
            {

                param1.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));

                param1.Add(_baseRepository.PrepareCommand("@p_planeventmasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.eventid));
                param1.Add(_baseRepository.PrepareCommand("@p_scheduledeventmasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.scheduleid));
                param1.Add(_baseRepository.PrepareCommand("@p_iscbotypeparticipant", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.iscbotypeparticipant));

                Result<List<employee>> resultList1 = _resultListDI.SelectResultToModel<employee>("training.fngetapprovalnominationdetails", param1);

                var particippentdata = resultList1.Data;
                foreach (var item in particippentdata)
                {

                    EmailContent = "";
                    try
                    {
                        EmailContent = EmailContent + "Kindly submit your feedback for the event batch no " + obj.batchno + ", " + obj.eventtitle + "that was held in " + obj.venue + " from " + obj.fromdate + " to " + obj.feedbackgenerateddate + ".";
                        EmailContent = EmailContent + "<p>" + obj.schedulelink + "fd/" + obj.eventid + "/" + obj.scheduleid + "/" + item.id + "</p>";
                        EmailContent = EmailContent + "<p>Thanks & Regards,</p>";
                        EmailContent = EmailContent + "<p>Administrator.</p>";
                        var getresponse = Constant.EmailSettings.SendEmail(item.emailid, "", "", EmailContent, EmailSubject);
                        if (getresponse == 1)
                        {
                            isSent = true;
                            resultList.IsSuccess = true;
                        }

                        if (!String.IsNullOrEmpty(item.contactno))
                        {
                            //obj.schedulelink = "https://www.smart-mh.org/";
                            string schedulelink = obj.schedulelink.Replace("www.", "");
                            var flink = "" + schedulelink + "fd/" + obj.eventid + "/" + obj.scheduleid + "/" + item.id + "";
                            string strMessage = "Dear User, Please provide your feedback for the event of " + obj.batchno + " that was held in " + obj.venue + ", " + "" + " from " + obj.fromdate + " to " + obj.feedbackgenerateddate + " . Click on the link to fill your feedback form " + flink + " : SMART_AMNEX";
                            //string strMessage = "Dear User, Please provide your feedback for the event of " + obj.batchno + " that was held in " + obj.venue + ", " + obj.venue + " from " + obj.fromdate + " to " + obj.feedbackgenerateddate + " . Click on the link to fill your feedback form " + schedulelink + "fd/" + obj.eventid + "/" + obj.scheduleid + "/" + item.id + " : SMART_AMNEX";
                            var d = Constant.smsSettings.SendSMS(strMessage, item.contactno);
                        }
                    }
                    catch (Exception ex)
                    {
                        _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), "SendEmailNotification", "");
                        resultList.Message = ex.Message;
                        resultList.IsSuccess = false;
                        return resultList;
                    }
                }
            }
            return resultList;
        }

        public Result<DataTable> SendNotificationToParticipantList(EventWiseNotificationDetail obj)
        {
            int emailresponse;
            bool isSent = false;
            var EmailSubject = "Event Details";
            var EmailContent = "";
            int SendNotificationFlagUpdateCnt = 0;
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            string PathToAttachment = Path.Combine(_hostingEnvironment.WebRootPath, "TrainingModuleAttachments");
            string actualAttachmentpath = "https://smart-ms-trainingapi.smart-mh.org/TrainingModuleAttachments/";
            //http://10.195.202.66:5008/TrainingModuleAttachments/

            string daywisematetils = "";
            string coursematerial = "";
            var resultList = new Result<DataTable>();

            foreach (var item in obj.notificationModels)
            {
                foreach (var participantObj in item.participantDetails)
                {
                    if (participantObj.emailid != null && participantObj.emailid != "")
                    {
                        daywisematetils = "";
                        coursematerial = "";

                        List<string> filePath = new List<string>();
                        SendNotificationFlagUpdateCnt = 0;
                        if (!string.IsNullOrEmpty(item.daywiseschedule))
                        {
                            var documentLst = JsonConvert.DeserializeObject<List<dynamic>>(item.daywiseschedule).ToList();
                            foreach (var doc in documentLst)
                            {
                                var path = Path.Combine(PathToAttachment, doc);
                                filePath.Add(path);
                                daywisematetils = daywisematetils + "<p><a href='" + actualAttachmentpath + doc + " '>" + doc + "</a></p>";
                            }
                        }
                        if (!string.IsNullOrEmpty(item.coursematerial))
                        {
                            var documentLst = JsonConvert.DeserializeObject<List<dynamic>>(item.coursematerial).ToList();
                            foreach (var doc in documentLst)
                            {
                                var path = Path.Combine(PathToAttachment, doc);
                                filePath.Add(path);
                                coursematerial = coursematerial + "<p><a href='" + actualAttachmentpath + doc + " '>" + doc + "</a></p>";
                            }
                        }

                        EmailSubject = "You have been nominated for the event " + item.eventtitle + " that will be held from " + item.fromdate + " to " + item.todate + ".";
                        EmailContent = "";
                        try
                        {
                            EmailContent = EmailContent + "Dear " + participantObj.participantname + "<br/>";
                            EmailContent = EmailContent + "<p>" + "You have been nominated for the event of " + item.eventtitle + " that will be held in " + (item.eventmode.ToLower() == ("online").ToLower() ? item.eventlink : item.venue) + " from " + item.fromdate + " to " + item.todate + ". Kindly find the event details below:-</p>";
                            EmailContent = EmailContent + "<p> Type Of Event: " + item.eventtype + "</p>";
                            EmailContent = EmailContent + "<p> Reporting Date: " + Convert.ToDateTime(item.reportingdate).ToString("dd/MM/yyyy") + " </p>";
                            EmailContent = EmailContent + "<p> Batch No: " + item.batchno + "</p>";
                            EmailContent = EmailContent + "<p> Faculty wise subject detial: </p>";
                            EmailContent = EmailContent + "</p><table border=" + 1 + "><tr><th>Sr. No.</th><th>Faculty Name</th><th>Faculty Subject</th></tr><tr>";
                            for (int i = 0; i < item.facultydetails.Count; i++)
                            {
                                EmailContent = EmailContent + "<td>" + (i + 1) + "</td><td>" + item.facultydetails[i].facultyname + "</td><td>" + item.facultydetails[i].facultysubeject + "</td></tr></table>";
                            }

                            EmailContent = EmailContent + "<p> Event Day wise schedule: kindly find the attached below.</p>";
                            EmailContent = EmailContent + daywisematetils;
                            EmailContent = EmailContent + "<p> Event Material: kindly find the attached below.</p><br/>";
                            EmailContent = EmailContent + coursematerial;
                            EmailContent = EmailContent + "<p><b> In case of any query you can reach out the below contact detail's:</b></p>";
                            EmailContent = EmailContent + "<p> Training Coordinator Name: " + item.trainingconame + "</p>";
                            EmailContent = EmailContent + "<p> Training Coordinator Mobile No: " + item.trainingconumber + "</p>";
                            EmailContent = EmailContent + "<p> Training Coordinator Email ID: " + item.trainingcoemail + "</p><br/>";
                            EmailContent = EmailContent + "<p>Thanks & Regards,</p>";
                            EmailContent = EmailContent + "<p>Administrator.</p>";
                            var getresponse = Constant.EmailSettings.SendEmail(participantObj.emailid, "", "", EmailContent, EmailSubject, filePath);
                            if (getresponse == 1)
                            {
                                isSent = true;
                                resultList.IsSuccess = true;
                                var param = new List<NpgsqlParameter>();
                                if (SendNotificationFlagUpdateCnt == 0)
                                {
                                    SendNotificationFlagUpdateCnt++;
                                    param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                                    param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
                                    param.Add(_baseRepository.PrepareCommand("@p_scheduledeventid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, participantObj.scheduledeventmasterid));

                                    resultList = _resultListDI.InsertUpdateResult("training.fnsaveattandanceandprepostevaluationdoc", param);
                                }

                            }
                        }
                        catch (Exception ex)
                        {
                            _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), "SendEmailNotification", "");
                            resultList.Message = ex.Message;
                            resultList.IsSuccess = false;
                            return resultList;
                        }
                    }
                    else
                    {
                        resultList.IsSuccess = true;
                        var param = new List<NpgsqlParameter>();
                        if (SendNotificationFlagUpdateCnt == 0)
                        {
                            SendNotificationFlagUpdateCnt++;
                            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
                            param.Add(_baseRepository.PrepareCommand("@p_scheduledeventid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, participantObj.scheduledeventmasterid));

                            resultList = _resultListDI.InsertUpdateResult("training.fnsaveattandanceandprepostevaluationdoc", param);
                        }
                    }
                }
            }
            return resultList;
        }

        public Result<DataTable> AddAttendanceAndPrePostEvaluationDocument(uploadEventDocumentModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));
                param.Add(_baseRepository.PrepareCommand("@p_scheduledeventid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.scheduledeventmasterid));
                param.Add(_baseRepository.PrepareCommand("@p_document", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.document));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

                resultList = _resultListDI.InsertUpdateResult("training.fnsaveattandanceandprepostevaluationdoc", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get office list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetNominationApprovalTimePeriod(ActivityBufferTimeModel obj)
        {
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                //param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                if (!string.IsNullOrEmpty(obj.activityname))
                    param.Add(_baseRepository.PrepareCommand("@p_activity", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.activityname));

                resultList = _resultListDI.SelectResult("training.fngetnominationapprovaltimeperiod", param);
            }
            catch (Exception ex)
            {
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetRatingFeedbackData(GeneratefeedbackModel obj)
        {
            var jString = JsonConvert.SerializeObject(null);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                if (obj.typeofeventid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_typeofeventid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.typeofeventid));
                if (obj.monthid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_monthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.monthid));

                resultList = _resultListDI.SelectResult("training.fnviewfeedbackdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetImplementationwiseDesignation(ImplementationwiseDesignationModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                if (obj.implementunitid > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_implementunitid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.implementunitid));
                param.Add(_baseRepository.PrepareCommand("@p_eventid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.eventid));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                param.Add(_baseRepository.PrepareCommand("@p_isreplace", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isreplace));

                resultList = _resultListDI.SelectResult("Training.fngetImplementationwiseDesignation", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetPlaneventReportData(ReportModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));
                if (obj.financialyear != null & obj.financialyear != "")
                    param.Add(_baseRepository.PrepareCommand("@p_financialyear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.financialyear));
                //param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));


                resultList = _resultListDI.SelectResult("training.fngettrainingplaneventreport", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetEventAttadanceAttachment(EventAttadanceAttachmentModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                param.Add(_baseRepository.PrepareCommand("@p_eventid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.eventid));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.createdby));

                resultList = _resultListDI.SelectResult("training.fncrudeventattadanceattachment", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> AddUpdateEventAttadanceAttachment(EventAttadanceAttachmentModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var param1 = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            var resultList1 = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
                param.Add(_baseRepository.PrepareCommand("@p_eventid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.eventid));
                param.Add(_baseRepository.PrepareCommand("@p_eventdate", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, Convert.ToDateTime(obj.eventdate)));
                param.Add(_baseRepository.PrepareCommand("@p_attachment", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.attachment));
                param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.createdby));

                resultList = _resultListDI.InsertUpdateResult("training.fncrudeventattadanceattachment", param);

            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> DeleteEventAttadanceAttachment(EventAttadanceAttachmentModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
                param.Add(_baseRepository.PrepareCommand("@p_eventid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.eventid));
                param.Add(_baseRepository.PrepareCommand("@p_eventdate", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.eventdate));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.createdby));

                resultList = _resultListDI.InsertUpdateResult("training.fncrudeventattadanceattachment", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        string GetUserList(string RoleName, string authToken, int districtdId)
        {
            string v_AssignUsers = "";
            var requestUrl = "";
            var RealmID = "Smart_Maharashtra";
            
            requestUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl + "api/RoleMenu/FetchUsersinRole?Rolename=" + RoleName + "&RealmID=" + RealmID;
            var userData = "";
            var httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUrl);
            List<UserIDAMModel> menus = null;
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
                        menus = Conversion.ConvertJSonToObject<List<UserIDAMModel>>(apiResponse).ToList();

                        var properties = new List<string>();
                        for (int i = 0; i < menus.Count; i++)
                        {
                            properties.Add(menus[i].id);
                        }
                        v_AssignUsers = string.Join(",", properties);
                        userData = GetDistrictWiseUserDetail(v_AssignUsers, districtdId).Data;
                    }
                }
            }
            return userData;
        }

        public Result<string> GetDistrictWiseUserDetail(string user, int districtId)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, user));
            param.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, districtId));

            var response = _resultListDI.SelectResult("cbo.fngetusersbyorgid", param);
            return response;
        }

        public Result<string> GetYearWiseTrainingReportData(yearWiseTrainingReportModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                if (obj.isdefaultdata)
                    param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
                else
                    param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                if(obj.institute != null)
                    param.Add(_baseRepository.PrepareCommand("@p_institute", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.institute));
                if (obj.fromdate != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromdate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.fromdate)));
                if (obj.todate != null)
                    param.Add(_baseRepository.PrepareCommand("@p_todate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.todate)));
                if (obj.selectedyear != null)
                    param.Add(_baseRepository.PrepareCommand("@p_selectedyear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.selectedyear));

                resultList = _resultListDI.SelectResult("training.fngetyearwisetrainingreport", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetRametiWiseTrainingReportData(yearWiseTrainingReportModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>(); 
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                if (obj.institute != null)
                    param.Add(_baseRepository.PrepareCommand("@p_institute", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.institute));
                if (obj.fromdate != null)
                    param.Add(_baseRepository.PrepareCommand("@p_fromdate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.fromdate)));
                if (obj.todate != null)
                    param.Add(_baseRepository.PrepareCommand("@p_todate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.todate)));
                if(obj.implementingagency != null && obj.implementingagency > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_piu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.implementingagency));
                resultList = _resultListDI.SelectResult("training.fngetrametiwisetrainingreport", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetTrainingDashbaordData(trainingDashboardData obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));
                if (obj.instituteid > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_instituteid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.instituteid));
                if (obj.year != null)
                    param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                if (obj.participanttype > 0 )
                    param.Add(_baseRepository.PrepareCommand("@p_typeid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.participanttype));
                if (!string.IsNullOrEmpty(obj.userid))
                    param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                if (obj.scheduleid > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_scheduleid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.scheduleid));
                if (!string.IsNullOrEmpty(obj.gender))
                    param.Add(_baseRepository.PrepareCommand("@p_gender", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.gender));
                if (!string.IsNullOrEmpty(obj.cast))
                    param.Add(_baseRepository.PrepareCommand("@p_cast", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cast));
                resultList = _resultListDI.SelectResult("training.fngettrainingdashboarddata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        #region other training module start

        public Result<DataTable> GetOtherTrainingImplementAgencyWithEventTitle()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                resultList = _resultListDI.InsertUpdateResult("Training.fnothertrainingmodulecrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get office list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> AttendanceUpload(IFormCollection formCollection)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            #region Variable Declaration
            var resultList = new Result<DataTable>();
            DataSet dsexcelRecords = new DataSet();
            IExcelDataReader reader = null;
            #endregion

            try
            {
                DataTable csvdataTable = new DataTable();
                AttachmentDetails attachmentDetails = JsonConvert.DeserializeObject<AttachmentDetails>(formCollection["attachment"]);
                var file = formCollection.Files.First();
                var folderName = Path.Combine(_hostingEnvironment.WebRootPath, "OtherTrainingModuleAttendance");
                var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);

                if (file.Length > 0)
                {
                    var fileName = DateTime.Now.ToString("ddMMyyyy_hhmmss") + "_" + ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"').Replace(" ", "");
                    var fullPath = Path.Combine(pathToSave, fileName);
                    var dbPath = Path.Combine(folderName, fileName);

                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        file.CopyTo(stream);
                    }

                    if (formCollection.Files.Count > 0)
                    {
                        var Inputfile = formCollection.Files[0];
                        System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

                        FileStream FileStream = System.IO.File.Open(fullPath, FileMode.Open, FileAccess.Read);

                        if (Inputfile != null && FileStream != null)
                        {
                            if (Inputfile.FileName.EndsWith(".xls"))
                                reader = ExcelReaderFactory.CreateBinaryReader(FileStream);
                            else if (Inputfile.FileName.EndsWith(".xlsx"))
                                reader = ExcelReaderFactory.CreateOpenXmlReader(FileStream);

                            else if (Inputfile.FileName.EndsWith(".csv"))
                                reader = ExcelReaderFactory.CreateOpenXmlReader(FileStream);
                            else
                                resultList.Message = "The file format is not supported.";

                            dsexcelRecords = reader.AsDataSet();
                            reader.Close();

                            if (dsexcelRecords != null && dsexcelRecords.Tables.Count > 0)
                            {
                                DataTable dataTable = dsexcelRecords.Tables[0];

                                if(attachmentDetails.typeOfData == "CBOData")
                                {
                                    return UploadCBOAttendanceData(attachmentDetails, dataTable, fileName);
                                }
                                if(attachmentDetails.typeOfData == "StaffData")
                                {
                                    return UploadStaffAttendanceData(attachmentDetails, dataTable, fileName); 
                                }
                                

                            }
                            else
                            resultList.Message = "Selected file is empty.";
                            resultList.IsSuccess = false;
                            return resultList;
                        }
                        else
                            resultList.Message = "Invalid File.";
                        resultList.IsSuccess = false;
                        return resultList;
                    }
                }
                resultList.IsSuccess = false;
                return resultList;
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                resultList.IsSuccess = false;
                resultList.Message = ex.Message.ToString();
                return resultList;
            }
        }

        public Result<DataTable> UploadCBOAttendanceData(AttachmentDetails attachmentDetails, DataTable dtCBORecords, string filename)
        {
            var resultList = new Result<DataTable>();
            DataRow row1 = dtCBORecords.Rows[0];
            DataRow row2 = dtCBORecords.Rows[1];
            dtCBORecords.Rows.Remove(row1);
            dtCBORecords.Rows.Remove(row2);
            List<CBOAttendanceDetails> cboList = new List<CBOAttendanceDetails>();
            StringBuilder errors = new StringBuilder();
            if (dtCBORecords.Rows.Count > 1)
            {
                for (var i = 0; i < dtCBORecords.Rows.Count; i++)
                {
                    try
                    {
                        var isEmpty = dtCBORecords.Rows[i].ItemArray.All(c => c is DBNull);
                        if (!isEmpty)
                        {
                            CBOAttendanceDetails cbodetails = new CBOAttendanceDetails
                            {
                                piu = dtCBORecords.Rows[i].ItemArray[0].ToString(),
                                district = dtCBORecords.Rows[i].ItemArray[1].ToString(),
                                taluka = dtCBORecords.Rows[i].ItemArray[2].ToString(),
                                gender = dtCBORecords.Rows[i].ItemArray[3].ToString(),
                                cast = dtCBORecords.Rows[i].ItemArray[4].ToString(),
                                cbocode = dtCBORecords.Rows[i].ItemArray[5].ToString(),
                                cboname = dtCBORecords.Rows[i].ItemArray[6].ToString(),
                                designation = dtCBORecords.Rows[i].ItemArray[7].ToString(),
                                name = dtCBORecords.Rows[i].ItemArray[8].ToString(),
                                email = dtCBORecords.Rows[i].ItemArray[9].ToString(),
                                contactno = dtCBORecords.Rows[i].ItemArray[10].ToString(),
                            };
                            cboList.Add(cbodetails);
                        }
                    }
                    catch (Exception ex)
                    {
                        _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), null, null);
                        resultList.Message = ex.Message;
                        resultList.IsSuccess = false;
                        return resultList;
                    }
                }

                for (int i = 0; i < cboList.Count; i++)
                {
                    if (string.IsNullOrEmpty(cboList[i].piu) ||( cboList[i].piu.ToLower() != "agri" && cboList[i].piu.ToLower() != "msrlm" && cboList[i].piu.ToLower() != "ahd"
                        && cboList[i].piu.ToLower() != "mavim" && cboList[i].piu.ToLower() != "mcdc" && cboList[i].piu.ToLower() != "vstf" && cboList[i].piu.ToLower() != "other"))
                    {
                        errors.Append("Please enter valid PIU at line No. " + (i + 3) + "<br/>");
                    }
                    if (string.IsNullOrEmpty(cboList[i].district))
                    {
                        errors.Append("Please enter valid District at line No. " + (i + 3) + "<br/>");
                    }
                    if (string.IsNullOrEmpty(cboList[i].taluka))
                    {
                        errors.Append("Please enter valid Taluka at line No. " + (i + 3) + "<br/>");
                    }
                    if (string.IsNullOrEmpty(cboList[i].gender) || (cboList[i].gender.ToLower() != "male" && cboList[i].gender.ToLower() != "female"))
                    {
                        errors.Append("Please enter valid Gender at line No. " + (i + 3) + "<br/>");
                    }
                    if (string.IsNullOrEmpty(cboList[i].cast) || (cboList[i].cast.ToLower() != "sc/st" && cboList[i].cast.ToLower() != "other"))
                    {
                        errors.Append("Please enter valid Cast at line No. " + (i + 3) + "<br/>");
                    }
                    if (string.IsNullOrEmpty(cboList[i].cbocode))
                    {
                        errors.Append("Please enter valid Cbocode at line No. " + (i + 3) + "<br/>");
                    }
                    if (string.IsNullOrEmpty(cboList[i].cboname))
                    {
                        errors.Append("Please enter valid CBO Name at line No. " + (i + 3) + "<br/>");
                    }
                    if (string.IsNullOrEmpty(cboList[i].designation) || ( cboList[i].designation.ToLower() != "bod" && cboList[i].designation.ToLower() != "shareholder" && cboList[i].designation.ToLower() != "staff" && cboList[i].designation.ToLower() != "farmer"))
                    {
                        errors.Append("Please enter valid Designation at line No. " + (i + 3) + "<br/>");
                    }
                    if (string.IsNullOrEmpty(cboList[i].name))
                    {
                        errors.Append("Please enter valid Name at line No. " + (i + 3) + "<br/>");
                    }
                    //if (string.IsNullOrEmpty(cboList[i].email))
                    //{
                    //    errors.Append("Please enter valid Email at line No. " + (i + 3) + "<br/>");
                    //}
                    if (string.IsNullOrEmpty(cboList[i].contactno) || !cboList[i].contactno.All(char.IsDigit) || cboList[i].contactno.Length != 10)
                    {
                        errors.Append("Please enter valid mobile number at line No. " + (i + 3) + "<br/>");
                    }
                }

                AttendanceCountDetails attendanceCountDetails = new AttendanceCountDetails();

                attendanceCountDetails.cbofrompiu = cboList.Select(cd => cd.piu).Distinct().Count();
                attendanceCountDetails.totalcbo = cboList.Count;
                attendanceCountDetails.uniquecbo = cboList.Select(x => x.cbocode).Distinct().Count();
                attendanceCountDetails.malecbo = cboList.Where(x => x.gender.Equals("Male", StringComparison.OrdinalIgnoreCase)).Count();
                attendanceCountDetails.femalecbo = cboList.Where(x => x.gender.Equals("Female", StringComparison.OrdinalIgnoreCase)).Count();
                attendanceCountDetails.scstcbo = cboList.Where(x => x.cast.Equals("SC/ST", StringComparison.OrdinalIgnoreCase)).Count();
                attendanceCountDetails.othercbo = cboList.Where(x => x.cast.Equals("Other", StringComparison.OrdinalIgnoreCase)).Count();


                // Step 1: Create a DataTable to hold the result
                DataTable dataTable = new DataTable();

                // Step 2: Add columns to the DataTable
                dataTable.Columns.Add("cbofrompiu", typeof(int));
                dataTable.Columns.Add("totalcbo", typeof(int));
                dataTable.Columns.Add("malecbo", typeof(int));
                dataTable.Columns.Add("femalecbo", typeof(int));
                dataTable.Columns.Add("scstcbo", typeof(int));
                dataTable.Columns.Add("othercbo", typeof(int));
                dataTable.Columns.Add("filename", typeof(string));
                dataTable.Columns.Add("uniquecbo", typeof(int));

                // Step 3: Populate the DataTable with data
                DataRow row = dataTable.NewRow();
                row["cbofrompiu"] = attendanceCountDetails.cbofrompiu;
                row["totalcbo"] = attendanceCountDetails.totalcbo;
                row["malecbo"] = attendanceCountDetails.malecbo;
                row["femalecbo"] = attendanceCountDetails.femalecbo;
                row["scstcbo"] = attendanceCountDetails.scstcbo;
                row["othercbo"] = attendanceCountDetails.othercbo;
                row["filename"] = filename;
                row["uniquecbo"] = attendanceCountDetails.uniquecbo;

                // Add the row to the DataTable
                dataTable.Rows.Add(row);

                if (errors.Length == 0)
                {
                    resultList = SaveCBOAttendanceDetails(cboList, filename, attachmentDetails.UserId);
                    if (resultList.IsSuccess == true)
                    {
                        resultList.Data = dataTable;
                        return resultList;
                    }
                    return resultList;
                }
                else
                {
                    resultList.Message = errors.ToString();
                    resultList.IsSuccess = false;
                    return resultList;
                }
            }
            else
            {
                resultList.Message = "No data found to upload";
                resultList.IsSuccess = false;
                return resultList;
            }
        }

        public Result<DataTable> UploadStaffAttendanceData(AttachmentDetails attachmentDetails, DataTable dtCBORecords, string filename)
        {
            var resultList = new Result<DataTable>();
            DataRow row1 = dtCBORecords.Rows[0];
            DataRow row2 = dtCBORecords.Rows[1];
            dtCBORecords.Rows.Remove(row1);
            dtCBORecords.Rows.Remove(row2);
            List<StaffAttendanceDetails> cboList = new List<StaffAttendanceDetails>();
            StringBuilder errors = new StringBuilder();
            if (dtCBORecords.Rows.Count > 1)
            {
                for (var i = 0; i < dtCBORecords.Rows.Count; i++)
                {
                    try
                    {
                        var isEmpty = dtCBORecords.Rows[i].ItemArray.All(c => c is DBNull);
                        if (!isEmpty)
                        {
                            StaffAttendanceDetails cbodetails = new StaffAttendanceDetails
                            {
                                district = dtCBORecords.Rows[i].ItemArray[0].ToString(),
                                taluka = dtCBORecords.Rows[i].ItemArray[1].ToString(),
                                gender = dtCBORecords.Rows[i].ItemArray[2].ToString(),
                                cast = dtCBORecords.Rows[i].ItemArray[3].ToString(),
                                participantDesignation = dtCBORecords.Rows[i].ItemArray[4].ToString(),
                                participantName = dtCBORecords.Rows[i].ItemArray[5].ToString(),
                                email = dtCBORecords.Rows[i].ItemArray[6].ToString(),
                                contactno = dtCBORecords.Rows[i].ItemArray[7].ToString(),
                            };
                            cboList.Add(cbodetails);
                        }
                    }
                    catch (Exception ex)
                    {
                        _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), null, null);
                        resultList.Message = ex.Message;
                        resultList.IsSuccess = false;
                        return resultList;
                    }
                }

                for (int i = 0; i < cboList.Count; i++)
                {
                    
                    if (string.IsNullOrEmpty(cboList[i].district))
                    {
                        errors.Append("Please enter valid District at line No. " + (i + 3) + "<br/>");
                    }
                    if (string.IsNullOrEmpty(cboList[i].taluka))
                    {
                        errors.Append("Please enter valid Taluka at line No. " + (i + 3) + "<br/>");
                    }
                    if (string.IsNullOrEmpty(cboList[i].gender) || ( cboList[i].gender.ToLower() != "male" && cboList[i].gender.ToLower() != "female"))
                    {
                        errors.Append("Please enter valid Gender at line No. " + (i + 3) + "<br/>");
                    }
                    if (string.IsNullOrEmpty(cboList[i].cast) || ( cboList[i].cast.ToLower() != "sc/st" && cboList[i].cast.ToLower() != "other"))
                    {
                        errors.Append("Please enter valid Cast at line No. " + (i + 3) + "<br/>");
                    }
                    if (string.IsNullOrEmpty(cboList[i].participantDesignation))
                    {
                        errors.Append("Please enter valid Participant Designation at line No. " + (i + 3) + "<br/>");
                    }
                    if (string.IsNullOrEmpty(cboList[i].participantName))
                    {
                        errors.Append("Please enter valid Participant Name at line No. " + (i + 3) + "<br/>");
                    }
                    //if (string.IsNullOrEmpty(cboList[i].email))
                    //{
                    //    errors.Append("Please enter valid Email at line No. " + (i + 3) + "<br/>");
                    //}
                    if (string.IsNullOrEmpty(cboList[i].contactno) || !cboList[i].contactno.All(char.IsDigit) || cboList[i].contactno.Length != 10)
                    {
                        errors.Append("Please enter valid mobile number at line No. " + (i + 3) + "<br/>");
                    }
                }

                AttendanceCountDetails attendanceCountDetails = new AttendanceCountDetails();

                attendanceCountDetails.totalcbo = cboList.Count;
                attendanceCountDetails.malecbo = cboList.Where(x => x.gender.Equals("Male", StringComparison.OrdinalIgnoreCase)).Count();
                attendanceCountDetails.femalecbo = cboList.Where(x => x.gender.Equals("Female", StringComparison.OrdinalIgnoreCase)).Count();
                attendanceCountDetails.scstcbo = cboList.Where(x => x.cast.Equals("SC/ST", StringComparison.OrdinalIgnoreCase)).Count();
                attendanceCountDetails.othercbo = cboList.Where(x => x.cast.Equals("Other", StringComparison.OrdinalIgnoreCase)).Count();


                // Step 1: Create a DataTable to hold the result
                DataTable dataTable = new DataTable();

                // Step 2: Add columns to the DataTable
                dataTable.Columns.Add("totalcbo", typeof(int));
                dataTable.Columns.Add("malecbo", typeof(int));
                dataTable.Columns.Add("femalecbo", typeof(int));
                dataTable.Columns.Add("scstcbo", typeof(int));
                dataTable.Columns.Add("othercbo", typeof(int));
                dataTable.Columns.Add("filename", typeof(string));

                // Step 3: Populate the DataTable with data
                DataRow row = dataTable.NewRow();
                row["totalcbo"] = attendanceCountDetails.totalcbo;
                row["malecbo"] = attendanceCountDetails.malecbo;
                row["femalecbo"] = attendanceCountDetails.femalecbo;
                row["scstcbo"] = attendanceCountDetails.scstcbo;
                row["othercbo"] = attendanceCountDetails.othercbo;
                row["filename"] = filename;

                // Add the row to the DataTable
                dataTable.Rows.Add(row);

                if (errors.Length == 0)
                {
                    resultList = SaveStaffAttendanceDetails(cboList, filename, attachmentDetails.UserId);
                    if(resultList.IsSuccess == true)
                    {
                        resultList.Data = dataTable;
                        return resultList;
                    }
                    return resultList;
                }
                else
                {
                    resultList.Message = errors.ToString();
                    resultList.IsSuccess = false;
                    return resultList;
                }
            }
            else
            {
                resultList.Message = "No data found to upload";
                resultList.IsSuccess = false;
                return resultList;
            }
        }

        public Result<DataTable> SaveStaffAttendanceDetails(List<StaffAttendanceDetails> StaffList, string fileName, string userid)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
                param.Add(_baseRepository.PrepareCommand("@datajson_attendancedetails", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(StaffList)));
                if (fileName != null)
                    param.Add(_baseRepository.PrepareCommand("@p_filename", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, fileName));
                if (userid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, userid));

                resultList = _resultListDI.InsertUpdateResult("Training.fnothertrainingmodulecrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get office list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> SaveCBOAttendanceDetails(List<CBOAttendanceDetails> CBOList, string fileName, string userid)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
                param.Add(_baseRepository.PrepareCommand("@datajson_attendancedetails", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(CBOList)));
                if (fileName != null)
                    param.Add(_baseRepository.PrepareCommand("@p_filename", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, fileName));
                if (userid != null)
                    param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, userid));

                resultList = _resultListDI.InsertUpdateResult("Training.fnothertrainingmodulecrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get office list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> AddUpdateOtherTrainingDetails(OtherTrainingModuleModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
                param.Add(_baseRepository.PrepareCommand("@datajson_othertrainingeventdetails", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(obj.trainingdetails)));
                if (obj.UserId != null)
                    param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                resultList = _resultListDI.InsertUpdateResult("Training.fnothertrainingmodulecrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get office list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetOtherPlanEventList(OtherTrainingModuleModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
                if (obj.UserId != null)
                    param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                resultList = _resultListDI.SelectResult("Training.fnothertrainingmodulecrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get office list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> DeleteOtherPlanEventDetails(OtherTrainingModuleModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 5));
                if (obj.UserId != null)
                    param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                if (obj.filename != null)
                    param.Add(_baseRepository.PrepareCommand("@p_filename", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.filename));
                if (obj.batchno != null)
                    param.Add(_baseRepository.PrepareCommand("@p_batchno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.batchno));
                resultList = _resultListDI.SelectResult("Training.fnothertrainingmodulecrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get office list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> DeleteAttendanceFile(OtherTrainingModuleModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            var folderName = Path.Combine(_hostingEnvironment.WebRootPath, "OtherTrainingModuleAttendance");
            var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);

            var fullPath = Path.Combine(pathToSave, obj.filename);

            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 6));
                if (obj.UserId != null)
                    param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                if (obj.filename != null)
                    param.Add(_baseRepository.PrepareCommand("@p_filename", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.filename));
                
                resultList = _resultListDI.SelectResult("Training.fnothertrainingmodulecrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get office list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetCBOWiseTrainingOtherEventReportData(OtherTrainingEventReportModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));
                if (!string.IsNullOrEmpty(obj.piu))
                    param.Add(_baseRepository.PrepareCommand("@p_piu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.piu));
                if (!string.IsNullOrEmpty(obj.riu))
                    param.Add(_baseRepository.PrepareCommand("@p_riu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.riu));
                if(obj.diu != null && obj.diu > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_diu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.diu));
                if (!string.IsNullOrEmpty(obj.cbocode))
                    param.Add(_baseRepository.PrepareCommand("@p_cbocode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbocode));
                if (!string.IsNullOrEmpty(obj.designation))
                    param.Add(_baseRepository.PrepareCommand("@p_designation", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.designation));
                if (!string.IsNullOrEmpty(obj.training_conducted_by))
                    param.Add(_baseRepository.PrepareCommand("@p_training_conducted_by", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.training_conducted_by));
                if (obj.eventtype != null && obj.eventtype > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_event_type", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.eventtype));
                if (!string.IsNullOrEmpty(obj.eventid))
                    param.Add(_baseRepository.PrepareCommand("@p_eventid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.eventid));
                if (!string.IsNullOrEmpty(obj.userid))
                    param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                if (obj.institute != null && obj.institute > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_institute", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.institute));
                if (!string.IsNullOrEmpty(obj.implemetingagency))
                    param.Add(_baseRepository.PrepareCommand("@p_implemetingagency", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.implemetingagency));
                if (!string.IsNullOrEmpty(obj.componentname))
                    param.Add(_baseRepository.PrepareCommand("@p_componentname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.componentname));
                if (!string.IsNullOrEmpty(obj.trainingname))
                    param.Add(_baseRepository.PrepareCommand("@p_trainingname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.trainingname));

                resultList = _resultListDI.SelectResult("Training.fngettrainingothereventreportdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get office list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetComprehensiveCapacityBuildingReportData(OtherTrainingEventReportModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));
                
                resultList = _resultListDI.SelectResult("Training.fngetcomprehensivecapacitybuildingdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get office list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }


        public Result<string> GetUniqueCboDetails(OtherTrainingEventReportModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));
                if (!string.IsNullOrEmpty(obj.training_conducted_by))
                    param.Add(_baseRepository.PrepareCommand("@p_training_conducted_by", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.training_conducted_by));
                if (obj.eventtype != null && obj.eventtype > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_event_type", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.eventtype));
                if (!string.IsNullOrEmpty(obj.eventid))
                    param.Add(_baseRepository.PrepareCommand("@p_eventid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.eventid));
                if (!string.IsNullOrEmpty(obj.userid))
                    param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

                resultList = _resultListDI.SelectResult("Training.fngettrainingothereventreportdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get office list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion other training module end
    }

}
