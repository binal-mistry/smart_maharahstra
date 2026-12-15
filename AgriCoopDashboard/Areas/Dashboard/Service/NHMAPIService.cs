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
    public class NHMAPIService : INHMAPI
    {
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;
        public NHMAPIService(IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList)
        {
            _baseRepository = baseRepository.ElementAt(0);
            _resultListDI = resultList.ElementAt(0);
        }

        public Result<string> GetNHMDashboardData(NHMModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.Input, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));
            if (obj.scheme != null)
                param.Add(_baseRepository.PrepareCommand("@scheme_param", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.scheme));
            if (obj.component != null)
                param.Add(_baseRepository.PrepareCommand("@component_param", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.component));
            if (obj.subcomponent != null)
                param.Add(_baseRepository.PrepareCommand("@sub_component_param", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.subcomponent));
            if (obj.type != null)
                param.Add(_baseRepository.PrepareCommand("@type_param", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.type));
            if (obj.caste != null)
                param.Add(_baseRepository.PrepareCommand("@caste_param", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.caste));

            var resultList = ResultList.SelectResult("nhm.getnhmdashboarddata", param);
            return resultList;
        }

        public Result<string> GetNHMFilterData(NHMModel obj)
        {
            throw new NotImplementedException();
        }
    }
}
