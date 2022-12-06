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
    public class UserEntityMasterController : ControllerBase
    {
        private readonly IBaseRepository baseRepository = new BaseRepository();
        private readonly IUserEntityMaster _IUserEntityMaster;
        ICustomLogger _customLogger;
        string page = "User Entity Master";

        public UserEntityMasterController(ICustomLogger customLogger, IUserEntityMaster IUserEntityMaster)
        {
            _customLogger = customLogger;
            _IUserEntityMaster = IUserEntityMaster;
        }

        [HttpPost, Route("GetUserMasterData")]
        public IActionResult GetUserMasterData(UserEntityModel rolemodle)
        {
            //var jString = JsonConvert.SerializeObject();
            string operation = "GetUserMasterData";
            //string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IUserEntityMaster.FetchUserMasterData(rolemodle);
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

        [HttpPost, Route("AddUserMasterData")]
        public IActionResult AddUserMasterData(UserEntityModel rolemodle)
        {
            //var jString = JsonConvert.SerializeObject();
            string operation = "AddUserMasterData";
            //string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IUserEntityMaster.AddUserMasterData(rolemodle);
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

        [HttpPost, Route("UpdateUserMasterData")]
        public IActionResult UpdateUserMasterData(UserEntityModel rolemodle)
        {
            //var jString = JsonConvert.SerializeObject();
            string operation = "UpdateUserMasterData";
            //string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IUserEntityMaster.UpdateUserMasterData(rolemodle);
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

        [HttpPost, Route("DeleteUserMasterData")]
        public IActionResult DeleteUserMasterData(UserEntityModel rolemodle)
        {
            //var jString = JsonConvert.SerializeObject();
            string operation = "DeleteUserMasterData";
            //string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IUserEntityMaster.DeleteUserMasterData(rolemodle);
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
