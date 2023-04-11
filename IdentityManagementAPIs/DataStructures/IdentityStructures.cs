using IdentityManagementAPIs.Model.KeyCloak;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace IdentityManagementAPIs.DataStructures
{
    public class AppSettings
    {
        public const string Setting = "AppSettings";

        public string Realm { get; set; }
        public string ClientID { get; set; }
        public string ClientSecret { get; set; }
        public string KeyCloakURL { get; set; }
        public string MasterMSUrl { get; set; }
        public string LoggingAPIURL { get; set; }
        public string LoginURL { get; set; }
    }

    public class KeyCloakClientInfo
    {
        [JsonProperty("realm_id")]
        public string Realm_ID { get; set; }
        [JsonProperty("client_id")]
        public string Client_ID { get; set; }
        [JsonProperty("client_secret")]
        public string Client_Secret { get; set; }
    }

    public class KeyCloakClientDetails : KeyCloakClientInfo
    {
        [JsonProperty("id")]
        public string ID { get; set; }
    }

    public class UserClientInfo : KeyCloakClientInfo
    {
        public string UserID { get; set; }
        public string Username { get; set; }
        public string Realm_Name { get; set; }
    }

    public class UserRealm
    {
        public string Username { get; set; }
        public string Realm_ID { get; set; }
        public string Realm_Name { get; set; }
        public string email { get; set; }
    }

    public class TokenModel : KeyCloakClientInfo
    {
        public string Refresh_Token { get; set; }
        public string Access_Token { get; set; }
    }

    public class UserLoginDetails : KeyCloakClientInfo
    {
        [JsonProperty("grant_type")]
        public string Grant_Type { get; set; }
        [JsonProperty("username")]
        public string Username { get; set; }
        [JsonProperty("password")]
        public string Password { get; set; }
    }

    public class LoginDetails
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public bool checkCurrentActiveSessions { get; set; } = false;
    }

    public class APIResponse
    {
        public HttpStatusCode StatusCode { get; set; }
        public string Message { get; set; }
        public APIResponse()
        {
            StatusCode = HttpStatusCode.OK;
        }
    }

    public class TokenResponse : APIResponse
    {
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
        public int AccessTokenExpiryTime { get; set; }
        public int RefreshTokenExpiryTime { get; set; }
        public string SessionState { get; set; }
        public LoginAttempt userloginattempt { get; set; }
    }

    internal enum Responses
    {
        FailOnError = 0,
        Success = 1,
        AlreadyExists = 2,
        NotFound = 3
    }

    [Flags]
    internal enum MenuPermissions
    {
        View = 1,
        Add = 2,
        Edit = 4,
        Delete = 8
    }

    public class RoleMenuFetchModel
    {
        public string UserID { get; set; }
        public string ClientID { get; set; }
    }

    public class UserDetails
    {
        public string ID { get; set; }
        public string UserName { get; set; }
        public string EmailID { get; set; }
        public string MobileNo { get; set; }
        public string FirstName { get; set; }
        public string last_name { get; set; }
    }

    public class ResetCredentials
    {
        public string UserName { get; set; }
        public string RealmName { get; set; }
    }

    public class RoleDetails
    {
        public int srno { get; set; }
        public string RoleID { get; set; }
        public string RoleName { get; set; }
        public string Description { get; set; }
        public string ClientName { get; set; }
        public bool ClientRole { get; set; }
        public List<string> UsersAssignedtoRole { get; set; }
    }

    public class ClientDetails
    {
        public string ID { get; set; }
        public string ClientID { get; set; }
        public string ClientSecret { get; set; }
    }
}
