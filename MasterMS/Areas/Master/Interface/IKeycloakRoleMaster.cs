using MasterMS.Areas.Master.Models;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Interface
{
    public interface IKeycloakRoleMaster
    {
        Result<string> FetchKeycloakRoleMasterData(KeycloakRoleModel obj);
        Result<string> FetchKeycloakParentRoleMasterData(KeycloakRoleModel obj);
        Result<string> FetchKeycloakChildRoleData(KeycloakRoleModel obj);
        Result<string> FetchKeycloakParentRoleData(KeycloakRoleModel obj);
        Result<DataTable> AddKeycloakRoleMasterData(KeycloakRoleModel obj);
        Result<DataTable> UpdateKeycloakRoleMasterData(KeycloakRoleModel obj);
        Result<DataTable> DeleteKeycloakRoleMasterData(KeycloakRoleModel obj);
    }
}
