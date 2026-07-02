using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using FinanceModule.Interface;
using FinanceModule.Models;
using MasterMS.Areas.Shared.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Npgsql;
using SmartMaharashtra.Business.Helpers;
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
        //private readonly IBaseRepository _baseRepository = new BaseRepository();
        private readonly INpgRepository _baseRepository;
        private readonly IFinanceModule _IFinanceModule;
        ICustomLogger _customLogger;
        private IHostingEnvironment _hostingEnvironment;
        string page = "FinanceModuleController";
        private readonly IResultListDI _resultListDI;

        public FinanceModuleController(ICustomLogger customLogger, IFinanceModule financeModule, IHostingEnvironment environment, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList)
        {
            _customLogger = customLogger;
            _hostingEnvironment = environment;
            _IFinanceModule = financeModule;
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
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
        [HttpPost, Route("InsertUpdateWebformAchievementsDetailsOld")]
        public IActionResult InsertUpdateWebformAchievementsDetailsOld(FinanceModuleModelUpdateTelly obj)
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
        [HttpPost, Route("InsertUpdateWebformAchievementsDetails")]
        public IActionResult InsertUpdateWebformAchievementsDetails(FinanceModuleModelUpdateTelly obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            string authToken = Request.Headers["Authorization"].ToString();
            string message = "";
            //var resultList = new Result<List<TallyErrorModel>>();
            var resultList = new Result<TallyResponse>();
            var responsetally = new TallyResponse
            {
                Success = new List<TallyErrorModel>(),
                Error = new List<TallyErrorModel>()
            };
            try
            {
                var data = JsonConvert.SerializeObject(obj);
                var checkparentcodevalue = JObject.Parse(data)["financeModuleModels"].Where(category => category.Values<JProperty>().Any(property => property.Name == "groupcode" && string.IsNullOrEmpty(property.Value.ToString())));

                if (!string.IsNullOrEmpty(authToken))
                {
                    if (checkparentcodevalue.Count() == 0)
                    {
                        var groupedUniqueIDList = obj.financeModuleModels.GroupBy(u => u.uniqueid).Select(grp => grp.ToList()).ToList();

                        if (groupedUniqueIDList != null)
                        {
                            for (var t = 0; t < groupedUniqueIDList.Count; t++)
                            {
                                var param1 = new List<NpgsqlParameter>();
                                param1.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                                param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
                                param1.Add(_baseRepository.PrepareCommand("@p_uniqueid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, groupedUniqueIDList[t][0].uniqueid));
                                var output = _resultListDI.InsertUpdateResult("masterms.fninsertphysicalfinancialachievements_rawdatanew2", param1);
                            }
                        }

                        if (obj.financeModuleModels != null && obj.financeModuleModels.Count > 0)
                        {
                            var param1 = new List<NpgsqlParameter>();
                            param1.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                            param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                            param1.Add(_baseRepository.PrepareCommand("@p_tallyjsonstringdata", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, jString));
                            var output2 = _resultListDI.InsertUpdateResult("masterms.fninsertphysicalfinancialachievements_rawjsondata", param1);

                            //List<string> errors = new List<string>();
                            List<TallyErrorModel> successes = new List<TallyErrorModel>();
                            List<TallyErrorModel> errors = new List<TallyErrorModel>();
                            for (var i = 0; i < obj.financeModuleModels.Count; i++)
                            {
                                try
                                {
                                    int cntr = 0;
                                    string concat = null;
                                    var param = new List<NpgsqlParameter>();

                                    param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                                    param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                                    param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                                    //param.Add(_baseRepository.PrepareCommand("@p_inserteddate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AchDataDate));
                                    param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RoleId));
                                    param.Add(_baseRepository.PrepareCommand("@p_groupcode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.financeModuleModels[i].groupcode));
                                    param.Add(_baseRepository.PrepareCommand("@p_achdatadate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.financeModuleModels[i].achdatadate));
                                    param.Add(_baseRepository.PrepareCommand("@p_financialachievements", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.financeModuleModels[i].financialachievements));
                                    param.Add(_baseRepository.PrepareCommand("@p_entryno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.financeModuleModels[i].entryno));
                                    param.Add(_baseRepository.PrepareCommand("@p_entrytype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.financeModuleModels[i].entrytype));
                                    param.Add(_baseRepository.PrepareCommand("@p_uniqueid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.financeModuleModels[i].uniqueid));
                                    param.Add(_baseRepository.PrepareCommand("@p_ledgername", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.financeModuleModels[i].ledgername));
                                    param.Add(_baseRepository.PrepareCommand("@p_companycode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.financeModuleModels[i].companycode));

                                    var output = _resultListDI.InsertUpdateResult("masterms.fninsertphysicalfinancialachievements_rawdatanew2", param);
                                    //var output = _resultListDI.InsertUpdateResult("masterms.fnauditpara", param);

                                    TallyErrorModel response = new TallyErrorModel();
                                    if (output.Data.Rows.Count > 0)
                                    {
                                        if (output.Data.Rows[0][0].ToString() == "1")
                                        {
                                            //message = "Success";
                                            response.entryno = obj.financeModuleModels[i].entryno;
                                            response.groupcode = obj.financeModuleModels[i].groupcode;
                                            response.ledgername = obj.financeModuleModels[i].ledgername;
                                            response.uniqueid = obj.financeModuleModels[i].uniqueid;
                                            response.response = "Success";
                                            successes.Add(response);
                                        }
                                        else if (output.Data.Rows[0][0].ToString() == "3")
                                        {
                                            response.entryno = obj.financeModuleModels[i].entryno;
                                            response.groupcode = obj.financeModuleModels[i].groupcode;
                                            response.ledgername = obj.financeModuleModels[i].ledgername;
                                            response.uniqueid = obj.financeModuleModels[i].uniqueid;
                                            response.response = "Fail - Group Code not found";
                                            errors.Add(response);
                                        }
                                        else if (output.Data.Rows[0][0].ToString() == "4")
                                        {
                                            response.entryno = obj.financeModuleModels[i].entryno;
                                            response.groupcode = obj.financeModuleModels[i].groupcode;
                                            response.ledgername = obj.financeModuleModels[i].ledgername;
                                            response.uniqueid = obj.financeModuleModels[i].uniqueid;
                                            response.response = "Fail - Group Code not found";
                                            errors.Add(response);
                                        }
                                        else if (output.Data.Rows[0][0].ToString() == "5")
                                        {
                                            //message = "Success";
                                            response.entryno = obj.financeModuleModels[i].entryno;
                                            response.groupcode = obj.financeModuleModels[i].groupcode;
                                            response.ledgername = obj.financeModuleModels[i].ledgername;
                                            response.uniqueid = obj.financeModuleModels[i].uniqueid;
                                            response.response = "Fail - Company Code is Blank";
                                            errors.Add(response);
                                        }
                                        else if (output.Data.Rows[0][0].ToString() == "6")
                                        {
                                            //message = "Success";
                                            response.entryno = obj.financeModuleModels[i].entryno;
                                            response.groupcode = obj.financeModuleModels[i].groupcode;
                                            response.ledgername = obj.financeModuleModels[i].ledgername;
                                            response.uniqueid = obj.financeModuleModels[i].uniqueid;
                                            response.response = "Fail - Company Code not found in system";
                                            errors.Add(response);
                                        }
                                        else
                                        {
                                            response.entryno = obj.financeModuleModels[i].entryno;
                                            response.groupcode = obj.financeModuleModels[i].groupcode;
                                            response.ledgername = obj.financeModuleModels[i].ledgername;
                                            response.uniqueid = obj.financeModuleModels[i].uniqueid;
                                            response.response = "Fail";
                                            errors.Add(response);
                                        }
                                    }
                                    else
                                    {
                                        response.entryno = obj.financeModuleModels[i].entryno;
                                        response.groupcode = obj.financeModuleModels[i].groupcode;
                                        response.ledgername = obj.financeModuleModels[i].ledgername;
                                        response.uniqueid = obj.financeModuleModels[i].uniqueid;
                                        response.response = "Fail";
                                        errors.Add(response);
                                    }
                                    //message = "Success";
                                    //return Ok(JsonConvert.SerializeObject(errors));
                                }
                                catch (Exception ex)
                                {
                                    _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                                    return BadRequest(new { result = ex.Message });
                                }
                            }
                            responsetally.Success = successes;
                            responsetally.Error = errors;
                            message = "Response";
                            //resultList.Data = errors;
                            resultList.Data = responsetally;
                            resultList.IsSuccess = true;
                            return Ok(new { result = resultList});
                        }
                        else
                        {
                            resultList.Message = "Data Not Found";
                            //return Unauthorized(JsonConvert.SerializeObject(resultList));
                            return Unauthorized(new { result = resultList });
                        }
                    }
                    else
                    {
                        resultList.Message = "Required parameter is missing in request.";
                        //return Unauthorized(JsonConvert.SerializeObject(resultList));
                        return Unauthorized(new { result = resultList });
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                //return BadRequest(new { message = ex.Message, isException = true });
                return BadRequest(new { result = ex.Message, isException = true });
            }
        }
        public DataTable ToDataTable<T>(List<T> items)
        {
            DataTable dataTable = new DataTable(typeof(T).Name);
            //Get all the properties
            PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (PropertyInfo prop in Props)
            {
                //Setting column names as Property names
                dataTable.Columns.Add(prop.Name);
            }
            foreach (T item in items)
            {
                var values = new object[Props.Length];
                for (int i = 0; i < Props.Length; i++)
                {
                    //inserting property values to datatable rows
                    values[i] = Props[i].GetValue(item, null);
                }
                dataTable.Rows.Add(values);
            }
            //put a breakpoint here and check datatable
            return dataTable;
        }
        [HttpPost, Route("GetViewExpenditureTallyDetails")]
        public IActionResult GetViewExpenditureTallyDetails(ViewExpenditureTallyModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IFinanceModule.GetViewExpenditureTallyDetails(obj);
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
        [HttpPost, Route("GetAccountCenterListWebFormTally")]
        public IActionResult GetAccountCenterListWebFormTally(AccountCenterListWebFormTallyModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IFinanceModule.GetAccountCenterListWebFormTally(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpPost, Route("InsertUpdateWebformAchievementsDetailsTesting")]
        public IActionResult InsertUpdateWebformAchievementsDetailsTesting(FinanceModuleModelUpdateTelly obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            string authToken = Request.Headers["Authorization"].ToString();
            string message = "";
            //var resultList = new Result<List<TallyErrorModel>>();
            var resultList = new Result<TallyResponse>();
            var responsetally = new TallyResponse
            {
                Success = new List<TallyErrorModel>(),
                Error = new List<TallyErrorModel>()
            };
            try
            {
                var data = JsonConvert.SerializeObject(obj);
                var checkparentcodevalue = JObject.Parse(data)["financeModuleModels"].Where(category => category.Values<JProperty>().Any(property => property.Name == "groupcode" && string.IsNullOrEmpty(property.Value.ToString())));

                if (!string.IsNullOrEmpty(authToken))
                {
                    if (checkparentcodevalue.Count() == 0)
                    {
                        var groupedUniqueIDList = obj.financeModuleModels.GroupBy(u => u.uniqueid).Select(grp => grp.ToList()).ToList();

                        if (groupedUniqueIDList != null)
                        {
                            for (var t = 0; t < groupedUniqueIDList.Count; t++)
                            {
                                var param1 = new List<NpgsqlParameter>();
                                param1.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                                param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
                                param1.Add(_baseRepository.PrepareCommand("@p_uniqueid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, groupedUniqueIDList[t][0].uniqueid));
                                var output = _resultListDI.InsertUpdateResult("masterms.fninsertphysicalfinancialachievements_rawdatanew_qa", param1);
                            }
                        }

                        if (obj.financeModuleModels != null && obj.financeModuleModels.Count > 0)
                        {
                            var param1 = new List<NpgsqlParameter>();
                            param1.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                            param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                            param1.Add(_baseRepository.PrepareCommand("@p_tallyjsonstringdata", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, jString));
                            var output2 = _resultListDI.InsertUpdateResult("masterms.fninsertphysicalfinancialachievements_rawjsondata_qa", param1);

                            //List<string> errors = new List<string>();
                            List<TallyErrorModel> successes= new List<TallyErrorModel>();
                            List<TallyErrorModel> errors = new List<TallyErrorModel>();
                            for (var i = 0; i < obj.financeModuleModels.Count; i++)
                            {
                                try
                                {
                                    int cntr = 0;
                                    string concat = null;
                                    var param = new List<NpgsqlParameter>();

                                    param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                                    param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                                    param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                                    //param.Add(_baseRepository.PrepareCommand("@p_inserteddate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.AchDataDate));
                                    param.Add(_baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.RoleId));
                                    param.Add(_baseRepository.PrepareCommand("@p_groupcode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.financeModuleModels[i].groupcode));
                                    param.Add(_baseRepository.PrepareCommand("@p_achdatadate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.financeModuleModels[i].achdatadate));
                                    param.Add(_baseRepository.PrepareCommand("@p_financialachievements", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.financeModuleModels[i].financialachievements));
                                    param.Add(_baseRepository.PrepareCommand("@p_entryno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.financeModuleModels[i].entryno));
                                    param.Add(_baseRepository.PrepareCommand("@p_entrytype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.financeModuleModels[i].entrytype));
                                    param.Add(_baseRepository.PrepareCommand("@p_uniqueid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.financeModuleModels[i].uniqueid));
                                    param.Add(_baseRepository.PrepareCommand("@p_ledgername", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.financeModuleModels[i].ledgername));
                                    param.Add(_baseRepository.PrepareCommand("@p_companycode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.financeModuleModels[i].companycode));

                                    var output = _resultListDI.InsertUpdateResult("masterms.fninsertphysicalfinancialachievements_rawdatanew_qa", param);
                                    //var output = _resultListDI.InsertUpdateResult("masterms.fnauditpara", param);

                                    TallyErrorModel response = new TallyErrorModel();
                                    if (output.Data.Rows.Count > 0)
                                    {
                                        if (output.Data.Rows[0][0].ToString() == "1")
                                        {
                                            //message = "Success";
                                            response.entryno = obj.financeModuleModels[i].entryno;
                                            response.groupcode = obj.financeModuleModels[i].groupcode;
                                            response.ledgername = obj.financeModuleModels[i].ledgername;
                                            response.uniqueid = obj.financeModuleModels[i].uniqueid;
                                            response.response = "Success";
                                            successes.Add(response);
                                        }
                                        else if (output.Data.Rows[0][0].ToString() == "3")
                                        {
                                            response.entryno = obj.financeModuleModels[i].entryno;
                                            response.groupcode = obj.financeModuleModels[i].groupcode;
                                            response.ledgername = obj.financeModuleModels[i].ledgername;
                                            response.uniqueid = obj.financeModuleModels[i].uniqueid;
                                            response.response = "Fail - Group Code not found";
                                            errors.Add(response);
                                        }
                                        else if (output.Data.Rows[0][0].ToString() == "4")
                                        {
                                            response.entryno = obj.financeModuleModels[i].entryno;
                                            response.groupcode = obj.financeModuleModels[i].groupcode;
                                            response.ledgername = obj.financeModuleModels[i].ledgername;
                                            response.uniqueid = obj.financeModuleModels[i].uniqueid;
                                            response.response = "Fail - Group Code not found";
                                            errors.Add(response);
                                        }
                                        else if (output.Data.Rows[0][0].ToString() == "5")
                                        {
                                            //message = "Success";
                                            response.entryno = obj.financeModuleModels[i].entryno;
                                            response.groupcode = obj.financeModuleModels[i].groupcode;
                                            response.ledgername = obj.financeModuleModels[i].ledgername;
                                            response.uniqueid = obj.financeModuleModels[i].uniqueid;
                                            response.response = "Fail - Company Code is Blank";
                                            errors.Add(response);
                                        }
                                        else if (output.Data.Rows[0][0].ToString() == "6")
                                        {
                                            //message = "Success";
                                            response.entryno = obj.financeModuleModels[i].entryno;
                                            response.groupcode = obj.financeModuleModels[i].groupcode;
                                            response.ledgername = obj.financeModuleModels[i].ledgername;
                                            response.uniqueid = obj.financeModuleModels[i].uniqueid;
                                            response.response = "Fail - Company Code not found in system";
                                            errors.Add(response);
                                        }
                                        else
                                        {
                                            response.entryno = obj.financeModuleModels[i].entryno;
                                            response.groupcode = obj.financeModuleModels[i].groupcode;
                                            response.ledgername = obj.financeModuleModels[i].ledgername;
                                            response.uniqueid = obj.financeModuleModels[i].uniqueid;
                                            response.response = "Fail";
                                            errors.Add(response);
                                        }
                                    }
                                    else
                                    {
                                        response.entryno = obj.financeModuleModels[i].entryno;
                                        response.groupcode = obj.financeModuleModels[i].groupcode;
                                        response.ledgername = obj.financeModuleModels[i].ledgername;
                                        response.uniqueid = obj.financeModuleModels[i].uniqueid;
                                        response.response = "Fail";
                                        errors.Add(response);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                                    return BadRequest(new { result = ex.Message });
                                }
                            }
                            responsetally.Success = successes;
                            responsetally.Error = errors;
                            message = "Response";
                            //resultList.Data = errors;
                            resultList.Data = responsetally;
                            resultList.IsSuccess = true;
                            return Ok(new { result = resultList });
                        }
                        else
                        {
                            resultList.Message = "Data Not Found";
                            //return Unauthorized(JsonConvert.SerializeObject(resultList));
                            return Unauthorized(new { result = resultList });
                        }
                    }
                    else
                    {
                        resultList.Message = "Required parameter is missing in request.";
                        //return Unauthorized(JsonConvert.SerializeObject(resultList));
                        return Unauthorized(new { result = resultList });
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                //return BadRequest(new { message = ex.Message, isException = true });
                return BadRequest(new { result = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("GetUnitWiseReportTally")]
        public IActionResult GetUnitWiseReportTally(ViewPFAchievementModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IFinanceModule.GetUnitWiseReportTally(obj);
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
        [HttpPost, Route("GetComponentWiseReportTally")]
        public IActionResult GetComponentWiseReportTally(ViewPFAchievementModelTally obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IFinanceModule.GetComponentWiseReportTally(obj);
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
        [HttpPost, Route("GetCumulativeProgressReportTally")]
        public IActionResult GetCumulativeProgressReportTally(AccountCenterListWebFormTallyModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IFinanceModule.GetCumulativeProgressReportTally(obj);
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
        [HttpPost, Route("GetCumulativeReportTally")]
        public IActionResult GetCumulativeReportTally(ViewPFAchievementModelTally obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IFinanceModule.GetCumulativeReportTally(obj);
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
        [HttpPost, Route("GetActivityUnitWiseReportTally")]
        public IActionResult GetActivityUnitWiseReportTally(ViewActivityUnitWiseReportTally obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IFinanceModule.GetActivityUnitWiseReportTally(obj);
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
        [HttpPost, Route("GetActivityProgressReport")]
        public IActionResult GetActivityProgressReport(ViewPFAchievementModelTally obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IFinanceModule.GetActivityProgressReport(obj);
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

        [HttpPost, Route("SaveActivityProgressReportData")]
        public IActionResult SaveActivityProgressReportData(ActivityPregressReportData obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IFinanceModule.SaveActivityProgressReport(obj);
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

        [HttpPost, Route("GetActivityUnitWiseCombineReportTally")]
        public IActionResult GetActivityUnitWiseCombineReportTally(ViewActivityUnitWiseReportTally obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IFinanceModule.GetActivityUnitWiseCombineReportTally(obj);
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

        [HttpPost, Route("GetTallyAccountCenterUpdatedStatusReport")]
        public IActionResult GetTallyAccountCenterUpdatedStatusReport(TallyAccountCenterStatusData obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IFinanceModule.GetTallyAccountCenterUpdatedStatusReport(obj);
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

        [HttpPost, Route("GetFinanceReport")]
        public IActionResult GetFinanceReport(FinanceReportData obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IFinanceModule.GetFinanceReport(obj);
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

        [HttpPost, Route("GetActivityUnitWiseCurrentTargetReportTally")]
        public IActionResult GetActivityUnitWiseCurrentYearTargetReportTally(ViewActivityUnitWiseReportTally obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IFinanceModule.GetActivityUnitWiseCurrentYearTargetReportTally(obj);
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

        [HttpPost, Route("GetActivityWiseProjectCostVSAchievementReportTally")]
        public IActionResult GetActivityWiseProjectCostVSAchievementReportTally(ViewActivityUnitWiseReportTally obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IFinanceModule.GetActivityWiseProjectCostVSAchievementReportTally(obj);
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