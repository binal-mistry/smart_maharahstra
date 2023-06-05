using IdentityManagementAPIs.DataAccess;
using IdentityManagementAPIs.DataStructures;
using IdentityManagementAPIs.Model.KeyCloak;
using Microsoft.AspNetCore.Authorization;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Web;
using System.Collections.Generic;
using System.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;
using Npgsql;
using System.Data;

namespace IdentityManagementAPIs.Model
{
    public class KeyCloakAPIs
    {
        private string Realm = string.Empty; // ConfigurationManager.AppSettings["Realm"].ToString();
        private string ClientId = string.Empty; // ConfigurationManager.AppSettings["ClientId"].ToString();
        private string ClientSecret = string.Empty; // ConfigurationManager.AppSettings["ClientSecret"].ToString();
        private string KeycloakUrl = string.Empty; // ConfigurationManager.AppSettings["KeycloakUrl"].ToString();
        //private string MasterMSUrl = string.Empty; // ConfigurationManager.AppSettings["KeycloakUrl"].ToString();
        private static string LoggingURL = null;

        //private static HttpClient httpClient = new HttpClient();

        private readonly IConfiguration Configuration;


        public KeyCloakAPIs(IConfiguration configuration)
        {
            Configuration = configuration;

            // Config parameters 
            var AppConfig = new AppSettings();
            Configuration.GetSection(AppSettings.Setting).Bind(AppConfig);

            Realm = AppConfig.Realm;
            ClientId = AppConfig.ClientID;
            ClientSecret = AppConfig.ClientSecret;
            KeycloakUrl = AppConfig.KeyCloakURL;
            //KeycloakUrl = AppConfig.MasterMSUrl;
            LoggingURL = AppConfig.LoggingAPIURL;
        }

        #region UserMaster

        //[Authorize]
        //public List<User> getUserDetails(string id = "")
        //{
        //    List<User> lstusers = new List<User>();
        //    string url = KeycloakUrl + "/admin/realms/" + Realm + "/users";
        //    if (id != null && id != "")
        //    {
        //        url += "/" + id;
        //    }
        //    UriBuilder builder = new UriBuilder(url);
        //    //builder.Query = "username=" + fp.username;

        //    //Create a query
        //    //using (HttpClient client = new HttpClient())
        //    {
        //        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", getAccessTokenAdmin());
        //        HttpResponseMessage response = httpClient.GetAsync(builder.Uri).Result;
        //        if (response.IsSuccessStatusCode)
        //        {
        //            try
        //            {
        //                lstusers = JsonConvert.DeserializeObject<List<User>>(response.Content.ReadAsStringAsync().Result);
        //            }
        //            catch (Exception ex)
        //            {
        //                lstusers = null;
        //            }
        //        }
        //        else
        //        {
        //            lstusers = null;
        //        }
        //    }
        //    return lstusers;
        //}

        [Authorize]
        internal string CreateUserAsync(CreateUser us, string realm_name, string access_token, out HttpStatusCode status_code)
        {
            string result = "";
            List<string> lstMobileNo = new List<string>() { us.MobileNo };
            List<string> lstPhoneNo = new List<string>() { us.PhoneNo };
            List<string> lstDesignation = new List<string>() { us.Designation };
            List<string> lstEmployeeID = new List<string>() { us.EmployeeID };
            us.Enabled = true;
            us.MobileNo = null; us.PhoneNo = null; us.Designation = null; us.EmployeeID = null;

            if (us.Attributes == null)
                us.Attributes = new Dictionary<string, IEnumerable<string>>();

            us.Attributes.Add("MobileNo", lstMobileNo);
            us.Attributes.Add("PhoneNo", lstPhoneNo);
            us.Attributes.Add("Designation", lstDesignation);
            us.Attributes.Add("EmployeeID", lstEmployeeID);

            us.cs = new Credentials[] { new Credentials { Type = "password", Value = us.password, Temporary = "false" } };
            var obj = Newtonsoft.Json.JsonConvert.SerializeObject(us, Newtonsoft.Json.Formatting.None,
                             new JsonSerializerSettings
                             {
                                 NullValueHandling = NullValueHandling.Ignore
                             });
            string url = KeycloakUrl + "/admin/realms/" + realm_name + "/users";
            var content = new StringContent(obj.ToString(), Encoding.UTF8, "application/json");
            using (HttpClient httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", access_token);
                HttpResponseMessage response = httpClient.PostAsync(url, content).Result;
                status_code = response.StatusCode;
                if (response.IsSuccessStatusCode)
                {
                    result = "1";
                }
                else
                {
                    JObject joResponse = JObject.Parse(response.Content.ReadAsStringAsync().Result.ToString());
                    if (joResponse["errorMessage"] != null)
                    {
                        result = joResponse["errorMessage"].ToString();
                    }
                    if (joResponse["error_description"] != null)
                    {
                        result = joResponse["error_description"].ToString();
                    }
                }
            }

            return result;
        }

        [Authorize]
        internal string UpdateUser(User us, string realm_name, string access_token, out HttpStatusCode status_code)
        {
            string result = "";

            if (!string.IsNullOrEmpty(us.MobileNo))
            {
                List<string> lstMobileNo = new List<string>() { us.MobileNo };
                us.MobileNo = null;

                if (us.Attributes == null)
                    us.Attributes = new Dictionary<string, IEnumerable<string>>();
                us.Attributes.Add("MobileNo", lstMobileNo);
            }

            if (!string.IsNullOrEmpty(us.PhoneNo))
            {
                List<string> lstPhoneNo = new List<string>() { us.PhoneNo };
                us.PhoneNo = null;

                if (us.Attributes == null)
                    us.Attributes = new Dictionary<string, IEnumerable<string>>();
                us.Attributes.Add("PhoneNo", lstPhoneNo);
            }

            if (!string.IsNullOrEmpty(us.Designation))
            {
                List<string> lstDesignation = new List<string>() { us.Designation };
                us.Designation = null;

                if (us.Attributes == null)
                    us.Attributes = new Dictionary<string, IEnumerable<string>>();
                us.Attributes.Add("Designation", lstDesignation);
            }

            if (!string.IsNullOrEmpty(us.EmployeeID))
            {
                List<string> lstEmployeeID = new List<string>() { us.EmployeeID };
                us.EmployeeID = null;

                if (us.Attributes == null)
                    us.Attributes = new Dictionary<string, IEnumerable<string>>();
                us.Attributes.Add("EmployeeID", lstEmployeeID);
            }

            if (!string.IsNullOrEmpty(us.password))
                us.cs = new Credentials[] { new Credentials { Type = "password", Value = us.password, Temporary = "false" } };

            var obj = Newtonsoft.Json.JsonConvert.SerializeObject(us, Newtonsoft.Json.Formatting.None,
                             new JsonSerializerSettings
                             {
                                 NullValueHandling = NullValueHandling.Ignore
                             });
            string url = KeycloakUrl + "/admin/realms/" + realm_name + "/users/" + us.Id;
            var content = new StringContent(obj.ToString(), Encoding.UTF8, "application/json");

            using (HttpClient httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", access_token);
                HttpResponseMessage response = httpClient.PutAsync(url, content).Result;
                status_code = response.StatusCode;
                if (response.IsSuccessStatusCode)
                {
                    result = "1";
                }
                else
                {
                    JObject joResponse = JObject.Parse(response.Content.ReadAsStringAsync().Result.ToString());
                    if (joResponse["errorMessage"] != null)
                    {
                        result = joResponse["errorMessage"].ToString();
                    }
                    if (joResponse["error_description"] != null)
                    {
                        result = joResponse["error_description"].ToString();
                    }
                }
            }

            return result;
        }

