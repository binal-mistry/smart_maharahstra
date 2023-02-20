using Microsoft.AspNetCore.Mvc;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using UserManagementMS.Areas.AuditTrail.Model;
using UserManagementMS.Areas.ClientConfiguration.Model;
using UserManagementMS.Areas.Login.Models;
using UserManagementMS.Areas.Master.Models;

namespace UserManagementMS.Areas.ClientConfiguration.Interface
{
    public interface IClientConfigurationService
    {
        public Result<string> FetchUsernameAndRealmFromEmail(string userName);
        public Result<string> FetchRealmFromUsername(string userName);
        public Task<Result<KeyCloakLoginResponseModel>> GenerateKeyCloakWebToken(string userName, string password, string realmid);
        public Task<Result<string>> SaveClient(string realmName, string displayName, string authToken);
        public Task<Result<string>> SaveClientModules(ClientList lstClientModel, string authToken);

        public Task<Result<string>> GetRoleModules(string authToken, string ClientId);
        public Task<Result<string>> GetRealmSecurityParam(string authToken, string realm_id);

        public Task<Result<string>> GetRoleMenuModules(string authToken, string clientid);

        public Task<Result<string>> SaveRoleMenu(List<Userroleassignment> rolelist, string authToken);

        //public Task<Result<string>> SaveUserData(UserModel lstClientModel, string authToken, string tokenParameters);
        //public Task<Result<string>> UpdateUserData(UserModel lstClientModel, string authToken, string tokenParameters);
        public Task<Result<string>> UpdateUserPassword(UserModel lstClientModel, string authToken, string tokenParameters);
        public Task<Result<string>> DeleteUserData(string authToken, string userid, string tokenParameters);
        public Task<Result<string>> GetUserData(string authToken, string tokenParameters, string userName);
        public Task<Result<string>> UpdateClientSecurityMappingData(ClientSecurityMapping clientSecurityMappingModel, string authToken);
        public Task<Result<string>> GetRoleData(string authToken, string clientid);
        public Task<Result<string>> GetUserRole(string authToken, string systemid);

        //Client START
        public Task<Result<string>> SaveClientSystems(ClientSystem ClientSystem, string authToken);
        public Task<Result<string>> UpdateClientSystems(ClientSystem ClientSystem, string authToken);

        public Task<string> CreateNewToken();

        ////Client END

        public Task<HttpResponseMessage> SaveRole(RoleMasterModel roleMasterModel, string authToken, string realmName = "");

        public Task<HttpResponseMessage> UpdateRole(RoleMasterModel roleMasterModel, string authToken);

        public Task<HttpResponseMessage> DeleteRole(string roleName, string clientname, string roleId, string authToken);



        public Task<Result<string>> GetFetchClientRoleData(string authToken, string clientid, string realmid);
        public Task<Result<string>> GetEditRoleData(string authToken, string clientid, string roleid);
        public Task<Result<string>> UpdateRoleMenu(List<UserroleassignmentUpdate> rolelist, string authToken);
        public Task<Result<string>> DeleteRoleData(List<Userroleassignment> DeleteRoleList, string authToken);
        public Task<Result<string>> DeleteClientRoleMenu(List<deleteModules> clientrolelist, string authToken);

        public Task<Result<string>> SaveRoleClientMenu(List<createmodulemaster> clientrolelist, string authToken);
        public Task<Result<string>> SaveRoleClientChildMenu(List<createmodulemaster> clientrolelist, string authToken);
        public Task<Result<string>> UpdateRoleClientMenu(List<savemodulemaster> clientrolelist, string authToken);

        public string CreateRole(RoleModel roleModel, string authToken, string refreshTokens);

        public string UpdateRole(RoleModel roleModel, string currentRoleName, string authToken, string refreshTokens);

        public string GetAllMenuMaster(string ClientID, string RealmID, string authToken);

        public string FetchClientMenus(string authToken);

        public string FetchRoleMenuMappingsofClient(string ClientID, string RoleID, string authToken);

        public string CreateUser(UserModel userModel, string authToken, string refreshTokens);

        public Task<Result<string>> GetActiveUsersCount(string authToken);
    }
}
