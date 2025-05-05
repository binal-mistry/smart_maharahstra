using MasterMS.Areas.Master.Interface;
using MasterMS.Areas.Master.Models;
using MasterMS.Areas.Shared.Services;
using Npgsql;
using SmartMaharashtra.Business.Common;
using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Service
{
    public class SmartCRMasterService : ISmartCRMaster
    {
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;
        public SmartCRMasterService(IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList)
        {
            _baseRepository = baseRepository.ElementAt(0);
            _resultListDI = resultList.ElementAt(0);
        }       

        public Result<string> GetSmartCRMasterData()
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));

            var resultList = _resultListDI.SelectResult("masterms.fnsmartcrmastercrud", param);
            return resultList;
        }

        public Result<DataTable> AddSmartCRMasterData(SmartCRMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            if (obj.id > 0)
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            if (!string.IsNullOrEmpty(obj.crname))
                param.Add(_baseRepository.PrepareCommand("@p_crname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.crname));
            if (!string.IsNullOrEmpty(obj.crdate))
                param.Add(_baseRepository.PrepareCommand("@p_crdate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.crdate));
            if (!string.IsNullOrEmpty(obj.departmentname))
                param.Add(_baseRepository.PrepareCommand("@p_departmentname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.departmentname));
            if (!string.IsNullOrEmpty(obj.crrequestedmail))
                param.Add(_baseRepository.PrepareCommand("@p_crrequestedmail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.crrequestedmail));
            if (!string.IsNullOrEmpty(obj.crsigneddoc))
                param.Add(_baseRepository.PrepareCommand("@p_crsigneddoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.crsigneddoc));
            if (!string.IsNullOrEmpty(obj.userid))
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            var resultList = _resultListDI.InsertUpdateResult("masterms.fnsmartcrmastercrud", param);
            return resultList;
        }

        public Result<DataTable> DeleteSmartCRMasterData(SmartCRMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnsmartcrmastercrud", param);
            return resultList;
        }
    }
}
