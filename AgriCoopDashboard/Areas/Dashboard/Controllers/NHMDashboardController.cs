using AgriCoopDashboard.Areas.Dashboard.Interface;
using AgriCoopDashboard.Areas.Dashboard.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json;
using SmartMaharashtra.Business.Logger.ELK;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AgriCoopDashboard.Areas.Dashboard.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NHMDashboardController : ControllerBase
    {
        ICustomLogger _customLogger;
        private IHostingEnvironment _hostingEnvironment;
        private readonly INHMAPI _INHMAPI;
        string page = "NHM Dashboard API";
        public NHMDashboardController(ICustomLogger customLogger, INHMAPI INHMAPI, IHostingEnvironment environment, IConfiguration Configuration)
        {
            _customLogger = customLogger;
            _hostingEnvironment = environment;
            _INHMAPI = INHMAPI;
        }

        [HttpPost, Route("GetNHMFilterData")]
        public IActionResult GetNHMFilterData(NHMModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _INHMAPI.GetNHMFilterData(obj);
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
        [HttpPost, Route("GetNHMDashboardData")]
        public IActionResult GetNHMDashboardData(NHMModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _INHMAPI.GetNHMDashboardData(obj);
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
