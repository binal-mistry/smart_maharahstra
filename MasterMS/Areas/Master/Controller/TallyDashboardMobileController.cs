using MasterMS.Areas.Classes;
using MasterMS.Areas.Master.Interface;
using MasterMS.Areas.Master.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using SmartMaharashtra.Business.Logger.ELK;
using System;
using System.Collections.Generic;

namespace MasterMS.Areas.Master.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class TallyDashboardMobileController : ControllerBase
    {
        ICustomLogger _customLogger;
        private readonly ITallyDashboardAPI _ITallyDashboardAPI;
        private IHostingEnvironment _hostingEnvironment;
        string page = "Tally Dashboard API";
        public TallyDashboardMobileController(ICustomLogger customLogger, ITallyDashboardAPI iTallyDashboardAPI, IHostingEnvironment environment, IConfiguration Configuration)
        {
            _customLogger = customLogger;
            _ITallyDashboardAPI = iTallyDashboardAPI;
            _hostingEnvironment = environment;
        }
        [HttpPost, Route("GetTallyDashboardMobileData")]
        public IActionResult GetTallyDashboardMobileData(TallyDashboardModel obj)
        {
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            List<TallyDashboardDetail> data = new List<TallyDashboardDetail>();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            string authToken = Request.Headers["authToken"].ToString();
            try
            {
                
                var resultList = _ITallyDashboardAPI.GetTallyDashboardData(obj);
                if (resultList.Data.Length > 0)
                {
                    data = JsonConvert.DeserializeObject<List<TallyDashboardDetail>>(resultList.Data);

                }
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.data = data;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)System.Net.HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.data = data;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)System.Net.HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpGet, Route("GetTallyComponent")]
        public IActionResult GetTallyComponent()
        {
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            List<ComponentData> data = new List<ComponentData>();
           // var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            string authToken = Request.Headers["authToken"].ToString();
            try
            {

                var resultList = _ITallyDashboardAPI.GetTallyComponent();
                if (resultList.Data.Length > 0)
                {
                    data = JsonConvert.DeserializeObject<List<ComponentData>>(resultList.Data);

                }
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.data = data;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)System.Net.HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.data = data;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)System.Net.HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpGet, Route("GetAccountCenterList")]
        public IActionResult GetAccountCenterList()
        {
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            List<AccountCenterData> data = new List<AccountCenterData>();
            // var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            string authToken = Request.Headers["authToken"].ToString();
            try
            {

                var resultList = _ITallyDashboardAPI.GetAccountCenterList();
                if (resultList.Data.Length > 0)
                {
                    data = JsonConvert.DeserializeObject<List<AccountCenterData>>(resultList.Data);

                }
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.data = data;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)System.Net.HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.data = data;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)System.Net.HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
    }
}
