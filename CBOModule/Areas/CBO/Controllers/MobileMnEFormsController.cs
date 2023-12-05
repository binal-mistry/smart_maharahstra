using CBOModule.Areas.CBO.Interface;
using CBOModule.Areas.CBO.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using SmartMaharashtra.Business.Interfaces.Repository;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MobileMnEFormsController : Controller
    {
        private readonly IBaseRepository baseRepository = new BaseRepository();
        private readonly ICBOAPIList _ICBOAPIList;
        private IHostingEnvironment _hostingEnvironment;
        private readonly ICBOregistration _ICBOregistration;
        ICustomLogger _customLogger;
        private readonly IConfiguration _Configuration;
        private string UserManagementUrl = string.Empty;
        string page = "MnEFormsController";
        public MobileMnEFormsController(ICustomLogger customLogger, ICBOAPIList icboapiList, IHostingEnvironment environment, ICBOregistration iCBOregistration, IConfiguration Configuration
)
        {
            var AppConfig = new AppSettings();
            Configuration.GetSection(AppSettings.Setting).Bind(AppConfig);
            _customLogger = customLogger;
            _hostingEnvironment = environment;
            _ICBOAPIList = icboapiList;
            _ICBOregistration = iCBOregistration;
            UserManagementUrl = AppConfig.UserManagementAPIUrl;
            _Configuration = Configuration;
        }
        [HttpPost, Route("GetMarketLinkageMapDetail")]
        public IActionResult GetMarketLinkageMapDetail(PostImplementationModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            MnEFormsDetails MnEFormsResult = new MnEFormsDetails();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.GetMarketLinkageMapDetail(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    var output = JsonConvert.DeserializeObject<List<MarketLinkageMapDetails>>(resultList.Data);
                    Dictionary<string, string> marketLinkageMapData = output.ToDictionary(k => k.description, v => v.monthremark);
                    MnEFormsResult.MarketLinkageMapDetail = marketLinkageMapData;
                    
                    result1.data = MnEFormsResult;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                //return BadRequest(JsonConvert.SerializeObject(resultList));
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                //return BadRequest(new { message = ex.Message, isException = true });
                return BadRequest(result1);
            }
        }

        [HttpPost, Route("GetFinanceDetail")]
        public IActionResult GetFinanceDetail(PostImplementationModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            MnEFormsDetails MnEFormsResult = new MnEFormsDetails();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.GetFinanceDetail(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    var output = JsonConvert.DeserializeObject<List<FinanceDetails>>(resultList.Data);
                    Dictionary<string, string> financeData = output.ToDictionary(k => k.description, v => v.monthremark);
                    MnEFormsResult.FinanceDetails = financeData;
                    
                    result1.data = MnEFormsResult;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                //return BadRequest(JsonConvert.SerializeObject(resultList));
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                //return BadRequest(new { message = ex.Message, isException = true });
                return BadRequest(result1);
            }
        }
        [HttpPost, Route("GetFarmerReachDetail")]
        public IActionResult GetFarmerReachDetail(PostImplementationModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            MnEFormsDetails MnEFormsResult = new MnEFormsDetails();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.GetFarmerReachDetail(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    var output = JsonConvert.DeserializeObject<List<FarmerReachDetails>>(resultList.Data);
                    
                    Dictionary<string, string> farmerReachData = output.ToDictionary(k => ((k.description == "Total" || k.description == "Male" || k.description == "Female" ||
                                                                                           k.description == "SC/ST" || k.description == "Other" || k.description == "Marginal (less than 1 ha)"
                                                                                           || k.description == "Small (1 to 2 ha)" || k.description == "Large (more than 2 ha)")
                                                                                    ? k.id + "_" + k.description : k.description), v => v.monthremark);
                    MnEFormsResult.FarmerReachDetails = farmerReachData;

                    result1.data = MnEFormsResult;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                //return BadRequest(JsonConvert.SerializeObject(resultList));
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                //return BadRequest(new { message = ex.Message, isException = true });
                return BadRequest(result1);
            }
        }

        [HttpPost, Route("GetMarketLinkageCMADetail")]
        public IActionResult GetMarketLinkageCMADetail(PostImplementationModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            MnEFormsDetails MnEFormsResult = new MnEFormsDetails();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.GetMarketLinkageCMADetail(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    var output = JsonConvert.DeserializeObject<List<MarketLinkageCMADetails>>(resultList.Data);
                    Dictionary<string, string> marketLinkageCMAData = output.ToDictionary(k => k.description, v => v.monthremark);
                    MnEFormsResult.MarketLinkageCMADetails = marketLinkageCMAData;

                    result1.data = MnEFormsResult;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                //return BadRequest(JsonConvert.SerializeObject(resultList));
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                //return BadRequest(new { message = ex.Message, isException = true });
                return BadRequest(result1);
            }
        }

        [HttpPost, Route("GetEmploymentGenerationDetail")]
        public IActionResult GetEmploymentGenerationDetail(PostImplementationModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            MnEFormsDetails MnEFormsResult = new MnEFormsDetails();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.GetEmploymentGenerationDetail(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    var output = JsonConvert.DeserializeObject<List<EmploymentGenerationDetails>>(resultList.Data);
                    Dictionary<string, string> employementGenerationData = output.ToDictionary(k => ((k.description == "Total" || k.description == "Male" || k.description == "Female" ||
                                                                                           k.description == "SC/ST" || k.description == "Other" || k.description == "No of Working Days in an year\n"
                                                                                           || k.description == "No of Working Days in an year" || k.description == "No of Hours per day"
                                                                                           || k.description == "Skilled" || k.description == "Unskilled")
                                                                                    ? k.id + "_" + k.description : k.description), v => v.monthremark);
                    MnEFormsResult.EmploymentGenerationDetails = employementGenerationData;

                    result1.data = MnEFormsResult;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                //return BadRequest(JsonConvert.SerializeObject(resultList));
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                //return BadRequest(new { message = ex.Message, isException = true });
                return BadRequest(result1);
            }
        }
        [HttpPost, Route("GetYearMonthList")]
        public IActionResult GetYearMonthList(PostImplementationModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            MnEFormsDetails MnEFormsResult = new MnEFormsDetails();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();    

            try
            {
                var yearresultList = _ICBOregistration.GetYearDetails();
                var monthresultList = _ICBOregistration.GetMonthdetails(obj.isquarterly);
                if (yearresultList.IsSuccess && yearresultList.Data != null)
                {
                    var yearOutput= JsonConvert.DeserializeObject<List<MnEYearMonthData>>(yearresultList.Data);
                    MnEFormsResult.MnEYearData = yearOutput;
      
                    if(monthresultList.IsSuccess && monthresultList.Data != null)
                    {
                        var monthOutput = JsonConvert.DeserializeObject<List<MnEYearMonthData>>(monthresultList.Data);
                        MnEFormsResult.MnEMonthData = monthOutput;
                    }

                    result1.data = MnEFormsResult;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                //return BadRequest(JsonConvert.SerializeObject(resultList));
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                //return BadRequest(new { message = ex.Message, isException = true });
                return BadRequest(result1);
            }

        }

        [HttpPost, Route("GetCSATechnologyDetail")]
        public IActionResult GetCSATechnologyDetail(CSATechnologyDetail obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            CSATechnologyMasterDetails CSATechnologyMasterDetails = new CSATechnologyMasterDetails();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOAPIList.GetCSATechnologyDetail(obj);
                if (resultList.IsSuccess && resultList.Data != "[]")
                {
                    var output = JsonConvert.DeserializeObject<List<CSATechnologyDetails>>(resultList.Data);
                    CSATechnologyMasterDetails.CSATechnologyDetails = output;

                    result1.data = CSATechnologyMasterDetails;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(result1);
            }
        }

        [HttpPost, Route("GetRenewableEnergySourceInfrastDetail")]
        public IActionResult GetRenewableEnergySourceInfrastDetail(RnewableenergysourceinfrastModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            RenewableEnergySourceMasterDetails RenewableEnergySourceMasterDetails = new RenewableEnergySourceMasterDetails();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICBOregistration.GetRenewableenergysourceinfrastDetail(obj);
                if (resultList.IsSuccess && resultList.Data != "[]")
                {
                    var output = JsonConvert.DeserializeObject<List<RenewableEnergySourceInfrastDetails>>(resultList.Data);
                    RenewableEnergySourceMasterDetails.RenewableEnergySourceInfrastDetails = output;

                    result1.data = RenewableEnergySourceMasterDetails;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(result1);
            }
        }

        [HttpPost, Route("GetGHGEmissionsAgriValueChainDetails")]
        public IActionResult GetGHGEmissionsAgriValueChainDetails(GHGEmissionsAgriValueChainModel obj)
        {
            TransactionStatusforalldata result = new TransactionStatusforalldata();
            List<GHGEmissionsAgriValueChainDetails> data = new List<GHGEmissionsAgriValueChainDetails>();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOregistration.GetGHGEmissionsAgriValueChainDetails(obj);
                //var output = resultList.Data;
                if (resultList.Data.Length > 0)
                {
                    data = JsonConvert.DeserializeObject<List<GHGEmissionsAgriValueChainDetails>>(resultList.Data);
                }
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result.data = data;
                    result.ReturnStatus = true;
                    result.ReturnMessage = "Success";
                    result.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result);
                }
                result.data = data;
                result.ReturnStatus = true;
                result.ReturnMessage = "";
                result.ResponseCode = (int)HttpStatusCode.BadRequest;
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                result.data = data;
                result.ReturnStatus = true;
                result.ReturnMessage = ex.Message;
                result.ResponseCode = (int)HttpStatusCode.BadRequest;
                return BadRequest(result);
            }
        }
        [HttpPost, Route("GetGHGgoatRearingdetails")]
        public IActionResult GetGHGgoatRearingdetails(PostImplementationModel obj)
        {
            TransactionStatusforalldata result = new TransactionStatusforalldata();
            string authToken = Request.Headers["authToken"].ToString();
            List<GHGgoatRearingdetails> data = new List<GHGgoatRearingdetails>();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetGHGgoatRearingdetails(obj);
                if (resultList.Data.Length > 0)
                {
                    data = JsonConvert.DeserializeObject<List<GHGgoatRearingdetails>>(resultList.Data);
                }
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result.data = data;
                    result.ReturnStatus = true;
                    result.ReturnMessage = "Success";
                    result.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result);
                }
                result.data = data;
                result.ReturnStatus = true;
                result.ReturnMessage = "";
                result.ResponseCode = (int)HttpStatusCode.BadRequest;
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                result.data = data;
                result.ReturnStatus = true;
                result.ReturnMessage = ex.Message;
                result.ResponseCode = (int)HttpStatusCode.BadRequest;
                return BadRequest(result);
            }
        }
    }
}
