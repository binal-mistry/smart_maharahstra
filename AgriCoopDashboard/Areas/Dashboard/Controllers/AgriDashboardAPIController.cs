using AgriCoopDashboard.Areas.Dashboard.Interface;
using AgriCoopDashboard.Areas.Dashboard.Model;
using Microsoft.AspNetCore.Hosting;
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
using System.IO;

namespace AgriCoopDashboard.Areas.Dashboard.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AgriDashboardAPIController : ControllerBase
    {

        private readonly IBaseRepository baseRepository = new BaseRepository();
        private readonly IAgriDashboardAPI _IAgriDashboardAPI;
        ICustomLogger _customLogger;
        string page = "Agri Coop Dashboard API";
        private IHostingEnvironment _hostingEnvironment;
        private string token = string.Empty;
        private string refresh_token = string.Empty;

        public AgriDashboardAPIController(ICustomLogger customLogger, IAgriDashboardAPI iAgriDashboardAPI, IHostingEnvironment environment)
        {
            _customLogger = customLogger;
            _IAgriDashboardAPI = iAgriDashboardAPI;
            _hostingEnvironment = environment;
        }
        #region Dashboard Data
        [HttpPost, Route("GetSeasonData")]
        public IActionResult GetSeasonData(AgriDashboardAPIModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAgriDashboardAPI.GetSeasonData(obj);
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

        [HttpPost, Route("GetYearData")]
        public IActionResult GetYearData(AgriDashboardAPIModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAgriDashboardAPI.GetYearData(obj);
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

        [HttpPost, Route("GetFarmerCountData")]
        public IActionResult GetFarmerCountData(AgriDashboardAPIModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAgriDashboardAPI.GetDashboardData(obj);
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


        [HttpPost, Route("GetApplicationDashboardData")]
        public IActionResult GetApplicationDashboardData(AgriDashboardAPIModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAgriDashboardAPI.GetApplicationDashboardData(obj);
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
        #endregion
    }
}
