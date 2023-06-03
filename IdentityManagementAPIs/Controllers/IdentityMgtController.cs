using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Threading.Tasks;
using IdentityManagementAPIs.DataAccess;
using IdentityManagementAPIs.DataStructures;
using IdentityManagementAPIs.Model;
using IdentityManagementAPIs.Model.KeyCloak;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

namespace IdentityManagementAPIs.Controllers
{
    [Produces("application/json")]
    [Route("api/[controller]/[action]")]
    [ApiController]
    // Controller for managing identity server related tasks
    public class IdentityController : ControllerBase
    {
        private IConfiguration Configuration;
        private KeyCloakAPIs apiObject = null;
        private IdentityServerDataAccess ISDataAccess = new IdentityServerDataAccess();

        public IdentityController(IConfiguration _configuration)
        {
            Configuration = _configuration;
            DefaultConnection connection = new DefaultConnection(Configuration);
            apiObject = new KeyCloakAPIs(Configuration);
        }

        /// <summary>
        /// Creates Realm with given details
        /// </summary>
        /// <param name="realm">Realm details structure</param>
        /// <response code="201">If realm created successfully</response>
        /// <response code="500">If any error occured</response>
        /// <response code="401">If token not found or is invalid</response>
        [HttpPost]
        public string CreateRealm(Realm realm)
        {
            try
            {
                // First fetch the token and pass same token data to server
                bool authHeaderPresent = Request.Headers.TryGetValue("Authorization", out var authToken);

                if (!authHeaderPresent)
                {
                    Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                }
                else
                {
                    // Validate the token then insert rolemenu mappings in database
                    string accessToken = authToken[0].Replace("Bearer ", "");

                    if (!apiObject.ValidateToken(accessToken, ISDataAccess, false))
                    {
                        Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    }
                    else
                    {
                        // Call the API to create user
                        TokenParameters tokenData = apiObject.ParseToken(accessToken);
                        Response.StatusCode = (int)apiObject.CreateRealm(realm, accessToken);
                        return null;
                    }
                }
            }
            catch (Exception ex)
            {
                apiObject.LogError(ex, MethodBase.GetCurrentMethod().Name);
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            }

            return null;
        }

        /// <summary>
        /// Deletes realm of given name
        /// </summary>
        /// <param name="realmName">Realm name</param>
        /// <response code="204">If realm deleted successfully</response>
        /// <response code="500">If any error occured</response>
        /// <response code="401">If token not found or is invalid</response>
        [HttpDelete]
        [DisableRequestSizeLimit]
        public string DeleteRealm(string realmName)
        {
            try
            {
                // First fetch the token and pass same token data to server
                bool authHeaderPresent = Request.Headers.TryGetValue("Authorization", out var authToken);

                if (!authHeaderPresent)
                {
                    Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                }
                else
                {
                    // Validate the token
                    string accessToken = authToken[0].Replace("Bearer ", "");

                    if (!apiObject.ValidateToken(accessToken, ISDataAccess, false))
                    {
                        Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    }
                    else
                    {
                        // Call the API to delete realm
                        Response.StatusCode = (int)apiObject.DeleteRealm(realmName, accessToken);
                        return null;
                    }
                }
            }
            catch (Exception ex)
            {
                apiObject.LogError(ex, MethodBase.GetCurrentMethod().Name);
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            }

            return null;
        }

