using AgriCoopDashboard.Areas.Dashboard.Interface;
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
    public class EParwanaDashboardAPIController : ControllerBase
    {
        private readonly IBaseRepository baseRepository = new BaseRepository();
        ICustomLogger _customLogger;
        string page = "CBO API List";
        private IHostingEnvironment _hostingEnvironment;
        private string token = string.Empty;
        private string refresh_token = string.Empty;
        private readonly string _baseUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl;
        private string UserManagementUrl = string.Empty;
        private readonly IConfiguration Configuration;
        public HttpClient _httpClient;
        public readonly IHttpClientFactory _httpClientFactory;
        public readonly IEParwanaDashboardAPI _IEParwanaAPIList;
        public EParwanaDashboardAPIController(ICustomLogger customLogger, IEParwanaDashboardAPI iEParwanaAPIList, IHostingEnvironment environment, IConfiguration Configuration)
        {
            //var AppConfig = new AppSettings();
            //Configuration.GetSection(AppSettings.Setting).Bind(AppConfig);

            _customLogger = customLogger;
            _IEParwanaAPIList = iEParwanaAPIList;
            _hostingEnvironment = environment;
            //UserManagementUrl = AppConfig.UserManagementAPIUrl;
        }
        [HttpPost, Route("getEParwanaDashboardData")]
        public IActionResult getEParwanaDashboardData(EParwanaAPIModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IEParwanaAPIList.getEParwanaDashboardData(obj);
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

        [HttpPost, Route("getFertilizerDashboardData")]
        public IActionResult getFertilizerDashboardData(EParwanaAPIModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IEParwanaAPIList.getFertilizerDashboardData(obj);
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


        [HttpPost, Route("getInsecticideDashboardData")]
        public IActionResult getInsecticideDashboardData(EParwanaAPIModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IEParwanaAPIList.getInsecticideDashboardData(obj);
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

        [HttpPost, Route("getSeedDashboardData")]
        public IActionResult getSeedDashboardData(EParwanaAPIModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IEParwanaAPIList.getSeedDashboardData(obj);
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

        [HttpPost, Route("getAnalyticsDashboardData")]
        public IActionResult getAnalyticsDashboardData(EParwanaAPIModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IEParwanaAPIList.getAnalyticsDashboardData(obj);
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
