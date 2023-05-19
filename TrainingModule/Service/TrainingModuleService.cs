using MasterMS.Areas.Shared.Services;
using Microsoft.AspNetCore.Http;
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
        string token = string.Empty;
        string refresh_token = string.Empty;

        public TrainingModuleService(ICustomLogger customLogger, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList)
        {
            _customLogger = customLogger;
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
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
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                if(obj.id != null)
                    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
                param.Add(_baseRepository.PrepareCommand("@p_eventtype", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.eventtype));
                param.Add(_baseRepository.PrepareCommand("@p_eventtitle", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.eventtitle));
                param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
                param.Add(_baseRepository.PrepareCommand("@p_institute", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.institute));
                param.Add(_baseRepository.PrepareCommand("@p_implemetingunit", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.implemetingunit));
                param.Add(_baseRepository.PrepareCommand("@p_participanttype", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.participanttype));
                param.Add(_baseRepository.PrepareCommand("@p_participantdes", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.participantdes));
                param.Add(_baseRepository.PrepareCommand("@p_batchsize", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.batchsize));
                param.Add(_baseRepository.PrepareCommand("@p_duration", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.duration));
                param.Add(_baseRepository.PrepareCommand("@p_norms", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.norms));
                param.Add(_baseRepository.PrepareCommand("@p_amount", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.amount));
                param.Add(_baseRepository.PrepareCommand("@p_scheme", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.scheme));

                resultList = _resultListDI.InsertUpdateResult("Training.FnCRUDPlanEventDetails", param);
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
    }
}
