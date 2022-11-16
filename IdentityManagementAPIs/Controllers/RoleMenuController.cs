using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Reflection;
using IdentityManagementAPIs.DataAccess;
using IdentityManagementAPIs.DataStructures;
using IdentityManagementAPIs.Model;
using IdentityManagementAPIs.Model.KeyCloak;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.VisualStudio.Web.CodeGeneration.Contracts.Messaging;
using Newtonsoft.Json;

namespace IdentityManagementAPIs.Controllers
{
    [Produces("application/json")]
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class RoleMenuController : ControllerBase
    {
        private IConfiguration Configuration;
        private KeyCloakAPIs apiObject = null;
        private IdentityServerDataAccess ISDataAccess = new IdentityServerDataAccess();

        public RoleMenuController(IConfiguration _configuration)
        {
            Configuration = _configuration;
            DefaultConnection connection = new DefaultConnection(Configuration);
            apiObject = new KeyCloakAPIs(Configuration);
        }

        /// <summary>
        /// Fetches role menu mapping of user and client of the token
        /// </summary>
        /// <response code="200">OK</response>
        /// <response code="500">If any error occured</response>
        /// <response code="401">If token not found or is invalid</response>
        [HttpGet]
        public List<RoleMenuMapping> FetchRoleMenuMappingsofClientUser(string ClientID, string UserID)
        {
            try
            {
                // From token, fetch client info, and from the client fetch roles and then fetch rolemappings
                // First fetch the token and validate
                bool authHeaderPresent = Request.Headers.TryGetValue("Authorization", out var authToken);
                string message = string.Empty;

                if (!authHeaderPresent)
                {
                    Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    message = "Unauthorized";
                }
                else
                {
                    // Validate the token then insert menus in database
                    string accessToken = authToken[0].Replace("Bearer ", "");
                    if (!apiObject.ValidateToken(accessToken, ISDataAccess))
                    {
                        // Token has expired, send response of invalid token
                        Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                        message = "Unauthorized";
                    }
                    else
                    {
                        TokenParameters tokenParam = apiObject.ParseToken(accessToken);

                        if (tokenParam != null)
                        {
                            // Fetch role of given client from the token..
                            //string roleid = tokenParam.resource_access.ClientRoles
                            Responses getResponse;
                            if (string.IsNullOrEmpty(UserID))
                                UserID = tokenParam.user_id;

                            if (string.IsNullOrEmpty(ClientID))
                                ClientID = tokenParam.client_id;

                            string roleMenuData = ISDataAccess.FetchRoleMenuAssignedtoUser(ClientID, UserID, out getResponse);

                            if (getResponse == Responses.Success)
                            {
                                List<RoleMenuMapping> lstMapping = JsonConvert.DeserializeObject<List<RoleMenuMapping>>(roleMenuData);
                                return lstMapping;
                            }
                            else
                            {
                                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                            }
                        }
                        else
                        {
                            Response.StatusCode = (int)HttpStatusCode.Unauthorized;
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
        /// Fetches role menu mapping of client and specific Role if given
        /// </summary>
        /// <param name="ClientID">ClientID</param>
        /// <param name="RoleID">RoleID</param>
        /// <response code="200">OK</response>
        /// <response code="500">If any error occured</response>
        /// <response code="401">If token not found or is invalid</response>
        [HttpGet]
        public List<RoleMenuMapping> FetchRoleMenuMappingsofClient(string ClientID, string RoleID)
        {
            try
            {
                // From token, fetch client info, and from the client fetch roles and then fetch rolemappings
                // First fetch the token and validate
                bool authHeaderPresent = Request.Headers.TryGetValue("Authorization", out var authToken);
                string message = string.Empty;

                if (!authHeaderPresent)
                {
                    Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    message = "Unauthorized";
                }
                else
                {
                    // Validate the token then insert menus in database
                    string accessToken = authToken[0].Replace("Bearer ", "");
                    if (!apiObject.ValidateToken(accessToken, ISDataAccess))
                    {
                        // Token has expired, send response of invalid token
                        Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                        message = "Unauthorized";
                    }
                    else
                    {
                        TokenParameters tokenParam = apiObject.ParseToken(accessToken);

                        if (tokenParam != null)
                        {
                            // Fetch role of given client from the token..
                            //string roleid = tokenParam.resource_access.ClientRoles
                            Responses getResponse;
                            if (string.IsNullOrEmpty(ClientID))
                                ClientID = tokenParam.client_id;

                            string RealmID = tokenParam.realm_name;
                            string roleMenuData = ISDataAccess.FetchRoleMenuofClient(ClientID, RealmID, RoleID, out getResponse);

                            if (getResponse == Responses.Success)
                            {
                                List<RoleMenuMapping> lstMapping = JsonConvert.DeserializeObject<List<RoleMenuMapping>>(roleMenuData);
                                return lstMapping;
                            }
                            else
                            {
                                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                            }
                        }
                        else
                        {
                            Response.StatusCode = (int)HttpStatusCode.Unauthorized;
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
        /// Creates menu in the given client 
        /// </summary>
        /// <param name="menuModel">Menu details</param>
        /// <response code="201">If menu is created successfull</response>
        /// <response code="500">If any error occured</response>
        /// <response code="401">If token not found or is invalid</response>
        [HttpPost]
        public string CreateMenu(Menu menuModel)
        {
            try
            {
                // First fetch the token and pass same token data to server
                bool authHeaderPresent = Request.Headers.TryGetValue("Authorization", out var authToken);
                string message = string.Empty;

                if (!authHeaderPresent)
                {
                    Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    message = "Unauthorized";
                }
                else
                {
                    // Validate the token then insert menus in database
                    string accessToken = authToken[0].Replace("Bearer ", "");

                    if (!apiObject.ValidateToken(accessToken, ISDataAccess))
                    {
                        // Token has expired, send response of invalid token
                        Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                        message = "Unauthorized";
                    }
                    else
                    {
                        Responses response = ISDataAccess.InsertMenu(menuModel);

                        switch (response)
                        {
                            case Responses.Success:
                                Response.StatusCode = (int)HttpStatusCode.Created;
                                message = "Menu inserted successfully";
                                break;

                            case Responses.FailOnError:
                                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                                message = "Internal Error Occured";
                                break;

                            case Responses.AlreadyExists:
                                Response.StatusCode = (int)HttpStatusCode.Conflict;
                                message = "Menu already exists";
                                break;

                            case Responses.NotFound:
                                Response.StatusCode = (int)HttpStatusCode.NotFound;
                                message = "Client or Realm not found";
                                break;
                        }
                    }
                }

                return message;
            }
            catch (Exception ex)
            {
                apiObject.LogError(ex, MethodBase.GetCurrentMethod().Name);
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                return null;
            }
        }


        /// <summary>
        /// Creates menu in the given client return menuid
        /// </summary>
        /// <param name="menuModel">Menu details</param>
        /// <response code="201">If menu is created successfull</response>
        /// <response code="500">If any error occured</response>
        /// <response code="401">If token not found or is invalid</response>
        [HttpPost]
        public string CreateMenuReturnMenuID(Menu menuModel)
        {
            try
            {
                // First fetch the token and pass same token data to server
                bool authHeaderPresent = Request.Headers.TryGetValue("Authorization", out var authToken);
                string message = string.Empty;

                if (!authHeaderPresent)
                {
                    Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    message = "Unauthorized";
                }
                else
                {
                    // Validate the token then insert menus in database
                    string accessToken = authToken[0].Replace("Bearer ", "");

                    if (!apiObject.ValidateToken(accessToken, ISDataAccess))
                    {
                        // Token has expired, send response of invalid token
                        Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                        message = "Unauthorized";
                    }
                    else
                    {
                        int menuID;
                        Responses response = ISDataAccess.InsertMenuReturnID(menuModel, out menuID);

                        switch (response)
                        {
                            case Responses.Success:
                                Response.StatusCode = (int)HttpStatusCode.Created;
                                message = Convert.ToString(menuID);
                                break;

                            case Responses.FailOnError:
                                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                                message = Convert.ToString(menuID);
                                break;

                            case Responses.AlreadyExists:
                                Response.StatusCode = (int)HttpStatusCode.Conflict;
                                message = Convert.ToString(menuID);
                                break;

                            case Responses.NotFound:
                                Response.StatusCode = (int)HttpStatusCode.NotFound;
                                message = "Client or Realm not found";
                                break;
                        }
                    }
                }

                return message;
            }
            catch (Exception ex)
            {
                apiObject.LogError(ex, MethodBase.GetCurrentMethod().Name);
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                return null;
            }
        }

        /// <summary>
        /// Updates menu details of given MenuID
        /// </summary>
        /// <param name="menuModel">Details to update</param>
        /// <returns></returns>
        /// <response code="200">If menu is updated successfully</response>
        /// <response code="409">If given menu name is conflicting with another menu of same client</response>
        /// <response code="500">If any error occured</response>
        /// <response code="401">If token not found or is invalid</response>
        [HttpPut]
        public string UpdateMenu(Menu menuModel)
        {
            try
            {
                // First fetch the token and pass same token data to server
                bool authHeaderPresent = Request.Headers.TryGetValue("Authorization", out var authToken);
                string message = string.Empty;

                if (!authHeaderPresent)
                {
                    Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    message = "Unauthorized";
                }
                else
                {
                    // Validate the token then insert menus in database
                    string accessToken = authToken[0].Replace("Bearer ", "");

                    if (!apiObject.ValidateToken(accessToken, ISDataAccess))
                    {
                        // Token has expired, send response of invalid token
                        Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                        message = "Unauthorized";
                    }
                    else
                    {
                        Responses response = ISDataAccess.UpdateMenu(menuModel);

                        switch (response)
                        {
                            case Responses.Success:
                                Response.StatusCode = (int)HttpStatusCode.Created;
                                message = "Menu updated successfully";
                                break;

                            case Responses.FailOnError:
                                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                                message = "Internal Error Occured";
                                break;

                            case Responses.AlreadyExists:
                                Response.StatusCode = (int)HttpStatusCode.Conflict;
                                message = "Menu already exists";
                                break;

                            case Responses.NotFound:
                                Response.StatusCode = (int)HttpStatusCode.NotFound;
                                message = "Menu not found";
                                break;
                        }
                    }
                }

                return message;
            }
            catch (Exception ex)
            {
                apiObject.LogError(ex, MethodBase.GetCurrentMethod().Name);
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                return null;
            }
        }

        /// <summary>
        /// Deletes menu 
        /// </summary>
        /// <param name="MenuID">MenuID</param>
        /// <returns></returns>
        /// <response code="200">If menu is deleted successfully</response>
        /// <response code="409">If given menu name is conflicting with another menu of same client</response>
        /// <response code="500">If any error occured</response>
        /// <response code="401">If token not found or is invalid</response>
        [HttpDelete]
        public string DeleteMenu(int MenuID)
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

                    if (!apiObject.ValidateToken(accessToken, ISDataAccess))
                    {
                        // Token has expired, send response of invalid token
                        Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                        message = "Unauthorized";
                    }
                    else
                    {
                        Responses response = ISDataAccess.DeleteMenu(MenuID);

                        switch (response)
                        {
                            case Responses.Success:
                                Response.StatusCode = (int)HttpStatusCode.OK;
                                message = "Menu deactivated successfully";
                                break;

                            case Responses.FailOnError:
                                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                                message = "Internal Error Occured";
                                break;

                            case Responses.NotFound:
                                Response.StatusCode = (int)HttpStatusCode.NotFound;
                                message = "Menu not found";
                                break;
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
            return message;
        }

        /// <summary>
        /// Fetches menus assigned to specific client
        /// </summary>
        /// <param name="ClientID">ID of client, if not passed then CientID from the token is accessed</param>
        /// <response code="200">OK</response>
        /// <response code="500">If any error occured</response>
        /// <response code="401">If token not found or is invalid</response>
        [HttpGet]
        public List<ClientMenus> FetchClientMenus(string ClientID, string RealmID)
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
                        // Parse token and fetch details
                        TokenParameters tokenParams = apiObject.ParseToken(accessToken);

                        if (string.IsNullOrEmpty(ClientID))
                            ClientID = tokenParams.client_id; // ClientID of the token

                        if (string.IsNullOrEmpty(RealmID))
                            RealmID = tokenParams.realm_name; // RealmID of the token

                        Responses eSuccessResponse = Responses.Success;

                        string menus = ISDataAccess.FetchMenuofClient(RealmID, ClientID, out eSuccessResponse);
                        if (eSuccessResponse == Responses.Success)
                        {
                            List<ClientMenus> lstMenus = JsonConvert.DeserializeObject<List<ClientMenus>>(menus);
                            return lstMenus;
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

        #region RoleMenu
        /// <summary>
        /// Creates role menu mapping of user and client of the token
        /// </summary>
        /// <response code="201">If mapping created successfully</response>
        /// <response code="500">If any error occured</response>
        /// <response code="401">If token not found or is invalid</response>
        [HttpPost]
        public string CreateRoleMappings(List<RoleMenuMapping> lstRoleMenuModel)
        {
            try
            {
                // First fetch the token and pass same token data to server
                bool authHeaderPresent = Request.Headers.TryGetValue("Authorization", out var authToken);
                string message = string.Empty;

                if (!authHeaderPresent)
                {
                    Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    message = "Unauthorized";
                }
                else
                {
                    // Validate the token then insert rolemenu mappings in database
                    string accessToken = authToken[0].Replace("Bearer ", "");

                    if (!apiObject.ValidateToken(accessToken, ISDataAccess))
                    {
                        // Token has expired, send response of invalid token
                        Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                        message = "Unauthorized";
                    }
                    else
                    {
                        bool isExit = false;
                        foreach (RoleMenuMapping roleMenuModel in lstRoleMenuModel)
                        {
                            if (!isExit)
                            {
                                Responses response = ISDataAccess.InsertRoleMenuMappings(roleMenuModel);

                                switch (response)
                                {
                                    case Responses.Success:
                                        Response.StatusCode = (int)HttpStatusCode.Created;
                                        message = "Role menu inserted successfully";
                                        break;

                                    case Responses.FailOnError:
                                        Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                                        message = "Internal Error Occured";
                                        isExit = true;
                                        break;

                                    case Responses.AlreadyExists:
                                        Response.StatusCode = (int)HttpStatusCode.Conflict;
                                        message = "Role menu already exists";
                                        break;
                                }
                            }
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

            return string.Empty;
        }

        /// <summary>
        /// Creates custom user menu mapping of user and client of the token
        /// </summary>
        /// <response code="201">If mapping created successfully</response>
        /// <response code="500">If any error occured</response>
        /// <response code="401">If token not found or is invalid</response>
        [HttpPost]
        public string CreateCustomUserMenuMappings(List<UserMenuMapping> lstUserMenuModel)
        {
            try
            {
                // First fetch the token and pass same token data to server
                bool authHeaderPresent = Request.Headers.TryGetValue("Authorization", out var authToken);
                string message = string.Empty;

                if (!authHeaderPresent)
                {
                    Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    message = "Unauthorized";
                }
                else
                {
                    // Validate the token then insert rolemenu mappings in database
                    string accessToken = authToken[0].Replace("Bearer ", "");

                    if (!apiObject.ValidateToken(accessToken, ISDataAccess))
                    {
                        // Token has expired, send response of invalid token
                        Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                        message = "Unauthorized";
                    }
                    else
                    {
                        bool isExit = false;
                        foreach (UserMenuMapping userMenuModel in lstUserMenuModel)
                        {
                            if (!isExit)
                            {
                                Responses response = ISDataAccess.InsertUserMenuMappings(userMenuModel);

                                switch (response)
                                {
                                    case Responses.Success:
                                        Response.StatusCode = (int)HttpStatusCode.Created;
                                        message = "User menu inserted successfully";
                                        break;

                                    case Responses.FailOnError:
                                        Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                                        message = "Internal Error Occured";
                                        isExit = true;
                                        break;

                                    case Responses.AlreadyExists:
                                        Response.StatusCode = (int)HttpStatusCode.Conflict;
                                        message = "User menu already exists";
                                        break;
                                }
                            }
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

            return string.Empty;
        }


        /// <summary>
        /// Updates role menu mapping of given id
        /// </summary>
        /// <param name="lstRoleMenuModel"></param>
        /// <response code="200">If mapping updated successfully</response>
        /// <response code="404">If role mapping not found</response>
        /// <response code="409">If conflicts with existing entries</response>
        /// <response code="500">If any error occured</response>
        /// <response code="401">If token not found or is invalid</response>
        [HttpPut]
        public string UpdateRoleMappings(List<RoleMenuMapping> lstRoleMenuModel)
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

                    if (!apiObject.ValidateToken(accessToken, ISDataAccess))
                    {
                        // Token has expired, send response of invalid token
                        Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                        message = "Unauthorized";
                    }
                    else
                    {
                        // First delete all role menu mappings
                        ISDataAccess.DeleteRoleMenuMappings(lstRoleMenuModel[0].RoleID);

                        bool isExit = false;
                        foreach (RoleMenuMapping roleMenuModel in lstRoleMenuModel)
                        {
                            if (!isExit)
                            {
                                Responses response = ISDataAccess.InsertRoleMenuMappings(roleMenuModel);

                                switch (response)
                                {
                                    case Responses.Success:
                                        Response.StatusCode = (int)HttpStatusCode.OK;
                                        message = "Role menu updated successfully";
                                        break;

                                    case Responses.FailOnError:
                                        Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                                        message = "Internal Error Occured";
                                        isExit = true;
                                        break;

                                    case Responses.AlreadyExists:
                                        Response.StatusCode = (int)HttpStatusCode.Conflict;
                                        message = "Role menu pair already exists";
                                        break;

                                    case Responses.NotFound:
                                        Response.StatusCode = (int)HttpStatusCode.NotFound;
                                        message = "Role menu not found";
                                        break;
                                }
                            }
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
            return message;
        }

        /// <summary>
        /// Updates role menu mapping of given id
        /// </summary>
        /// <param name="lstUserMenuModel"></param>
        /// <response code="200">If mapping updated successfully</response>
        /// <response code="404">If role mapping not found</response>
        /// <response code="409">If conflicts with existing entries</response>
        /// <response code="500">If any error occured</response>
        /// <response code="401">If token not found or is invalid</response>
        [HttpPut]
        public string UpdateUserMenuMappings(List<UserMenuMapping> lstUserMenuModel)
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

                    if (!apiObject.ValidateToken(accessToken, ISDataAccess))
                    {
                        // Token has expired, send response of invalid token
                        Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                        message = "Unauthorized";
                    }
                    else
                    {
                        bool isExit = false;
                        ISDataAccess.DeleteMenuMappingsofUser(lstUserMenuModel[0].UserID);
                        foreach (UserMenuMapping userMenuModel in lstUserMenuModel)
                        {
                            if (!isExit)
                            {
                                Responses response = ISDataAccess.InsertUserMenuMappings(userMenuModel);

                                switch (response)
                                {
                                    case Responses.Success:
                                        Response.StatusCode = (int)HttpStatusCode.OK;
                                        message = "User menu updated successfully";
                                        break;

                                    case Responses.FailOnError:
                                        Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                                        message = "Internal Error Occured";
                                        isExit = true;
                                        break;

                                    case Responses.AlreadyExists:
                                        Response.StatusCode = (int)HttpStatusCode.Conflict;
                                        message = "User menu pair already exists";
                                        break;

                                    case Responses.NotFound:
                                        Response.StatusCode = (int)HttpStatusCode.NotFound;
                                        message = "User menu not found";
                                        break;
                                }
                            }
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
            return message;
        }


        /// <summary>
        /// Deletes role menu mapping
        /// </summary>
        /// <response code="200">If mapping deleted successfully</response>
        /// <response code="500">If any error occured</response>
        /// <response code="401">If token not found or is invalid</response>
        [HttpDelete]
        public string DeleteRoleMapping(int RoleMenuID)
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

                    if (!apiObject.ValidateToken(accessToken, ISDataAccess))
                    {
                        // Token has expired, send response of invalid token
                        Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                        message = "Unauthorized";
                    }
                    else
                    {
                        Responses response = ISDataAccess.DeleteRoleMenuMapping(RoleMenuID);

                        switch (response)
                        {
                            case Responses.Success:
                                Response.StatusCode = (int)HttpStatusCode.OK;
                                message = "Rolemenu deleted successfully";
                                break;

                            case Responses.FailOnError:
                                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                                message = "Internal Error Occured";
                                break;

                            case Responses.NotFound:
                                Response.StatusCode = (int)HttpStatusCode.NotFound;
                                message = "Role menu not found";
                                break;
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
            return message;
        }

        #endregion

        /// <summary>
        /// Fetches role details of given client, if RoleID passed, then of specific role has been fetched
        /// </summary>
        /// <response code="200">OK</response>
        /// <response code="500">If any error occured</response>
        /// <response code="401">If token not found or is invalid</response>
        [HttpGet]
        public List<RoleDetails> FetchRoleDetails(string ClientID, string RoleID)
        {
            try
            {
                // Validate and parse token
                // First fetch the token and pass same token data to server
                bool authHeaderPresent = Request.Headers.TryGetValue("Authorization", out var authToken);
                string RealmID = string.Empty;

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
                        // If userid not passed in the request, then fetch from the token
                        //if (string.IsNullOrEmpty(ClientID))
                        {
                            TokenParameters tokenParams = apiObject.ParseToken(accessToken);

                            if (string.IsNullOrEmpty(ClientID))
                            {
                                if (tokenParams != null)
                                {
                                    ClientID = tokenParams.client_id;
                                }
                                else
                                {
                                    Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                                }
                            }

                            RealmID = tokenParams.realm_name;
                        }

                        // Fetch details from database
                        Responses eSuccessResponse = Responses.Success;
                        List<RoleDetails> lstDetails = ISDataAccess.FetchRoleDetails(ClientID, RoleID, RealmID, out eSuccessResponse);

                        if (eSuccessResponse == Responses.Success)
                        {
                            return lstDetails;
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
        /// Creates role in the given client 
        /// </summary>
        /// <param name="roleModel">Role details</param>
        /// <response code="201">If client role is created successfull</response>
        /// <response code="500">If any error occured</response>
        /// <response code="401">If token not found or is invalid</response>
        [HttpPost]
        public string CreateRole(RoleModel roleModel, string realmName = null)
        {
            try
            {
                // First fetch the token and pass same token data to server
                bool authHeaderPresent = Request.Headers.TryGetValue("Authorization", out var authToken);
                string message = string.Empty;

                if (!authHeaderPresent)
                {
                    Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    message = "Unauthorized";
                }
                else
                {
                    // Validate the token then insert menus in database
                    string accessToken = authToken[0].Replace("Bearer ", "");

                    if (!apiObject.ValidateToken(accessToken, ISDataAccess, false))
                    {
                        // Token has expired, send response of invalid token
                        Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                        message = "Unauthorized";
                    }
                    else
                    {
                        // Fetch realm from the token and then assign menu to the client
                        TokenParameters tkParams = apiObject.ParseToken(accessToken);
                        HttpStatusCode responseCode;
                        Responses responseStatus;

                        if (string.IsNullOrEmpty(roleModel.clientId))
                            roleModel.clientId = tkParams.client_id;

                        if (string.IsNullOrEmpty(realmName))
                            realmName = tkParams.realm_name;

                        string clientCredentials = ISDataAccess.FetchClientDetails(roleModel.clientId, realmName, out responseStatus);
                        if (responseStatus == Responses.Success && !string.IsNullOrEmpty(clientCredentials))
                        {
                            List<ClientDetails> lstDetails = JsonConvert.DeserializeObject<List<ClientDetails>>(clientCredentials);
                            roleModel.clientId = lstDetails[0].ID;

                            Responses response = apiObject.CreateRole(roleModel, realmName, accessToken, out responseCode);

                            Response.StatusCode = (int)responseCode;
                            switch (responseCode)
                            {
                                case HttpStatusCode.OK:
                                case HttpStatusCode.Created:
                                    Response.StatusCode = (int)HttpStatusCode.Created;
                                    message = ISDataAccess.FetchRoleID(roleModel.name, lstDetails[0].ID);
                                    //message = "Role inserted successfully";
                                    break;

                                case HttpStatusCode.Forbidden:
                                    message = string.Empty; // "Internal Error Occured";
                                    break;

                                case HttpStatusCode.InternalServerError:
                                    message = string.Empty; //"Internal Error Occured";
                                    break;

                                case HttpStatusCode.Conflict:
                                    message = ISDataAccess.FetchRoleID(roleModel.name, lstDetails[0].ID);
                                    //message = roleID;
                                    break;
                            }
                        }
                        else if (responseStatus == Responses.NotFound)
                            Response.StatusCode = (int)HttpStatusCode.NotFound;
                        else
                            Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    }
                }

                return message;
            }
            catch (Exception ex)
            {
                apiObject.LogError(ex, MethodBase.GetCurrentMethod().Name);
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                return null;
            }
        }

        //public string CreateRole(RoleModel roleModel)
        //{
        //    try
        //    {
        //        // First fetch the token and pass same token data to server
        //        bool authHeaderPresent = Request.Headers.TryGetValue("Authorization", out var authToken);
        //        string message = string.Empty;

        //        if (!authHeaderPresent)
        //        {
        //            Response.StatusCode = (int)HttpStatusCode.Unauthorized;
        //            message = "Unauthorized";
        //        }
        //        else
        //        {
        //            // Validate the token then insert menus in database
        //            string accessToken = authToken[0].Replace("Bearer ", "");

        //            if (!apiObject.ValidateToken(accessToken, ISDataAccess, false))
        //            {
        //                // Token has expired, send response of invalid token
        //                Response.StatusCode = (int)HttpStatusCode.Unauthorized;
        //                message = "Unauthorized";
        //            }
        //            else
        //            {
        //                // Fetch realm from the token and then assign menu to the client
        //                TokenParameters tkParams = apiObject.ParseToken(accessToken);
        //                HttpStatusCode responseCode;
        //                Responses responseStatus;

        //                if (string.IsNullOrEmpty(roleModel.clientId))
        //                    roleModel.clientId = tkParams.client_id;

        //                string clientCredentials = ISDataAccess.FetchClientDetails(roleModel.clientId, tkParams.realm_name, out responseStatus);
        //                if (responseStatus == Responses.Success && !string.IsNullOrEmpty(clientCredentials))
        //                {
        //                    List<ClientDetails> lstDetails = JsonConvert.DeserializeObject<List<ClientDetails>>(clientCredentials);
        //                    roleModel.clientId = lstDetails[0].ID;

        //                    Responses response = apiObject.CreateRole(roleModel, tkParams.realm_name, accessToken, out responseCode);

        //                    Response.StatusCode = (int)responseCode;
        //                    switch (responseCode)
        //                    {
        //                        case HttpStatusCode.OK:
        //                        case HttpStatusCode.Created:
        //                            Response.StatusCode = (int)HttpStatusCode.Created;
        //                            message = ISDataAccess.FetchRoleID(roleModel.name, lstDetails[0].ID);
        //                            //message = "Role inserted successfully";
        //                            break;

        //                        case HttpStatusCode.Forbidden:
        //                            message = string.Empty; // "Internal Error Occured";
        //                            break;

        //                        case HttpStatusCode.InternalServerError:
        //                            message = string.Empty; //"Internal Error Occured";
        //                            break;

        //                        case HttpStatusCode.Conflict:
        //                            message = ISDataAccess.FetchRoleID(roleModel.name, lstDetails[0].ID);
        //                            //message = roleID;
        //                            break;
        //                    }
        //                }
        //                else if (responseStatus == Responses.NotFound)
        //                    Response.StatusCode = (int)HttpStatusCode.NotFound;
        //                else
        //                    Response.StatusCode = (int)HttpStatusCode.InternalServerError;
        //            }
        //        }

        //        return message;
        //    }
        //    catch (Exception ex)
        //    {
        //        apiObject.LogError(ex, MethodBase.GetCurrentMethod().Name);
        //        Response.StatusCode = (int)HttpStatusCode.InternalServerError;
        //        return null;
        //    }
        //}

        /// <summary>
        /// Updates role of rolename passed in given client 
        /// </summary>
        /// <param name="roleModel">Role details</param>
        /// <response code="204">If client role is updated successfully</response>
        /// <response code="500">If any error occured</response>
        /// <response code="404">If role not found</response>
        /// <response code="401">If token not found or is invalid</response>
        [HttpPost]
        public string UpdateRole(string currentRoleName, RoleModel roleModel)
        {
            try
            {
                // First fetch the token and pass same token data to server
                bool authHeaderPresent = Request.Headers.TryGetValue("Authorization", out var authToken);
                string message = string.Empty;

                if (!authHeaderPresent)
                {
                    Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    message = "Unauthorized";
                }
                else
                {
                    // Validate the token then insert menus in database
                    string accessToken = authToken[0].Replace("Bearer ", "");

                    if (!apiObject.ValidateToken(accessToken, ISDataAccess, false))
                    {
                        // Token has expired, send response of invalid token
                        Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                        message = "Unauthorized";
                    }
                    else
                    {
                        // Fetch realm from the token and then assign menu to the client
                        TokenParameters tkParams = apiObject.ParseToken(accessToken);
                        Responses responseStatus;

                        if (string.IsNullOrEmpty(roleModel.clientId))
                            roleModel.clientId = tkParams.client_id;

                        string clientCredentials = ISDataAccess.FetchClientDetails(roleModel.clientId, tkParams.realm_name, out responseStatus);
                        if (responseStatus == Responses.Success && !string.IsNullOrEmpty(clientCredentials))
                        {
                            List<ClientDetails> lstDetails = JsonConvert.DeserializeObject<List<ClientDetails>>(clientCredentials);

                            roleModel.clientId = lstDetails[0].ID;

                            HttpStatusCode responseCode = apiObject.UpdateRole(roleModel, currentRoleName, tkParams.realm_name, accessToken);

                            Response.StatusCode = (int)responseCode;
                            switch (responseCode)
                            {
                                case HttpStatusCode.OK:
                                case HttpStatusCode.NoContent:
                                    message = "Role updated successfully";
                                    break;

                                case HttpStatusCode.Forbidden:
                                    message = "Forbidden";
                                    break;

                                case HttpStatusCode.InternalServerError:
                                    message = "Internal Error Occured";
                                    break;

                                case HttpStatusCode.NotFound:
                                    message = "Role not found";
                                    break;
                            }
                        }
                        else if (responseStatus == Responses.NotFound)
                            Response.StatusCode = (int)HttpStatusCode.NotFound;
                        else
                            Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    }
                }

                return message;
            }
            catch (Exception ex)
            {
                apiObject.LogError(ex, MethodBase.GetCurrentMethod().Name);
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                return null;
            }
        }

        /// <summary>
        /// Updates role of rolename passed in given client 
        /// </summary>
        /// <param name="roleName">Role name to delete</param>
        /// <param name="roleID">Role ID to delete, will be used to delete rolemenu mappings of the role</param>
        /// <response code="204">If client role is deleted successfully</response>
        /// <response code="500">If any error occured</response>
        /// <response code="404">If role not found</response>
        /// <response code="401">If token not found or is invalid</response>
        [HttpPost]
        public string DeleteRole(string roleName, string roleID = null,string clientId = null)
        {
            try
            {
                // First fetch the token and pass same token data to server
                bool authHeaderPresent = Request.Headers.TryGetValue("Authorization", out var authToken);
                string message = string.Empty;

                if (!authHeaderPresent)
                {
                    Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    message = "Unauthorized";
                }
                else
                {
                    // Validate the token then insert menus in database
                    string accessToken = authToken[0].Replace("Bearer ", "");

                    if (!apiObject.ValidateToken(accessToken, ISDataAccess, false))
                    {
                        // Token has expired, send response of invalid token
                        Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                        message = "Unauthorized";
                    }
                    else
                    {
                        // Fetch realm from the token and then assign menu to the client
                        TokenParameters tkParams = apiObject.ParseToken(accessToken);
                        Responses responseStatus;
                        
                        if(string.IsNullOrEmpty(clientId))
                            clientId = tkParams.client_id;

                        string clientCredentials = ISDataAccess.FetchClientDetails(clientId, tkParams.realm_name, out responseStatus);
                        if (responseStatus == Responses.Success && !string.IsNullOrEmpty(clientCredentials))
                        {
                            List<ClientDetails> lstDetails = JsonConvert.DeserializeObject<List<ClientDetails>>(clientCredentials);
                            string client_id = lstDetails[0].ID;
                            bool bUserFound = false;

                            if (!string.IsNullOrEmpty(roleID))
                            {
                                // First check whether users assigned in the role, if assigned do not delete and return error
                                HttpResponseMessage usersFetchedResponse = apiObject.FetchUsersinRole(tkParams.realm_name, client_id, roleName, accessToken);

                                if (usersFetchedResponse.StatusCode == HttpStatusCode.OK && usersFetchedResponse.Content.ReadAsStringAsync().Result != "[]")
                                    bUserFound = true;
                                else
                                    ISDataAccess.DeleteRoleMenuMappings(roleID);
                            }

                            if (!bUserFound)
                            {
                                HttpStatusCode responseCode = apiObject.DeleteRole(roleName, tkParams.realm_name, client_id, accessToken);

                                Response.StatusCode = (int)responseCode;
                                switch (responseCode)
                                {
                                    case HttpStatusCode.OK:
                                    case HttpStatusCode.NoContent:
                                        message = "Role deleted successfully";
                                        break;

                                    case HttpStatusCode.Forbidden:
                                        message = "Forbidden";
                                        break;

                                    case HttpStatusCode.InternalServerError:
                                        message = "Internal Error Occured";
                                        break;

                                    case HttpStatusCode.NotFound:
                                        message = "Role not found";
                                        break;
                                }
                            }
                            else
                            {
                                Response.StatusCode = (int)HttpStatusCode.Conflict;
                                message = "Users in role, hence cannot be deleted";
                            }
                        }
                        else if (responseStatus == Responses.NotFound)
                            Response.StatusCode = (int)HttpStatusCode.NotFound;
                        else
                            Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    }
                }

                return message;
            }
            catch (Exception ex)
            {
                apiObject.LogError(ex, MethodBase.GetCurrentMethod().Name);
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                return null;
            }
        }


        // Added By sunny Raval For Client Admin Menu Fetch 
        /// <summary>
        /// Fetches menus assigned to specific clientadmin
        /// </summary>
        /// <param name="clientmenus">ID of client, if not passed then CientID from the token is accessed,realmID of client OR MenuName </param> 
        /// <response code="200">OK</response>
        /// <response code="500">If any error occured</response>
        /// <response code="401">If token not found or is invalid</response>
        [HttpPost]
        public List<ClientMenus> FetchClientAdminMenus([FromBody] ClientAdminRequestParam clientmenus)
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
                        // Parse token and fetch details
                        TokenParameters tokenParams = apiObject.ParseToken(accessToken);

                        if (string.IsNullOrEmpty(clientmenus.ClientID))
                            clientmenus.ClientID = tokenParams.client_id; // ClientID of the token

                        if (string.IsNullOrEmpty(clientmenus.RealmID))
                            clientmenus.RealmID = tokenParams.realm_name; // RealmID of the token

                        Responses eSuccessResponse = Responses.Success;

                        string menus = ISDataAccess.FetchMenuofClientAdmin(clientmenus.RealmID, clientmenus.ClientID, clientmenus.MenuName, out eSuccessResponse);
                        if (eSuccessResponse == Responses.Success)
                        {
                            List<ClientMenus> lstMenus = JsonConvert.DeserializeObject<List<ClientMenus>>(menus);
                            return lstMenus;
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
        /// Fetches users of the realm of given role
        /// </summary>
        /// <param name="Rolename">Rolename</param> 
        /// <param name="RealmID">Realm name</param> 
        /// <response code="200">OK</response>
        /// <response code="500">If any error occured</response>
        /// <response code="401">If token not found or is invalid</response>
        [HttpGet]
        public List<UserDetails> FetchUsersinRole(string Rolename, string RealmID)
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
                    // Validate the token then fetch users in role from database
                    string accessToken = authToken[0].Replace("Bearer ", "");

                    if (!apiObject.ValidateToken(accessToken, ISDataAccess))
                    {
                        Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    }
                    else
                    {
                        // Parse token and fetch details
                        TokenParameters tokenParams = apiObject.ParseToken(accessToken);
                        Responses response = Responses.Success;
                        string users = ISDataAccess.FetchUsersinRole(RealmID, Rolename, out response);
                        if (response == Responses.Success)
                        {
                            List<UserDetails> lstUsers = JsonConvert.DeserializeObject<List<UserDetails>>(users);
                            return lstUsers;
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
    }
}