        [Authorize]
        internal string DeleteUser(string user_id, string realm_name, string access_token)
        {
            string result = "";
            string url = KeycloakUrl + "/admin/realms/" + realm_name + "/users/" + user_id;

            using (HttpClient httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", access_token);
                HttpResponseMessage response = httpClient.DeleteAsync(url).Result;
                if (response.IsSuccessStatusCode)
                {
                    result = "1";
                }
                else
                {
                    JObject joResponse = JObject.Parse(response.Content.ReadAsStringAsync().Result.ToString());
                    if (joResponse["errorMessage"] != null)
                    {
                        result = joResponse["errorMessage"].ToString();
                    }
                    if (joResponse["error_description"] != null)
                    {
                        result = joResponse["error_description"].ToString();
                    }
                }
            }

            return result;
        }

        #endregion

        #region Role Master
        internal List<RoleModel> getRoles(string clientid, string realmid, string access_token)
        {
            List<RoleModel> lstroles = new List<RoleModel>();
            if (clientid != null && clientid != "")
            {
                string url = KeycloakUrl + "/admin/realms/" + realmid + "/clients/" + clientid + "/roles";
                UriBuilder builder = new UriBuilder(url);

                using (HttpClient httpClient = new HttpClient())
                {
                    HttpResponseMessage response = httpClient.GetAsync(builder.Uri).Result;
                    if (response.IsSuccessStatusCode)
                    {
                        try
                        {
                            lstroles = JsonConvert.DeserializeObject<List<RoleModel>>(response.Content.ReadAsStringAsync().Result);
                        }
                        catch (Exception ex)
                        {

                            lstroles = null;
                        }
                    }
                    else
                    {
                        lstroles = null;
                        // fp.status = false;
                    }
                }
            }

            return lstroles;
        }

        internal Responses CreateRole(RoleModel role, string realmname, string access_token, out HttpStatusCode status_code)
        {
            string result = "";
            role.clientRole = true;
            //role.clientId = getClientID();
            //string url = KeycloakUrl + "/admin/realms/" + realmname + "/clients/" + role.clientId + "/roles";
            string url = KeycloakUrl + "/admin/realms/" + realmname + "/clients/" + role.clientId + "/roles";

            role.clientId = null;
            var obj = Newtonsoft.Json.JsonConvert.SerializeObject(role, Newtonsoft.Json.Formatting.None,
                         new JsonSerializerSettings
                         {
                             NullValueHandling = NullValueHandling.Ignore
                         });
            var content = new StringContent(obj.ToString(), Encoding.UTF8, "application/json");

            using (HttpClient httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", access_token);
                HttpResponseMessage response = httpClient.PostAsync(url, content).Result;
                status_code = response.StatusCode;
                if (response.IsSuccessStatusCode)
                {

                    return Responses.Success;
                }
                else
                {
                    JObject joResponse = JObject.Parse(response.Content.ReadAsStringAsync().Result.ToString());
                    if (joResponse["errorMessage"] != null)
                    {
                        result = joResponse["errorMessage"].ToString();
                        return Responses.FailOnError;
                    }
                    if (joResponse["error_description"] != null)
                    {
                        result = joResponse["error_description"].ToString();
                        return Responses.FailOnError;
                    }
                }
            }

            return Responses.FailOnError;
        }

        internal HttpStatusCode UpdateRole(RoleModel role, string current_role_name, string realmid, string access_token)
        {
            role.clientRole = true;
            string clientID = role.clientId;

            role.clientId = null;
            var obj = Newtonsoft.Json.JsonConvert.SerializeObject(role, Newtonsoft.Json.Formatting.None,
                             new JsonSerializerSettings
                             {
                                 NullValueHandling = NullValueHandling.Ignore
                             });
            string url = KeycloakUrl + "/admin/realms/" + realmid + "/clients/" + clientID + "/roles/" + current_role_name;
            var content = new StringContent(obj.ToString(), Encoding.UTF8, "application/json");

            using (HttpClient httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", access_token);
                HttpResponseMessage response = httpClient.PutAsync(url, content).Result;
                //if (response.IsSuccessStatusCode)
                //{
                //    return Responses.Success;
                //}
                //else
                //{
                //    JObject joResponse = JObject.Parse(response.Content.ReadAsStringAsync().Result.ToString());
                //    if (joResponse["error"] != null)
                //    {
                //        result = joResponse["error"].ToString();
                //    }
                //    if (joResponse["error_description"] != null)
                //    {
                //        result = joResponse["error_description"].ToString();
                //    }
                //    return Responses.FailOnError;
                //}
                return response.StatusCode;
            }
        }

