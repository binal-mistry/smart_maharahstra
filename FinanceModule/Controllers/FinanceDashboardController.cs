using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FinanceModule.Interface;
using FinanceModule.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SmartMaharashtra.Business.Interfaces.Repository;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;

namespace FinanceModule.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FinanceDashboardController : ControllerBase
    {
        //Created by Maharshi on 07-03-2023
        private readonly IBaseRepository baseRepository = new BaseRepository();
        private readonly IFinanceDashboard _IFinanceDashboard;
        ICustomLogger _customLogger;
        private IHostingEnvironment _hostingEnvironment;
        string page = "FinanceDashboardController";

        public FinanceDashboardController(ICustomLogger customLogger, IFinanceDashboard financeDashboard, IHostingEnvironment environment)
        {
            _customLogger = customLogger;
            _hostingEnvironment = environment;
            _IFinanceDashboard = financeDashboard;
        }

        [HttpPost, Route("GetCategoryWiseData_Chart")]
        public IActionResult GetCategoryWiseData_Chart(FinanceDashboardModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IFinanceDashboard.GetCategoryWiseData(obj);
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
        
        [HttpPost, Route("GetCategoryWiseData_BarChart")]
        public IActionResult GetCategoryWiseData_BarChart(FinanceDashboardModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IFinanceDashboard.GetCategoryWiseData_BarChart(obj);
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
        
        [HttpPost, Route("GetComponentWiseData_HoriBarChart")]
        public IActionResult GetComponentWiseData_HoriBarChart(FinanceDashboardModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IFinanceDashboard.GetComponentWiseData_HoriBarChart(obj);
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
        
        [HttpPost, Route("GetImplementingUnitWiseData_Chart")]
        public IActionResult GetImplementingUnitWiseData_Chart(FinanceDashboardModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IFinanceDashboard.GetImplementingUnitWiseData_Chart(obj);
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

        [HttpPost, Route("GetAccountingCenterList")]
        public IActionResult GetAccountingCenterList(FinanceDashboardModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            
            string authToken = Request.Headers["authToken"].ToString();
            string refreshTokens = Request.Headers["refreshToken"].ToString();
            try
            {
                var resultList = _IFinanceDashboard.GetAccountingCenterList(obj, authToken);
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

        [HttpPost, Route("GetGetWebfromDashboardFinancialData")]
        public IActionResult GetGetWebfromDashboardCount(FinanceDashboardModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IFinanceDashboard.GetGetWebfromDashboardFinancialData(obj);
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

        [HttpPost, Route("GetImplementingUnitWiseData_Chart")]
        public IActionResult GetImplementingUnitWiseData_Chart(FinanceDashboardModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IFinanceDashboard.GetImplementingUnitWiseData_Chart(obj);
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