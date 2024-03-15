using AgriCoopDashboard.Areas.Dashboard.Interface;
using AgriCoopDashboard.Areas.Models;
using AgriCoopDashboard.Areas.Shared.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Options;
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

namespace AgriCoopDashboard.Areas.Dashboard.Service
{
    public class MahaDBTDashboardAPIService : IMahaDBTDashboardAPI
    {
        public HttpClient _httpClient;
        public readonly IHttpClientFactory _httpClientFactory;
        ICustomLogger _customLogger;
        string page = "IMahaDBTAPIListServices";
        private readonly string _baseUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl;
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;
        private string token = string.Empty;
        private string refresh_token = string.Empty;
        private string user_detail = string.Empty;
        private IHostingEnvironment _hostingEnvironment;
        public MahaDBTDashboardAPIService(ICustomLogger customLogger, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList, IHttpClientFactory factory,
            IOptions<SMSSettings> smsSettings, IOptions<EmailSettings> emailsettings, IHostingEnvironment environment)
        {
            _customLogger = customLogger;
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
            _httpClientFactory = factory;
            Constant.EmailSettings = emailsettings.Value;
            Constant.smsSettings = smsSettings.Value;
            _hostingEnvironment = environment;
        }

        public Result<string> getHorticultureFilterData(MahaDBTAPIModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));
                if (!string.IsNullOrEmpty(obj.year))
                    param.Add(_baseRepository.PrepareCommand("@year_lst", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                if (!string.IsNullOrEmpty(obj.division))
                    param.Add(_baseRepository.PrepareCommand("@division_list_param", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.division));
                if (!string.IsNullOrEmpty(obj.district))
                    param.Add(_baseRepository.PrepareCommand("@district_list_param", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.district));
                if (!string.IsNullOrEmpty(obj.taluka))
                    param.Add(_baseRepository.PrepareCommand("@taluk_list_param", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.taluka));
                if (!string.IsNullOrEmpty(obj.scheme))
                    param.Add(_baseRepository.PrepareCommand("@scheme_lst", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.scheme));
                if (!string.IsNullOrEmpty(obj.component))
                    param.Add(_baseRepository.PrepareCommand("@component_lst", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.component));
                if (!string.IsNullOrEmpty(obj.subcomponent))
                    param.Add(_baseRepository.PrepareCommand("@sub_component_lst", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.subcomponent));
                
                resultList = _resultListDI.SelectResult("mahadbt.horticulturedata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> GetIrrigationDashboardData(MahaDBTAPIModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));
                if (!string.IsNullOrEmpty(obj.year))
                    param.Add(_baseRepository.PrepareCommand("@year_lst", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                if (!string.IsNullOrEmpty(obj.division))
                    param.Add(_baseRepository.PrepareCommand("@division_list_param", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.division));
                if (!string.IsNullOrEmpty(obj.district))
                    param.Add(_baseRepository.PrepareCommand("@district_list_param", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.district));
                if (!string.IsNullOrEmpty(obj.taluka))
                    param.Add(_baseRepository.PrepareCommand("@taluk_list_param", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.taluka));
                if (!string.IsNullOrEmpty(obj.scheme))
                    param.Add(_baseRepository.PrepareCommand("@scheme_lst", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.scheme));
                if (!string.IsNullOrEmpty(obj.component))
                    param.Add(_baseRepository.PrepareCommand("@component_lst", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.component));
                if (!string.IsNullOrEmpty(obj.subcomponent))
                    param.Add(_baseRepository.PrepareCommand("@sub_component_lst", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.subcomponent));

                resultList = _resultListDI.SelectResult("mahadbt.dripirrigationdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> GetFarmMechanizationDashboardData(MahaDBTAPIModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));
                if (!string.IsNullOrEmpty(obj.year))
                    param.Add(_baseRepository.PrepareCommand("@year_lst", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                if (!string.IsNullOrEmpty(obj.division))
                    param.Add(_baseRepository.PrepareCommand("@division_list_param", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.division));
                if (!string.IsNullOrEmpty(obj.district))
                    param.Add(_baseRepository.PrepareCommand("@district_list_param", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.district));
                if (!string.IsNullOrEmpty(obj.taluka))
                    param.Add(_baseRepository.PrepareCommand("@taluk_list_param", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.taluka));
                if (!string.IsNullOrEmpty(obj.scheme))
                    param.Add(_baseRepository.PrepareCommand("@scheme_lst", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.scheme));
                if (!string.IsNullOrEmpty(obj.component))
                    param.Add(_baseRepository.PrepareCommand("@component_lst", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.component));
                if (!string.IsNullOrEmpty(obj.subcomponent))
                    param.Add(_baseRepository.PrepareCommand("@sub_component_lst", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.subcomponent));

                resultList = _resultListDI.SelectResult("mahadbt.farmmechanizationdata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }
    }
}
