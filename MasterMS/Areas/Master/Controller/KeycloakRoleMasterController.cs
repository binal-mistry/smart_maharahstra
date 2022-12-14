using MasterMS.Areas.Master.Interface;
using MasterMS.Areas.Master.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SmartMaharashtra.Business.Interfaces.Repository;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    [CustomeAuthorization]
    public class KeycloakRoleMasterController : ControllerBase
    {
        private readonly IBaseRepository baseRepository = new BaseRepository();
        private readonly IKeycloakRoleMaster _IKeycloakRoleMaster;
        ICustomLogger _customLogger;
        string page = "Keycloak Role Master";

        public KeycloakRoleMasterController(ICustomLogger customLogger, IKeycloakRoleMaster IKeycloakRoleMaster)
        {
            _customLogger = customLogger;
            _IKeycloakRoleMaster = IKeycloakRoleMaster;
        }

        [HttpPost, Route("GetKeycloakRole")]
        public IActionResult GetKeycloakRole(KeycloakRoleModel rolemodle)
        {
            //var jString = JsonConvert.SerializeObject();
            string operation = "GetKeycloakRoleMasterData";
            //string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IKeycloakRoleMaster.FetchKeycloakRoleMasterData(rolemodle);
                //_customLogger.AcitivityLog(page, operation, jString, Constant.siteConfiguration.ITMSWebAPIUrl, obj.userId.ToString(), obj.clientId.ToString());
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return new JsonResult(resultList);
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString(), obj.userId.ToString(), obj.clientId.ToString());
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("GetKeycloakParentRole")]
        public IActionResult GetKeycloakParentRole(KeycloakRoleModel rolemodle)
        {
            //var jString = JsonConvert.SerializeObject();
            string operation = "GetKeycloakParentRoleMasterData";
            //string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IKeycloakRoleMaster.FetchKeycloakParentRoleMasterData(rolemodle);
                //_customLogger.AcitivityLog(page, operation, jString, Constant.siteConfiguration.ITMSWebAPIUrl, obj.userId.ToString(), obj.clientId.ToString());
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return new JsonResult(resultList);
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString(), obj.userId.ToString(), obj.clientId.ToString());
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet, Route("GetKeycloakChildRole/{parentroleid}")]
        public IActionResult GetKeycloakChildRole(int parentroleid)
        {
            //var jString = JsonConvert.SerializeObject();
            string operation = "GetKeycloakChildRoleMasterData";
            //string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IKeycloakRoleMaster.FetchKeycloakChildRoleData(new KeycloakRoleModel { name = "", keycloak_role_master_id = 0, client_realm_constraint = "", keycloak_role_id = "", client = "", description = "", realm = "", realm_id = "", client_role = true, isparent = true, parent_role_id = parentroleid });
                //_customLogger.AcitivityLog(page, operation, jString, Constant.siteConfiguration.ITMSWebAPIUrl, obj.userId.ToString(), obj.clientId.ToString());
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return new JsonResult(resultList);
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString(), obj.userId.ToString(), obj.clientId.ToString());
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet, Route("GetKeycloakChildParentRole/{Name}")]
        public IActionResult FetchKeycloakChildParentRole(string Name)
        {
            //var jString = JsonConvert.SerializeObject();
            string operation = "GetKeycloakParentRoleData based on child id";
            //string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IKeycloakRoleMaster.FetchKeycloakParentRoleData(new KeycloakRoleModel { name = Name, keycloak_role_master_id = 0, client_realm_constraint = "", keycloak_role_id = "", client = "", description = "", realm = "", realm_id = "", client_role = false, isparent = false });
                //_customLogger.AcitivityLog(page, operation, jString, Constant.siteConfiguration.ITMSWebAPIUrl, obj.userId.ToString(), obj.clientId.ToString());
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return new JsonResult(resultList);
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString(), obj.userId.ToString(), obj.clientId.ToString());
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("AddKeycloakRole")]
        public IActionResult AddKeycloakRole(KeycloakRoleModel rolemodle)
        {
            //var jString = JsonConvert.SerializeObject();
            string operation = "addKeycloakRoleMasterData";
            //string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IKeycloakRoleMaster.AddKeycloakRoleMasterData(rolemodle);
                //_customLogger.AcitivityLog(page, operation, jString, Constant.siteConfiguration.ITMSWebAPIUrl, obj.userId.ToString(), obj.clientId.ToString());
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString(), obj.userId.ToString(), obj.clientId.ToString());
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("UpdateKeycloakRole")]
        public IActionResult UpdateKeycloakRole(KeycloakRoleModel rolemodle)
        {
            //var jString = JsonConvert.SerializeObject();
            string operation = "UpdateKeycloakRoleMasterData";
            //string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IKeycloakRoleMaster.UpdateKeycloakRoleMasterData(rolemodle);
                //_customLogger.AcitivityLog(page, operation, jString, Constant.siteConfiguration.ITMSWebAPIUrl, obj.userId.ToString(), obj.clientId.ToString());
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString(), obj.userId.ToString(), obj.clientId.ToString());
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("DeleteKeycloakRole")]
        public IActionResult DeleteKeycloakRole(KeycloakRoleModel rolemodle)
        {
            //var jString = JsonConvert.SerializeObject();
            string operation = "DeleteKeycloakRoleMasterData";
            //string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IKeycloakRoleMaster.DeleteKeycloakRoleMasterData(rolemodle);
                //_customLogger.AcitivityLog(page, operation, jString, Constant.siteConfiguration.ITMSWebAPIUrl, obj.userId.ToString(), obj.clientId.ToString());
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString(), obj.userId.ToString(), obj.clientId.ToString());
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