        internal HttpStatusCode DeleteRole(string role_name, string realm_name, string client_id, string access_token)
        {
            string url = KeycloakUrl + "/admin/realms/" + realm_name + "/clients/" + client_id + "/roles/" + role_name;

            using (HttpClient httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", access_token);
                HttpResponseMessage response = httpClient.DeleteAsync(url).Result;
                //if (response.IsSuccessStatusCode)
                //{
                //    var CreateRoleMasterUrl = MasterMSUrl + "KeycloakRoleMaster/AddKeycloakRole";

                //    KeycloakRoleModel keycloakRoleModel = new KeycloakRoleModel()
                //    {
                //        client = "",
                //        client_realm_constraint = "",
                //        client_role = true,
                //        description = roleModel.description,
                //        isparent = roleModel.isparent,
                //        keycloak_role_id = roleModel.roleID,
                //        keycloak_role_master_id = 0,
                //        name = roleModel.name,
                //        parent_role_id = roleModel.parent_role_id,
                //        realm = "",
                //        realm_id = roleModel.clientId,
                //    };
                //    var createrolemastermodel = JsonConvert.SerializeObject(keycloakRoleModel);
                //    using (HttpClient createRoleMaster = new HttpClient())
                //    {
                //        createRole.DefaultRequestHeaders.Accept.Clear();
                //        createRole.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                //        createRole.DefaultRequestHeaders.Add("authToken", authToken);
                //        createRole.DefaultRequestHeaders.Add("refreshToken", refreshTokens);
                //        HttpContent httpRoleMasterContent = new StringContent(createrolemastermodel, Encoding.UTF8, "application/json");
                //        //Pass access token as authentication parameter .                                                       
                //        HttpResponseMessage roleMasterResponse = createRole.PostAsync(CreateRoleMasterUrl, httpRoleMasterContent).Result;
                //        if (roleMasterResponse.IsSuccessStatusCode)
                //        {
                //            string roleMappingResponse = roleMasterResponse.Content.ReadAsStringAsync().Result;
                //            return roleIdResponse;
                //        }
                //    }
                //}
                //else
                //{
                //    JObject joResponse = JObject.Parse(response.Content.ReadAsStringAsync().Result.ToString());
                //    if (joResponse["errorMessage"] != null)
                //    {
                //        result = joResponse["errorMessage"].ToString();
                //    }
                //    if (joResponse["error_description"] != null)
                //    {
                //        result = joResponse["error_description"].ToString();
                //    }
                //}

                return response.StatusCode;
            }
        }
        #endregion

        #region RoleMappings
        internal HttpStatusCode CreateUserRoleMapping(string user_id, string client_id, string realm_id, List<UserRoleMapping> mappings, string access_token)
        {


            string url = KeycloakUrl + "/admin/realms/" + realm_id + "/users/" + user_id + "/role-mappings/clients/" + client_id;

            var obj = Newtonsoft.Json.JsonConvert.SerializeObject(mappings, Newtonsoft.Json.Formatting.None,
                 new JsonSerializerSettings
                 {
                     NullValueHandling = NullValueHandling.Ignore
                 });
            var content = new StringContent(obj.ToString(), Encoding.UTF8, "application/json");

            using (HttpClient httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", access_token);
                HttpResponseMessage response = httpClient.PostAsync(url, content).Result;
                return response.StatusCode;
            }
        }

        // Added by Sunny 20-11-2020 Delete RoleMapping of User 
        internal HttpStatusCode DeleteUserRoleMapping(string user_id, string client_id, string realm_id, List<UserRoleMapping> mappings, string access_token)
        {
            string url = KeycloakUrl + "/admin/realms/" + realm_id + "/users/" + user_id + "/role-mappings/clients/" + client_id;

            WebRequest request = WebRequest.Create(url);
            request.Method = "DELETE";
            request.Headers.Add("Authorization", "Bearer " + access_token);
            request.Headers.Add("Content-Type", "application/json");
            request.Headers.Add("Accept", "application/json");
            HttpWebResponse response = (HttpWebResponse)request.GetResponse();

            return response.StatusCode;


        }

        internal HttpResponseMessage FetchUsersinRole(string realm_id, string client_id, string role_name, string access_token)
        {
            if (client_id != null && client_id != "")
            {
                string url = KeycloakUrl + "/admin/realms/" + realm_id + "/clients/" + client_id + "/roles/" + role_name + "/users";
                UriBuilder builder = new UriBuilder(url);

                using (HttpClient httpClient = new HttpClient())
                {
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", access_token);
                    HttpResponseMessage response = httpClient.GetAsync(builder.Uri).Result;

                    return response;
                }
            }
            return null;
        }
        #endregion

        #region Change Password
        //ChangePassword From Keycloak
        //[Authorize]
        //internal string ChangePassword(LoginModel lm)
        //{
        //    string result = "";
        //    if (VarifyPassword(lm))
        //    {
        //        string url = KeycloakUrl + "/admin/realms/" + Realm + "/users/" + getUserId() + "/reset-password";
        //        var obj = Newtonsoft.Json.JsonConvert.SerializeObject(new { type = "password", value = lm.newpassword, temporary = "false" });
        //        var content = new StringContent(obj.ToString(), Encoding.UTF8, "application/json");
        //        using (HttpClient client = new HttpClient())
        //        {
        //            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", getAccessTokenAdmin());
        //            HttpResponseMessage response = client.PutAsync(url, content).Result;
        //            if (response.IsSuccessStatusCode)
        //            {
        //                result = "1";
        //            }
        //            else
        //            {
        //                JObject joResponse = JObject.Parse(response.Content.ReadAsStringAsync().Result.ToString());
        //                //if (joResponse["error"] != null)
        //                //{
        //                //    result = joResponse["error"].ToString();
        //                //}
        //                if (joResponse["error_description"] != null)
        //                {
        //                    result = joResponse["error_description"].ToString();
        //                }
        //            }
        //        }
        //    }
        //    else
        //    {
        //        result = "Entered Old Password is Invalid";
        //    }
        //    return result;
        //}

        //[Authorize]
        //private bool VarifyPassword(LoginModel lm)
        //{
        //    string accessToken = "";
        //    bool retval = false;
        //    string url1 = KeycloakUrl + "/realms/" + Realm + "/protocol/openid-connect/token";
        //    Dictionary<string, string> paramssd = new Dictionary<string, string>();
        //    paramssd.Add("client_id", ClientId);
        //    paramssd.Add("client_secret", ClientSecret);
        //    paramssd.Add("grant_type", "password");
        //    paramssd.Add("username", User.Identity.Name.ToString());
        //    paramssd.Add("password", lm.password);
        //    using (HttpClient client = new HttpClient())
        //    {
        //        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        //        HttpResponseMessage response = client.PostAsync(url1, new FormUrlEncodedContent(paramssd)).Result;
        //        string result1 = response.Content.ReadAsStringAsync().Result;
        //        JObject joResponse = JObject.Parse(response.Content.ReadAsStringAsync().Result.ToString());

        //        if (response.IsSuccessStatusCode)
        //        {
        //            if (joResponse["access_token"] != null)
        //            {
        //                accessToken = joResponse["access_token"].ToString();
        //                retval = true;
        //            }
        //        }
        //        else
        //        {
        //            accessToken = "";
        //            retval = false;
        //        }

        //    }
        //    return retval;
        //}

        #endregion

