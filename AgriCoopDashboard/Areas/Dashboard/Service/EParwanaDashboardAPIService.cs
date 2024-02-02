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
    public class EParwanaDashboardAPIService : IEParwanaDashboardAPI
    {
        public HttpClient _httpClient;
        public readonly IHttpClientFactory _httpClientFactory;
        ICustomLogger _customLogger;
        string page = "IEParwanaAPIListServices";
        private readonly string _baseUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl;
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;
        private string token = string.Empty;
        private string refresh_token = string.Empty;
        private string user_detail = string.Empty;
        private IHostingEnvironment _hostingEnvironment;
        public EParwanaDashboardAPIService(ICustomLogger customLogger, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList, IHttpClientFactory factory,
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

        public Result<string> getEParwanaDashboardData(EParwanaAPIModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                if (!string.IsNullOrEmpty(obj.year))
                    param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                if (!string.IsNullOrEmpty(obj.component))
                    param.Add(_baseRepository.PrepareCommand("@p_component", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.component));
                if (!string.IsNullOrEmpty(obj.areaofbusiness))
                    param.Add(_baseRepository.PrepareCommand("@p_areaofbusiness", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.areaofbusiness));
                if (!string.IsNullOrEmpty(obj.licensetype))
                    param.Add(_baseRepository.PrepareCommand("@p_licensetype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.licensetype));
                if (!string.IsNullOrEmpty(obj.licensecategory))
                    param.Add(_baseRepository.PrepareCommand("@p_licensecategory", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.licensecategory));

                resultList = _resultListDI.SelectResult("eparwana.fneparwanadashboarddata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> getFertilizerDashboardData(EParwanaAPIModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                if (!string.IsNullOrEmpty(obj.year))
                    param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                if (!string.IsNullOrEmpty(obj.component))
                    param.Add(_baseRepository.PrepareCommand("@p_component", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.component));
                if (!string.IsNullOrEmpty(obj.areaofbusiness))
                    param.Add(_baseRepository.PrepareCommand("@p_areaofbusiness", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.areaofbusiness));
                if (!string.IsNullOrEmpty(obj.licensetype))
                    param.Add(_baseRepository.PrepareCommand("@p_licensetype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.licensetype));
                if (!string.IsNullOrEmpty(obj.licensecategory))
                    param.Add(_baseRepository.PrepareCommand("@p_licensecategory", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.licensecategory));

                resultList = _resultListDI.SelectResult("eparwana.fnfertilizerdashboarddata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> getInsecticideDashboardData(EParwanaAPIModel obj)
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
                    param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                if (!string.IsNullOrEmpty(obj.component))
                    param.Add(_baseRepository.PrepareCommand("@p_component", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.component));
                if (!string.IsNullOrEmpty(obj.areaofbusiness))
                    param.Add(_baseRepository.PrepareCommand("@p_areaofbusiness", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.areaofbusiness));
                if (!string.IsNullOrEmpty(obj.licensetype))
                    param.Add(_baseRepository.PrepareCommand("@p_licensetype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.licensetype));
                if (!string.IsNullOrEmpty(obj.licensecategory))
                    param.Add(_baseRepository.PrepareCommand("@p_licensecategory", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.licensecategory));

                resultList = _resultListDI.SelectResult("eparwana.fninsecticidedashboarddata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> getSeedDashboardData(EParwanaAPIModel obj)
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
                    param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                if (!string.IsNullOrEmpty(obj.component))
                    param.Add(_baseRepository.PrepareCommand("@p_component", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.component));
                if (!string.IsNullOrEmpty(obj.areaofbusiness))
                    param.Add(_baseRepository.PrepareCommand("@p_areaofbusiness", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.areaofbusiness));
                if (!string.IsNullOrEmpty(obj.licensetype))
                    param.Add(_baseRepository.PrepareCommand("@p_licensetype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.licensetype));
                if (!string.IsNullOrEmpty(obj.licensecategory))
                    param.Add(_baseRepository.PrepareCommand("@p_licensecategory", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.licensecategory));

                resultList = _resultListDI.SelectResult("eparwana.fnseeddashboarddata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> getAnalyticsDashboardData(EParwanaAPIModel obj)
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
                    param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
                if (!string.IsNullOrEmpty(obj.component))
                    param.Add(_baseRepository.PrepareCommand("@p_component", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.component));
                if (!string.IsNullOrEmpty(obj.areaofbusiness))
                    param.Add(_baseRepository.PrepareCommand("@p_areaofbusiness", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.areaofbusiness));
                if (!string.IsNullOrEmpty(obj.licensetype))
                    param.Add(_baseRepository.PrepareCommand("@p_licensetype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.licensetype));
                if (!string.IsNullOrEmpty(obj.licensecategory))
                    param.Add(_baseRepository.PrepareCommand("@p_licensecategory", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.licensecategory));

                resultList = _resultListDI.SelectResult("eparwana.fnanalyticsdashboarddata", param);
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
