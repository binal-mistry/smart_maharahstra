using AgriDataConnectModuleAPI.Interface;
using MasterMS.Areas.Shared.Services;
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

namespace AgriDataConnectModuleAPI.Service
{
    public class AgriDataConnectModuleService : IAgriDataConnectModule
    {
        string page = "Agri Data Connect Module Services";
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
        public AgriDataConnectModuleService(ICustomLogger customLogger, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList, IOptions<EmailSettings> emailsettings, IHostingEnvironment environment, IOptions<SMSSettings> smsSettings)
        {
            _customLogger = customLogger;
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
            Constant.EmailSettings = emailsettings.Value;
            _hostingEnvironment = environment;
            Constant.smsSettings = smsSettings.Value;
        }

        public Result<string> GetInputtypeDetails(SchemeDesignModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));

                resultList = _resultListDI.SelectResult("agridata.fnschemedesignmastercrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetSchemeDesignmasterDetails(SchemeDesignModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

                resultList = _resultListDI.SelectResult("agridata.fnschemedesignmastercrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> AddUpdateSchemeDesign(SchemeDesignModel obj)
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
                param.Add(_baseRepository.PrepareCommand("@p_schemename", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.schemename));
                param.Add(_baseRepository.PrepareCommand("@p_schemedate", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, Convert.ToDateTime(obj.schemedate)));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
                param.Add(_baseRepository.PrepareCommand("@p_schemeatemplate", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, JsonConvert.SerializeObject(obj.schemeatemplate)));
                param.Add(_baseRepository.PrepareCommand("@p_schemebtemplate", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, JsonConvert.SerializeObject(obj.schemebtemplate)));
                param.Add(_baseRepository.PrepareCommand("@p_schemectemplate", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, JsonConvert.SerializeObject(obj.schemectemplate)));
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));


                resultList = _resultListDI.InsertUpdateResult("agridata.fnschemedesignmastercrud", param);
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
