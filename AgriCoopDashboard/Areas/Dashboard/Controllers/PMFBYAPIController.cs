using AgriCoopDashboard.Areas.Dashboard.Interface;
using AgriCoopDashboard.Areas.Dashboard.Model;
using AgriCoopDashboard.Areas.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using SmartMaharashtra.Business.Common;
using SmartMaharashtra.Business.Interfaces.Repository;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace AgriCoopDashboard.Areas.Dashboard.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PMFBYAPIController : ControllerBase
    {
        private readonly string _baseSoilTestLabAPIUrl = Constant.siteConfiguration.SoilTestLabAPIUrl;
        private readonly IBaseRepository baseRepository = new BaseRepository();
        private readonly IPMFBYDashboardAPI _IPMFBYDashboardAPI;
        ICustomLogger _customLogger;
        string page = "PMFBY API List";
        private IHostingEnvironment _hostingEnvironment;
        private string token = string.Empty;
        private string refresh_token = string.Empty;
        private readonly string _baseUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl;
        private string UserManagementUrl = string.Empty;
        private readonly IConfiguration Configuration;
        public HttpClient _httpClient;
        public readonly IHttpClientFactory _httpClientFactory;

        public PMFBYAPIController(ICustomLogger customLogger, IPMFBYDashboardAPI iPMFBYDashboardAPI, IHostingEnvironment environment, IConfiguration Configuration)
        {
            _customLogger = customLogger;
            _IPMFBYDashboardAPI = iPMFBYDashboardAPI;
            _hostingEnvironment = environment;
        }
        [HttpPost, Route("GePMFBYStateData")]
        public IActionResult GePMFBYStateData(PMFBYAPIModel obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            string refreshToken = Request.Headers["refreshToken"].ToString();

            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IPMFBYDashboardAPI.GePMFBYStateData(obj);
                if (resultList != null)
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
        [HttpPost, Route("GePMFBYDistrictData")]
        public IActionResult GePMFBYDistrictData(PMFBYAPIModel obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            string refreshToken = Request.Headers["refreshToken"].ToString();

            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IPMFBYDashboardAPI.GePMFBYDistrictData(obj);
                if (resultList != null)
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

        [HttpPost, Route("GePMFBYSubDistrictData")]
        public IActionResult GePMFBYSubDistrictData(PMFBYAPIModel obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            string refreshToken = Request.Headers["refreshToken"].ToString();

            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IPMFBYDashboardAPI.GePMFBYSubDistrictData(obj);
                if (resultList != null)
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
        [HttpPost, Route("GePMFBYBlockData")]
        public IActionResult GePMFBYBlockData(PMFBYAPIModel obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            string refreshToken = Request.Headers["refreshToken"].ToString();

            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IPMFBYDashboardAPI.GePMFBYBlockData(obj);
                if (resultList != null)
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

        [HttpPost, Route("GePMFBYGrampanchayatData")]
        public IActionResult GePMFBYGrampanchayatData(PMFBYAPIModel obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            string refreshToken = Request.Headers["refreshToken"].ToString();

            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IPMFBYDashboardAPI.GePMFBYGrampanchayatData(obj);
                if (resultList != null)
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

        [HttpPost, Route("GePMFBYVillageData")]
        public IActionResult GePMFBYVillageData(PMFBYAPIModel obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            string refreshToken = Request.Headers["refreshToken"].ToString();

            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IPMFBYDashboardAPI.GePMFBYVillageData(obj);
                if (resultList != null)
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

        [HttpPost, Route("GeVanamatiData")]
        public IActionResult GeVanamatiData(VanamatiModel obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            string refreshToken = Request.Headers["refreshToken"].ToString();

            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IPMFBYDashboardAPI.GeVanamatiData(obj);

                if (resultList != null)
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

        [HttpPost, Route("GetPMFBYDashboardDetails")]
        public IActionResult GetPMFBYDashboardDetails(PMFBYModel obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            string refreshToken = Request.Headers["refreshToken"].ToString();

            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IPMFBYDashboardAPI.GetPMFBYDashboardDetails(obj);

                if (resultList != null)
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
