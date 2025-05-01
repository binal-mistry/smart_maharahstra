using MasterMS.Areas.Master.Interface;
using MasterMS.Areas.Master.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SmartMaharashtra.Business.Helpers;
using SmartMaharashtra.Business.Interfaces.Repository;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS
{
    [Route("api/[controller]")]
    [ApiController]
    public class SmartCRController : ControllerBase
    {
        private readonly IBaseRepository baseRepository = new BaseRepository();
        private readonly ISmartCRMaster _ISmartCRMaster;
        private readonly IWebHostEnvironment _hostingEnvironment;
        ICustomLogger _customLogger;
        string page = "Smart CR";
        public SmartCRController(ICustomLogger customLogger, ISmartCRMaster ISmartCRMaster, IWebHostEnvironment hostingEnvironment)
        {
            _customLogger = customLogger;
            _ISmartCRMaster = ISmartCRMaster;
            _hostingEnvironment = hostingEnvironment;
        }
        [HttpGet, Route("GetSmartCRMasterData")]
        public IActionResult GetSmartCRMasterData()
        {
            var jString = JsonConvert.SerializeObject("");
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ISmartCRMaster.GetSmartCRMasterData();

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("AddSmartCRMasterData")]
        public IActionResult AddSmartCRMasterData(SmartCRMasterModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ISmartCRMaster.AddSmartCRMasterData(obj);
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

        [HttpPost, Route("DeleteSmartCRMasterData")]
        public IActionResult DeleteSmartCRMasterData(SmartCRMasterModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ISmartCRMaster.DeleteSmartCRMasterData(obj);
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
