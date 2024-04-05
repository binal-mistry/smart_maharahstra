using CBOModule.Areas.CBO.Interface;
using CBOModule.Areas.CBO.Models;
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

namespace CBOModule.Areas.CBO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportWizardController : ControllerBase
    {
        private readonly IBaseRepository baseRepository = new BaseRepository();
        private readonly IReportWizard _IReportWizard;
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
        public ReportWizardController(ICustomLogger customLogger, IReportWizard iReportWizard, IHostingEnvironment environment, IConfiguration Configuration)
        {
            var AppConfig = new AppSettings();
            Configuration.GetSection(AppSettings.Setting).Bind(AppConfig);

            _customLogger = customLogger;
            _IReportWizard = iReportWizard;
            _hostingEnvironment = environment;
            UserManagementUrl = AppConfig.UserManagementAPIUrl;
        }

        [HttpPost, Route("GetReportWizardData")]
        public IActionResult GetReportWizardData(ReportWizardModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IReportWizard.GetReportWizardData(obj);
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
