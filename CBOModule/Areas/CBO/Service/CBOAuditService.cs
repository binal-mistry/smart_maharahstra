using CBOModule.Areas.CBO.Interface;
using CBOModule.Areas.CBO.Models;
using MasterMS.Areas.Shared.Services;
using Newtonsoft.Json;
using Npgsql;
using ServiceStack;

using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http;

namespace CBOModule.Areas.CBO.Service
{
    public class CBOAuditService : ICBOAudit
    {
        public HttpClient _httpClient;
        public readonly IHttpClientFactory _httpClientFactory;
        ICustomLogger _customLogger;
        string page = "CBOAudit";
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;
        private string token = string.Empty;
        private string refresh_token = string.Empty;
        public CBOAuditService( ICustomLogger customLogger, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList, IHttpClientFactory factory)
        {
            _customLogger = customLogger;
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
            _httpClientFactory = factory;
        }

        public Result<string> GetAuditTypeList()
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            
            var resultList = _resultListDI.SelectResult("cbo.fncboauditdetails", param);
            return resultList;
        }

        public Result<string> GetSpecialAuditDetails(CBOAuditModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.pcheck));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.SelectResult("cbo.fncboauditdetails", param);
            return resultList;
        }

        public Result<string> GetPendingCBOList(CBOAuditModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.pcheck));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            if(obj.diuid != null)
                param.Add(_baseRepository.PrepareCommand("@p_diu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.diuid));

            var resultList = _resultListDI.SelectResult("cbo.fnpreauditonedetails", param);
            return resultList;
        }

        public Result<string> GetPreAuditOneMasterData(CBOAuditModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.pcheck));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbouserid));

            var resultList = _resultListDI.SelectResult("cbo.fnpreauditonedetails", param);
            return resultList;
        }

        public Result<string> GetCBOLevelRevertMessage(CBOAuditModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.pcheck));
            if(obj.cboformid != null)
                param.Add(_baseRepository.PrepareCommand("@p_cboformid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.cboformid));
            if(!string.IsNullOrEmpty(obj.cbouserid))
                param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbouserid));

            var resultList = _resultListDI.SelectResult("cbo.fngetcbolevelrevertmessage", param);
            return resultList;
        }

        public Result<DataTable> SavePreAuditOneDetails(PreAuditOneModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_saveasdraft", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.saveasdraft));
                param.Add(_baseRepository.PrepareCommand("@datajson_precheckonedetails", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, obj.PreAuditOneDetails));

                resultList = _resultListDI.InsertUpdateResult("cbo.fnpreauditonedetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> GetAuditOneMasterData(CBOAuditModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.pcheck));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbouserid));

            var resultList = _resultListDI.SelectResult("cbo.fnauditonedetails", param);
            return resultList;
        }

        public Result<DataTable> SaveAuditOneDetails(AuditOneModel obj)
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
              //  param.Add(_baseRepository.PrepareCommand("@p_saveasdraft", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.saveasdraft));
                param.Add(_baseRepository.PrepareCommand("@datajson_partonedetails", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, obj.PartOneDetails));
                param.Add(_baseRepository.PrepareCommand("@datajson_parttwodetails", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, obj.PartTwoDetails));

                resultList = _resultListDI.InsertUpdateResult("cbo.fnauditonedetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> GetAuditOneCBOList(CBOAuditModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.pcheck));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            if(obj.isAuditOneLevelZero != null)
                param.Add(_baseRepository.PrepareCommand("@p_isauditonelevelzero", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isAuditOneLevelZero));

            var resultList = _resultListDI.SelectResult("cbo.fnauditonedetails", param);
            return resultList;
        }

        public Result<string> GetAuditOneStatus(CBOAuditModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.pcheck));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbouserid));

            var resultList = _resultListDI.SelectResult("cbo.fnauditonedetails", param);
            return resultList;
        }

        public Result<string> GetCBOAuditReportData(CBOAuditModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.pcheck));
            if (!string.IsNullOrEmpty(obj.userid))
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            if(obj.piu != null)
                param.Add(_baseRepository.PrepareCommand("@p_piu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.piu));
            if (obj.diuid > 0)
                param.Add(_baseRepository.PrepareCommand("@p_diu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.diuid));
            if (obj.riu != null)
                param.Add(_baseRepository.PrepareCommand("@p_riu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riu));
            if (obj.columntype != null)
                param.Add(_baseRepository.PrepareCommand("@p_columntype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.columntype));
            if(obj.auditformid != null)
                param.Add(_baseRepository.PrepareCommand("@p_auditformid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.auditformid));
            if(obj.auditorid != null)
                param.Add(_baseRepository.PrepareCommand("@p_auditorid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.auditorid));

            var resultList = _resultListDI.SelectResult("cbo.fncboauditreportdata", param);
            return resultList;
        }

        public Result<string> GetAuditOneComplianceLog(AuditOneModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbouserid));

            var resultList = _resultListDI.SelectResult("cbo.fnauditonedetails", param);
            return resultList;
        }

        #region Pre Audit Two

        public Result<string> GetPreAuditTwoPendingCBOList(CBOAuditModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.pcheck));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            if(obj.diuid != null)
                param.Add(_baseRepository.PrepareCommand("@p_diu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.diuid));

            var resultList = _resultListDI.SelectResult("cbo.fnpreaudittwodetails", param);
            return resultList;
        }

        public Result<string> GetPreAuditTwoMasterData(CBOAuditModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.pcheck));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbouserid));

            var resultList = _resultListDI.SelectResult("cbo.fnpreaudittwodetails", param);
            return resultList;
        }


        public Result<DataTable> SavePreAuditTwoDetails(PreAuditOneModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_saveasdraft", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.saveasdraft));
                param.Add(_baseRepository.PrepareCommand("@datajson_prechecktwodetails", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, obj.PreAuditOneDetails));

                resultList = _resultListDI.InsertUpdateResult("cbo.fnpreaudittwodetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> GetAuditTwoMasterData(CBOAuditModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.pcheck));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbouserid));

            var resultList = _resultListDI.SelectResult("cbo.fnaudittwodetails", param);
            return resultList;
        }

        public Result<DataTable> SaveAuditTwoDetails(AuditOneModel obj)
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
                //  param.Add(_baseRepository.PrepareCommand("@p_saveasdraft", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.saveasdraft));
                param.Add(_baseRepository.PrepareCommand("@datajson_partonedetails", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, obj.PartOneDetails));
                param.Add(_baseRepository.PrepareCommand("@datajson_parttwodetails", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, obj.PartTwoDetails));

                resultList = _resultListDI.InsertUpdateResult("cbo.fnaudittwodetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> GetAuditTwoCBOList(CBOAuditModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.pcheck));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            if (obj.isAuditOneLevelZero != null)
                param.Add(_baseRepository.PrepareCommand("@p_isauditonelevelzero", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isAuditOneLevelZero));

            var resultList = _resultListDI.SelectResult("cbo.fnaudittwodetails", param);
            return resultList;
        }

        public Result<string> GetAuditTwoStatus(CBOAuditModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.pcheck));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbouserid));

            var resultList = _resultListDI.SelectResult("cbo.fnaudittwodetails", param);
            return resultList;
        }


        public Result<string> GetAuditTwoComplianceLog(AuditOneModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbouserid));

            var resultList = _resultListDI.SelectResult("cbo.fnaudittwodetails", param);
            return resultList;
        }

        #endregion

        public Result<string> GetCBOAuditorMappingData(CBOAuditModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.pcheck));
            if(obj.diuid != null && obj.diuid > 0)
                param.Add(_baseRepository.PrepareCommand("@p_diu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.diuid));
            if (obj.riu != null && obj.riu > 0)
                param.Add(_baseRepository.PrepareCommand("@p_riu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riu));
            if (obj.piu != null && obj.piu > 0)
                param.Add(_baseRepository.PrepareCommand("@p_piu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.piu));

            var resultList = _resultListDI.SelectResult("cbo.fncboauditormappingdetails", param);
            return resultList;
        }

        public Result<DataTable> SaveCBOAuditorMappingData(cboAuditorMappingModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.pcheck));
            if (obj.cbouserid != null )
                param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbouserid));
            if (obj.audit1auditoruserid != null)
                param.Add(_baseRepository.PrepareCommand("@p_audit1auditoruserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.audit1auditoruserid));
            if (obj.audit2auditoruserid != null)
                param.Add(_baseRepository.PrepareCommand("@p_audit2auditoruserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.audit2auditoruserid));
            if (obj.oldauditoruserid != null)
                param.Add(_baseRepository.PrepareCommand("@p_oldauditoruserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.oldauditoruserid));
            if (obj.loginuserid != null )
                param.Add(_baseRepository.PrepareCommand("@p_loginuserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.loginuserid));
            param.Add(_baseRepository.PrepareCommand("@p_isspecialaudit", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isspecialaudit));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fncboauditormappingdetails", param);
            return resultList;
        }

        #region Special Audit 

        public Result<string> GetSpecialPreAuditPendingCBOList(CBOAuditModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.pcheck));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            if (obj.diuid != null)
                param.Add(_baseRepository.PrepareCommand("@p_diu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.diuid));

            var resultList = _resultListDI.SelectResult("cbo.fnspecialpreauditdetails", param);
            return resultList;
        }

        public Result<string> GetSpecialPreAuditMasterData(CBOAuditModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.pcheck));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbouserid));

            var resultList = _resultListDI.SelectResult("cbo.fnspecialpreauditdetails", param);
            return resultList;
        }


        public Result<DataTable> SaveSpecialPreAuditDetails(PreAuditOneModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_saveasdraft", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.saveasdraft));
                param.Add(_baseRepository.PrepareCommand("@datajson_prechecktwodetails", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, obj.PreAuditOneDetails));

                resultList = _resultListDI.InsertUpdateResult("cbo.fnspecialpreauditdetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> GetSpecialAuditMasterData(CBOAuditModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.pcheck));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbouserid));

            var resultList = _resultListDI.SelectResult("cbo.fnspecialauditdetails", param);
            return resultList;
        }

        public Result<DataTable> SaveSpecialAuditDetails(AuditOneModel obj)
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
                //  param.Add(_baseRepository.PrepareCommand("@p_saveasdraft", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.saveasdraft));
                param.Add(_baseRepository.PrepareCommand("@datajson_partonedetails", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, obj.PartOneDetails));
                param.Add(_baseRepository.PrepareCommand("@datajson_parttwodetails", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, obj.PartTwoDetails));

                resultList = _resultListDI.InsertUpdateResult("cbo.fnspecialauditdetails", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> GetSpecialAuditCBOList(CBOAuditModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.pcheck));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            if (obj.isAuditOneLevelZero != null)
                param.Add(_baseRepository.PrepareCommand("@p_isauditonelevelzero", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isAuditOneLevelZero));

            var resultList = _resultListDI.SelectResult("cbo.fnspecialauditdetails", param);
            return resultList;
        }

        public Result<string> GetSpecialAuditStatus(CBOAuditModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.pcheck));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbouserid));

            var resultList = _resultListDI.SelectResult("cbo.fnspecialauditdetails", param);
            return resultList;
        }


        public Result<string> GetSpecialAuditComplianceLog(AuditOneModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbouserid));

            var resultList = _resultListDI.SelectResult("cbo.fnspecialauditdetails", param);
            return resultList;
        }

        #endregion
    }
}
