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
    public class DesignationMasterController : ControllerBase
    {

        private readonly IBaseRepository baseRepository = new BaseRepository();
        private readonly IDesignationMaster _IDesignationMaster;
        ICustomLogger _customLogger;
        string page = "Designation Master";

        public DesignationMasterController(ICustomLogger customLogger, IDesignationMaster IDesignationMaster)
        {
            _customLogger = customLogger;
            _IDesignationMaster = IDesignationMaster;
        }

        [HttpGet, Route("GetDesignationMasterData")]
        public IActionResult GetKeycloakRole()
        {
            //var jString = JsonConvert.SerializeObject();
            string operation = "GetDesignationMasterData";
            //string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IDesignationMaster.FetchDesignationMasterData();
                //_customLogger.AcitivityLog(page, operation, jString, Constant.siteConfiguration.ITMSWebAPIUrl, obj.userId.ToString(), obj.clientId.ToString());
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return new JsonResult(resultList);
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString(), obj.userId.ToString(), obj.clientId.ToString());
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
