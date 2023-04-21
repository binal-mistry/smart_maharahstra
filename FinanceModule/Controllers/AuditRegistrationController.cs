using FinanceModule.Interface;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using SmartMaharashtra.Business.Interfaces.Repository;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FinanceModule.Models;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using SmartMaharashtra.Business.Helpers;

namespace FinanceModule.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuditRegistrationController : ControllerBase
    {
        //public IActionResult Index()
        //{
        //    return View();
        //}
        //Created by DeepPatel on 19-04-2023.
        private readonly IBaseRepository baseRepository = new BaseRepository();
        private readonly IAuditModule _IAuditModule;
        private readonly IAuditRegistration _IAuditRegistration;
        ICustomLogger _customLogger;
        private IHostingEnvironment _hostingEnvironment;
        string page = "AuditRegistrationController";

        public AuditRegistrationController(ICustomLogger customLogger, IAuditRegistration auditRegistration, IHostingEnvironment environment)
        {
            _customLogger = customLogger;
            _hostingEnvironment = environment;
            _IAuditRegistration = auditRegistration;
        }
        [HttpPost, Route("SaveAuditorRegistationDetails")]
        public IActionResult SaveAuditorRegistationDetails(AuditorRegistrationModel model)
        {
            var jString = JsonConvert.SerializeObject(model);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IAuditRegistration.SaveAuditorRegistationDetails(model);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Auditor Registation added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Auditor Registation already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating Auditor Registation";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Auditor Registation";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating Auditor Registation";
                return Ok(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
    }
}
