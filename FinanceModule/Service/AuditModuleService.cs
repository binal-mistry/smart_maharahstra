using FinanceModule.Interface;
using FinanceModule.Models;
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
using SmartMaharashtra.Business.Common;
using System.Globalization;
using Microsoft.Extensions.Options;

namespace FinanceModule.Service
{
    public class AuditModuleService : IAuditModule
    {
        string page = "Audit Module Services";
        ICustomLogger _customLogger;

        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;
        public readonly IHttpClientFactory _httpClientFactory;
        public HttpClient _httpClient;

        private readonly string _baseUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl;

        string token = string.Empty;
        string refresh_token = string.Empty;

        public AuditModuleService(ICustomLogger customLogger, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList, IOptions<EmailSettings> emailsettings)
        {
            _customLogger = customLogger;
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
            Constant.EmailSettings = emailsettings.Value;
        }

        #region Audit Office Master
        public Result<DataTable> AddAuditOfficeMasterData(AuditOfficeMaster obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param.Add(_baseRepository.PrepareCommand("@p_accountcenterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.AccountCenterId));
                param.Add(_baseRepository.PrepareCommand("@p_auditofficename", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AuditOfficeName));
                param.Add(_baseRepository.PrepareCommand("@p_description", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Description));
                param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

                resultList = _resultListDI.InsertUpdateResult("MasterMs.fnauditofficemastercrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<string> GetAuditOfficeMasterData(AuditOfficeMaster obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));

            var resultList = _resultListDI.SelectResult("masterms.fnauditofficemastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateAuditOfficeMasterData(AuditOfficeMaster obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_accountcenterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.AccountCenterId));
            param.Add(_baseRepository.PrepareCommand("@p_auditofficename", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AuditOfficeName));
            param.Add(_baseRepository.PrepareCommand("@p_description", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Description));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnauditofficemastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteAuditOfficeMasterData(AuditOfficeMaster obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnauditofficemastercrud", param);
            return resultList;
        }
        #endregion
        #region Office Master
        public Result<DataTable> AddOfficeMasterData(OfficeMaster obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param.Add(_baseRepository.PrepareCommand("@p_officename", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.OfficeName));
                param.Add(_baseRepository.PrepareCommand("@p_description", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Description));
                param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

                resultList = _resultListDI.InsertUpdateResult("MasterMs.fnofficemastercrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<string> GetOfficeMasterData(OfficeMaster obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));

            var resultList = _resultListDI.SelectResult("masterms.fnofficemastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateOfficeMasterData(OfficeMaster obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_officename", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.OfficeName));
            param.Add(_baseRepository.PrepareCommand("@p_description", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Description));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnofficemastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteOfficeMasterData(OfficeMaster obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnofficemastercrud", param);
            return resultList;
        }
        #endregion


        #region Account Center Master
        public Result<DataTable> AddAccountCenterMasterData(AccountCenterMaster obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param.Add(_baseRepository.PrepareCommand("@p_auditofficeid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.OfficeId));
                param.Add(_baseRepository.PrepareCommand("@p_accountcentername", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AccountCenterName));
                param.Add(_baseRepository.PrepareCommand("@p_accountcentercode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AccountCenterCode));
                param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.DistrictId));
                param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

                resultList = _resultListDI.InsertUpdateResult("MasterMs.fnauditaccountcentermastercrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<string> GetAccountCenterMasterData(AccountCenterMaster obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));

            var resultList = _resultListDI.SelectResult("masterms.fnauditaccountcentermastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateAccountCenterMasterData(AccountCenterMaster obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_auditofficeid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.OfficeId));
            param.Add(_baseRepository.PrepareCommand("@p_accountcentername", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AccountCenterName));
            param.Add(_baseRepository.PrepareCommand("@p_accountcentercode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AccountCenterCode));
            param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.DistrictId));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnauditaccountcentermastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteAccountCenterMasterData(AccountCenterMaster obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnauditaccountcentermastercrud", param);
            return resultList;
        }
        #endregion


        #region Office Section Master
        public Result<DataTable> AddOfficeSectionMasterData(OfficeSectionMaster obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param.Add(_baseRepository.PrepareCommand("@p_parentroleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ParentRoleId));
                param.Add(_baseRepository.PrepareCommand("@p_childroleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ChildRoleId));
                param.Add(_baseRepository.PrepareCommand("@p_selectedauditsectionids", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AuditSectionId));
                param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

                resultList = _resultListDI.InsertUpdateResult("MasterMs.fnofficesectionmastercrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        public Result<string> GetOfficeSectionMasterData(OfficeSectionMaster obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));

            var resultList = _resultListDI.SelectResult("masterms.fnofficesectionmastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateOfficeSectionMasterData(OfficeSectionMaster obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_parentroleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ParentRoleId));
            param.Add(_baseRepository.PrepareCommand("@p_childroleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ChildRoleId));
            param.Add(_baseRepository.PrepareCommand("@p_selectedauditsectionids", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AuditSectionId));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnofficesectionmastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteOfficeSectionMasterData(OfficeSectionMaster obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnofficesectionmastercrud", param);
            return resultList;
        }
        #endregion

        #region Audit Schedule

        public Result<string> GetAuditScheduleData(AuditSchedule obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
            var resultList = _resultListDI.SelectResult("masterms.fnauditschedule", param);
            return resultList;
        }
        public Result<DataTable> InsertAuditScheduleData(AuditSchedule obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_audityear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AuditYear));
            if (obj.AuditCenterId != 0)
                param.Add(_baseRepository.PrepareCommand("@p_auditcenterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.AuditCenterId));
            if (obj.AuditTypeId != 0)
                param.Add(_baseRepository.PrepareCommand("@p_audittypeid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.AuditTypeId));
            if (obj.AuditQuarterId != 0)
                param.Add(_baseRepository.PrepareCommand("@p_auditquarterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.AuditQuarterId));
            param.Add(_baseRepository.PrepareCommand("@p_auditplandate", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, obj.AuditPlanDate));
            if (obj.AuditStartDate != null)
                param.Add(_baseRepository.PrepareCommand("@p_auditstartdate", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, obj.AuditStartDate.Value.AddDays(1)));
            if (obj.AuditCompletedDate != null)
                param.Add(_baseRepository.PrepareCommand("@p_auditcompleteddate", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, obj.AuditCompletedDate.Value.AddDays(1)));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
            // param.Add(_baseRepository.PrepareCommand("@p_auditoffice", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AuditOfficeName));
            var resultList = _resultListDI.InsertUpdateResult("masterms.fnauditschedule", param);
            return resultList;
        }

        public Result<DataTable> UpdateAuditScheduleData(AuditSchedule obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            if (obj.AuditStartDate != null)
                param.Add(_baseRepository.PrepareCommand("@p_auditstartdate", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, obj.AuditStartDate));
            if (obj.AuditCompletedDate != null)
                param.Add(_baseRepository.PrepareCommand("@p_auditcompleteddate", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, obj.AuditCompletedDate));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnauditschedule", param);
            return resultList;
        }
        #endregion

        #region Audit Para
        public Result<string> GetAuditParaData(AuditSchedule obj)
        {
            //var userDistrictList = GetDistrictListByUserId(obj.UserId, obj.chk).Data.AsEnumerable().ToList();

            //var districtList = new List<string>();
            //foreach (var r in userDistrictList)
            //{
            //    districtList.Add(r.ItemArray[0].ToString());
            //}

            //string districts = string.Join(",", districtList);
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
            param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RoleId));
            //  param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, districts));
            var resultList = _resultListDI.SelectResult("masterms.fnauditpara", param);
            return resultList;
        }

        public Result<DataTable> GetDistrictListByUserId(string userId, int chk)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, chk));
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

        public Result<string> GetAuditParaTempData(AuditParaTemp obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            var resultList = _resultListDI.SelectResult("masterms.fnauditpara", param);
            return resultList;
        }

        public Result<DataTable> ProcessAuditParaData(AuditParaTemp obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_filename", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.filename));
            param.Add(_baseRepository.PrepareCommand("@p_auditrefno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.auditrefno));
            param.Add(_baseRepository.PrepareCommand("@p_auditparauploadedby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
            var resultList = _resultListDI.InsertUpdateResult("masterms.fnauditpara", param);
            return resultList;
        }

        public Result<string> GetUploadFailedData(AuditParaTemp obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
            param.Add(_baseRepository.PrepareCommand("@p_filename", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.filename));
            if (obj.auditrefno != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_auditrefno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.auditrefno));
            }
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
            var resultList = _resultListDI.SelectResult("masterms.fnauditpara", param);
            return resultList;
        }
        public Result<DataTable> AddReassignData(AuditParaReassign obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 5));
            param.Add(_baseRepository.PrepareCommand("@p_parano", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.parano));
            param.Add(_baseRepository.PrepareCommand("@p_auditrefno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.auditrefno));
            // param.Add(_baseRepository.PrepareCommand("@p_reassignamount", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.reassignamount));
            param.Add(_baseRepository.PrepareCommand("@p_reassignsectionid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.reassignsectionid));
            //  param.Add(_baseRepository.PrepareCommand("@p_reasonforreassign", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.reasonforreassign));
            param.Add(_baseRepository.PrepareCommand("@p_auditstatus", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.auditstatus));
            param.Add(_baseRepository.PrepareCommand("@p_reassignby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
            var resultList = _resultListDI.InsertUpdateResult("masterms.fnauditpara", param);
            return resultList;
        }

        public Result<string> GetClarificationDetailsData(AuditParaClarificationData obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 11));
            param.Add(_baseRepository.PrepareCommand("@p_parano", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.parano));
            param.Add(_baseRepository.PrepareCommand("@p_auditrefno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.auditrefno));
            var resultList = _resultListDI.SelectResult("masterms.fnauditpara", param);
            return resultList;
        }

        public Result<string> GetNodClarificationData(AuditParaClarificationNODData obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 13));
            param.Add(_baseRepository.PrepareCommand("@p_parano", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.parano));
            param.Add(_baseRepository.PrepareCommand("@p_auditrefno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.auditrefno));
            var resultList = _resultListDI.SelectResult("masterms.fnauditpara", param);
            return resultList;
        }

        public Result<string> GetNodComplianceData(AuditParaClarificationNODData obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 16));
            param.Add(_baseRepository.PrepareCommand("@p_parano", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.parano));
            param.Add(_baseRepository.PrepareCommand("@p_auditrefno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.auditrefno));
            var resultList = _resultListDI.SelectResult("masterms.fnauditpara", param);
            return resultList;
        }
        public Result<string> GetViewComplianceData(AuditParaCompliance obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 14));
            param.Add(_baseRepository.PrepareCommand("@p_parano", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.parano));
            param.Add(_baseRepository.PrepareCommand("@p_auditrefno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.auditrefno));
            param.Add(_baseRepository.PrepareCommand("@p_complianceamount", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.complianceamount));
            var resultList = _resultListDI.SelectResult("masterms.fnauditpara", param);
            return resultList;
        }
        #endregion

        public Result<string> GetAuditorAuthorizationData(AuditAuthorization obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            var resultList = _resultListDI.SelectResult("masterms.fnauditorregistrationcrud", param);
            return resultList;
        }

        public Result<DataTable> UpdateAuditorAuthorization(AuditAuthorization obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
            param.Add(_baseRepository.PrepareCommand("@p_isapprove", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.isapprove));
            var resultList = _resultListDI.InsertUpdateResult("masterms.fnauditorregistrationcrud", param);
            if (obj.isapprove == "yes")
            {
                int issent = SendEmailNotification(obj, 1);
            }
            return resultList;
        }

        private int SendEmailNotification(AuditAuthorization obj, int StatusId)
        {
            int isSent = 0;

            var ToEmailIds = "";
            var EmailSubject = "";
            var EmailContent = "";

            if (!string.IsNullOrEmpty(obj.emailid))
                ToEmailIds = obj.emailid;
            else
                ToEmailIds = "prachi2@amnex.com";

            EmailContent = "<HTML><BODY>Dear " + obj.auditorusername
                + ",</b>";
            if (StatusId == 1)
            {
                //When Admin Approve Auditor
                EmailSubject = "Auditor Approved Sucessfully";
                //"CBO Autocode" Application Rejected from "Level Name" level "Desk name" by "Respective Designated officer" with Below  Details
                EmailContent = EmailContent + "<p>Auditor Approved Successfully with below Details</ p>";
                EmailContent = EmailContent + "<p><b>Auditor Details :</b></p>";
                EmailContent = EmailContent + "<table border=" + 1 + " cellpadding=" + 0 + " cellspacing=" + 0 + "><tr><th>Sr.No</th><th>Auditor Email </th><th>Auditor Password</th></tr>" +
                                              "<tr><td>" + 1 + "</td><td>" + obj.emailid + "</td><td>" + obj.password + "</td>" + "</tr></table>";
            }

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
        public Result<string> GetComplianceCertificateData(ComplianceCertificate obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            var resultList = _resultListDI.SelectResult("masterms.fncompliancecertificatecrud", param);
            return resultList;
        }

        public Result<DataTable> DeleteComplianceCertificateData(ComplianceCertificate obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
            var resultList = _resultListDI.InsertUpdateResult("masterms.fncompliancecertificatecrud", param);
            return resultList;
        }

        public Result<DataTable> UpdateAuditParaLock(AuditPara obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 12));
            param.Add(_baseRepository.PrepareCommand("@p_parano", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.ParaNo));
            param.Add(_baseRepository.PrepareCommand("@p_auditrefno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AuditRefNo));
            param.Add(_baseRepository.PrepareCommand("@p_islock", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.IsLock));
            param.Add(_baseRepository.PrepareCommand("@p_lockedby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.LockedBy));
            if (obj.UnLockedBy != null)
                param.Add(_baseRepository.PrepareCommand("@p_unlockedby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UnLockedBy));
            var resultList = _resultListDI.InsertUpdateResult("masterms.fnauditpara", param);
            return resultList;
        }

        public Result<string> GetViewAuditCount(CommonAuditModel obj)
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
                //    param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.roleid));
                resultList = _resultListDI.SelectResult("masterms.fnauditschedule", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<DataTable> GetAuditSectionList()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
                resultList = _resultListDI.InsertUpdateResult("MasterMs.fnofficesectionmastercrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get office list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetAuditActivityRoadmapData(AuditActivityRoadmap obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                param.Add(_baseRepository.PrepareCommand("@p_audityear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AuditYear));
                param.Add(_baseRepository.PrepareCommand("@p_accountingcenterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.AccountingCenterId));
                param.Add(_baseRepository.PrepareCommand("@p_auditeesectionid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.AuditeeSectionId));
                if (obj.AuditCategory != "")
                    param.Add(_baseRepository.PrepareCommand("@p_auditcategory", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AuditCategory));
                param.Add(_baseRepository.PrepareCommand("@p_audittypeid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.AuditTypeId));
                if (obj.AuditQuarterId != 0)
                    param.Add(_baseRepository.PrepareCommand("@p_auditquarterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.AuditQuarterId));
                resultList = _resultListDI.SelectResult("masterms.fnauditactivityroadmap", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> GetComplianceWiseAuditReport(AuditReport obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            string districts = Convert.ToString(obj.AccountingCenterId);
            string getRIUdistrict = Convert.ToString(obj.AccountingCenterId);

            if (string.IsNullOrEmpty(districts))
            {
                var userDistrictList = GetDistrictListByUserId(obj.UserId, obj.districtchk).Data.AsEnumerable().ToList();
                string userIds = string.Empty;

                var districtList = new List<string>();
                foreach (var r in userDistrictList)
                {
                    districtList.Add(r.ItemArray[0].ToString());
                }
                districts = string.Join(",", districtList);
                if ((userDistrictList.Count() == 34 || userDistrictList.Count() == 35 || userDistrictList.Count() == 46 || userDistrictList.Count() == 0) && obj.chk == 4) //PCMU
                {
                    districts = "4";
                }
                else if(obj.chk == 5)  //ALL PIU
                {
                    districts = "47,48,49,50,51,52,1,57,53,54,56,55";
                }

            }
            else
            {
                districts = Convert.ToString(obj.AccountingCenterId);
            }
          

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                
                param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, districts));
                
                if (getRIUdistrict != null && getRIUdistrict != "")
                {
                    param.Add(_baseRepository.PrepareCommand("@p_riudistrictid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, getRIUdistrict));
                }
                if(!string.IsNullOrEmpty(obj.AuditYear))
                    param.Add(_baseRepository.PrepareCommand("@p_audityear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AuditYear));
                param.Add(_baseRepository.PrepareCommand("@p_audittypeid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.AuditTypeId));
                if(!string.IsNullOrEmpty(obj.auditoruserid))
                   param.Add(_baseRepository.PrepareCommand("@p_auditoruserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.auditoruserid));
                resultList = _resultListDI.SelectResult("masterms.fnauditreportcompliancewise", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> GetAuditParaDetailCenterWise(AuditReport obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            string districts = Convert.ToString(obj.AccountingCenterId);
            if (string.IsNullOrEmpty(districts))
            {
                var userDistrictList = GetDistrictListByUserId(obj.UserId, obj.chk).Data.AsEnumerable().ToList();
                string userIds = string.Empty;

                var districtList = new List<string>();
                foreach (var r in userDistrictList)
                {
                    districtList.Add(r.ItemArray[0].ToString());
                }

                districts = string.Join(",", districtList);
            }
            else
            {
                districts = Convert.ToString(obj.AccountingCenterId);
            }

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param.Add(_baseRepository.PrepareCommand("@p_gdchk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.gd_chk));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, districts));
                if (obj.AuditYear != null)
                { param.Add(_baseRepository.PrepareCommand("@p_audityear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AuditYear)); }
                param.Add(_baseRepository.PrepareCommand("@p_audittypeid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.AuditTypeId));
                if(obj.AuditeeSection != null)
                { param.Add(_baseRepository.PrepareCommand("@p_auditeesection", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AuditeeSection)); }
                if(obj.ParaPendingAt != null && obj.ParaPendingAt > 0)
                {
                    param.Add(_baseRepository.PrepareCommand("@p_parapendingat", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.ParaPendingAt));
                }
                if (!string.IsNullOrEmpty(obj.auditoruserid))
                    param.Add(_baseRepository.PrepareCommand("@p_auditoruserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.auditoruserid));
                resultList = _resultListDI.SelectResult("masterms.fnauditreportcompliancewise", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> GetSectionWiseAuditReportData(AuditReport obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            string districts = Convert.ToString(obj.AccountingCenterId);
            if (string.IsNullOrEmpty(districts))
            {
                var userDistrictList = GetDistrictListByUserId(obj.UserId, obj.districtchk).Data.AsEnumerable().ToList();
                string userIds = string.Empty;

                var districtList = new List<string>();
                foreach (var r in userDistrictList)
                {
                    districtList.Add(r.ItemArray[0].ToString());
                }

                districts = string.Join(",", districtList);
                if ((userDistrictList.Count() == 34 || userDistrictList.Count() == 35 || userDistrictList.Count() == 0) && obj.chk == 4) //PCMU
                {
                    districts = "4";
                }
                else if (obj.chk == 5)  //ALL PIU
                {
                    districts = "47,48,49,50,51,52,1,57,53,54,56,55";
                }
            }
            else
            {
                districts = Convert.ToString(obj.AccountingCenterId);
            }

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                //if (obj.chk == 4)   //PCMU
                //{
                //    param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, "4"));
                //}
                //else
                //{
                param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, districts));
                //}
                //if (getRIUdistrict != null && getRIUdistrict != "")
                //{
                //    param.Add(_baseRepository.PrepareCommand("@p_riudistrictid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, getRIUdistrict));
                //}
                if(!string.IsNullOrEmpty(obj.AuditYear))
                    param.Add(_baseRepository.PrepareCommand("@p_audityear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AuditYear));
                param.Add(_baseRepository.PrepareCommand("@p_audittypeid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.AuditTypeId));
                resultList = _resultListDI.SelectResult("masterms.fnauditreportsectionwise", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> GetAuditParaDetailSectionWise(AuditReport obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            string districts = Convert.ToString(obj.AccountingCenterId);
            if (string.IsNullOrEmpty(districts))
            {
                var userDistrictList = GetDistrictListByUserId(obj.UserId, obj.chk).Data.AsEnumerable().ToList();
                string userIds = string.Empty;

                var districtList = new List<string>();
                foreach (var r in userDistrictList)
                {
                    districtList.Add(r.ItemArray[0].ToString());
                }

                districts = string.Join(",", districtList);
            }
            else
            {
                districts = Convert.ToString(obj.AccountingCenterId);
            }

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param.Add(_baseRepository.PrepareCommand("@p_gdchk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.gd_chk));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, districts));
                if (!string.IsNullOrEmpty(obj.AuditYear))
                { param.Add(_baseRepository.PrepareCommand("@p_audityear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AuditYear)); }
                param.Add(_baseRepository.PrepareCommand("@p_audittypeid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.AuditTypeId));
                if (obj.AuditeeSection != null)
                { param.Add(_baseRepository.PrepareCommand("@p_auditeesection", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AuditeeSection)); }
                resultList = _resultListDI.SelectResult("masterms.fnauditreportsectionwise", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> GetCommonDashboardData(AuditCommonDashboard obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();           
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                param.Add(_baseRepository.PrepareCommand("@p_audityear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AuditYear));
                if(obj.AccountingCenterId != null)
                param.Add(_baseRepository.PrepareCommand("@p_accountingcenterid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AccountingCenterId));
                if(obj.AuditeeSectionId != null)
                param.Add(_baseRepository.PrepareCommand("@p_auditeesectionid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AuditeeSectionId));
                if (obj.AuditCategory != null)
                    param.Add(_baseRepository.PrepareCommand("@p_auditcategory", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AuditCategory));
                param.Add(_baseRepository.PrepareCommand("@p_audittypeid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.AuditTypeId));
                if (obj.AuditQuarterId != null)
                    param.Add(_baseRepository.PrepareCommand("@p_auditquarterid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AuditQuarterId));
                resultList = _resultListDI.SelectResult("masterms.fnauditcommondashboard", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> GetBoxDetails(AuditCommonDashboard obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param.Add(_baseRepository.PrepareCommand("@p_boxchk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.BoxChk));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                param.Add(_baseRepository.PrepareCommand("@p_audityear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AuditYear));
                param.Add(_baseRepository.PrepareCommand("@p_accountingcenterid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AccountingCenterId));
                param.Add(_baseRepository.PrepareCommand("@p_auditeesectionid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AuditeeSectionId));
                param.Add(_baseRepository.PrepareCommand("@p_audittypeid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.AuditTypeId));
                if (obj.AuditCategory != null)
                    param.Add(_baseRepository.PrepareCommand("@p_auditcategory", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AuditCategory));
                if (obj.AuditQuarterId != null)
                    param.Add(_baseRepository.PrepareCommand("@p_auditquarterid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AuditQuarterId));
                resultList = _resultListDI.SelectResult("masterms.fnauditcommondashboard", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> GetAuditAccountCenterListForPIU(CommonAuditModel obj)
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
                resultList = _resultListDI.SelectResult("masterms.fnauditcommondashboard", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<DataTable> GetPIUsList()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 22));
                resultList = _resultListDI.InsertUpdateResult("MasterMs.fngetalldropdownlist", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get office list");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetAuditeeSectionCount(AuditCommonDashboard obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                if (!string.IsNullOrEmpty(obj.UserId))
                    param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                if (!string.IsNullOrEmpty(obj.RoleId))
                    param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RoleId));
                if (!string.IsNullOrEmpty(obj.AuditYear))
                    param.Add(_baseRepository.PrepareCommand("@p_audityear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AuditYear));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
                resultList = _resultListDI.SelectResult("MasterMs.fnauditdashboardpcmu", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get section count");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetAuditCategoryCount(AuditCommonDashboard obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                if (!string.IsNullOrEmpty(obj.UserId))
                    param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                if (!string.IsNullOrEmpty(obj.RoleId))
                    param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RoleId));
                if (!string.IsNullOrEmpty(obj.AuditYear))
                    param.Add(_baseRepository.PrepareCommand("@p_audityear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AuditYear));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
                resultList = _resultListDI.SelectResult("MasterMs.fnauditdashboardpcmu", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get category count");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetMaxAuditParaCount(AuditCommonDashboard obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                if (!string.IsNullOrEmpty(obj.UserId))
                    param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                if (!string.IsNullOrEmpty(obj.RoleId))
                    param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RoleId));
                if (!string.IsNullOrEmpty(obj.AuditYear))
                    param.Add(_baseRepository.PrepareCommand("@p_audityear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AuditYear));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 6));
                resultList = _resultListDI.SelectResult("MasterMs.fnauditdashboardpcmu", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get category count");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetAuditAmtVSCompliedAmt(AuditCommonDashboard obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                if (!string.IsNullOrEmpty(obj.UserId))
                    param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                if (!string.IsNullOrEmpty(obj.RoleId))
                    param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RoleId));
                if (!string.IsNullOrEmpty(obj.AuditYear))
                    param.Add(_baseRepository.PrepareCommand("@p_audityear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AuditYear));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 5));
                resultList = _resultListDI.SelectResult("MasterMs.fnauditdashboardpcmu", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get amount count");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetAuditParavsCompliance(AuditCommonDashboard obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                if(!string.IsNullOrEmpty(obj.UserId))
                 param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                if (!string.IsNullOrEmpty(obj.RoleId))
                    param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RoleId));
                if (!string.IsNullOrEmpty(obj.AuditYear))
                    param.Add(_baseRepository.PrepareCommand("@p_audityear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AuditYear));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
                resultList = _resultListDI.SelectResult("MasterMs.fnauditdashboardpcmu", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get amount count");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetAuditParaCount(AuditCommonDashboard obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                if(!string.IsNullOrEmpty(obj.UserId))
                    param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                if (!string.IsNullOrEmpty(obj.RoleId))
                    param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RoleId));
                if (!string.IsNullOrEmpty(obj.AuditYear))
                    param.Add(_baseRepository.PrepareCommand("@p_audityear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AuditYear));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                resultList = _resultListDI.SelectResult("MasterMs.fnauditdashboardpcmu", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get amount count");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> DeleteAuditPara(AuditPara obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 17));
            param.Add(_baseRepository.PrepareCommand("@p_parano", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.ParaNo));
            param.Add(_baseRepository.PrepareCommand("@p_auditrefno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AuditRefNo));
            param.Add(_baseRepository.PrepareCommand("@p_accountingcenterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.AccountingCenterId));
            param.Add(_baseRepository.PrepareCommand("@p_auditparatitle", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.paratitle));
            param.Add(_baseRepository.PrepareCommand("@p_auditdescription", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.paradescription));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
            var resultList = _resultListDI.SelectResult("masterms.fnauditpara", param);
            return resultList;
        }

        public Result<string> GetAuditQuaterList(AuditPara obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 18));
            param.Add(_baseRepository.PrepareCommand("@p_accountingcenterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.AccountingCenterId));
            var resultList = _resultListDI.SelectResult("masterms.fnauditpara", param);
            return resultList;
        }

        public Result<string> TrashAuditPara(AuditPara obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 19));
            param.Add(_baseRepository.PrepareCommand("@p_parano", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.ParaNo));
            param.Add(_baseRepository.PrepareCommand("@p_auditrefno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AuditRefNo));
            param.Add(_baseRepository.PrepareCommand("@p_accountingcenterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.AccountingCenterId));
            param.Add(_baseRepository.PrepareCommand("@p_auditparatitle", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.paratitle));
            param.Add(_baseRepository.PrepareCommand("@p_auditdescription", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.paradescription));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
            var resultList = _resultListDI.SelectResult("masterms.fnauditpara", param);
            return resultList;
        }

        public Result<string> GetAuditorUserDetail()
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            var resultList = _resultListDI.SelectResult("masterms.fngetauditoruser", param);
            return resultList;
        }
        public Result<string> GetDistrictWiseAuditParaCount(AuditCommonDashboard obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                if (!string.IsNullOrEmpty(obj.UserId))
                    param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                if (!string.IsNullOrEmpty(obj.RoleId))
                    param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RoleId));
                if (!string.IsNullOrEmpty(obj.AuditYear))
                    param.Add(_baseRepository.PrepareCommand("@p_audityear", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AuditYear));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 7));
                resultList = _resultListDI.SelectResult("MasterMs.fnauditdashboardpcmu", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get category count");
                resultList.Message = ex.Message;
            }
            return resultList;
        }

    }
}
