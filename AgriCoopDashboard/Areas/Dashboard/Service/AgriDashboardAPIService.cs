using AgriCoopDashboard.Areas.Dashboard.Interface;
using AgriCoopDashboard.Areas.Dashboard.Model;
using AgriCoopDashboard.Areas.Shared.Services;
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

namespace AgriCoopDashboard.Areas.Dashboard.Service
{
    public class AgriDashboardAPIService : IAgriDashboardAPI
    {
        public HttpClient _httpClient;
        public readonly IHttpClientFactory _httpClientFactory;
        ICustomLogger _customLogger;
        string page = "CBOFPPAPIList";
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;
        private string token = string.Empty;
        private string refresh_token = string.Empty;

        public AgriDashboardAPIService(ICustomLogger customLogger, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList, IHttpClientFactory factory)
        {
            _customLogger = customLogger;
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
            _httpClientFactory = factory;
        }
        public Result<string> GetSeasonData(AgriDashboardAPIModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));

            var resultList = _resultListDI.SelectResult("pmfby.fngetdashboarddata", param);
            return resultList;
        }

        public Result<string> GetYearData(AgriDashboardAPIModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));

            var resultList = _resultListDI.SelectResult("pmfby.fngetdashboarddata", param);
            return resultList;
        }
        public Result<string> GetDashboardData(AgriDashboardAPIModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));
            if (obj.year != null)
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
            if (obj.season != null)
                param.Add(_baseRepository.PrepareCommand("@p_season", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.season));

            var resultList = _resultListDI.SelectResult("pmfby.fngetdashboarddata", param);
            return resultList;
        }
        public Result<string> GetApplicationDashboardData(AgriDashboardAPIModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));            
            if (obj.district != null)
                param.Add(_baseRepository.PrepareCommand("@p_season", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.district));

            var resultList = _resultListDI.SelectResult("pmfby.fngetapplicationdashboarddata", param);
            return resultList;
        }
    }
}