        #region Forgot Password
        internal bool SendResetPasswordLink(string userid, string realm_name, string accessToken, out HttpStatusCode responseCode)
        {
            bool result = false;
            responseCode = HttpStatusCode.InternalServerError;

            if (userid != null && userid != "")
            {
                string url = KeycloakUrl + "/admin/realms/" + realm_name + "/users/" + userid + "/execute-actions-email";
                string[] body = new string[1];
                body[0] = "UPDATE_PASSWORD";

                var obj = Newtonsoft.Json.JsonConvert.SerializeObject(body);
                var content = new StringContent(obj, Encoding.UTF8, "application/json");

                using (HttpClient httpClient = new HttpClient())
                {
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                    HttpResponseMessage response = httpClient.PutAsync(url, content).Result;
                    responseCode = response.StatusCode;
                    if (response.IsSuccessStatusCode)
                    {
                        result = true;
                    }
                    else
                    {
                        result = false;
                    }
                }
            }
            else
            {
                result = false;
            }
            return result;
        }

        //internal PasswordRetrieve CheckUser(PasswordRetrieve fp)
        //{
        //    string result = "";
        //    string url = KeycloakUrl + "/admin/realms/" + Realm + "/users";

        //    UriBuilder builder = new UriBuilder(url);
        //    builder.Query = "username=" + fp.username;

        //    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", getAccessTokenAdmin());
        //    HttpResponseMessage response = httpClient.GetAsync(builder.Uri).Result;
        //    if (response.IsSuccessStatusCode)
        //    {
        //        string str = response.Content.ReadAsStringAsync().Result.ToString().TrimStart(new char[] { '[' }).TrimEnd(new char[] { ']' });
        //        if (str != null && str != "" && str != "[]")
        //        {
        //            JObject joResponse = JObject.Parse(str);
        //            if (joResponse["id"] != null)
        //            {
        //                fp.userid = joResponse["id"].ToString();
        //            }
        //            if (joResponse["email"] != null)
        //            {
        //                fp.email = joResponse["email"].ToString();
        //            }
        //            if (joResponse["firstName"] != null)
        //            {
        //                fp.firstName = joResponse["firstName"].ToString();
        //            }
        //            if (joResponse["lastName"] != null)
        //            {
        //                fp.lastName = joResponse["lastName"].ToString();
        //            }
        //            //if (joResponse["username"] != null)
        //            //{
        //            //    result = joResponse["username"].ToString();
        //            //}
        //            fp.status = true;
        //        }
        //        else
        //        {
        //            fp.status = false;
        //        }
        //    }
        //    else
        //    {
        //        fp.status = false;
        //        //JObject joResponse = JObject.Parse(response.Content.ReadAsStringAsync().Result.ToString());
        //        ////if (joResponse["error"] != null)
        //        ////{
        //        ////    result = joResponse["error"].ToString();
        //        ////}
        //        //if (joResponse["error_description"] != null)
        //        //{
        //        //    result = joResponse["error_description"].ToString();
        //        //}
        //    }

        //    return fp;
        //}

        internal string ResetUserPassword(PasswordRetrieve fp)
        {
            string result = "";

            //string url = KeycloakUrl + "/admin/realms/" + Realm + "/users/" + fp.userid + "/reset-password";
            string url = KeycloakUrl + "/admin/realms/" + "Smart_Maharashtra" + "/users/" + fp.userid + "/reset-password";
            var obj = Newtonsoft.Json.JsonConvert.SerializeObject(new { type = "password", value = fp.newpassword, temporary = "false" });
            var content = new StringContent(obj.ToString(), Encoding.UTF8, "application/json");
            using (HttpClient httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", getAccessTokenAdmin());
                HttpResponseMessage response = httpClient.PutAsync(url, content).Result;
                if (response.IsSuccessStatusCode)
                {
                    result = "1";
                }
                else
                {
                    JObject joResponse = JObject.Parse(response.Content.ReadAsStringAsync().Result.ToString());
                    //if (joResponse["error"] != null)
                    //{
                    //    result = joResponse["error"].ToString();
                    //}
                    if (joResponse["error_description"] != null)
                    {
                        result = joResponse["error_description"].ToString();
                    }
                }
            }

            return result;
        }

        #endregion

        #region Token
        internal TokenParameters ParseToken(string accessToken)
        {
            try
            {
                JwtSecurityTokenHandler handler = new JwtSecurityTokenHandler();
                var tokenData = handler.ReadToken(accessToken) as JwtSecurityToken;

                string tokenJson = tokenData.ToString();
                tokenJson = tokenJson.Substring(80);
                //tokenJson = tokenJson.Replace(".{\"exp", ",{\"exp");
                TokenParameters parameters = JsonConvert.DeserializeObject<TokenParameters>(tokenJson);
                parameters.realm_name = tokenData.Issuer.Substring(tokenData.Issuer.LastIndexOf('/') + 1);
                parameters.realm_name = HttpUtility.UrlDecode(parameters.realm_name);
                parameters.client_id = parameters.azp;
                parameters.user_id = parameters.sub;
                return parameters;
            }
            catch (Exception ex)
            {
                // To Do: Log error in Logging module
                return null;
            }
        }

        internal bool ValidateToken(string accessToken, IdentityServerDataAccess ISDataAccess, bool bCallIntroSpectAPI = true)
        {
            bool returnVal = false;

            // Fetch details from the token data, and client credentials from database and call keycloak Token introspection API
            try
            {
                JwtSecurityTokenHandler handler = new JwtSecurityTokenHandler();
                var tokenS = handler.ReadToken(accessToken) as JwtSecurityToken;
                var validationParameters = GetValidationParameters();

                DateTime? notBefore = null;
                if (tokenS.Payload.Nbf != null)
                {
                    notBefore = tokenS.ValidFrom;
                }
                DateTime? expires = null;
                if (tokenS.Payload.Exp != null)
                {
                    expires = tokenS.ValidTo;
                }

                Validators.ValidateTokenReplay(accessToken, expires, validationParameters);
                try
                {
                    Validators.ValidateLifetime(notBefore, expires, tokenS, validationParameters);

                    //result = tokenS.Payload.Sub;
                    returnVal = true;

                    // Token is valid, now call Introspection API
                    if (bCallIntroSpectAPI)
                    {
                        Responses getResponse;
                        TokenParameters tokenParam = ParseToken(accessToken);
                        string clientDetails = ISDataAccess.FetchClientDetails(tokenParam.client_id, tokenParam.realm_name, out getResponse);
                        if (getResponse == Responses.Success && !string.IsNullOrEmpty(clientDetails))
                        {
                            List<ClientDetails> lstDetails = JsonConvert.DeserializeObject<List<ClientDetails>>(clientDetails);

                            // Now Call introspect API..
                            returnVal = IntrospectToken(lstDetails[0].ClientID, lstDetails[0].ClientSecret, accessToken, tokenParam.realm_name);
                        }
                        else
                        {
                            returnVal = false;
                        }
                    }
                    else
                        return true;
                }
                catch (Exception ex)
                {
                    returnVal = false;
                }
            }
            catch (Exception ex)
            {
            }

            return returnVal;
        }

