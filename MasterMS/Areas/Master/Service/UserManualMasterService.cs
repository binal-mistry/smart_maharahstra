using MasterMS.Areas.Master.Interface;
using MasterMS.Areas.Master.Models;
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
    public class UserManualMasterService : IUserManualMaster
    {
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;
        public UserManualMasterService(IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList)
        {
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
        }

        public Result<string> GetModuleWiseUserManualDocument(UserManualModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_lang", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.lang));
            param.Add(_baseRepository.PrepareCommand("@p_module", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.module));

            var resultList = _resultListDI.SelectResult("usermanagement.fngetusermanualdocument", param);
            return resultList;
        }

        public Result<string> sendChatMessage(UserManualModel obj)
        {
            throw new NotImplementedException();
        }
    }
}
