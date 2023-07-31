using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using FinanceModule.Interface;
using FinanceModule.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SmartMaharashtra.Business.Interfaces.Repository;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Database.Domain.Common;
using static GrievanceMS.Areas.Classes.CommonModels;

namespace FinanceModule.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FinanceModuleController : ControllerBase
    {
        //Created by Maharshi on 27-11-2022
        private readonly IBaseRepository baseRepository = new BaseRepository();
        private readonly IFinanceModule _IFinanceModule;
        ICustomLogger _customLogger;
        private IHostingEnvironment _hostingEnvironment;
        string page = "FinanceModuleController";

        public FinanceModuleController(ICustomLogger customLogger, IFinanceModule financeModule, IHostingEnvironment environment)
        {
            _customLogger = customLogger;
            _hostingEnvironment = environment;
            _IFinanceModule = financeModule;
        }

        [HttpPost, Route("GetSubActivityList")]
        public IActionResult GetSubActivityList(FinanceModuleModel_Telly obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            string authToken = Request.Headers["Authorization"].ToString();
            var resultList = new Result<DataTable>();
            try
            {
                if (!string.IsNullOrEmpty(authToken))
                {
                    resultList = _IFinanceModule.GetSubActivityList(obj);
                    if (resultList.IsSuccess && resultList.Data != null)
                    {
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    return BadRequest(JsonConvert.SerializeObject(resultList));
                }
                else
                {
                    resultList.Message = "This is user is not authorize.";
                    return Unauthorized(JsonConvert.SerializeObject(resultList));
                }
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }

        }

        [HttpPost, Route("GetPFAchievementsDetails")]
        public IActionResult GetPFAchievementsDetails(FinanceModuleModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IFinanceModule.GetPFAchievementsDetails(obj);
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
        
        [HttpPost, Route("UpdatePFAchievementsDetails")]
        public IActionResult UpdatePFAchievementsDetails(FinanceModuleModelUpdate obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IFinanceModule.UpdatePFAchievementsDetails(obj);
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

        [HttpPost, Route("InsertUpdatePFAchievementsDetails")]
        public IActionResult InsertUpdatePFAchievementsDetails(FinanceModuleModelUpdate_Telly obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            string authToken = Request.Headers["Authorization"].ToString();
            var resultList = new Result<DataTable>();
            try
            {
                if(!string.IsNullOrEmpty(authToken))
                {
                    resultList = _IFinanceModule.InsertUpdatePFAchievementsDetails(obj);
                    if (resultList.IsSuccess && resultList.Data != null)
                    {
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    return BadRequest(JsonConvert.SerializeObject(resultList));
                }
                else
                {
                    resultList.Message = "This is user is not authorize.";
                    return Unauthorized(JsonConvert.SerializeObject(resultList));
                }
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }

        }

        [HttpPost, Route("ViewPFAchievementData")]
        public IActionResult ViewPFAchievementData(ViewPFAchievementModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IFinanceModule.ViewPFAchievementData(obj);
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

        [HttpPost, Route("PFAchievementDataYearlyReport")]
        public IActionResult PFAchievementDataYearlyReport(ViewPFAchievementModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IFinanceModule.PFAchievementDataYearlyReport(obj);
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

        [HttpPost, Route("GetCostActivityTrail")]
        public IActionResult GetCostActivityTrail(FinanceModuleModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            string authToken = Request.Headers["authToken"].ToString();
            try
            {
                var resultList = _IFinanceModule.GetCostActivityTrailCount(obj, authToken);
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

        [HttpPost, Route("GetCostActivityTrailDetail")]
        public IActionResult GetCostActivityTrailDetail(ActivityTrailDetailReportModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            string authToken = Request.Headers["authToken"].ToString();
            try
            {
                var resultList = _IFinanceModule.GetCostActivityTrailDetail(obj, authToken);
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

        [HttpPost, Route("GetActivityTrailDetail")]
        public IActionResult GetActivityTrailDetail(ActivityTrailReportModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            
            try
            {
                var resultList = _IFinanceModule.GetActivityTrailDetail(obj);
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

        [HttpGet, Route("GetAccountCenterList")]
        public IActionResult GetAccountCenterList()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            try
            {
                var resultList = _IFinanceModule.GetAccountCenterList();
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get account center list");
                return BadRequest(new { message = ex.Message, isException = true });
            }

        }

        [HttpGet, Route("GetOfficeList")]
        public IActionResult GetOfficeList()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            try
            {
                var resultList = _IFinanceModule.GetOfficeList();
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get office list");
                return BadRequest(new { message = ex.Message, isException = true });
            }

        }

        #region Physical-Financial Dropdown
        //Get OrganizationStructureList for Dropdown
        [HttpPost, Route("GetOrganizationStructureList")]
        public IActionResult GetOrganizationStructureList(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            string authToken = Request.Headers["authToken"].ToString();
            string refreshTokens = Request.Headers["refreshToken"].ToString();
            try
            {
                var resultList = _IFinanceModule.GetOrganizationStructureList(obj, authToken, refreshTokens);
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

        [HttpPost, Route("GetRIURoleList")]
        public IActionResult GetRIURoleList(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            try
            {
                var resultList = _IFinanceModule.GetRIURoleList(obj);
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

        [HttpPost, Route("GetPIURoleList")]
        public IActionResult GetPIURoleList(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            try
            {
                var resultList = _IFinanceModule.GetPIURoleList(obj);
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

        [HttpPost, Route("GetActiveUsersRIU")]
        public IActionResult GetActiveUsersRIU(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            string authToken = Request.Headers["authToken"].ToString();
            string refreshTokens = Request.Headers["refreshToken"].ToString();
            try
            {
                var resultList = _IFinanceModule.GetActiveUsersRIU(obj, authToken, refreshTokens);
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

        [HttpPost, Route("GetRoleList")]
        public IActionResult GetRoleList(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IFinanceModule.GetRoleList(obj);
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
        //Get OrganizationStructureList for Dropdown
        #endregion

        #region Physical-Financial Reports APIs
        [HttpPost, Route("GetCommulativeReportData")]
        public IActionResult GetCommulativeReportData(ViewPFAchievementModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IFinanceModule.GetCommulativeReportData(obj);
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

        [HttpPost, Route("GetFinancialDataof31And33")]
        public IActionResult GetFinancialDataof31And33(ViewPFAchievementModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IFinanceModule.GetFinancialDataof31And33(obj);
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

        [HttpPost, Route("GetCumulativeProgressReport")]
        public IActionResult GetCumulativeProgressReport(ViewPFAchievementModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IFinanceModule.GetCumulativeProgressReport(obj);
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

        [HttpPost, Route("GetHeaderDetails")]
        public IActionResult GetHeaderDetails(ViewPFAchievementModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IFinanceModule.GetHeaderDetails(obj);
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

        [HttpPost, Route("GetComponentWiseReport")]
        public IActionResult GetComponentWiseReport(ViewPFAchievementModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IFinanceModule.GetComponentWiseReport(obj);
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

        [HttpPost, Route("GetUnitWiseReport")]
        public IActionResult GetUnitWiseReport(ViewPFAchievementModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IFinanceModule.GetUnitWiseReport(obj);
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

        [HttpPost, Route("GetCategoryWiseReport")]
        public IActionResult GetCategoryWiseReport(ViewPFAchievementModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IFinanceModule.GetCategoryWiseReport(obj);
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

        [HttpPost, Route("GetActivityWiseExpenditureReport")]
        public IActionResult GetActivityWiseExpenditureReport(ViewPFAchievementModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IFinanceModule.GetActivityWiseExpenditureReport(obj);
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

        [HttpGet, Route("GetOfficeSectionList")]
        public IActionResult GetOfficeSectionList()
        {          
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IFinanceModule.GetOfficeSectionList();
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "get office section list");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("InsertUpdateWebformAchievementsDetails")]
        public IActionResult InsertUpdateWebformAchievementsDetails(FinanceModuleModelUpdateTelly obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            string authToken = Request.Headers["Authorization"].ToString();
            var resultList = new Result<DataTable>();
            try
            {
                var data = JsonConvert.SerializeObject(obj);
                var checkparentcodevalue = JObject.Parse(data)["financeModuleModels"].Where(category => category.Values<JProperty>().Any(property => property.Name == "groupcode" && string.IsNullOrEmpty(property.Value.ToString())));

                if (!string.IsNullOrEmpty(authToken))
                {
                    if(checkparentcodevalue.Count() == 0)
                    {
                        resultList = _IFinanceModule.InsertUpdateWebformAchievementsDetails(obj);
                        if (resultList.IsSuccess && resultList.Data != null)
                        {
                            return Ok(JsonConvert.SerializeObject(resultList));
                        }
                        else
                        {
                            return BadRequest(JsonConvert.SerializeObject(resultList));
                        }
                    }
                    else
                    {
                        resultList.Message = "Invalid Request.";
                        return Unauthorized(JsonConvert.SerializeObject(resultList));
                    }
                }
                else
                {
                    resultList.Message = "This is user is not authorize.";
                    return Unauthorized(JsonConvert.SerializeObject(resultList));
                }
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("GetTallyWebFormData")]
        public IActionResult GetTallyWebFormData(FinanceModuleModelUpdateTelly obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            string authToken = Request.Headers["Authorization"].ToString();
            var resultList = new Result<DataTable>();
            try
            {
                if (!string.IsNullOrEmpty(authToken))
                {
                    resultList = _IFinanceModule.GetTallyWebFormData(obj);
                    if (resultList.IsSuccess && resultList.Data != null)
                    {
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    return BadRequest(JsonConvert.SerializeObject(resultList));
                }
                else
                {
                    resultList.Message = "This is user is not authorize.";
                    return Unauthorized(JsonConvert.SerializeObject(resultList));
                }
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }

        }
    }
}