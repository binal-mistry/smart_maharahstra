using MasterMS.Areas.Master.Interface;
using MasterMS.Areas.Master.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SmartMaharashtra.Business.Logger.ELK;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class PilotLandEntitleWomenController : ControllerBase
    {
        private readonly IPilotLandEntitleWomen _IPilotLandEntitleWomen;
        ICustomLogger _customLogger;
        string page = "Pilot Land Entitle Women";
        public PilotLandEntitleWomenController(IPilotLandEntitleWomen IPilotLandEntitleWomen, ICustomLogger customLogger)
        {
            _customLogger = customLogger;
            _IPilotLandEntitleWomen = IPilotLandEntitleWomen;
        }

        [HttpPost, Route("GetPilotLandEntitleWomenData")]
        public IActionResult GetPilotLandEntitleWomenData(PilotLandEntitleWomenModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IPilotLandEntitleWomen.GetPilotLandEntitleWomenData(obj);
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

        [HttpPost, Route("AddPilotLandEntitleWomenData")]
        public IActionResult AddPilotLandEntitleWomenData(PilotLandEntitleWomenModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IPilotLandEntitleWomen.AddPilotLandEntitleWomenData(obj);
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
