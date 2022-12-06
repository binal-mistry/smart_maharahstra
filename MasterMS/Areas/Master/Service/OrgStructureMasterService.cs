using MasterMS.Areas.Master.Interface;
using MasterMS.Areas.Master.Models;
using MasterMS.Areas.Shared.Services;
using Newtonsoft.Json;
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
    public class OrgStructureMasterService : IOrgStructureMaster
    {
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;
        public OrgStructureMasterService(IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList)
        {
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
        }
        public Result<DataTable> FetchKeycloakParentRoleMasterData(List<OrgStructureModel> OrgStructData)
        {
            var jstring = JsonConvert.SerializeObject(OrgStructData);
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@p_action", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.InputOutput, 1));
            param.Add(_baseRepository.PrepareCommand("@p_json", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, jstring));
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));

            var resultList = _resultListDI.InsertUpdateResult("usermanagement.spcrudorganizationstructuremaster", param);
            return resultList;

        }
    }
}