        /// <summary>
        /// Fetch users in given realm, as that of token passed
        /// </summary>
        /// <param name="realmname">Realm name whose users are to be fetched, if null users of token realm are fetched</param>
        /// <response code="200">If users fetched successfully</response>
        /// <response code="500">If any error occured</response>
        /// <response code="401">If token not found or is invalid</response>
        [HttpGet]
        public List<UserFetch> FetchUsers(string realmname)
        {
            try
            {
                // First fetch the token and pass same token data to server
                bool authHeaderPresent = Request.Headers.TryGetValue("Authorization", out var authToken);

                if (!authHeaderPresent)
                {
                    Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                }
                else
                {
                    // Validate the token then insert rolemenu mappings in database
                    string accessToken = authToken[0].Replace("Bearer ", "");

                    if (!apiObject.ValidateToken(accessToken, ISDataAccess, true))
                    {
                        Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(realmname))
                        {
                            TokenParameters tokenData = apiObject.ParseToken(accessToken);
                            realmname = tokenData.realm_name;
                        }

                        Responses eSuccessResponse;
                        string userDetails = ISDataAccess.FetchUsers(realmname, out eSuccessResponse);

                        if (eSuccessResponse == Responses.Success)
                        {
                            List<UserFetch> lstDetails = JsonConvert.DeserializeObject<List<UserFetch>>(userDetails, new JsonSerializerSettings() { NullValueHandling = NullValueHandling.Ignore });

                            if (lstDetails == null || lstDetails.Count == 0)
                                Response.StatusCode = (int)HttpStatusCode.NotFound;
                            else
                            {
                                return lstDetails;
                            }
                        }
                        else
                        {
                            if (eSuccessResponse == Responses.NotFound)
                                Response.StatusCode = (int)HttpStatusCode.NotFound;
                            else if (eSuccessResponse == Responses.AlreadyExists)
                                Response.StatusCode = (int)HttpStatusCode.Conflict;
                            else
                                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                apiObject.LogError(ex, MethodBase.GetCurrentMethod().Name);
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            }
            return null;
        }

        /// <summary>
        /// Sends an email of password-reset to registered email address from keycloak server
        /// </summary>
        /// <param name="email"></param>
        /// <returns>Status of success/failure</returns>
        /// <response code="204">If reset mail sent successfully</response>
        /// <response code="404">If user email not found</response>
        /// <response code="500">If any error occured</response>
        /// <response code="401">If token not found or is invalid</response>
        [HttpPost]
        public bool ResetPassword(string email)
        {
            try
            {
                // First fetch the token and pass same token data to server
                bool authHeaderPresent = Request.Headers.TryGetValue("Authorization", out var authToken);

                if (!authHeaderPresent)
                {
                    Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                }
                else
                {
                    // Validate the token then insert rolemenu mappings in database
                    string accessToken = authToken[0].Replace("Bearer ", "");

                    if (!apiObject.ValidateToken(accessToken, ISDataAccess, false))
                    {
                        Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    }
                    else
                    {
                        TokenParameters tokenData = apiObject.ParseToken(accessToken);

                        // Fetch user details from database based on email
                        string UserID = ISDataAccess.FetchUserID(email, null, true);

                        HttpStatusCode responseCode;
                        bool isSent = apiObject.SendResetPasswordLink(UserID, tokenData.client_id, accessToken, out responseCode);
                        Response.StatusCode = (int)responseCode;
                        return isSent;
                    }
                }
            }
            catch (Exception ex)
            {
                apiObject.LogError(ex, MethodBase.GetCurrentMethod().Name);
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            }
            return false;
        }

        /// <summary>
        /// Sends an email of password-reset to registered email address from keycloak server
        /// </summary>
        /// <param name="email"></param>
        /// <returns>Status of success/failure</returns>
        /// <response code="204">If reset mail sent successfully</response>
        /// <response code="404">If user email not found</response>
        /// <response code="500">If any error occured</response>
        /// <response code="401">If token not found or is invalid</response>
        [HttpPost]
        public string getUsetId(string email)
        {
            try
            {
                // First fetch the token and pass same token data to server
                bool authHeaderPresent = Request.Headers.TryGetValue("Authorization", out var authToken);

                if (!authHeaderPresent)
                {
                    Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                }
                else
                {
                    // Validate the token then insert rolemenu mappings in database
                    string accessToken = authToken[0].Replace("Bearer ", "");

                    if (!apiObject.ValidateToken(accessToken, ISDataAccess, false))
                    {
                        Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    }
                    else
                    {
                        TokenParameters tokenData = apiObject.ParseToken(accessToken);

                        // Fetch user details from database based on email
                        string UserID = ISDataAccess.FetchUserID(email, null, true);
                        return UserID;


                    }
                }
            }
            catch (Exception ex)
            {
                apiObject.LogError(ex, MethodBase.GetCurrentMethod().Name);
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            }
            return null;
        }

        [HttpPost]
        public string ResetUserPassword(PasswordRetrieve fp)
        {
            try
            {
                // First fetch the token and pass same token data to server
                bool authHeaderPresent = Request.Headers.TryGetValue("Authorization", out var authToken);

                if (!authHeaderPresent)
                {
                    Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                }
                else
                {
                    // Validate the token then insert rolemenu mappings in database
                    string accessToken = authToken[0].Replace("Bearer ", "");

                    if (!apiObject.ValidateToken(accessToken, ISDataAccess, false))
                    {
                        Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    }
                    else
                    {
                        TokenParameters tokenData = apiObject.ParseToken(accessToken);

                        HttpStatusCode responseCode;
                        string isSent = apiObject.ResetUserPassword(fp);
                        if (isSent == "1")
                            //Response.StatusCode = 1;
                        return isSent;
                    }
                }
            }
            catch (Exception ex)
            {
                apiObject.LogError(ex, MethodBase.GetCurrentMethod().Name);
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            }
            return null;
        }

        /// <summary>
        /// Fetches realm and username of the email id passed
        /// </summary>
        /// <param name="email">Email ID of user</param>
        /// <returns>Details if found</returns>
        /// <response code="200">If user fetched successfully</response>
        /// <response code="500">If any error occured</response>
        /// <response code="404">If user not found</response>
        [HttpGet]
        public UserRealm FetchRealm(string email)
        {
            try
            {
                HttpStatusCode DBResponse;
                string details = ISDataAccess.FetchRealmClientDetails(email, out DBResponse);

                if (DBResponse == HttpStatusCode.OK)
                {
                    List<UserRealm> lstDetails = JsonConvert.DeserializeObject<List<UserRealm>>(details, new JsonSerializerSettings() { NullValueHandling = NullValueHandling.Ignore });

                    if (lstDetails == null || lstDetails.Count == 0)
                        Response.StatusCode = (int)HttpStatusCode.NotFound;
                    else
                    {
                        return lstDetails[0];
                    }
                }
                else
                {
                    Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                }
            }
            catch (Exception ex)
            {
                apiObject.LogError(ex, MethodBase.GetCurrentMethod().Name);
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            }
            return null;
        }

        /// <summary>
        /// Update Realm Security Param with given details
        /// </summary>
        /// <param name="realm">Realm details structure</param>
        /// <response code="204">If realm security param updated successfully</response>
        /// <response code="500">If any error occured</response>
        /// <response code="401">If token not found or is invalid</response>
        [HttpPost]
        public string UpdateRealmSecurityParam(RealmSecurityParam realm)
        {
            try
            {
                // First fetch the token and pass same token data to server
                bool authHeaderPresent = Request.Headers.TryGetValue("Authorization", out var authToken);

                if (!authHeaderPresent)
                {
                    Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                }
                else
                {
                    // Validate the token then insert rolemenu mappings in database
                    string accessToken = authToken[0].Replace("Bearer ", "");

                    if (!apiObject.ValidateToken(accessToken, ISDataAccess, false))
                    {
                        Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    }
                    else
                    {
                        // Call the API to update  realm security param
                        TokenParameters tokenData = apiObject.ParseToken(accessToken);
                        Response.StatusCode = (int)apiObject.UpdateRealmSecurityParam(realm, accessToken);
                        return null;
                    }
                }
            }
            catch (Exception ex)
            {
                apiObject.LogError(ex, MethodBase.GetCurrentMethod().Name);
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            }

            return null;
        }

        /// <summary>
        /// Get Realm Security Param with given details
        /// </summary>
        /// <param name="realm">Realm details structure</param>
        /// <response code="200">If realm security param updated successfully</response>
        /// <response code="500">If any error occured</response>
        /// <response code="401">If token not found or is invalid</response>

        [HttpPost]
        public RealmSecurityParam FetchRealmSecurityParam(RealmSecurityParam realm)
        {
            try
            {
                // First fetch the token and pass same token data to server
                bool authHeaderPresent = Request.Headers.TryGetValue("Authorization", out var authToken);

                if (!authHeaderPresent)
                {
                    Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                }
                else
                {
                    // Validate the token then insert rolemenu mappings in database
                    string accessToken = authToken[0].Replace("Bearer ", "");

                    if (!apiObject.ValidateToken(accessToken, ISDataAccess, false))
                    {
                        Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    }
                    else
                    {
                        // Call the API to update  realm security param
                        TokenParameters tokenData = apiObject.ParseToken(accessToken);
                        realm = apiObject.FetchRealmSecurityParam(realm, accessToken);
                        Response.StatusCode = (int)HttpStatusCode.OK;

                        return realm;
                    }
                }
            }
            catch (Exception ex)
            {
                apiObject.LogError(ex, MethodBase.GetCurrentMethod().Name);
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            }

            return realm;
        }


        /// <summary>
        /// Set Password Policy Value with given details
        /// </summary>
        /// <param name="pass">Realm name</param>
        /// <response code="204">If Policy Set successfully</response>
        /// <response code="500">If any error occured</response>
        /// <response code="401">If token not found or is invalid</response>
        [HttpPost]
        public string SetPasswordPolicy(PasswordPolicy pass)
        {
            try
            {
                // First fetch the token and pass same token data to server
                bool authHeaderPresent = Request.Headers.TryGetValue("Authorization", out var authToken);

                if (!authHeaderPresent)
                {
                    Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                }
                else
                {
                    // Validate the token then insert rolemenu mappings in database
                    string accessToken = authToken[0].Replace("Bearer ", "");

                    if (!apiObject.ValidateToken(accessToken, ISDataAccess, false))
                    {
                        Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    }
                    else
                    {
                        // Call the API to create user
                        TokenParameters tokenData = apiObject.ParseToken(accessToken);
                        Response.StatusCode = (int)apiObject.SetPasswordPolicy(pass.realmname, pass.passwordPolicy, accessToken);
                        return null;
                    }
                }
            }
            catch (Exception ex)
            {
                apiObject.LogError(ex, MethodBase.GetCurrentMethod().Name);
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            }

            return null;
        }

        /// <summary>
        /// Fetches realm and username of the email id passed
        /// </summary>
        /// <param name="email">Email ID of user</param>
        /// <returns>Details if found</returns>
        /// <response code="200">If user fetched successfully</response>
        /// <response code="500">If any error occured</response>
        /// <response code="404">If user not found</response>
        /// 
        [HttpGet]
        public UserRealm FetchRealmFromUsername(string username)
        {
            try
            {
                HttpStatusCode DBResponse;
                string details = ISDataAccess.FetchRealmDetailsFromUsername(username, out DBResponse);

                if (DBResponse == HttpStatusCode.OK)
                {
                    List<UserRealm> lstDetails = JsonConvert.DeserializeObject<List<UserRealm>>(details, new JsonSerializerSettings() { NullValueHandling = NullValueHandling.Ignore });

                    if (lstDetails == null || lstDetails.Count == 0)
                        Response.StatusCode = (int)HttpStatusCode.NotFound;
                    else
                    {
                        return lstDetails[0];
                    }
                }
                else if (DBResponse == HttpStatusCode.NotFound)
                {
                    Response.StatusCode = (int)HttpStatusCode.NotFound;
                }
            }
            catch (Exception ex)
            {
                apiObject.LogError(ex, MethodBase.GetCurrentMethod().Name);
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            }
            return null;
        }

        /// <summary>
        /// Get Active Client User Current Session Count
        /// </summary>
        /// <response code="204">If realm security param updated successfully</response>
        /// <response code="500">If any error occured</response>
        /// <response code="401">If token not found or is invalid</response>
        [HttpGet]
        public string GetActiveLoginUserData()
        {
            try
            {
                // First fetch the token and pass same token data to server
                bool authHeaderPresent = Request.Headers.TryGetValue("Authorization", out var authToken);

                if (!authHeaderPresent)
                {
                    Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                }
                else
                {
                    // Validate the token then insert rolemenu mappings in database
                    string accessToken = authToken[0].Replace("Bearer ", "");

                    if (!apiObject.ValidateToken(accessToken, ISDataAccess, false))
                    {
                        Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    }
                    else
                    {
                        // Call the API to update  realm security param
                        TokenParameters tokenData = apiObject.ParseToken(accessToken);
                        var response = apiObject.FetchActiveLoginUserData(accessToken);
                        return response;
                    }
                }
            }
            catch (Exception ex)
            {
                apiObject.LogError(ex, MethodBase.GetCurrentMethod().Name);
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            }

            return null;
        }
    }
}