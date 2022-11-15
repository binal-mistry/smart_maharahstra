using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Threading.Tasks;
using IdentityManagementAPIs.DataAccess;
using IdentityManagementAPIs.DataStructures;
using IdentityManagementAPIs.Model;
using IdentityManagementAPIs.Model.KeyCloak;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using CreateUserDetails = IdentityManagementAPIs.Model.KeyCloak.CreateUser;
using UserDetails = IdentityManagementAPIs.Model.KeyCloak.User;

namespace IdentityManagementAPIs.Controllers
{
    [Produces("application/json")]
    [Route("api/[controller]/{realmname}")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private IConfiguration Configuration;
        private KeyCloakAPIs apiObject = null;
        private IdentityServerDataAccess ISDataAccess = new IdentityServerDataAccess();

        public UserController(IConfiguration _configuration)
        {
            Configuration = _configuration;
            DefaultConnection connection = new DefaultConnection(Configuration);
            apiObject = new KeyCloakAPIs(Configuration);
        }

        /// <summary>
        /// Creates user with given details
        /// </summary>
        /// <param name="user">User details structure</param>
        /// <param name="realmname">Realmname in the URL</param>
        /// <response code="201">If user created successfully</response>
        /// <response code="500">If any error occured</response>
        /// <response code="401">If token not found or is invalid</response>
        [HttpPost]
        public string Post(string realmname, CreateUserDetails user)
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

                    if (!apiObject.ValidateToken(accessToken, ISDataAccess))
                    {
                        Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    }
                    else
                    {
                        // Call the API to create user
                        if (string.IsNullOrEmpty(realmname))
                        {
                            TokenParameters tokenData = apiObject.ParseToken(accessToken);
                            realmname = tokenData.realm_name;
                        }
                        else
                            realmname = realmname.Replace("realmname=", "");

                        HttpStatusCode responseCode;
                        string response = apiObject.CreateUserAsync(user, realmname, accessToken, out responseCode);

                        // Fetch userid from database and return back
                        if (responseCode == HttpStatusCode.OK || responseCode == HttpStatusCode.Created)
                        {
                            response = ISDataAccess.FetchUserID(user.UserName, realmname, false);

                            // Assign user roles
                            // we have ClientID, RealmID, rolename, fetch roleid

                            if (user.ClientRoles != null)
                            {
                                foreach (string ClientID in user.ClientRoles.Keys)
                                {
                                    string id = ISDataAccess.FetchClientID(ClientID, realmname);
                                    List<UserRoleMapping> lstMappings = new List<UserRoleMapping>();

                                    foreach (string rolename in user.ClientRoles[ClientID])
                                    {
                                        string roleid = ISDataAccess.FetchRoleID(rolename, id);
                                        lstMappings.Add(new UserRoleMapping() { id = roleid, name = rolename });
                                    }

                                    responseCode = apiObject.CreateUserRoleMapping(response, id, realmname, lstMappings, accessToken);
                                }
                            }


                        }
                        else
                        {
                            Response.StatusCode = (int)responseCode;
                        }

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

        /// <summary>
        /// Fetches details of UserID 
        /// </summary>
        /// <param name="UserID">ID of user whose details are to be fetched, if not passed, then token details are fetched from User</param>
        /// <param name="realmname">Realmname in the URL</param>
        /// <response code="200">OK</response>
        /// <response code="500">If any error occured</response>
        /// <response code="401">If token not found or is invalid</response>
        /// <response code="404">If user not found</response>
        [HttpGet]
        // Fetch user details of userid passed in the request, or user in the token
        public UserFetch Get(string realmname, string Username)
        {
            try
            {
                //Validate and parse token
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

                    if (!apiObject.ValidateToken(accessToken, ISDataAccess))
                    {
                        Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    }
                    else
                    {
                        string userID = string.Empty;
                        // If userid not passed in the request, then fetch from the token
                        if (string.IsNullOrEmpty(Username))
                        {
                            TokenParameters tokenParams = apiObject.ParseToken(accessToken);

                            if (tokenParams != null)
                            {
                                userID = tokenParams.user_id;
                            }
                            else
                            {
                                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                            }
                        }
                        else
                        {
                            userID = ISDataAccess.FetchUserID(Username, realmname, false);
                        }

                        // Fetch details from database
                        Responses eSuccessResponse = Responses.Success;
                        string userDetails = ISDataAccess.FetchUserDetails(userID, out eSuccessResponse);

                        if (eSuccessResponse == Responses.Success)
                        {
                            List<UserFetch> lstDetails = JsonConvert.DeserializeObject<List<UserFetch>>(userDetails, new JsonSerializerSettings() { NullValueHandling = NullValueHandling.Ignore});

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
                }
            }
            catch (Exception ex)
            {
                apiObject.LogError(ex, MethodBase.GetCurrentMethod().Name);
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                return null;
            }

            return null;
        }

        /// <summary>
        /// Updates user details as per given ID
        /// </summary>
        /// <param name="userData">User details to update</param>
        /// <param name="realmname">Realmname in the URL</param>
        /// <response code="204">On Successful update</response>
        /// <response code="500">If any error occured</response>
        /// <response code="401">If token not found or is invalid</response>
        [HttpPut]
        public string Put(string realmname, UserDetails userData)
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

                    if (!apiObject.ValidateToken(accessToken, ISDataAccess))
                    {
                        Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    }
                    else
                    {
                        // Call the API to update user
                        TokenParameters tokenData = apiObject.ParseToken(accessToken);
                        if (string.IsNullOrEmpty(realmname))
                        {
                            realmname = tokenData.realm_name;
                        }
                        else
                        {
                            realmname = realmname.Replace("realmname=", "");
                            tokenData.realm_name = realmname; 
                        }

                        HttpStatusCode responseCode;

                        if (userData.ClientRoles != null && userData.ClientRoles.Count > 0)
                        {
                            // Delete Roles 
                            responseCode = DeleteRole(tokenData, userData, accessToken);
                        }
                        // Update User Details 
                        //userData.Id = UserID;

                        string response = apiObject.UpdateUser(userData, realmname, accessToken, out responseCode);
                        Response.StatusCode = (int)responseCode;

                        //// Fetch userid from database and return back
                        if ((responseCode == HttpStatusCode.OK || responseCode == HttpStatusCode.NoContent) &&
                            (userData.ClientRoles != null && userData.ClientRoles.Count > 0))
                        {
                            // Assign user roles 
                                
                            //apiObject.CreateUserRoleMapping(userData.Id, id, tokenData.realm_name, lstMappings, accessToken);
                                
                            responseCode = AssignRole(userData.ClientRoles, userData.Id, realmname, accessToken);
                        }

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

        /// <summary>
        /// Deletes a user of given UserID
        /// </summary>
        /// <response code="200">OK</response>
        /// <response code="500">If any error occured</response>
        /// <response code="401">If token not found or is invalid</response>
        [HttpDelete]
        public string Delete(string realmname, string UserID)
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

                    if (!apiObject.ValidateToken(accessToken, ISDataAccess))
                    {
                        Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    }
                    else
                    {
                        // Call the API to update user
                        if(string.IsNullOrEmpty(realmname))
                        {
                            TokenParameters tokenData = apiObject.ParseToken(accessToken);
                            realmname = tokenData.realm_name;
                        }
                        else
                            realmname = realmname.Replace("realmname=", "");

                        return apiObject.DeleteUser(UserID, realmname, accessToken);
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

        private HttpStatusCode AssignRole(Dictionary<string, List<string>> ClientRoles, string userDataid, string realmname, string accessToken) 
        {
            HttpStatusCode responseCode = new HttpStatusCode();

            // We have ClientID, RealmID, rolename, fetch roleid
            if (ClientRoles != null)
            {
                foreach (string ClientID in ClientRoles.Keys)
                {
                    string id = ISDataAccess.FetchClientID(ClientID, realmname);
                    List<UserRoleMapping> lstMappings = new List<UserRoleMapping>();

                    foreach (string rolename in ClientRoles[ClientID])
                    {
                        string roleid = ISDataAccess.FetchRoleID(rolename, id);
                        lstMappings.Add(new UserRoleMapping() { id = roleid, name = rolename });
                    }

                    responseCode = apiObject.CreateUserRoleMapping(userDataid, id, realmname, lstMappings, accessToken);
                }
            }

            return responseCode;
        }

        private HttpStatusCode DeleteRole(TokenParameters tokenData, UserDetails userData,  string accessToken)
        {
            HttpStatusCode responseCode = new HttpStatusCode();

            Responses eSuccessResponse;
            List<UserFetch> lstDetails = null;
            
            // Fatch UserPrevious ClientRole from DataBase
            string userDetails = ISDataAccess.FetchUsers(tokenData.realm_name, out eSuccessResponse);

            if (eSuccessResponse == Responses.Success)
            {
                lstDetails = JsonConvert.DeserializeObject<List<UserFetch>>(userDetails, new JsonSerializerSettings() { NullValueHandling = NullValueHandling.Ignore });

            }

            lstDetails = lstDetails.Where(x => x.Id == userData.Id).ToList();


            if (lstDetails.Count > 0)
            {
                Dictionary<string, List<string>> PreviousClientRoles = null;
                if (lstDetails[0].ClientRoles != null)
                {
                    PreviousClientRoles = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(lstDetails[0].ClientRoles);
                    // Delete all user role assignment
                    foreach (string ClientID in PreviousClientRoles.Keys)
                    {
                        string id = ISDataAccess.FetchClientID(ClientID, tokenData.realm_name);
                        List<UserRoleMapping> lstMappings = new List<UserRoleMapping>();

                        foreach (string rolename in PreviousClientRoles[ClientID])
                        {
                            string roleid = ISDataAccess.FetchRoleID(rolename, id);
                            lstMappings.Add(new UserRoleMapping() { id = roleid, name = rolename });
                        }

                        responseCode = apiObject.DeleteUserRoleMapping(userData.Id, id, tokenData.realm_name, lstMappings, accessToken);
                    }

                }
             
            }
            return responseCode;
       
        }
}
}
