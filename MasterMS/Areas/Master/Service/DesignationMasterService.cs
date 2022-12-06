using MasterMS.Areas.Master.Interface;
using MasterMS.Areas.Shared.Services;
using Npgsql;
using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Database.Domain.Common;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace MasterMS.Areas.Master.Service
{
    public class DesignationMasterService : IDesignationMaster
    {
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;
        public DesignationMasterService(IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList)
        {
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
        }
        public Result<string> FetchDesignationMasterData()
        {

            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));

            var resultList = _resultListDI.SelectResult("usermanagement.designationmastercrud", param);
            return resultList;
        }
    }
}
