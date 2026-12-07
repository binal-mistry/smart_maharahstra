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
    public class MaharainAPIService : IMaharainAPI
    {
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;
        public MaharainAPIService(IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList)
        {
            _baseRepository = baseRepository.ElementAt(0);
            _resultListDI = resultList.ElementAt(0);
        }
        public Result<string> GetMaharainData(MaharainModel obj)
        {
            var param = new List<NpgsqlParameter>();
           // param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.Input, "ref1"));
           // param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));
            if (obj.month_year != null)
                param.Add(_baseRepository.PrepareCommand("@month_year_param", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.month_year));
            if (obj.district != null)
                param.Add(_baseRepository.PrepareCommand("@district_param", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.district));
            if (obj.date != null)
                param.Add(_baseRepository.PrepareCommand("@date_param", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.date));
            //if (obj.todate != null)
            //    param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.todate));
            var resultList = ResultList.SelectResult("maharain.getmaharaindashboarddata", param);
            return resultList;
        }
    }
}
