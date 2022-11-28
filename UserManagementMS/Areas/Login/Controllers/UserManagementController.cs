using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartMaharashtra.Business.Interfaces.Repository;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using UserManagementMS.Areas.ClientConfiguration.Interface;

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
        public HttpClient _httpClient;
        string IPAddress = string.Empty;

        public UserManagementController(ICustomLogger customLogger, IClientConfigurationService ClientConfigurationService, IHttpClientFactory factory)
        {
            _customLogger = customLogger;
            _ClientConfigurationService = ClientConfigurationService;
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
    }
}
