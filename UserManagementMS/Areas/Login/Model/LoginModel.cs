using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace UserManagementMS.Areas.Login.Models
{
    public class LoginModel
    {
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool isRememberMe { get; set; } = false;
        public bool isLocalStorageData { get; set; } = false;
        //public string Token { get; set; }
        public string email { get; set; }
    }

    public class FetchRealmDetails
    {

        public string username { get; set; }
        public string realm_ID { get; set; }
    }

    public class IDMClientDetails
    {

        public string realm_id { get; set; }
        public string client_id { get; set; }
        public string client_secret { get; set; }
        public string grant_type { get; set; }
        public string username { get; set; }
        public string password { get; set; }
        public string access_token { get; set; }
        public string refresh_token { get; set; }

    }

    public class ResetPasswordTokenInfo
    {
        public string accessToken { get; set; }
        public string refreshToken { get; set; }
    }

    public class GenerateTokenModel
    {
        public string UserName { get; set; }
        public string Password { get; set; }
        public string UnitName { get; set; }
        public string realmid { get; set; }
    }
    public class LoginResponse
    {
        public string token { get; set; }
        public string refreshToken { get; set; }
        public string idamUserId { get; set; }
        public string id { get; set; }
        public string firstname { get; set; }
        public string lastname { get; set; }
        public string realmName { get; set; }
        public string userName { get; set; }
        public string userMenu { get; set; }
        public string systemId { get; set; }
        public int clientId { get; set; }
        public string standardDateFormat { get; set; }
        public string loginusername { get; set; }
        public string rsdx { get; set; }
        public string masterrole { get; set; }
        public string rolename { get; set; }
        public string IPAddress { get; set; }
    }
    public class TransactionStatusforalldata
    {
        public bool ReturnStatus { get; set; }
        public string ReturnMessage { get; set; }
        public int ResponseCode { get; set; }
        public object data { get; set; }
    }
    public class LoginResponseView : TransactionStatusforalldata
    {
        public LoginResponse loginResponse { get; set; }
    }
}
