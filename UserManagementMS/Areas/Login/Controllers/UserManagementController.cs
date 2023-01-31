using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SmartMaharashtra.Business.Interfaces.Repository;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using UserManagementMS.Areas.ClientConfiguration.Interface;
using UserManagementMS.Areas.ClientConfiguration.Model;
using UserManagementMS.Areas.Master.Models;

namespace UserManagementMS.Areas.Login.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserManagementController : ControllerBase
    {

        ICustomLogger _customLogger;
        private IClientConfigurationService _ClientConfigurationService;
        string page = "UserManagement";
        private readonly IBaseRepository baseRepository = new BaseRepository();
        public readonly IHttpClientFactory _httpClientFactory;
        private readonly IUserEntityMaster _IUserEntityMaster;
        public HttpClient _httpClient;
        string IPAddress = string.Empty;

        public UserManagementController(ICustomLogger customLogger, IClientConfigurationService ClientConfigurationService, IUserEntityMaster iuserEntityMaster, IHttpClientFactory factory)
        {
            _customLogger = customLogger;
            _ClientConfigurationService = ClientConfigurationService;
            _IUserEntityMaster = iuserEntityMaster;
            _httpClientFactory = factory;

        }


        /// <summary>
        /// FetchRoleMenuMappingsofClient.
        /// </summary>
        /// /// <remarks>
        ///    Method : GET
        /// 
        ///    URL : */api/UserManagement/FetchRoleMenuMappingsofClient
        ///
        /// </remarks>
        /// <response code="200">OK</response>
        /// <response code="400">Bad Request</response>
        /// <response code="500">Internal Server Error</response>
        [HttpGet, Route("FetchRoleMenuMappingsofClient")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult FetchRoleMenuMappingsofClient(string ClientID, string RoleID)
        {
            IActionResult response;
            string authToken = Request.Headers["authToken"].ToString();
            var userRealmDataJson = _ClientConfigurationService.FetchRoleMenuMappingsofClient(ClientID, RoleID, authToken);

            return new JsonResult(userRealmDataJson);
        }

        /// <summary>
        /// Gets All UserManagement.
        /// </summary>
        /// /// <remarks>
        ///    Method : GET
        /// 
        ///    URL : */api/UserManagement/GetAllMenuMaster
        ///
        /// </remarks>
        /// <response code="200">OK</response>
        /// <response code="400">Bad Request</response>
        /// <response code="500">Internal Server Error</response>
        [HttpGet, Route("GetAllMenuMaster")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult GetAllMenuMaster(string ClientID, string RealmID)
        {
            bool status;
            string authToken = Request.Headers["authToken"].ToString();
            var menuTree = _ClientConfigurationService.GetAllMenuMaster(ClientID, RealmID, authToken);
            return new JsonResult(menuTree);
        }

        /// <summary>
        /// Create Role
        /// </summary>
        /// /// <remarks>
        ///    Method : POST
        /// 
        ///    URL : */api/UserManagement/CreateRole
        ///        
        /// </remarks>
        /// <response code="200">OK</response>
        /// <response code="400">Bad Request</response>
        /// <response code="500">Internal Server Error</response>
        [HttpPost, Route("CreateRole")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult CreateRole([FromBody] RoleModel roleModel)
        {
            string authToken = Request.Headers["authToken"].ToString();
            string refreshTokens = Request.Headers["refreshToken"].ToString();
            var dt = _ClientConfigurationService.CreateRole(roleModel, authToken, refreshTokens);
            return new JsonResult(dt);
        }

        /// <summary>
        /// Update Role
        /// </summary>
        /// /// <remarks>
        ///    Method : POST
        /// 
        ///    URL : */api/UserManagement/UpdateRole
        ///        
        /// </remarks>
        /// <response code="200">OK</response>
        /// <response code="400">Bad Request</response>
        /// <response code="500">Internal Server Error</response>
        [HttpPost, Route("UpdateRole")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult UpdateRole(string currentRoleName, [FromBody] RoleModel roleModel)
        {
            string authToken = Request.Headers["authToken"].ToString();
            string refreshTokens = Request.Headers["refreshToken"].ToString();
            var dt = _ClientConfigurationService.UpdateRole(roleModel, currentRoleName, authToken, refreshTokens);
            return new JsonResult(dt);
        }

        #region Create User
        /// <summary>
        /// Create User
        /// </summary>
        /// /// <remarks>
        ///    Method : POST
        /// 
        ///    URL : */api/UserManagement/CreateUser
        ///        
        /// </remarks>
        /// <response code="200">OK</response>
        /// <response code="400">Bad Request</response>
        /// <response code="500">Internal Server Error</response>
        [HttpPost, Route("CreateUser")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult CreateUser([FromBody] UserModel userModel)
        {
            //bool status;
            string authToken = Request.Headers["authToken"].ToString();
            string refreshTokens = Request.Headers["refreshToken"].ToString();
            string dt = _ClientConfigurationService.CreateUser(userModel, authToken, refreshTokens);
            if (dt == null)
            {
                return new JsonResult(HttpStatusCode.InternalServerError);
            }
            return new JsonResult(dt);
        }
        #endregion

        /// <summary>
        /// Gets All ClientMenus.
        /// </summary>
        /// /// <remarks>
        ///    Method : GET
        /// 
        ///    URL : */api/UserManagement/FetchClientMenus
        ///
        /// </remarks>
        /// <response code="200">OK</response>
        /// <response code="400">Bad Request</response>
        /// <response code="500">Internal Server Error</response>
        [HttpGet, Route("FetchClientMenus")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult FetchClientMenus()
        {
            bool status;
            string authToken = Request.Headers["authToken"].ToString();
            var menuTree = _ClientConfigurationService.FetchClientMenus(authToken);
            return new JsonResult(menuTree);
        }

    }
}

