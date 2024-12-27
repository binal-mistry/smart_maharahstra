using CBOModule.Areas.CBO.Interface;
using CBOModule.Areas.CBO.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using SmartMaharashtra.Business.Helpers;
using SmartMaharashtra.Business.Interfaces.Repository;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CBORegistrationController : ControllerBase
    {
        private readonly IBaseRepository baseRepository = new BaseRepository();
        private readonly ICBOregistration _ICBOregistration;
        ICustomLogger _customLogger;
        string page = "CBO Registration API";
        private IHostingEnvironment _hostingEnvironment;

        public CBORegistrationController(ICustomLogger customLogger, ICBOregistration iCBOregistration, IHostingEnvironment environment, IConfiguration Configuration)
        {
            _customLogger = customLogger;
            _ICBOregistration = iCBOregistration;
            _hostingEnvironment = environment;
        }

        [HttpPost, Route("SaveCBORegistationDetail")]
        public IActionResult SaveCBORegistationDetail(CBORegistrationModel model)
        {
            var jString = JsonConvert.SerializeObject(model);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOregistration.CreateCBOregistration(model);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "CBO Registation added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "CBO Registation already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "CBO Mobile No already exists.";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating CBO Registation";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "User already exists";
                return Ok(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #region CBO DIU Dashboard
        [HttpPost, Route("GetCBORegisteredUserDetail")]
        public IActionResult GetCBORegisteredUserDetail(CBORegistrationModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            string authToken = Request.Headers["authToken"].ToString();

            try
            {
                var resultList = _ICBOregistration.GetCBORegisteredUserDetail(obj, authToken);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        #endregion

        #region Renewable energy source infrast Detail
        [HttpGet, Route("GetYearDetails")]
        public IActionResult GetYearDetails()
        {
            //var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOregistration.GetYearDetails();
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpGet, Route("GetMonthdetails")]
        public IActionResult GetMonthdetails(bool? isquarterly)
        {
            var jString = JsonConvert.SerializeObject(isquarterly);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOregistration.GetMonthdetails(isquarterly);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpGet, Route("GetMonthdetailsMonthly")]
        public IActionResult GetMonthdetailsMonthly(bool? isquarterly)
        {
            var jString = JsonConvert.SerializeObject(isquarterly);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOregistration.GetMonthdetailsMonthly(isquarterly);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpGet, Route("GetCategoryInfrastructureDetails")]
        public IActionResult GetCategoryInfrastructureDetails()
        {
            //var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOregistration.GetCategoryInfrastructureDetails();
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpGet, Route("GetTypeofConstructiondetails")]
        public IActionResult GetTypeofConstructiondetails()
        {
            //var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOregistration.GetTypeofConstructiondetails();
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetRenewableenergysourceinfrastDetail")]
        public IActionResult GetRenewableenergysourceinfrastDetail(RnewableenergysourceinfrastModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOregistration.GetRenewableenergysourceinfrastDetail(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetRenewableenergysourceinfrastDetailNew")]
        public IActionResult GetRenewableenergysourceinfrastDetailNew(RnewableenergysourceinfrastModelNew obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOregistration.GetRenewableenergysourceinfrastDetailNew(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("CreateUpdateRenewableenergysourceinfrastDetail")]
        public IActionResult CreateUpdateRenewableenergysourceinfrastDetail(RnewableenergysourceinfrastModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOregistration.CreateUpdateRenewableenergysourceinfrastDetail(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Renewable energy source added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Renewable energy source updated successfully";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating Renewable energy source";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Renewable energy source ";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Renewable energy source already exists";
                return Ok(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("CreateUpdateRenewableenergysourceinfrastDetailNew")]
        public IActionResult CreateUpdateRenewableenergysourceinfrastDetailNew(RnewableenergysourceinfrastModelNew obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOregistration.CreateUpdateRenewableenergysourceinfrastDetailNew(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Renewable energy source added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Renewable energy source updated successfully";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating Renewable energy source";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Renewable energy source ";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Renewable energy source already exists";
                return Ok(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        #region GHG Emissions(Agri Value chain)
        [HttpGet, Route("GetDropdownlist")]
        public IActionResult GetDropdownlist(int tableid, int? id)
        {
            var jString = JsonConvert.SerializeObject(tableid);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOregistration.GetDropdownlist(tableid, id);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetGHGEmissionsAgriValueChainDetails")]
        public IActionResult GetGHGEmissionsAgriValueChainDetails(GHGEmissionsAgriValueChainModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOregistration.GetGHGEmissionsAgriValueChainDetails(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }


        [HttpPost, Route("CreateUpdateGHGEmissionsAgriValueChainDetails")]
        public IActionResult CreateUpdateGHGEmissionsAgriValueChainDetails(GHGEmissionsAgriValueChainModel model)
        {
            var jString = JsonConvert.SerializeObject(model);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOregistration.CreateUpdateGHGEmissionsAgriValueChainDetails(model);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "GHG emissions agri value chain details added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "GHG emissions agri value chain details updated successfully.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating GHG emissions agri value chain details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating GHG emissions agri value chain details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "User already exists";
                return Ok(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetGHGEmissionsAgriList")]
        public IActionResult GetGHGEmissionsAgriList(PostImplementationModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOregistration.GetGHGEmissionsAgriList(obj);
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
        [HttpPost, Route("DeleteGHGEmissionsAgriDetail")]
        public IActionResult DeleteGHGEmissionsAgriDetail(PostImplementationModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOregistration.DeleteGHGEmissionsAgriDetail(obj);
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

        #region Dashboard Data
        [HttpPost, Route("GetSeasonData")]
        public IActionResult GetSeasonData(AgriDashboardAPIModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOregistration.GetSeasonData(obj);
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

        [HttpPost, Route("GetYearData")]
        public IActionResult GetYearData(AgriDashboardAPIModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOregistration.GetYearData(obj);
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

        [HttpPost, Route("GetFarmerCountData")]
        public IActionResult GetFarmerCountData(AgriDashboardAPIModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOregistration.GetDashboardData(obj);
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


        [HttpPost, Route("GetApplicationDashboardData")]
        public IActionResult GetApplicationDashboardData(AgriDashboardAPIModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOregistration.GetApplicationDashboardData(obj);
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

        [HttpPost, Route("GetCboUserMandependencyReportDetails")]
        public IActionResult GetCboUserMandependencyReportDetails(MandependencyReportModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            string authToken = Request.Headers["authToken"].ToString();

            try
            {
                var resultList = _ICBOregistration.GetCboUserMandependencyReportDetails(obj, authToken);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        #region Crop Name List
        [HttpGet, Route("GetCropNameListData")]
        public IActionResult GetCropNameListData()
        {
            //var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOregistration.GetCropNameListData();
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                //_customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion
    }
}
