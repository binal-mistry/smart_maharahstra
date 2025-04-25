using AgriCoopDashboard.Areas.Dashboard.Interface;
using AgriCoopDashboard.Areas.Dashboard.Model;
using AgriCoopDashboard.Areas.Shared.Models;
using AgriCoopDashboard.Areas.Shared.Services;
using Npgsql;
using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace AgriCoopDashboard.Areas.Dashboard.Service
{
    public class TallyDashboardAPIService : ITallyDashboardAPI
    {
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;
        public TallyDashboardAPIService(IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList)
        {
            _baseRepository = baseRepository.ElementAt(0);
            _resultListDI = resultList.ElementAt(0);
        }
        public Result<string> GetTallyDashboardData(TallyDashboardData obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.Input, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));
            if (obj.accountcenterid != null)
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.accountcenterid));
            if (obj.component != null)
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.component));
            if (obj.fromdate != null)
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.fromdate));
            if (obj.todate != null)
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.todate));
            var resultList = ResultList.SelectResult("masterms.fntallydashboarddetails", param);
            return resultList;
        }
    }
}
