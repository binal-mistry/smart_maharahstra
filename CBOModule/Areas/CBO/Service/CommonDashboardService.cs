using CBOModule.Areas.CBO.Interface;
using CBOModule.Areas.CBO.Models;
using MasterMS.Areas.Shared.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Caching.Memory;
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

namespace CBOModule.Areas.CBO.Service
{
    public class CommonDashboardService : ICommonDashboardAPI
    {
        public HttpClient _httpClient;
        public readonly IHttpClientFactory _httpClientFactory;
        ICustomLogger _customLogger;
        string page = "CommonDashboardService";
        private readonly string _baseUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl;
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;
        private string token = string.Empty;
        private string refresh_token = string.Empty;
        private string user_detail = string.Empty;
        private IHostingEnvironment _hostingEnvironment;
        private readonly IMemoryCache _memoryCache;

        public CommonDashboardService(ICustomLogger customLogger, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList, IHttpClientFactory factory,
             IHostingEnvironment environment, IMemoryCache memoryCache)
        {
            _customLogger = customLogger;
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
            _httpClientFactory = factory;
            _hostingEnvironment = environment;
            _memoryCache = memoryCache;
        }
        public Result<string> GetCommonDashboardData(CommonDashboardModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                if(obj.district > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_diu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.district));
                if(obj.riu > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_riu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riu));
                resultList = _resultListDI.SelectResult("cbo.fngetcommondashboarddata", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> GetAIAISCBODetails(AIAISCBODetailsModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                //param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                if (obj.piu != null && obj.piu > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_piu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.piu));
                if (obj.riu != null && obj.riu > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_riu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riu));
                if (obj.diu != null && obj.diu > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_diu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.diu));
                resultList = _resultListDI.SelectResult("cbo.fngetaiaiscbodetails", param);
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
