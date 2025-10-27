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
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace AgriCoopDashboard.Areas.Dashboard.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ERMSAPIController : Controller
    {
        private readonly string _baseSoilTestLabAPIUrl = Constant.siteConfiguration.SoilTestLabAPIUrl;
        private readonly IBaseRepository baseRepository = new BaseRepository();
        private readonly IERMSDashboardAPI _IERMSDashboardAPI;
        ICustomLogger _customLogger;
        string page = "ERMS API List";
        private IHostingEnvironment _hostingEnvironment;
        private string token = string.Empty;
        private string refresh_token = string.Empty;
        private readonly string _baseUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl;
        private string UserManagementUrl = string.Empty;
        private readonly IConfiguration Configuration;
        public HttpClient _httpClient;
        public readonly IHttpClientFactory _httpClientFactory;

        public ERMSAPIController(ICustomLogger customLogger, IERMSDashboardAPI iERMSDashboardAPI, IHostingEnvironment environment, IConfiguration Configuration)
        {
            _customLogger = customLogger;
            _IERMSDashboardAPI = iERMSDashboardAPI;
            _hostingEnvironment = environment;
        }
        [HttpPost, Route("GetStateConsolidatedMPR")]
        public IActionResult GetStateConsolidatedMPR(ERMSDashboardModel obj)
        {
            string authToken = Request.Headers["Authorization"].ToString();
           // string refreshToken = Request.Headers["refreshToken"].ToString();

            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IERMSDashboardAPI.GetStateConsolidatedMPR(obj, authToken);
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

        [HttpPost, Route("GetManPowerList")]
        public IActionResult GetManPowerList(ERMSDashboardModel obj)
        {
            string authToken = Request.Headers["Authorization"].ToString();
            // string refreshToken = Request.Headers["refreshToken"].ToString();

            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IERMSDashboardAPI.GetManPowerList(obj, authToken);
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

        [HttpGet, Route("GetDistrictWiseManpowerEntriesStatus")]
        public IActionResult GetDistrictWiseManpowerEntriesStatus()
        {
            string authToken = Request.Headers["Authorization"].ToString();
            // string refreshToken = Request.Headers["refreshToken"].ToString();

            //var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IERMSDashboardAPI.GetDistrictWiseManpowerEntriesStatus();
                if (resultList != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
              //  _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetOpeningBalance")]
        public IActionResult GetOpeningBalance(ERMSDashboardModel obj)
        {
            string authToken = Request.Headers["Authorization"].ToString();
            // string refreshToken = Request.Headers["refreshToken"].ToString();

            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IERMSDashboardAPI.GetOpeningBalance(obj, authToken);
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


        [HttpPost, Route("GetManPowerPayment")]
        public IActionResult GetManPowerPayment(ManPowerPaymentModel obj)
        {
            string authToken = Request.Headers["Authorization"].ToString();
            // string refreshToken = Request.Headers["refreshToken"].ToString();

            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IERMSDashboardAPI.GetManPowerPayment(obj, authToken);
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

        [HttpPost, Route("GetDeactivatedPersonDetailsList")]
        public IActionResult GetDeactivatedPersonDetailsList(ManPowerPaymentModel obj)
        {
            string authToken = Request.Headers["Authorization"].ToString();
            // string refreshToken = Request.Headers["refreshToken"].ToString();

            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IERMSDashboardAPI.GetDeactivatedPersonDetailsList(obj, authToken);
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
