using MasterMS.Areas.Master.Interfaces;
using MasterMS.Areas.Master.Models;
using MasterMS.Areas.Shared.Services;
using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Database.Domain.Common;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace MasterMS.Areas.Master.Services
{
    public class DepartmentMasterService : IDepartmentMaster
    {
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;

        public DepartmentMasterService(IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList)
        {
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
        }

        public Result<string> FetchDepartmentMasterData(DepartmentMasterModel obj)
        {

            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@dept1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "dept1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_clientid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(obj.clientId)));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(obj.userId)));


            var resultList = _resultListDI.SelectResult("master.fndepartmentmastercrud", param);
            return resultList;

        }

        public Result<DataTable> AddDepartmentMasterData(DepartmentMasterModel obj)
        {

            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@dept1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "dept1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            if (obj.orgid != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.orgid));
            }
            param.Add(_baseRepository.PrepareCommand("@p_departmentname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.departmentname.Trim()));
            if (obj.departmentremarks != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.departmentremarks));
            }
            if (obj.costcentercode != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_costcentercode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.costcentercode.Trim()));
            }
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(obj.userId)));
            param.Add(_baseRepository.PrepareCommand("@p_clientid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(obj.clientId)));

            var resultList = _resultListDI.InsertUpdateResult("master.fndepartmentmastercrud", param);
            return resultList;

        }

        public Result<DataTable> UpdateDepartmentMasterData(DepartmentMasterModel obj)
        {

            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@dept1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "dept1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_departmentid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.departmentid));
            if (obj.orgid != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.orgid));
            }
            param.Add(_baseRepository.PrepareCommand("@p_departmentname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.departmentname.Trim()));
            if (obj.departmentremarks != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.departmentremarks));
            }
            if (obj.costcentercode != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_costcentercode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.costcentercode.Trim()));
            }
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(obj.userId)));
            param.Add(_baseRepository.PrepareCommand("@p_clientid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(obj.clientId)));

            var resultList = _resultListDI.InsertUpdateResult("master.fndepartmentmastercrud", param);
            return resultList;

        }

        public Result<DataTable> DeleteDepartmentMasterData(DepartmentMasterModel obj)
        {
            throw new NotImplementedException();
        }
    }
}
