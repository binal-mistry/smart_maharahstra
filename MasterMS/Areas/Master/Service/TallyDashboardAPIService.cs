using MasterMS.Areas.Master.Interface;
using MasterMS.Areas.Master.Models;
using MasterMS.Areas.Shared.Models;
using MasterMS.Areas.Shared.Services;
using Npgsql;
using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Service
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

        public Result<string> GetAccountCenterList()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            var resultList = _resultListDI.SelectResult("UserManagement.fngetaccountcenterlist", param);
            return resultList;
        }

        public Result<string> GetTallyComponent()
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.Input, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            var resultList = ResultList.SelectResult("masterms.fntallydashboarddetails", param);
            return resultList;
        }

        public Result<string> GetTallyDashboardData(TallyDashboardModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.Input, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));
            if (obj.piu != null)
                param.Add(_baseRepository.PrepareCommand("@p_piu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.piu));
            if (obj.riu != null)
                param.Add(_baseRepository.PrepareCommand("@p_riu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riu));
            if (obj.diu != null)
                param.Add(_baseRepository.PrepareCommand("@p_diu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.diu));
            if (obj.accountcenterid != null)
                param.Add(_baseRepository.PrepareCommand("@p_accid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.accountcenterid));
            if (obj.component != null)
                param.Add(_baseRepository.PrepareCommand("@p_component", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.component));
            if(obj.subcomponentid != null) 
                param.Add(_baseRepository.PrepareCommand("@p_subcomponentid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.subcomponentid));
            if (obj.fromdate != null)
                param.Add(_baseRepository.PrepareCommand("@p_fromdate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.fromdate));
            if (obj.todate != null)
                param.Add(_baseRepository.PrepareCommand("@p_todate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.todate));
            var resultList = ResultList.SelectResult("masterms.fntallydashboarddetails", param);
            return resultList;
        }
    }
}
