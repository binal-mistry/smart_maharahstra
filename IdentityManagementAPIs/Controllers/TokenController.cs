using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Security.Cryptography.Xml;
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
using Newtonsoft.Json.Linq;

namespace IdentityManagementAPIs.Controllers
{
    [Produces("application/json")]
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class TokenController : ControllerBase
    {
        private IConfiguration Configuration;
        private KeyCloakAPIs apiObject = null;
        private IdentityServerDataAccess ISDataAccess = new IdentityServerDataAccess();

        public TokenController(IConfiguration _configuration)
        {
            Configuration = _configuration;
            DefaultConnection connection = new DefaultConnection(Configuration);
            apiObject = new KeyCloakAPIs(Configuration);
        }

        /// <summary>
        /// Generates access token from the user and client credentials passed
        /// </summary>
        /// <param name="loginDetails">Details of user and client</param>
        /// <response code="200">OK</response>
        /// <response code="500">If any error occured</response>
        /// <response code="401">If token not found or is invalid</response>
        [HttpPost]
        //[Authorize]
        public TokenResponse GenerateAccess(UserLoginDetails loginDetails)
        {
            try
            {
                // Call KeyCloak API to validate user and generate token
                TokenResponse response = apiObject.GetAccessToken(loginDetails).Result;                
                //int a = 0;
                //int test = 10 / a;

                if (response.StatusCode != HttpStatusCode.OK)
                {
                    // check no of login attempt of user added by sunny raval 03-11-2020 
                    string userID = string.Empty;
                    userID = ISDataAccess.FetchUserID(loginDetails.Username, null, false);

                    //Get no of login attempt of user.
                    LoginAttempt userattemptdetect = apiObject.IsUserLocked(loginDetails, userID);                    
                    if (userattemptdetect.disabled == true)
                    {
                        response.userloginattempt = userattemptdetect;
                        Response.StatusCode = (int)HttpStatusCode.Locked;
                        response.Message = "User is locked.";
                            response.StatusCode = HttpStatusCode.Locked;
                    }
                    else
                    {

                        Response.StatusCode = (int)response.StatusCode;
                    }
                }

                return response;
            }
            catch (Exception ex)
            {                
                apiObject.LogError(ex, MethodBase.GetCurrentMethod().Name);
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;                
                return null;
            }
        }

        /// <summary>
        /// Generates access token from user email address
        /// </summary>
        /// <param name="userDetails">Details of user</param>
        /// <response code="200">OK</response>
        /// <response code="500">If any error occured</response>
        /// <response code="401">If token not found or is invalid</response>
        [HttpPost]
        public TokenResponse ValidateUserfromEmail(LoginDetails userDetails)
        {
            try
            {
                // Fetch client details from database of given user's email address
                HttpStatusCode getResponse;
                string clientDetails = ISDataAccess.FetchRealmClientDetails(userDetails.Email, out getResponse);

                Console.WriteLine("Inside ValidateUserfromEmail");

                if (!string.IsNullOrEmpty(clientDetails) && getResponse == HttpStatusCode.OK)
                {
                    List<UserClientInfo> lstDetails = JsonConvert.DeserializeObject<List<UserClientInfo>>(clientDetails);

                    UserLoginDetails loginDetails = new UserLoginDetails();
                    loginDetails.Client_ID = lstDetails[0].Client_ID;
                    loginDetails.Client_Secret = lstDetails[0].Client_Secret;
                    loginDetails.Realm_ID = lstDetails[0].Realm_Name;
                    loginDetails.Username = lstDetails[0].Username;
                    loginDetails.Password = userDetails.Password;
                    loginDetails.Grant_Type = "password";

                    // Call KeyCloak API to validate user and generate token
                    TokenResponse response = apiObject.GetAccessToken(loginDetails).Result;
                    if (response.StatusCode != HttpStatusCode.OK)
                    {
                        // check no of login attempt of user added by sunny raval 03-11-2020 
                        string userID = string.Empty;
                        userID = ISDataAccess.FetchUserID(userDetails.Email, null, true);

                        //Get no of login attempt of user.
                        LoginAttempt userattemptdetect = apiObject.IsUserLocked(loginDetails, userID);

                        if (userattemptdetect.disabled == true)
                        {
                            response.userloginattempt = userattemptdetect;
                            Response.StatusCode = (int)HttpStatusCode.Locked;
                            response.Message = "User is locked.";
                            response.StatusCode = HttpStatusCode.Locked;
                        }
                        else
                        {
                            Response.StatusCode = (int)response.StatusCode;
                        }
                    }
                    else
                    {
                        // Fetch any active Users sessions are there or not
                        if (userDetails.checkCurrentActiveSessions == true)
                        {
                            // check no of login attempt of user added by sunny raval 03-11-2020 
                            string userID = string.Empty;
                            userID = ISDataAccess.FetchUserID(userDetails.Email, null, true);

                            List<UserSession> userSessions = apiObject.FetchUserSessions(userID, loginDetails.Realm_ID, string.Empty);
                            if (userSessions != null && userSessions.Count > 1)
                            {
                                response.StatusCode = HttpStatusCode.NotAcceptable;
                                Response.StatusCode = (int)HttpStatusCode.NotAcceptable;
                                response.Message = "User is already active";

                                TokenModel model = new TokenModel();
                                model.Access_Token = response.AccessToken;
                                model.Refresh_Token = response.RefreshToken;
                                model.Client_ID = loginDetails.Client_ID;
                                model.Client_Secret = loginDetails.Client_Secret;
                                model.Realm_ID = loginDetails.Realm_ID;

                                apiObject.Logout(model);
                            }
                        }
                    }

                    return response;
                }
                else
                {
                    Response.StatusCode = (int)getResponse;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("---Inside ValidateUserfromEmail Exception Message---:::", ex.Message);
                Console.WriteLine("---Inside ValidateUserfromEmail Exception StackTrace---:::", ex.StackTrace);
                //apiObject.LogError(ex, MethodBase.GetCurrentMethod().Name);
                //Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            }
            return null;
        }

        /// <summary>
        /// Generates access token from the refresh token
        /// </summary>
        /// <param name="tokenModel">Token data</param>
        /// <response code="200">OK</response>
        /// <response code="500">If any error occured</response>
        /// <response code="401">If token not found or is invalid</response>
        [HttpPost]
        public TokenResponse RefreshAccess(TokenModel tokenModel)
        {
            try
            {
                // Call KeyCloak API to generate access token from refresh token
                TokenResponse response = apiObject.RefreshAccessToken(tokenModel).Result;

                if (response.StatusCode != HttpStatusCode.OK)
                {
                    Response.StatusCode = (int)response.StatusCode;
                }

                return response;
            }
            catch (Exception ex)
            {
                apiObject.LogError(ex, MethodBase.GetCurrentMethod().Name);
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;

                Console.WriteLine("Exception: " + ex.Message + ", StackTrace: " + ex.StackTrace);

                return null;
            }
        }

        /// <summary>
        /// Takes back access and refresh token, logs user out
        /// </summary>
        /// <response code="204">Token Revoked Successfully</response>
        /// <response code="500">If any error occured</response>
        /// <response code="401">If token not found or is invalid</response>
        [HttpPost]
        public void Revoke(TokenModel tokenModel)
        {
            try
            {
                HttpStatusCode StatusCode = apiObject.Logout(tokenModel);

                Response.StatusCode = (int)StatusCode;
            }
            catch (Exception ex)
            {
                apiObject.LogError(ex, MethodBase.GetCurrentMethod().Name);
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            }
        }

        /// <summary>
        /// Logout user of the token from all active sessions
        /// </summary>
        /// <response code="204">Successful logout and all tokens are revoked</response>
        /// <response code="500">If any error occured</response>
        /// <response code="404">If user not found</response>
        /// <response code="401">Token invalid</response>
        [HttpPost]
        public void LogoutAllUserLogins(LoginDetails userDetails)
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
                    string accessToken = authToken[0].Replace("Bearer ", "");
                    TokenParameters tokenParam = apiObject.ParseToken(accessToken);

                    HttpStatusCode getResponse;
                    string UserID = string.Empty;
                    string RealmName = string.Empty;
                   

                    if (string.IsNullOrEmpty(userDetails.Email))
                    {
                        if (tokenParam != null)
                        {
                         
                            if (string.IsNullOrEmpty(UserID))
                                UserID = tokenParam.user_id;

                             
                                RealmName = tokenParam.realm_name;
                        }

                    }
                    else
                    {

                        // Fetch User Realm Name and its details via Email 
                        string clientDetails = ISDataAccess.FetchRealmClientDetails(userDetails.Email, out getResponse);

                        if (!string.IsNullOrEmpty(clientDetails) && getResponse == HttpStatusCode.OK)
                        {
                            List<UserClientInfo> lstDetails = JsonConvert.DeserializeObject<List<UserClientInfo>>(clientDetails);
                            RealmName = lstDetails[0].Realm_Name;
                            UserID = lstDetails[0].UserID;

                        }
                    }



                        HttpStatusCode StatusCode = apiObject.LogoutAllSessions(RealmName, UserID, accessToken);

                        Response.StatusCode = (int)StatusCode;
                    }
                
            }
            catch (Exception ex)
            {
                apiObject.LogError(ex, MethodBase.GetCurrentMethod().Name);
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            }
        }

        /// <summary>
        /// Validates the token
        /// </summary>
        /// <param name="tokenModel">Token details including realm id and client details</param>
        /// <returns>Http status code of authorized or not </returns>
        /// <response code = "200">Token Valid</response>
        /// <response code = "401">Token Invalid</response>

        [HttpPost]
        public void Validate(TokenModel tokenModel)
        {
            try
            {
                bool isActive = apiObject.IntrospectToken(tokenModel.Client_ID, tokenModel.Client_Secret, tokenModel.Access_Token, tokenModel.Realm_ID);

                if (isActive)
                    Response.StatusCode = (int)HttpStatusCode.OK;
                else
                    Response.StatusCode = (int)HttpStatusCode.Unauthorized;
            }
            catch (Exception ex)
            {
                apiObject.LogError(ex, MethodBase.GetCurrentMethod().Name);
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            }
        }
    }
}
