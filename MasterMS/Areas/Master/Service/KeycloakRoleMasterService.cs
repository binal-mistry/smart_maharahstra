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
    public class KeycloakRoleMasterService : IKeycloakRoleMaster
    {
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;

        public KeycloakRoleMasterService(IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList)
        {
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
        }

        public Result<string> FetchKeycloakRoleMasterData(KeycloakRoleModel obj)
        {

            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_keycloak_role_master_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_keycloak_role_id", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.keycloak_role_id));
            param.Add(_baseRepository.PrepareCommand("@p_client_realm_constraint", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.client_realm_constraint));
            param.Add(_baseRepository.PrepareCommand("@p_client_role", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.client_role));
            param.Add(_baseRepository.PrepareCommand("@p_description", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.description));
            param.Add(_baseRepository.PrepareCommand("@p_name", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.name));
            param.Add(_baseRepository.PrepareCommand("@p_realm_id", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.realm_id));
            param.Add(_baseRepository.PrepareCommand("@p_client", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.client));
            param.Add(_baseRepository.PrepareCommand("@p_realm", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.realm));
            param.Add(_baseRepository.PrepareCommand("@p_isparent", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isparent));
            if (obj.parent_role_id != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_parent_role_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.parent_role_id));
            }
            else
            {
                param.Add(_baseRepository.PrepareCommand("@p_parent_role_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, DBNull.Value));
            }



            var resultList = _resultListDI.SelectResult("usermanagement.keycloakrolemastercrud", param);
            return resultList;

        }

        public Result<string> FetchKeycloakParentRoleMasterData(KeycloakRoleModel obj)
        {

            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
            param.Add(_baseRepository.PrepareCommand("@p_keycloak_role_master_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_keycloak_role_id", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.keycloak_role_id));
            param.Add(_baseRepository.PrepareCommand("@p_client_realm_constraint", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.client_realm_constraint));
            param.Add(_baseRepository.PrepareCommand("@p_client_role", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.client_role));
            param.Add(_baseRepository.PrepareCommand("@p_description", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.description));
            param.Add(_baseRepository.PrepareCommand("@p_name", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.name));
            param.Add(_baseRepository.PrepareCommand("@p_realm_id", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.realm_id));
            param.Add(_baseRepository.PrepareCommand("@p_client", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.client));
            param.Add(_baseRepository.PrepareCommand("@p_realm", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.realm));
            param.Add(_baseRepository.PrepareCommand("@p_isparent", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isparent));
            if (obj.parent_role_id != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_parent_role_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.parent_role_id));
            }
            else
            {
                param.Add(_baseRepository.PrepareCommand("@p_parent_role_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, DBNull.Value));
            }



            var resultList = _resultListDI.SelectResult("usermanagement.keycloakrolemastercrud", param);
            return resultList;

        }

        public Result<string> FetchKeycloakChildRoleData(KeycloakRoleModel obj)
        {

            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 5));
            param.Add(_baseRepository.PrepareCommand("@p_keycloak_role_master_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.keycloak_role_master_id));
            param.Add(_baseRepository.PrepareCommand("@p_keycloak_role_id", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.keycloak_role_id));
            param.Add(_baseRepository.PrepareCommand("@p_client_realm_constraint", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.client_realm_constraint));
            param.Add(_baseRepository.PrepareCommand("@p_client_role", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.client_role));
            param.Add(_baseRepository.PrepareCommand("@p_description", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.description));
            param.Add(_baseRepository.PrepareCommand("@p_name", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.name));
            param.Add(_baseRepository.PrepareCommand("@p_realm_id", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.realm_id));
            param.Add(_baseRepository.PrepareCommand("@p_client", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.client));
            param.Add(_baseRepository.PrepareCommand("@p_realm", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.realm));
            param.Add(_baseRepository.PrepareCommand("@p_isparent", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isparent));
            if (obj.parent_role_id != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_parent_role_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.parent_role_id));
            }
            else
            {
                param.Add(_baseRepository.PrepareCommand("@p_parent_role_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, DBNull.Value));
            }



            var resultList = _resultListDI.SelectResult("usermanagement.keycloakrolemastercrud", param);
            return resultList;

        }

        public Result<string> FetchKeycloakParentRoleData(KeycloakRoleModel obj)
        {

            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 6));
            param.Add(_baseRepository.PrepareCommand("@p_keycloak_role_master_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.keycloak_role_master_id));
            param.Add(_baseRepository.PrepareCommand("@p_keycloak_role_id", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.keycloak_role_id));
            param.Add(_baseRepository.PrepareCommand("@p_client_realm_constraint", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.client_realm_constraint));
            param.Add(_baseRepository.PrepareCommand("@p_client_role", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.client_role));
            param.Add(_baseRepository.PrepareCommand("@p_description", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.description));
            param.Add(_baseRepository.PrepareCommand("@p_name", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.name));
            param.Add(_baseRepository.PrepareCommand("@p_realm_id", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.realm_id));
            param.Add(_baseRepository.PrepareCommand("@p_client", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.client));
            param.Add(_baseRepository.PrepareCommand("@p_realm", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.realm));
            param.Add(_baseRepository.PrepareCommand("@p_isparent", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isparent));
            if (obj.parent_role_id != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_parent_role_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.parent_role_id));
            }
            else
            {
                param.Add(_baseRepository.PrepareCommand("@p_parent_role_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, DBNull.Value));
            }



            var resultList = _resultListDI.SelectResult("usermanagement.keycloakrolemastercrud", param);
            return resultList;

        }

        public Result<DataTable> AddKeycloakRoleMasterData(KeycloakRoleModel obj)
        {

            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_keycloak_role_master_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_keycloak_role_id", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.keycloak_role_id));
            param.Add(_baseRepository.PrepareCommand("@p_client_realm_constraint", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.client_realm_constraint));
            param.Add(_baseRepository.PrepareCommand("@p_client_role", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.client_role));
            param.Add(_baseRepository.PrepareCommand("@p_description", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.description));
            param.Add(_baseRepository.PrepareCommand("@p_name", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.name));
            param.Add(_baseRepository.PrepareCommand("@p_realm_id", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.realm_id));
            param.Add(_baseRepository.PrepareCommand("@p_client", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.client));
            param.Add(_baseRepository.PrepareCommand("@p_realm", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.realm));
            param.Add(_baseRepository.PrepareCommand("@p_isparent", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isparent));
            if (obj.parent_role_id != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_parent_role_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.parent_role_id));
            }
            else
            {
                param.Add(_baseRepository.PrepareCommand("@p_parent_role_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, DBNull.Value));
            }

            var resultList = _resultListDI.InsertUpdateResult("usermanagement.keycloakrolemastercrud", param);
            return resultList;

        }

        public Result<DataTable> UpdateKeycloakRoleMasterData(KeycloakRoleModel obj)
        {

            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_keycloak_role_master_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.keycloak_role_master_id));
            param.Add(_baseRepository.PrepareCommand("@p_keycloak_role_id", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.keycloak_role_id));
            param.Add(_baseRepository.PrepareCommand("@p_client_realm_constraint", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.client_realm_constraint));
            param.Add(_baseRepository.PrepareCommand("@p_client_role", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.client_role));
            param.Add(_baseRepository.PrepareCommand("@p_description", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.description));
            param.Add(_baseRepository.PrepareCommand("@p_name", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.name));
            param.Add(_baseRepository.PrepareCommand("@p_realm_id", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.realm_id));
            param.Add(_baseRepository.PrepareCommand("@p_client", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.client));
            param.Add(_baseRepository.PrepareCommand("@p_realm", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.realm));
            param.Add(_baseRepository.PrepareCommand("@p_isparent", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isparent));
            if (obj.parent_role_id != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_parent_role_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.parent_role_id));
            }
            else
            {
                param.Add(_baseRepository.PrepareCommand("@p_parent_role_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, DBNull.Value));
            }

            var resultList = _resultListDI.InsertUpdateResult("usermanagement.keycloakrolemastercrud", param);
            return resultList;

        }

        public Result<DataTable> DeleteKeycloakRoleMasterData(KeycloakRoleModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_keycloak_role_master_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.keycloak_role_master_id));
            param.Add(_baseRepository.PrepareCommand("@p_keycloak_role_id", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.keycloak_role_id));
            param.Add(_baseRepository.PrepareCommand("@p_client_realm_constraint", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.client_realm_constraint));
            param.Add(_baseRepository.PrepareCommand("@p_client_role", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.client_role));
            param.Add(_baseRepository.PrepareCommand("@p_description", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.description));
            param.Add(_baseRepository.PrepareCommand("@p_name", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.name));
            param.Add(_baseRepository.PrepareCommand("@p_realm_id", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.realm_id));
            param.Add(_baseRepository.PrepareCommand("@p_client", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.client));
            param.Add(_baseRepository.PrepareCommand("@p_realm", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.realm));
            param.Add(_baseRepository.PrepareCommand("@p_isparent", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isparent));
            param.Add(_baseRepository.PrepareCommand("@p_parent_role_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.parent_role_id));

            var resultList = _resultListDI.InsertUpdateResult("usermanagement.keycloakrolemastercrud", param);
            return resultList;
        }
    }

}
