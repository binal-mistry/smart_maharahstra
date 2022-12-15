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
    public class UserEntityMasterService : IUserEntityMaster
    {
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;

        public UserEntityMasterService(IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList)
        {
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
        }

        public Result<string> FetchUserMasterData(UserEntityModel obj)
        {
            try
            {
                var param = new List<NpgsqlParameter>();

                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                param.Add(_baseRepository.PrepareCommand("@p_user_entity_master_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                param.Add(_baseRepository.PrepareCommand("@p_user_entity_id", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.user_entity_id));
                param.Add(_baseRepository.PrepareCommand("@p_role_id", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.role_id));
                param.Add(_baseRepository.PrepareCommand("@p_email", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.email));
                param.Add(_baseRepository.PrepareCommand("@p_email_constraint", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.email_constraint));
                param.Add(_baseRepository.PrepareCommand("@p_email_verified", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.email_verified));
                param.Add(_baseRepository.PrepareCommand("@p_enabled", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.enabled));
                param.Add(_baseRepository.PrepareCommand("@p_federation_link", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.federation_link));
                param.Add(_baseRepository.PrepareCommand("@p_first_name", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.first_name));
                param.Add(_baseRepository.PrepareCommand("@p_last_name", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.last_name));
                param.Add(_baseRepository.PrepareCommand("@p_realm_id", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.realm_id));
                param.Add(_baseRepository.PrepareCommand("@p_username", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.username));
                param.Add(_baseRepository.PrepareCommand("@p_isclientadmin", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isclientadmin));
                param.Add(_baseRepository.PrepareCommand("@p_clientid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.clientid));

                var resultList = _resultListDI.SelectResult("usermanagement.usermastercrud_v1", param);
                return resultList;
            }
            catch (Exception ex)
            {

            }
            return null;

        }

        public Result<DataTable> AddUserMasterData(UserEntityModel obj)
        {

            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_user_entity_master_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_user_entity_id", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.user_entity_id));
            param.Add(_baseRepository.PrepareCommand("@p_role_id", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.role_id));
            param.Add(_baseRepository.PrepareCommand("@p_email", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.email));
            param.Add(_baseRepository.PrepareCommand("@p_email_constraint", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.email_constraint));
            param.Add(_baseRepository.PrepareCommand("@p_email_verified", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.email_verified));
            param.Add(_baseRepository.PrepareCommand("@p_enabled", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.enabled));
            param.Add(_baseRepository.PrepareCommand("@p_federation_link", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.federation_link));
            param.Add(_baseRepository.PrepareCommand("@p_first_name", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.first_name));
            param.Add(_baseRepository.PrepareCommand("@p_last_name", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.last_name));
            param.Add(_baseRepository.PrepareCommand("@p_realm_id", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.realm_id));
            param.Add(_baseRepository.PrepareCommand("@p_username", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.username));
            param.Add(_baseRepository.PrepareCommand("@p_isclientadmin", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isclientadmin));
            param.Add(_baseRepository.PrepareCommand("@p_clientid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.clientid));

            var resultList = _resultListDI.InsertUpdateResult("usermanagement.usermastercrud_v1", param);
            return resultList;

        }

        public Result<DataTable> UpdateUserMasterData(UserEntityModel obj)
        {

            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_user_entity_master_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.user_entity_Master_id));
            param.Add(_baseRepository.PrepareCommand("@p_user_entity_id", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.user_entity_id));
            param.Add(_baseRepository.PrepareCommand("@p_role_id", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.role_id));
            param.Add(_baseRepository.PrepareCommand("@p_email", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.email));
            param.Add(_baseRepository.PrepareCommand("@p_email_constraint", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.email_constraint));
            param.Add(_baseRepository.PrepareCommand("@p_email_verified", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.email_verified));
            param.Add(_baseRepository.PrepareCommand("@p_enabled", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.enabled));
            param.Add(_baseRepository.PrepareCommand("@p_federation_link", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.federation_link));
            param.Add(_baseRepository.PrepareCommand("@p_first_name", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.first_name));
            param.Add(_baseRepository.PrepareCommand("@p_last_name", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.last_name));
            param.Add(_baseRepository.PrepareCommand("@p_realm_id", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.realm_id));
            param.Add(_baseRepository.PrepareCommand("@p_username", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.username));
            param.Add(_baseRepository.PrepareCommand("@p_isclientadmin", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isclientadmin));
            param.Add(_baseRepository.PrepareCommand("@p_clientid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.clientid));

            var resultList = _resultListDI.InsertUpdateResult("usermanagement.usermastercrud_v1", param);
            return resultList;

        }

        public Result<DataTable> DeleteUserMasterData(UserEntityModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_user_entity_master_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.user_entity_Master_id));
            param.Add(_baseRepository.PrepareCommand("@p_user_entity_id", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.user_entity_id));
            param.Add(_baseRepository.PrepareCommand("@p_role_id", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.role_id));
            param.Add(_baseRepository.PrepareCommand("@p_email", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.email));
            param.Add(_baseRepository.PrepareCommand("@p_email_constraint", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.email_constraint));
            param.Add(_baseRepository.PrepareCommand("@p_email_verified", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.email_verified));
            param.Add(_baseRepository.PrepareCommand("@p_enabled", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.enabled));
            param.Add(_baseRepository.PrepareCommand("@p_federation_link", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.federation_link));
            param.Add(_baseRepository.PrepareCommand("@p_first_name", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.first_name));
            param.Add(_baseRepository.PrepareCommand("@p_last_name", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.last_name));
            param.Add(_baseRepository.PrepareCommand("@p_realm_id", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.realm_id));
            param.Add(_baseRepository.PrepareCommand("@p_username", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.username));
            param.Add(_baseRepository.PrepareCommand("@p_isclientadmin", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isclientadmin));
            param.Add(_baseRepository.PrepareCommand("@p_clientid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.clientid));

            var resultList = _resultListDI.InsertUpdateResult("usermanagement.usermastercrud_v1", param);
            return resultList;
        }
    }
}
