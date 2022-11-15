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
using Microsoft.VisualStudio.Web.CodeGeneration.Contracts.Messaging;
using Newtonsoft.Json;

namespace IdentityManagementAPIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientController : ControllerBase
    {
        private IConfiguration Configuration;
        private KeyCloakAPIs apiObject = null;
        private IdentityServerDataAccess ISDataAccess = new IdentityServerDataAccess();

        public ClientController(IConfiguration _configuration)
        {
            Configuration = _configuration;
            DefaultConnection connection = new DefaultConnection(Configuration);
            apiObject = new KeyCloakAPIs(Configuration);
        }

        /// <summary>
        /// Creates client with given details in the token realm
        /// </summary>
        /// <param name="clientDetails">Client details structure</param>
        /// <response code="201">If client created successfully</response>
        /// <response code="500">If any error occured</response>
        /// <response code="401">If token not found or is invalid</response>
        [HttpPost]
        [DisableRequestSizeLimit]
        public KeyCloakClientDetails Post(Client clientDetails)
        {
            try
            {
                // In service account role, add manage user rights in the client, so that reset password email can be sent
                clientDetails.serviceAccountsEnabled = true;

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
                        // Call the API to create client
                        string realmname = clientDetails.RealmName;
                        Response.StatusCode = (int)apiObject.CreateClient(clientDetails, accessToken);

                        if (Response.StatusCode == (int)HttpStatusCode.OK || Response.StatusCode == (int)HttpStatusCode.Created)
                        {
                            // Fetch client details and response back
                            Responses responseStatus;
                            string clientCredentials = ISDataAccess.FetchClientDetails(clientDetails.ClientID, realmname, out responseStatus);
                            if (responseStatus == Responses.Success && !string.IsNullOrEmpty(clientCredentials))
                            {
                                List<ClientDetails> lstDetails = JsonConvert.DeserializeObject<List<ClientDetails>>(clientCredentials);
                                KeyCloakClientDetails clientInfo = new KeyCloakClientDetails() { ID = lstDetails[0].ID, Client_ID = lstDetails[0].ClientID, Client_Secret = lstDetails[0].ClientSecret, Realm_ID = realmname };

                                // Also call function to assign manage-users role to service account user of the client
                                ISDataAccess.AssignRoletoServiceAccountUser(realmname, clientInfo.ID, clientInfo.Client_ID);

                                return clientInfo;
                            }
                        }
                        else
                        {
                            return null;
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
        /// Deletes client in given realm
        /// </summary>
        /// <param name="clientID">UID of client</param>
        /// <param name="realmName">Realm name</param>
        /// <response code="204">If client deleted successfully</response>
        /// <response code="500">If any error occured</response>
        /// <response code="401">If token not found or is invalid</response>
        [HttpDelete]
        public void Delete(string clientID, string realmName)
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
                        // Call the API to create client
                        Response.StatusCode = (int)apiObject.DeleteClient(clientID, realmName, accessToken);
                    }
                }
            }
            catch (Exception ex)
            {
                apiObject.LogError(ex, MethodBase.GetCurrentMethod().Name);
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            }

            return;
        }


        /// <summary>
        /// Updates client with given details in the token realm
        /// </summary>
        /// <param name="clientDetails">Client details structure</param>
        /// <response code="204">If client updated successfully</response>
        /// <response code="500">If any error occured</response>
        /// <response code="401">If token not found or is invalid</response>
        /// <response code="404">If client not found</response>
        [HttpPut]
        [DisableRequestSizeLimit]
        public string Put(Client clientDetails)
        {
            string message = string.Empty;
            try
            {
                // First fetch the token and pass same token data to server
                bool authHeaderPresent = Request.Headers.TryGetValue("Authorization", out var authToken);

                if (!authHeaderPresent)
                {
                    Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    message = "Unauthorized";
                }
                else
                {
                    // Validate the token then insert rolemenu mappings in database
                    string accessToken = authToken[0].Replace("Bearer ", "");

                    if (!apiObject.ValidateToken(accessToken, ISDataAccess, false))
                    {
                        Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                        message = "Unauthorized";
                    }
                    else
                    {
                        // Call the API to create client
                        Response.StatusCode = (int)apiObject.UpdateClient(clientDetails, accessToken);

                        switch (Response.StatusCode)
                        {
                            case (int)HttpStatusCode.OK:
                            case (int)HttpStatusCode.NoContent:
                                message = "Client updated successfully";
                                break;

                            case (int)HttpStatusCode.InternalServerError:
                                message = "Internal error Occured";
                                break;

                            case (int)HttpStatusCode.Conflict:
                                message = "Client already exists";
                                break;

                            case (int)HttpStatusCode.NotFound:
                                message = "Client not found";
                                break;
                        }


                        //if (Response.StatusCode == (int)HttpStatusCode.OK || Response.StatusCode == (int)HttpStatusCode.Created)
                        //{
                        //    // Fetch client details and response back
                        //    Responses responseStatus;
                        //    string clientCredentials = ISDataAccess.FetchClientDetails(clientDetails.ClientID, clientDetails.RealmName, out responseStatus);
                        //    if (responseStatus == Responses.Success && !string.IsNullOrEmpty(clientCredentials))
                        //    {
                        //        List<ClientDetails> lstDetails = JsonConvert.DeserializeObject<List<ClientDetails>>(clientCredentials);
                        //        KeyCloakClientInfo clientInfo = new KeyCloakClientInfo() { Client_ID = lstDetails[0].ClientID, Client_Secret = lstDetails[0].ClientSecret, Realm_ID = clientDetails.RealmName };
                        //        return clientInfo;
                        //    }
                        //}
                        //else
                        //{
                        //    return null;
                        //}
                    }
                }
            }
            catch (Exception ex)
            {
                apiObject.LogError(ex, MethodBase.GetCurrentMethod().Name);
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            }

            return message;
        }
    }
}
