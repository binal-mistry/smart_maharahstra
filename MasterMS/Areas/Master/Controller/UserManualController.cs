using MasterMS.Areas.Master.Interface;
using MasterMS.Areas.Master.Models;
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
    public class UserManualController : ControllerBase
    {
        private readonly IBaseRepository baseRepository = new BaseRepository();
        private readonly IUserManualMaster _IUserManualMaster;
        ICustomLogger _customLogger;
        string page = "User Manual Master";

        public UserManualController(ICustomLogger customLogger, IUserManualMaster IUserManualMaster)
        {
            _customLogger = customLogger;
            _IUserManualMaster = IUserManualMaster;
        }
        [HttpPost, Route("GetModuleWiseUserManualDocument")]
        public IActionResult GetModuleWiseUserManualDocument(UserManualModel model)
        {
            var jString = JsonConvert.SerializeObject(model);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IUserManualMaster.GetModuleWiseUserManualDocument(model);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
    }
}