        internal bool IntrospectToken(string clientID, string clientSecret, string accessToken, string realmName)
        {
            string result = "";
            bool bValid = false;
            string url = KeycloakUrl + "/realms/" + realmName + "/protocol/openid-connect/token/introspect";
            var obj = Newtonsoft.Json.JsonConvert.SerializeObject(new { token = accessToken });
            var content = new StringContent(obj.ToString(), Encoding.UTF8, "application/json");

            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(clientID + ":" + clientSecret)));
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                Dictionary<string, string> reqparam = new Dictionary<string, string>();
                reqparam.Add("token", accessToken);


                HttpResponseMessage response = client.PostAsync(url, new FormUrlEncodedContent(reqparam)).Result;
                string result1 = response.Content.ReadAsStringAsync().Result;
                JObject joResponse = JObject.Parse(response.Content.ReadAsStringAsync().Result.ToString());

                if (response.IsSuccessStatusCode)
                {
                    bValid = joResponse.Value<bool>("active");
                }
                else
                {
                    if (joResponse["error_description"] != null)
                    {
                        result = joResponse["error_description"].ToString();
                        bValid = false;
                    }
                }
            }
            return bValid;
        }

        internal string ValidateToken_Old(string accessToken)
        {
            string result = "";
            try
            {
                JwtSecurityTokenHandler handler = new JwtSecurityTokenHandler();
                var jsonToken = handler.ReadToken(accessToken);
                var tokenS = handler.ReadToken(accessToken) as JwtSecurityToken;
                var validationParameters = GetValidationParameters();
                DateTime? notBefore = null;
                if (tokenS.Payload.Nbf != null)
                {
                    notBefore = tokenS.ValidFrom;
                }
                DateTime? expires = null;
                if (tokenS.Payload.Exp != null)
                {
                    expires = tokenS.ValidTo;
                }
                Validators.ValidateTokenReplay(accessToken, expires, validationParameters);
                try
                {
                    Validators.ValidateLifetime(notBefore, expires, tokenS, validationParameters);

                    result = tokenS.Payload.Sub;

                }
                catch (Exception ex)
                {
                    result = "0";
                    //throw new SecurityTokenInvalidLifetimeException(string.Format(CultureInfo.InvariantCulture,
                    //        Constants.ErrorMessages.IDX10230, tokenS));
                }
            }
            catch (Exception e)
            {
                result = "0";
            }

            return result;

        }

        private static TokenValidationParameters GetValidationParameters()
        {
            return new TokenValidationParameters()
            {
                ValidateLifetime = true,
                RequireExpirationTime = true,
            };
        }

        private string getAccessTokenAdmin(string realm_name = "master")
        {
            string accessToken = "";
            string url1 = KeycloakUrl + "/realms/" + realm_name + "/protocol/openid-connect/token";
            Dictionary<string, string> paramssd = new Dictionary<string, string>();
            paramssd.Add("grant_type", "password");
            paramssd.Add("username", "admin");
            paramssd.Add("password", "admin");
            paramssd.Add("client_id", "admin-cli");
            using (HttpClient httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                HttpResponseMessage response = httpClient.PostAsync(url1, new FormUrlEncodedContent(paramssd)).Result;
                string result1 = response.Content.ReadAsStringAsync().Result;
                JObject joResponse = JObject.Parse(response.Content.ReadAsStringAsync().Result.ToString());

                if (response.IsSuccessStatusCode)
                {
                    if (joResponse["access_token"] != null)
                    {
                        accessToken = joResponse["access_token"].ToString();
                    }
                }
                else
                {
                    accessToken = "";
                }
            }
            return accessToken;
        }


        private string getAccessTokenSuperAdmin(string realm_name = "master")
        {
            string accessToken = "";
            string url1 = KeycloakUrl + "/realms/" + realm_name + "/protocol/openid-connect/token";
            Dictionary<string, string> paramssd = new Dictionary<string, string>();
            paramssd.Add("grant_type", "password");
            paramssd.Add("username", Configuration["AppSettings:Superadminusername"]);
            paramssd.Add("password", Configuration["AppSettings:Superadminpassword"]);
            paramssd.Add("client_id", Configuration["AppSettings:Superadminclientid"]);

            using (HttpClient httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                HttpResponseMessage response = httpClient.PostAsync(url1, new FormUrlEncodedContent(paramssd)).Result;
                string result1 = response.Content.ReadAsStringAsync().Result;
                JObject joResponse = JObject.Parse(response.Content.ReadAsStringAsync().Result.ToString());

                if (response.IsSuccessStatusCode)
                {
                    if (joResponse["access_token"] != null)
                    {
                        accessToken = joResponse["access_token"].ToString();
                    }
                }
                else
                {
                    accessToken = "";
                }
            }

            return accessToken;
        }

        public async Task<TokenResponse> GetAccessToken(UserLoginDetails userData)
        {
            TokenResponse tokenResponse = new TokenResponse();
            try
            {
                string accessToken = "";
                string url1 = KeycloakUrl + "/realms/" + userData.Realm_ID + "/protocol/openid-connect/token";
                Dictionary<string, string> paramssd = new Dictionary<string, string>();
                paramssd.Add("client_id", userData.Client_ID);
                paramssd.Add("client_secret", userData.Client_Secret);
                paramssd.Add("grant_type", userData.Grant_Type);
                paramssd.Add("username", userData.Username);
                paramssd.Add("password", userData.Password);

                using (HttpClient httpClient = new HttpClient())
                {
                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    HttpResponseMessage response = await httpClient.PostAsync(url1, new FormUrlEncodedContent(paramssd));
                    string result1 = response.Content.ReadAsStringAsync().Result;

                    if (response.IsSuccessStatusCode)
                    {
                        JObject joResponse = JObject.Parse(result1);

                        if (joResponse["access_token"] != null)
                        {
                            accessToken = joResponse["access_token"].ToString();
                        }
                        tokenResponse.AccessToken = accessToken;
                        tokenResponse.AccessTokenExpiryTime = Convert.ToInt32(joResponse["expires_in"].ToString());
                        tokenResponse.RefreshToken = joResponse["refresh_token"].ToString();
                        tokenResponse.RefreshTokenExpiryTime = Convert.ToInt32(joResponse["refresh_expires_in"].ToString());
                        tokenResponse.SessionState = joResponse["session_state"].ToString();
                    }
                    else
                    {
                        accessToken = "";
                        if (!string.IsNullOrEmpty(result1))
                        {
                            JObject joResponse = JObject.Parse(result1);
                            tokenResponse.Message = joResponse["error"].ToString();
                        }
                    }
                    tokenResponse.StatusCode = response.StatusCode;
                }
                return tokenResponse;
            }
            catch (Exception ex)
            {
                Console.WriteLine("---Inside GetAccessToken Exception Message---:::", ex.Message);
                Console.WriteLine("---Inside GetAccessToken StackTrace Message---:::", ex.StackTrace);
                LogError(ex, MethodBase.GetCurrentMethod().Name);
                tokenResponse.Message = "GetAccessToken Exception";
                tokenResponse.StatusCode = HttpStatusCode.BadRequest;
                return tokenResponse;
            }
        }

        public async Task<TokenResponse> RefreshAccessToken(TokenModel tokenModel)
        {
            TokenResponse tokenResponse = new TokenResponse();
            string accessToken = "";
            string url1 = KeycloakUrl + "/realms/" + tokenModel.Realm_ID + "/protocol/openid-connect/token";
            Dictionary<string, string> paramssd = new Dictionary<string, string>();
            paramssd.Add("client_id", tokenModel.Client_ID);
            paramssd.Add("client_secret", tokenModel.Client_Secret);
            paramssd.Add("grant_type", "refresh_token");
            paramssd.Add("refresh_token", tokenModel.Refresh_Token);

            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                HttpResponseMessage response = await client.PostAsync(url1, new FormUrlEncodedContent(paramssd));
                string result1 = response.Content.ReadAsStringAsync().Result;
                JObject joResponse = JObject.Parse(response.Content.ReadAsStringAsync().Result.ToString());

                if (response.IsSuccessStatusCode)
                {
                    if (joResponse["access_token"] != null)
                    {
                        accessToken = joResponse["access_token"].ToString();
                    }
                    tokenResponse.AccessToken = accessToken;
                    tokenResponse.AccessTokenExpiryTime = Convert.ToInt32(joResponse["expires_in"].ToString());
                    tokenResponse.RefreshToken = joResponse["refresh_token"].ToString();
                    tokenResponse.RefreshTokenExpiryTime = Convert.ToInt32(joResponse["refresh_expires_in"].ToString());
                    tokenResponse.SessionState = joResponse["session_state"].ToString();
                }
                else
                {
                    accessToken = "";
                    if (joResponse["error_description"] != null)
                        tokenResponse.Message = joResponse["error_description"].ToString();
                    else
                        tokenResponse.Message = "Error occured while refreshing the token";
                }
                tokenResponse.StatusCode = response.StatusCode;
            }

            return tokenResponse;
        }

        //internal TokenParameters ValidateAccessToken(string accessToken, string realmID)
        //{
        //    TokenParameters tokenResponse = new TokenParameters();
        //    string url1 = KeycloakUrl + "/realms/" + userData.Realm_ID + "/protocol/openid-connect/introspect";
        //    Dictionary<string, string> paramssd = new Dictionary<string, string>();
        //    paramssd.Add("token", accessToken);
        //    using (HttpClient client = new HttpClient())
        //    {
        //        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        //        HttpResponseMessage response = client.PostAsync(url1, new FormUrlEncodedContent(paramssd)).Result;
        //        string result1 = response.Content.ReadAsStringAsync().Result;
        //        JObject joResponse = JObject.Parse(response.Content.ReadAsStringAsync().Result.ToString());

        //        if (response.IsSuccessStatusCode)
        //        {
        //            if (joResponse["access_token"] != null)
        //            {
        //                accessToken = joResponse["access_token"].ToString();
        //            }
        //            tokenResponse.AccessToken = accessToken;
        //            tokenResponse.AccessTokenExpiryTime = Convert.ToInt32(joResponse["expires_in"].ToString());
        //            tokenResponse.RefreshToken = joResponse["refresh_token"].ToString();
        //            tokenResponse.RefreshTokenExpiryTime = Convert.ToInt32(joResponse["refresh_expires_in"].ToString());
        //            tokenResponse.SessionState = joResponse["session_state"].ToString();
        //        }
        //        else
        //        {
        //            accessToken = "";
        //            tokenResponse.Message = joResponse["error_description"].ToString();
        //        }
        //        tokenResponse.StatusCode = response.StatusCode;
        //    }
        //    return tokenResponse;
        //}

        //Logout Session From Keycloak
        [Authorize]
        public HttpStatusCode Logout(TokenModel tokenModel)
        {
            string url = KeycloakUrl + "/realms/" + tokenModel.Realm_ID + "/protocol/openid-connect/logout";
            Dictionary<string, string> reqParams = new Dictionary<string, string>();

            reqParams.Add("client_id", tokenModel.Client_ID);
            reqParams.Add("client_secret", tokenModel.Client_Secret);
            reqParams.Add("token", tokenModel.Access_Token);
            reqParams.Add("refresh_token", tokenModel.Refresh_Token);

            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                HttpResponseMessage response = client.PostAsync(url, new FormUrlEncodedContent(reqParams)).Result;

                return response.StatusCode;
            }
        }

        [Authorize]
        public HttpStatusCode LogoutAllSessions(string realm_name, string user_id, string access_token)
        {
            string url = KeycloakUrl + "/admin/realms/" + realm_name + "/users/" + user_id + "/logout";
            Dictionary<string, string> reqParams = new Dictionary<string, string>();


            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", access_token);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                HttpResponseMessage response = client.PostAsync(url, null).Result;

                return response.StatusCode;
            }
        }

        #endregion

        #region Server Management
        internal HttpStatusCode CreateRealm(Realm realm, string access_token)
        {
            // Set default value of max time to block user if its zero ;
            if (realm.maxDeltaTimeSeconds == 0)
            {
                realm.maxDeltaTimeSeconds = 1800;
            }
            // Set default value of  to Actionlifespan created by admin for user ;
            if (realm.ActionLifespanInSeconds == 0)
            {
                realm.ActionLifespanInSeconds = 1800;
            }
            realm.editUsernameAllowed = true;

            string url = KeycloakUrl + "/admin/realms/";

            var obj = Newtonsoft.Json.JsonConvert.SerializeObject(realm, Newtonsoft.Json.Formatting.None,
                 new JsonSerializerSettings
                 {
                     NullValueHandling = NullValueHandling.Ignore
                 });
            var content = new StringContent(obj.ToString(), Encoding.UTF8, "application/json");

            using (HttpClient httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", access_token);
                HttpResponseMessage response = httpClient.PostAsync(url, content).Result;
                return response.StatusCode;
            }
        }

        internal HttpStatusCode DeleteRealm(string realm_name, string access_token)
        {
            string url = KeycloakUrl + "/admin/realms/" + realm_name;

            using (HttpClient httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", access_token);
                HttpResponseMessage response = httpClient.DeleteAsync(url).Result;
                return response.StatusCode;
            }
        }

        internal HttpStatusCode CreateClient(Client client_dtls, string access_token)
        {
            string url = KeycloakUrl + "/admin/realms/" + client_dtls.RealmName + "/clients";

            client_dtls.RealmName = null;
            var obj = Newtonsoft.Json.JsonConvert.SerializeObject(client_dtls, Newtonsoft.Json.Formatting.None,
                 new JsonSerializerSettings
                 {
                     NullValueHandling = NullValueHandling.Ignore
                 });
            var content = new StringContent(obj.ToString(), Encoding.UTF8, "application/json");

            using (HttpClient httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", access_token);
                HttpResponseMessage response = httpClient.PostAsync(url, content).Result;
                return response.StatusCode;
            }
        }

        internal HttpStatusCode UpdateClient(Client client_dtls, string access_token)
        {
            string url = KeycloakUrl + "/admin/realms/" + client_dtls.RealmName + "/clients/" + client_dtls.id;

            client_dtls.RealmName = null;
            var obj = Newtonsoft.Json.JsonConvert.SerializeObject(client_dtls, Newtonsoft.Json.Formatting.None,
                 new JsonSerializerSettings
                 {
                     NullValueHandling = NullValueHandling.Ignore
                 });
            var content = new StringContent(obj.ToString(), Encoding.UTF8, "application/json");

            using (HttpClient httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", access_token);
                HttpResponseMessage response = httpClient.PutAsync(url, content).Result;
                return response.StatusCode;
            }
        }

        internal HttpStatusCode DeleteClient(string clientid, string realm_name, string access_token)
        {
            string url = KeycloakUrl + "/admin/realms/" + realm_name + "/clients/" + clientid;

            using (HttpClient httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", access_token);
                HttpResponseMessage response = httpClient.DeleteAsync(url).Result;
                return response.StatusCode;
            }
        }
        #endregion

        //private string getClientID()
        //{

        //    string result = "";
        //    string url = KeycloakUrl + "/admin/realms/" + Realm + "/clients";

        //    UriBuilder builder = new UriBuilder(url);
        //    builder.Query = "clientId=" + ClientId;

        //    //Create a query

        //    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", getAccessTokenAdmin());
        //    HttpResponseMessage response = httpClient.GetAsync(builder.Uri).Result;
        //    if (response.IsSuccessStatusCode)
        //    {
        //        string str = response.Content.ReadAsStringAsync().Result.ToString().TrimStart(new char[] { '[' }).TrimEnd(new char[] { ']' });
        //        if (str != null && str != "" && str != "[]")
        //        {
        //            JObject joResponse = JObject.Parse(str);
        //            if (joResponse["id"] != null)
        //            {
        //                result = joResponse["id"].ToString();
        //            }
        //        }
        //        else
        //        {
        //            result = "";
        //        }
        //    }
        //    else
        //    {
        //        result = "";
        //    }

        //    return result;
        //}

        #region Get Claims Data 
        //public string getRefreshToken()
        //{
        //    string reftoken = "";
        //    var identity = User as ClaimsPrincipal;
        //    reftoken = identity.Claims.Where(c => c.Type == "refresh_token")
        //           .Select(c => c.Value).LastOrDefault();
        //    return reftoken;
        //}
        //public string getAccessToken()
        //{
        //    string access_token = "";
        //    var identity = User as ClaimsPrincipal;
        //    access_token = identity.Claims.Where(c => c.Type == "access_token")
        //           .Select(c => c.Value).SingleOrDefault();
        //    return access_token;
        //}
        //public string getUserId()
        //{
        //    string useid = "";
        //    var identity = User as ClaimsPrincipal;
        //    useid = identity.Claims.Where(c => c.Type == "subject")
        //           .Select(c => c.Value).SingleOrDefault();
        //    return useid;
        //}
        //public string getReleam()
        //{
        //    string releam = "";
        //    var identity = User as ClaimsPrincipal;
        //    releam = identity.Claims.Where(c => c.Type == ClaimTypes.Name)
        //           .Select(c => c.Value).SingleOrDefault();
        //    return releam;
        //}
        //public string getUserFirstName()
        //{
        //    string firstname = "";
        //    var identity = User as ClaimsPrincipal;
        //    firstname = identity.Claims.Where(c => c.Type == ClaimTypes.GivenName)
        //           .Select(c => c.Value).SingleOrDefault();
        //    return firstname;
        //}
        //public string getUserEmail()
        //{
        //    string email = "";
        //    var identity = User as ClaimsPrincipal;
        //    email = identity.Claims.Where(c => c.Type == ClaimTypes.Email)
        //           .Select(c => c.Value).SingleOrDefault();
        //    return email;
        //}
        //public IEnumerable<string> getUserRoles()
        //{
        //    var identity = User as ClaimsPrincipal;
        //    var role = identity.Claims.Where(c => c.Type == ClaimTypes.Role)
        //       .Select(c => c.Value).Distinct();
        //    return role;
        //}

        #endregion


        internal HttpStatusCode LogError(Exception ex, string APIName)
        {
            // Kibana URL
            // http://10.195.82.218:5601/app/kibana#/discover
            try
            {
                object returnValue = null;
                using (NpgsqlConnection conn = new NpgsqlConnection("Server=172.27.11.191;Port=2433;User Id=postgres;Password=FG%$@8^64!gfQ);Database=NMDC_Masters"))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    using (NpgsqlCommand command = new NpgsqlCommand())
                    {
                        NpgsqlTransaction tran = conn.BeginTransaction();

                        command.CommandText = "loggerror";
                        command.CommandTimeout = 500;
                        command.Connection = conn;
                        var param = new List<NpgsqlParameter>();
                        //command.Parameters.AddWithValue("@ref1", "ref1");
                        command.Parameters.AddWithValue("@errormessage", JsonConvert.SerializeObject(new { ex = JsonConvert.SerializeObject(ex), apiname = APIName }));
                        command.CommandType = CommandType.StoredProcedure;
                        command.Transaction = tran;

                        returnValue = command.ExecuteScalar();
                        tran.Commit();
                    }
                }
                //return returnValue;
            }
            catch (Exception ex1)
            {
                //clsLogger.WriteLog("NpgHelpoer found error while executing method ExecuteScalar", ex, LogLevel.Error, 0);
                //throw ex1;
                Console.WriteLine("in catch2" + JsonConvert.SerializeObject(ex1));
                return HttpStatusCode.InternalServerError;
            }
            try
            {
                using (HttpClient httpClient1 = new HttpClient())
                {
                    object input = new
                    {
                        UserId = 0,
                        ErrorMessage = Convert.ToString(ex.Message) + ((ex.InnerException != null) ? ", " + ex.InnerException.Message : ""),
                        ErrorStacktrace = string.IsNullOrEmpty(ex.StackTrace) ? string.Empty : ex.StackTrace,
                        Module = "Identity Server API",
                        Page = APIName,
                        Operation = APIName,
                        DateTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
                    };

                    var reqData = Newtonsoft.Json.JsonConvert.SerializeObject(input);
                    var content = new StringContent(reqData.ToString(), Encoding.UTF8, "application/json");

                    HttpResponseMessage response = httpClient1.PostAsync(LoggingURL, content).Result;
                    return response.StatusCode;
                }
            }
            catch (Exception)
            {
                // Failed while logging error
                return HttpStatusCode.InternalServerError;
            }
        }

        public LoginAttempt IsUserLocked(UserLoginDetails userData, string userid)
        {
            LoginAttempt userattemptdetect = new LoginAttempt();

            // call Keyclock brute-force Api to check user is locked or not 
            string url1 = KeycloakUrl + "/admin/realms/" + userData.Realm_ID + "/attack-detection/brute-force/users/" + userid;

            using (HttpClient httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", getAccessTokenSuperAdmin());

                HttpResponseMessage response = httpClient.GetAsync(url1).Result;

                string result1 = response.Content.ReadAsStringAsync().Result;
                userattemptdetect = JsonConvert.DeserializeObject<LoginAttempt>(result1);
                //JObject joResponse = JObject.Parse(response.Content.ReadAsStringAsync().Result.ToString());
                return userattemptdetect;
            }
        }


        internal HttpStatusCode UpdateRealmSecurityParam(RealmSecurityParam realm, string access_token)
        {
            // Set default value of max time to block user if its zero ;
            if (realm.maxDeltaTimeSeconds == 0)
            {
                realm.maxDeltaTimeSeconds = 1800;
            }
            // Set default value of  to Actionlifespan created by admin for user ;
            if (realm.ActionLifespanInSeconds == 0)
            {
                realm.ActionLifespanInSeconds = 1800;
            }

            // Set DefaultValue Minimum Quick Login Failure
            if (realm.minimumQuickLoginWaitSeconds == 0)
            {
                realm.ActionLifespanInSeconds = 1000;
            }
            // Set DefaultValue max Failure Wait Seconds
            if (realm.maxFailureWaitSeconds == 0)
            {
                realm.maxFailureWaitSeconds = 60;
            }
            // Set DefaultValue Wait Increament
            if (realm.waitIncrementSeconds == 0)
            {
                realm.waitIncrementSeconds = 60;
            }


            string url = KeycloakUrl + "/admin/realms/" + realm.RealmName;

            var obj = Newtonsoft.Json.JsonConvert.SerializeObject(realm, Newtonsoft.Json.Formatting.None,
                 new JsonSerializerSettings
                 {
                     NullValueHandling = NullValueHandling.Ignore
                 });
            var content = new StringContent(obj.ToString(), Encoding.UTF8, "application/json");

            using (HttpClient httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", access_token);
                HttpResponseMessage response = httpClient.PutAsync(url, content).Result;
                return response.StatusCode;
            }
        }

        internal RealmSecurityParam FetchRealmSecurityParam(RealmSecurityParam realm, string access_token)
        {
            // Set default value of max time to block user if its zero ;

            string url = KeycloakUrl + "/admin/realms/" + realm.RealmName;

            var obj = Newtonsoft.Json.JsonConvert.SerializeObject(realm, Newtonsoft.Json.Formatting.None,
                 new JsonSerializerSettings
                 {
                     NullValueHandling = NullValueHandling.Ignore
                 });
            var content = new StringContent(obj.ToString(), Encoding.UTF8, "application/json");

            using (HttpClient httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", access_token);
                HttpResponseMessage response = httpClient.GetAsync(url).Result;
                RealmSecurityParam SecurityParam = JsonConvert.DeserializeObject<RealmSecurityParam>(response.Content.ReadAsStringAsync().Result);

                return SecurityParam;
            }
        }

        internal List<UserSession> FetchUserSessions(string user_id, string realm_name, string access_token)
        {
            string url = KeycloakUrl + "/admin/realms/" + realm_name + "/users/" + user_id + "/sessions";

            string token = getAccessTokenSuperAdmin();
            var obj = Newtonsoft.Json.JsonConvert.SerializeObject(realm_name, Newtonsoft.Json.Formatting.None,
                 new JsonSerializerSettings
                 {
                     NullValueHandling = NullValueHandling.Ignore
                 });
            var content = new StringContent(obj.ToString(), Encoding.UTF8, "application/json");

            using (HttpClient httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                HttpResponseMessage response = httpClient.GetAsync(url).Result;
                List<UserSession> userSessions = JsonConvert.DeserializeObject<List<UserSession>>(response.Content.ReadAsStringAsync().Result);

                return userSessions;
            }
        }


        internal HttpStatusCode SetPasswordPolicy(string realmname, string passwordpolicy, string access_token)
        {
            string url = KeycloakUrl + "/admin/realms/" + realmname;

            //string passwordpolicys = "{ passwordPolicy :"  + passwordpolicy + "}";
            PasswordPolicyRequest requestParam = new PasswordPolicyRequest();

            requestParam.passwordPolicy = passwordpolicy;

            //string passwordpolicys = "{\"passwordPolicy\":\"passwordHistory(3) and upperCase(1) and length(8) and specialChars(1) and digits(1)\"}";


            var obj = Newtonsoft.Json.JsonConvert.SerializeObject(requestParam, Newtonsoft.Json.Formatting.None,
                 new JsonSerializerSettings
                 {
                     NullValueHandling = NullValueHandling.Ignore
                 });
            var content = new StringContent(obj.ToString(), Encoding.UTF8, "application/json");

            using (HttpClient httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", getAccessTokenSuperAdmin());
                HttpResponseMessage response = httpClient.PutAsync(url, content).Result;
                return response.StatusCode;
            }
        }

        internal string FetchActiveLoginUserData(string access_token)
        {
            // Set default value of max time to block user if its zero ;

            string url = KeycloakUrl + "/admin/realms/Smart_Maharashtra/client-session-stats";

            using (HttpClient httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", access_token);
                HttpResponseMessage response = httpClient.GetAsync(url).Result;
                var resultList = response.Content.ReadAsStringAsync().Result;

                return resultList;
            }
        }
    }
}
