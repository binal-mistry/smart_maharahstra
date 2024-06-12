using AgriCoopDashboard.Areas.Dashboard.Interface;
using AgriCoopDashboard.Areas.Dashboard.Model;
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
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace AgriCoopDashboard.Areas.Dashboard.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SoilHealthCardAPIController : ControllerBase
    {
        private readonly string _baseSoilTestLabAPIUrl = Constant.siteConfiguration.SoilTestLabAPIUrl;
        private readonly IBaseRepository baseRepository = new BaseRepository();
        private readonly ISoilHealthCardAPI _ISoilHealthCardAPI;
        ICustomLogger _customLogger;
        string page = "Report Wizard List";
        private IHostingEnvironment _hostingEnvironment;
        private string token = string.Empty;
        private string refresh_token = string.Empty;
        private readonly string _baseUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl;
        private string UserManagementUrl = string.Empty;
        private readonly IConfiguration Configuration;
        public HttpClient _httpClient;
        public readonly IHttpClientFactory _httpClientFactory;
        public SoilHealthCardAPIController(ICustomLogger customLogger, ISoilHealthCardAPI iSoilHealthCardAPI, IHostingEnvironment environment, IConfiguration Configuration)
        {
            _customLogger = customLogger;
            _ISoilHealthCardAPI = iSoilHealthCardAPI;
            _hostingEnvironment = environment;
        }
        [HttpPost, Route("getSoilTestLabAPIData")]
        public IActionResult getSoilTestLabAPIData(SoilHealthCardAPIModel obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            string refreshToken = Request.Headers["refreshToken"].ToString();

            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ISoilHealthCardAPI.getSoilTestLabAPIData(obj);
                if (resultList != null && resultList.Count > 0)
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

        [HttpPost, Route("getSHCFarmerAPIData")]
        public IActionResult getSHCFarmerAPIData(SHCFarmerAPIModel obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            string refreshToken = Request.Headers["refreshToken"].ToString();

            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ISoilHealthCardAPI.getSHCFarmerAPIData(obj);
                if (resultList.IsSuccess != null && resultList.Data != null)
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

        [HttpPost, Route("getPDMCAPIData")]
        public IActionResult getPDMCAPIData(PDMCAPIModel obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            string refreshToken = Request.Headers["refreshToken"].ToString();

            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ISoilHealthCardAPI.getPDMCAPIData(obj);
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


        
        [HttpPost, Route("GetSoilTestLabDashboardData")]
        public IActionResult GetSoilTestLabDashboardData(soilDashboardData obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            string refreshToken = Request.Headers["refreshToken"].ToString();

            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ISoilHealthCardAPI.GetSoilTestLabDashboardData(obj);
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

        [HttpPost, Route("GetDistrictList")]
        public IActionResult GetDistrictList()
        {
            string authToken = Request.Headers["authToken"].ToString();
            string refreshToken = Request.Headers["refreshToken"].ToString();

            var jString = ""; //JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ISoilHealthCardAPI.GetDistrictList();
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
        
        [HttpPost, Route("GetSubDistrictList")]
        public IActionResult GetSubDistrictList(soilDashboardFilterData obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            string refreshToken = Request.Headers["refreshToken"].ToString();

            var jString = ""; //JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ISoilHealthCardAPI.GetSubDistrictList(obj);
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

        [HttpPost, Route("GetTalukaList")]
        public IActionResult GetTalukaList(soilDashboardFilterData obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            string refreshToken = Request.Headers["refreshToken"].ToString();

            var jString = ""; //JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ISoilHealthCardAPI.GetTalukaList(obj);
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

        [HttpPost, Route("GetVillageList")]
        public IActionResult GetVillageList(soilDashboardFilterData obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            string refreshToken = Request.Headers["refreshToken"].ToString();

            var jString = ""; //JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ISoilHealthCardAPI.GetVillageList(obj);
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
        
        [HttpPost, Route("GetSHCFarmerDataByFarmerId")]
        public IActionResult GetSHCFarmerDataByFarmerId(Farmer obj)
        {
            string authToken = Request.Headers["authToken"].ToString();
            string refreshToken = Request.Headers["refreshToken"].ToString();

            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ISoilHealthCardAPI.GetSHCFarmerDataByFarmerId(obj);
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
