using MasterMS.Areas.Master.Interface;
using MasterMS.Areas.Master.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using SmartMaharashtra.Business.Common;
using SmartMaharashtra.Business.Helpers;
using SmartMaharashtra.Business.Interfaces.Repository;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Net;
using MasterMS.Areas.Classes;
using Microsoft.AspNetCore.Authorization;

namespace MasterMS.Areas.Master.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class CMSDashboardController : ControllerBase
    {
        private readonly IBaseRepository baseRepository = new BaseRepository();
        private readonly ICMSDashboard _ICMSDashboard;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly string _baseMasterAPIUrl = Constant.siteConfiguration.MasterAPIUrl;
        ICustomLogger _customLogger;
        string page = "CMS Dashboard";

        public CMSDashboardController(ICustomLogger customLogger, ICMSDashboard ICMSDashboard, IWebHostEnvironment hostingEnvironment, IOptions<EmailSettings> emailsettings, IOptions<SMSSettings> smsSettings)
        {
            _customLogger = customLogger;
            _ICMSDashboard = ICMSDashboard;
            _hostingEnvironment = hostingEnvironment;
            Constant.EmailSettings = emailsettings.Value;
            Constant.smsSettings = smsSettings.Value;
        }

        #region Banner Master Data
        [HttpPost, Route("FetchBannerMasterData")]
        public IActionResult FetchBannerMasterData(BannerMasterModel bannerModel)
        {
            var jString = JsonConvert.SerializeObject(bannerModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.FetchBannerMasterData(bannerModel);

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

        [HttpPost, Route("AddBannerMasterData")]
        public IActionResult AddBannerMasterData(BannerMasterModel bannerModel)
        {
            var jString = JsonConvert.SerializeObject(bannerModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.AddBannerMasterData(bannerModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Banner added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Banner already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating Banner";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Banner";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating Banner";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdateBannerMasterData")]
        public IActionResult UpdateBannerMasterData(BannerMasterModel bannerModel)
        {
            var jString = JsonConvert.SerializeObject(bannerModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.UpdateBannerMasterData(bannerModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Banner updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Banner already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Banner already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Banner";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Banner";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteBannerMasterData")]
        public IActionResult DeleteBannerMasterData(BannerMasterModel bannerModel)
        {
            var jString = JsonConvert.SerializeObject(bannerModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.DeleteBannerMasterData(bannerModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Banner deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while deleting Banner";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while deleting Shift";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                if (resultList.Message == null)
                {
                    resultList.Message = "Error while deleting Banner";
                    return BadRequest(JsonConvert.SerializeObject(resultList));
                }
                resultList.Message = "Error while deleting Banner";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        #region Value Chain Master Data
        [HttpPost, Route("FetchValueChainMasterData")]
        public IActionResult FetchValueChainMasterData(ValueChainMasterModel valueChainModel)
        {
            var jString = JsonConvert.SerializeObject(valueChainModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.FetchValueChainMasterData(valueChainModel);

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

        [HttpPost, Route("AddValueChainMasterData")]
        public IActionResult AddValueChainMasterData(ValueChainMasterModel valueChainModel)
        {
            var jString = JsonConvert.SerializeObject(valueChainModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.AddValueChainMasterData(valueChainModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Value Chain added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Value Chain already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating Value Chain";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Value Chain";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating Banner";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdateValueChainMasterData")]
        public IActionResult UpdateValueChainMasterData(ValueChainMasterModel valueChainModel)
        {
            var jString = JsonConvert.SerializeObject(valueChainModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.UpdateValueChainMasterData(valueChainModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Value Chain updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Value Chain already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Value Chain already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Value Chain";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Value Chain";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteValueChainMasterData")]
        public IActionResult DeleteValueChainMasterData(ValueChainMasterModel valueChainModel)
        {
            var jString = JsonConvert.SerializeObject(valueChainModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.DeleteValueChainMasterData(valueChainModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Value Chain deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while deleting Value Chain";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while deleting Value Chain";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                if (resultList.Message == null)
                {
                    resultList.Message = "Error while deleting Value Chain";
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                resultList.Message = "Error while deleting Value Chain";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        #region Implementing Agency Master Data
        [HttpPost, Route("FetchAgencyMasterData")]
        public IActionResult FetchAgencyMasterData(AgencyMasterModel agencyMasterModel)
        {
            var jString = JsonConvert.SerializeObject(agencyMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.FetchAgencyMasterData(agencyMasterModel);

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

        [HttpPost, Route("AddAgencyMasterData")]
        public IActionResult AddAgencyMasterData(AgencyMasterModel agencyMasterModel)
        {
            var jString = JsonConvert.SerializeObject(agencyMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.AddAgencyMasterData(agencyMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Agency added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Agency already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating Agency";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Agency";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating Agency";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdateAgencyMasterData")]
        public IActionResult UpdateAgencyMasterData(AgencyMasterModel agencyMasterModel)
        {
            var jString = JsonConvert.SerializeObject(agencyMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.UpdateAgencyMasterData(agencyMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Agency updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Agency already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Agency already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Agency";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Agency";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteAgencyMasterData")]
        public IActionResult DeleteAgencyMasterData(AgencyMasterModel agencyMasterModel)
        {
            var jString = JsonConvert.SerializeObject(agencyMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.DeleteAgencyMasterData(agencyMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Agency deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while deleting Agency";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while deleting Agency";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                if (resultList.Message == null)
                {
                    resultList.Message = "Error while deleting Agency";
                    return BadRequest(JsonConvert.SerializeObject(resultList));
                }
                resultList.Message = "Error while deleting Agency";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        #region External Links Master Data
        [HttpPost, Route("FetchExternalLinkMasterData")]
        public IActionResult FetchExternalLinkMasterData(ExternalLinkMasterModel linkMasterModel)
        {
            var jString = JsonConvert.SerializeObject(linkMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.FetchExternalLinkMasterData(linkMasterModel);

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

        [HttpPost, Route("AddExternalLinkMasterData")]
        public IActionResult AddExternalLinkMasterData(ExternalLinkMasterModel linkMasterModel)
        {
            var jString = JsonConvert.SerializeObject(linkMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.AddExternalLinkMasterData(linkMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "External link added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "External link already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating External link";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating External link";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating External link";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdateExternalLinkMasterData")]
        public IActionResult UpdateExternalLinkMasterData(ExternalLinkMasterModel linkMasterModel)
        {
            var jString = JsonConvert.SerializeObject(linkMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.UpdateExternalLinkMasterData(linkMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "External link updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "External link already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "External link already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating External link";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating External link";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteExternalLinkMasterData")]
        public IActionResult DeleteExternalLinkMasterData(ExternalLinkMasterModel linkMasterModel)
        {
            var jString = JsonConvert.SerializeObject(linkMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.DeleteExternalLinkMasterData(linkMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "External link deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while deleting External link";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while deleting External link";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                if (resultList.Message == null)
                {
                    resultList.Message = "Error while deleting External link";
                    return BadRequest(JsonConvert.SerializeObject(resultList));
                }
                resultList.Message = "Error while deleting External link";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        #region Feedback
        [HttpPost, Route("FetchFeedbackMasterData")]
        public IActionResult FetchFeedbackMasterData(FeedbackMasterModel feedbackModel)
        {
            var jString = JsonConvert.SerializeObject(feedbackModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.FetchFeedbackMasterData(feedbackModel);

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

        [HttpPost, Route("AddFeedbackMasterData")]
        public IActionResult AddFeedbackMasterData(FeedbackMasterModel feedbackModel)
        {
            var jString = JsonConvert.SerializeObject(feedbackModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.AddFeedbackMasterData(feedbackModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Feedback added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Feedback already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating Feedback";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Feedback";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating Feedback";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdateFeedbackMasterData")]
        public IActionResult UpdateFeedbackMasterData(FeedbackMasterModel feedbackModel)
        {
            var jString = JsonConvert.SerializeObject(feedbackModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.UpdateFeedbackMasterData(feedbackModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Feedback updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Feedback already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Feedback already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Feedback";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Feedback";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteFeedbackMasterData")]
        public IActionResult DeleteFeedbackMasterData(FeedbackMasterModel feedbackModel)
        {
            var jString = JsonConvert.SerializeObject(feedbackModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.DeleteFeedbackMasterData(feedbackModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Feedback deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while deleting Feedback";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while deleting Feedback";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                if (resultList.Message == null)
                {
                    resultList.Message = "Error while deleting Feedback";
                    return BadRequest(JsonConvert.SerializeObject(resultList));
                }
                resultList.Message = "Error while deleting Feedback";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        #region Dignitaries
        [HttpPost, Route("FetchDignitaryMasterData")]
        public IActionResult FetchDignitaryMasterData(DignitaryMasterModel dignitaryModel)
        {
            var jString = JsonConvert.SerializeObject(dignitaryModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.FetchDignitaryMasterData(dignitaryModel);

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

        [HttpPost, Route("AddDignitaryMasterData")]
        public IActionResult AddDignitaryMasterData(DignitaryMasterModel dignitaryModel)
        {
            var jString = JsonConvert.SerializeObject(dignitaryModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.AddDignitaryMasterData(dignitaryModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Dignitary added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Dignitary already exists.";
                        resultList.IsSuccess = false;
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating Dignitary";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Dignitary";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating Dignitary";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdateDignitaryMasterData")]
        public IActionResult UpdateDignitaryMasterData(DignitaryMasterModel dignitaryModel)
        {
            var jString = JsonConvert.SerializeObject(dignitaryModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.UpdateDignitaryMasterData(dignitaryModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Dignitary updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Dignitary already exists";
                        resultList.IsSuccess = false;
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Dignitary already exists";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Dignitary";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Dignitary";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteDignitaryMasterData")]
        public IActionResult DeleteDignitaryMasterData(DignitaryMasterModel dignitaryModel)
        {
            var jString = JsonConvert.SerializeObject(dignitaryModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.DeleteDignitaryMasterData(dignitaryModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Dignitary deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while deleting Dignitary";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while deleting Dignitary";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                }
                if (resultList.Message == null)
                {
                    resultList.Message = "Error while deleting Dignitary";
                    return BadRequest(JsonConvert.SerializeObject(resultList));
                }
                resultList.Message = "Error while deleting Dignitary";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        #region Success Story
        [HttpPost, Route("FetchSuccessStoryMasterData")]
        public IActionResult FetchSuccessStoryMasterData(SuccessStoryMasterModel storyModel)
        {
            var jString = JsonConvert.SerializeObject(storyModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.FetchSuccessStoryMasterData(storyModel);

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

        [HttpPost, Route("AddSuccessStoryMasterData")]
        public IActionResult AddSuccessStoryMasterData(SuccessStoryMasterModel storyModel)
        {
            var jString = JsonConvert.SerializeObject(storyModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.AddSuccessStoryMasterData(storyModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Success Story added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Success Story already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating Success Story";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Success Story";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating Success Story";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdateSuccessStoryMasterData")]
        public IActionResult UpdateSuccessStoryMasterData(SuccessStoryMasterModel storyModel)
        {
            var jString = JsonConvert.SerializeObject(storyModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.UpdateSuccessStoryMasterData(storyModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Success Story updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Success Story already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Success Story already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Success Story";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Success Story";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteSuccessStoryMasterData")]
        public IActionResult DeleteSuccessStoryMasterData(SuccessStoryMasterModel storyModel)
        {
            var jString = JsonConvert.SerializeObject(storyModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.DeleteSuccessStoryMasterData(storyModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Success Story deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while deleting Success Story";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while deleting Success Story";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                if (resultList.Message == null)
                {
                    resultList.Message = "Error while deleting Success Story";
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                resultList.Message = "Error while deleting Success Story";
                return Ok(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        #region Market Intelligence & Risk Integration
        [HttpPost, Route("FetchIntelligenceMasterData")]
        public IActionResult FetchIntelligenceMasterData(IntelligenceMasterModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.FetchIntelligenceMasterData(obj);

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

        [HttpPost, Route("AddIntelligenceMasterData")]
        public IActionResult AddIntelligenceMasterData(IntelligenceMasterModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.AddIntelligenceMasterData(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Market Intelligence & Risk Integration added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Market Intelligence & Risk Integration already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating Market Intelligence & Risk Integration";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Market Intelligence & Risk Integration";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating Market Intelligence & Risk Integration";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdateIntelligenceMasterData")]
        public IActionResult UpdateIntelligenceMasterData(IntelligenceMasterModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.UpdateIntelligenceMasterData(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Market Intelligence & Risk Integration updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Market Intelligence & Risk Integration already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Market Intelligence & Risk Integration already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Market Intelligence & Risk Integration";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Market Intelligence & Risk Integration";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteIntelligenceMasterData")]
        public IActionResult DeleteIntelligenceMasterData(IntelligenceMasterModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.DeleteIntelligenceMasterData(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Market Intelligence & Risk Integration deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while deleting Market Intelligence & Risk Integration";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while deleting Market Intelligence & Risk Integration";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                if (resultList.Message == null)
                {
                    resultList.Message = "Error while deleting Market Intelligence & Risk Integration";
                    return BadRequest(JsonConvert.SerializeObject(resultList));
                }
                resultList.Message = "Error while deleting Market Intelligence & Risk Integration";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        #region Photo Gallary Master
        [HttpPost, Route("FetchPhotoGalleryMasterData")]
        public IActionResult FetchPhotoGalleryMasterData(PhotoGalleryMasterModel photoModel)
        {
            var jString = JsonConvert.SerializeObject(photoModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.FetchPhotoGalleryMasterData(photoModel);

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

        [HttpPost, Route("AddPhotoGalleryMasterData")]
        public IActionResult AddPhotoGalleryMasterData(PhotoGalleryMasterModel photoModel)
        {
            var jString = JsonConvert.SerializeObject(photoModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.AddPhotoGalleryMasterData(photoModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Photo added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Photo already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating Photo";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while adding Photo";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while adding Photo";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdatePhotoGalleryMasterData")]
        public IActionResult UpdatePhotoGalleryMasterData(PhotoGalleryMasterModel photoModel)
        {
            var jString = JsonConvert.SerializeObject(photoModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.UpdatePhotoGalleryMasterData(photoModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Photo updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Photo already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Photo already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Photo";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Photo";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeletePhotoGalleryMasterData")]
        public IActionResult DeletePhotoGalleryMasterData(PhotoGalleryMasterModel photoModel)
        {
            var jString = JsonConvert.SerializeObject(photoModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.DeletePhotoGalleryMasterData(photoModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Photo deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while deleting Photo";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while deleting Photo";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                if (resultList.Message == null)
                {
                    resultList.Message = "Error while deleting Photo";
                    return BadRequest(JsonConvert.SerializeObject(resultList));
                }
                resultList.Message = "Error while deleting Photo";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        #region Video Gallary Master
        [HttpPost, Route("FetchVideoGalleryMasterData")]
        public IActionResult FetchVideoGalleryMasterData(VideoGalleryMasterModel videoModel)
        {
            var jString = JsonConvert.SerializeObject(videoModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.FetchVideoGalleryMasterData(videoModel);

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

        [HttpPost, Route("AddVideoGalleryMasterData")]
        public IActionResult AddVideoGalleryMasterData(VideoGalleryMasterModel videoModel)
        {
            var jString = JsonConvert.SerializeObject(videoModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.AddVideoGalleryMasterData(videoModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Video added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Video already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating Video";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while adding Video";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while adding Video";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdateVideoGalleryMasterData")]
        public IActionResult UpdateVideoGalleryMasterData(VideoGalleryMasterModel videoModel)
        {
            var jString = JsonConvert.SerializeObject(videoModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.UpdateVideoGalleryMasterData(videoModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Video updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Video already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Video already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Video";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Video";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteVideoGalleryMasterData")]
        public IActionResult DeleteVideoGalleryMasterData(VideoGalleryMasterModel videoModel)
        {
            var jString = JsonConvert.SerializeObject(videoModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.DeleteVideoGalleryMasterData(videoModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Video deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while deleting Video";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while deleting Video";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                if (resultList.Message == null)
                {
                    resultList.Message = "Error while deleting Video";
                    return BadRequest(JsonConvert.SerializeObject(resultList));
                }
                resultList.Message = "Error while deleting Video";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        /*public IActionResult FileUpload(IFormCollection data)
        {
                string path = "";
                if (data.Files[0].Length > 0)
                {
                    using (var ms = new MemoryStream())
                {
                    data.Files[0].CopyTo(ms);
                    var fileBytes = ms.ToArray();

                    string filePath = "";
                    string fileName = "Test.mp4";
                    if (!string.IsNullOrEmpty(fileName))
                    {
                        string contentRootPath = Path.Combine(_hostingEnvironment.ContentRootPath, "wwwroot");
                        var checkPath = Path.Combine(contentRootPath, "/MISVideo");
                        if (!Directory.Exists(checkPath))
                        {
                            DirectoryInfo di = Directory.CreateDirectory(checkPath);
                        }

                        var fileNameWithType = DateTime.Now.Ticks.ToString() + '_' + fileName.Split('.')[0] + '_' + clientName + '_' + Filetype + '.' + fileName.Split('.')[1];
                        var destinationPath = Path.Combine(checkPath, fileNameWithType);
                        filePath = Path.Combine("/MISVideo", fileNameWithType);
                    }
                    
                }
            }
            return Ok(JsonConvert.SerializeObject(path));
        }*/

        #region Footer Master Data for FooterLocationandFollowOnMaster, ContactDetailsMaster

        [HttpPost, Route("FetchMediaLinkDetails")]
        public IActionResult FetchMediaLinkDetails(MediaLinkModel mediaLinkModel)
        {
            var jString = JsonConvert.SerializeObject("");
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.FetchMediaLinkDetails(mediaLinkModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("AddMediaLinkDetails")]
        public IActionResult AddMediaLinkDetails(MediaLinkModel mediaLinkModel)
        {
            var jString = JsonConvert.SerializeObject(mediaLinkModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.AddMediaLinkDetails(mediaLinkModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Media Link added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Media Link already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating Media link";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Media link";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating Media link";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdateMediaLinkDetails")]
        public IActionResult UpdateMediaLinkDetails(MediaLinkModel mediaLinkModel)
        {
            var jString = JsonConvert.SerializeObject(mediaLinkModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.UpdateMediaLinkDetails(mediaLinkModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Media link updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Media link already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Media link already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Media link";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Media link";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteMediaLinkDetails")]
        public IActionResult DeleteMediaLinkDetails(MediaLinkModel mediaLinkModel)
        {
            var jString = JsonConvert.SerializeObject(mediaLinkModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.DeleteMediaLinkDetails(mediaLinkModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Media link deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while deleting Media link";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while deleting Media link";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                if (resultList.Message == null)
                {
                    resultList.Message = "Error while deleting Media link";
                    return BadRequest(JsonConvert.SerializeObject(resultList));
                }
                resultList.Message = "Error while deleting Media link";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("FatchContactDetails")]
        public IActionResult FatchContactDetails(ContactDetailsModel contactDetailsModel)
        {
            var jString = JsonConvert.SerializeObject("");
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.FatchContactDetails(contactDetailsModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("AddContactDetails")]
        public IActionResult AddContactDetails(ContactDetailsModel contactDetailsModel)
        {
            var jString = JsonConvert.SerializeObject(contactDetailsModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.AddContactDetails(contactDetailsModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Contact Details added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Contact Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating Contact Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Contact Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating Contact Details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdateContactDetails")]
        public IActionResult UpdateContactDetails(ContactDetailsModel contactDetailsModel)
        {
            var jString = JsonConvert.SerializeObject(contactDetailsModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.UpdateContactDetails(contactDetailsModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Contact Details added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Contact Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating Contact Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Contact Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Contact Details";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteContactDetails")]
        public IActionResult DeleteContactDetails(ContactDetailsModel contactDetailsModel)
        {
            var jString = JsonConvert.SerializeObject(contactDetailsModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.DeleteContactDetails(contactDetailsModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Contact Details added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Contact Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating Contact Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Contact Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Contact Details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        #region Event Master Data

        [HttpPost, Route("FetchEventDetails")]
        public IActionResult FetchEventDetails(EventMasterModel eventMasterModel)
        {
            var jString = JsonConvert.SerializeObject(eventMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.FetchEventDetails(eventMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("AddEventDetails")]
        public IActionResult AddEventDetails(EventMasterModel eventMasterModel)
        {
            var jString = JsonConvert.SerializeObject(eventMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.AddEventDetails(eventMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Event Details added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Event Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating Event Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Event Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating Event Details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdateEventDetails")]
        public IActionResult UpdateEventDetails(EventMasterModel eventMasterModel)
        {
            var jString = JsonConvert.SerializeObject(eventMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.UpdateEventDetails(eventMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Event Details added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Event Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while updating Event Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Event Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Event Details";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteEventDetails")]
        public IActionResult DeleteEventDetails(EventMasterModel eventMasterModel)
        {
            var jString = JsonConvert.SerializeObject(eventMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.DeleteEventDetails(eventMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Event Details added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Event Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while deleting Event Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while deleting Event Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while deleting Event Details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        #region Tender Master Data

        [HttpPost, Route("FatchTenderAgenciesMaster")]
        public IActionResult FatchTenderAgenciesMaster(TenderMasterModel tenderMasterModel)
        {
            var jString = JsonConvert.SerializeObject("");
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.FatchTenderAgenciesMaster(tenderMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString);
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpPost, Route("FetchTenderCBODistrictMaster")]
        public IActionResult FetchTenderCBODistrictMaster(TenderMasterModel obj)
        {
            var jString = JsonConvert.SerializeObject("");
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.FetchTenderCBODistrictMaster(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString);
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpGet, Route("FetchTenderImplementingUnitMaster")]
        public IActionResult FetchTenderImplementingUnitMaster()
        {
            var jString = JsonConvert.SerializeObject("");
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.FetchTenderImplementingUnitMaster();

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("FetchTenderDetails")]
        public IActionResult FetchTenderDetails(TenderMasterModel tenderMasterModel)
        {
            string authToken = Request.Headers["authToken"].ToString();
            string refreshToken = Request.Headers["refreshToken"].ToString();
            var jString = JsonConvert.SerializeObject("");
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                //var requestUrl = "http://localhost:23460/api/KeycloakRoleMaster/GetKeycloakChildParentRole/"+ tenderMasterModel.loginUserRole;
                var requestUrl = _baseMasterAPIUrl + "KeycloakRoleMaster/GetKeycloakChildParentRole/"+ tenderMasterModel.loginUserRole;
                using (HttpClient fetchClientMenus = new HttpClient())
                {
                    //var fetchClientMenus = (HttpWebRequest)WebRequest.Create(requestUrl);
                    fetchClientMenus.DefaultRequestHeaders.Accept.Clear();
                    fetchClientMenus.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    //Pass access token as authentication parameter .
                    fetchClientMenus.DefaultRequestHeaders.Add("authToken", " " + authToken);
                    fetchClientMenus.DefaultRequestHeaders.Add("refreshToken", " " + refreshToken);

                    // Validate user using email and password.Call Identity Management API .
                    HttpResponseMessage roleMenuResponse = fetchClientMenus.GetAsync(requestUrl).Result;
                    if (roleMenuResponse.IsSuccessStatusCode)
                    {
                        var responseString = Newtonsoft.Json.Linq.JObject.Parse(roleMenuResponse.Content.ReadAsStringAsync().Result.ToString());// roleMenuResponse.Content.ReadAsStringAsync().Result;
                        var resData = responseString.Value<string>("data");
                        var data = JsonConvert.DeserializeObject<List<RoleModel>>(resData);
                        tenderMasterModel.loginUserRole = data.Count > 0 ? data[0].name : "ClientAdminRole";
                    }

                    }
                    var resultList = _ICMSDashboard.FetchTenderDetails(tenderMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("AddTenderDetails")]
        public IActionResult AddTenderDetails(TenderMasterModel tenderMasterModel)
        {
            var jString = JsonConvert.SerializeObject(tenderMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.AddTenderDetails(tenderMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Tender Details added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Tender Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating Tender Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Tender Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating Tender Details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdateTenderDetails")]
        public IActionResult UpdateTenderDetails(TenderMasterModel tenderMasterModel)
        {
            var jString = JsonConvert.SerializeObject(tenderMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.UpdateTenderDetails(tenderMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Tender Details added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Tender Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating Tender Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Tender Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating Tender Details";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteTenderDetails")]
        public IActionResult DeleteTenderDetails(TenderMasterModel tenderMasterModel)
        {
            var jString = JsonConvert.SerializeObject(tenderMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.DeleteTenderDetails(tenderMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Tender Details added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Tender Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating Tender Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Tender Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating Tender Details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        
       [HttpPost, Route("AddTenderDocumentValidateDetails")]
        public IActionResult AddTenderDocumentValidateDetails(TenderDocumentValidateModel tenderDocumentValidateModel)
        {
            var jString = JsonConvert.SerializeObject(tenderDocumentValidateModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.AddTenderDocumentValidateDetails(tenderDocumentValidateModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Tender Document Validate Details added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Tender Document Validate Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while validate Tender Document Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while validate Tender Document Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while validate Tender Document Validate Details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        #region News letter Master Data

        [HttpPost, Route("FetchNewsletterDetails")]
        public IActionResult FetchNewsletterDetails(NewsletterMasterModel newsletterMasterModel)
        {
            var jString = JsonConvert.SerializeObject("");
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.FetchNewsletterDetails(newsletterMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("AddNewsletterDetails")]
        public IActionResult AddNewsletterDetails(NewsletterMasterModel newsletterMasterModel)
        {
            var jString = JsonConvert.SerializeObject(newsletterMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.AddNewsletterDetails(newsletterMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Newsletter Details added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Newsletter Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating Newsletter Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Newsletter Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating Newsletter Details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdateNewsletterDetails")]
        public IActionResult UpdateNewsletterDetails(NewsletterMasterModel newsletterMasterModel)
        {
            var jString = JsonConvert.SerializeObject(newsletterMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.UpdateNewsletterDetails(newsletterMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Newsletter Details Updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Newsletter Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while updating Newsletter Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Newsletter Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Newsletter Details";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteNewsletterDetails")]
        public IActionResult DeleteNewsletterDetails(NewsletterMasterModel newsletterMasterModel)
        {
            var jString = JsonConvert.SerializeObject(newsletterMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.DeleteNewsletterDetails(newsletterMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Newsletter Details deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Newsletter Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while delete Newsletter Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while delete Newsletter Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while delete Newsletter Details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        #region Menu Master Data
        [HttpPost, Route("FetchMenuMasterData")]
        public IActionResult FetchMenuMasterData(MenuMasterModel menuModel)
        {
            var jString = JsonConvert.SerializeObject(menuModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.FetchMenuMasterData(menuModel);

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

        [HttpPost, Route("GetMenuMasterData")]
        public IActionResult GetMenuMasterData(MenuMasterModel menuModel)
        {
            var jString = JsonConvert.SerializeObject(menuModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.GetMenuMasterData(menuModel);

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

        [HttpPost, Route("FetchSiteMapMasterData")]
        public IActionResult FetchSiteMapMasterData(MenuMasterModel menuModel)
        {
            var jString = JsonConvert.SerializeObject(menuModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.FetchSiteMapMasterData(menuModel);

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


        [HttpPost, Route("AddMenuMasterData")]
        public IActionResult AddMenuMasterData(MenuMasterModel menuModel)
        {
            var jString = JsonConvert.SerializeObject(menuModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.AddMenuMasterData(menuModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Menu added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Menu already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating Menu";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Menu";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating Menu";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdateMenuMasterData")]
        public IActionResult UpdateMenuMasterData(MenuMasterModel menuModel)
        {
            var jString = JsonConvert.SerializeObject(menuModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.UpdateMenuMasterData(menuModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Menu updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Menu already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Menu already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Menu";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Menu";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteMenuMasterData")]
        public IActionResult DeleteMenuMasterData(MenuMasterModel menuModel)
        {
            var jString = JsonConvert.SerializeObject(menuModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.DeleteMenuMasterData(menuModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Menu deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while deleting Dignitary";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while deleting Menu";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                if (resultList.Message == null)
                {
                    resultList.Message = "Error while deleting Menu";
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                resultList.Message = "Error while deleting Menu";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        #region Follow On Master

        [HttpPost, Route("FetchFollowOnMasterData")]
        public IActionResult FetchFollowOnMasterData(FollowOnMasterModel followOnMasterModel)
        {
            var jString = JsonConvert.SerializeObject(followOnMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.FetchFollowOnMasterData(followOnMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("AddFollowOnMasterData")]
        public IActionResult AddFollowOnMasterData(FollowOnMasterModel followOnMasterModel)
        {
            var jString = JsonConvert.SerializeObject(followOnMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.AddFollowOnMasterData(followOnMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "FollowOn Details added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "FollowOn Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating FollowOn Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating FollowOn Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating FollowOn Details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdateFollowOnMasterData")]
        public IActionResult UpdateFollowOnMasterData(FollowOnMasterModel followOnMasterModel)
        {
            var jString = JsonConvert.SerializeObject(followOnMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.UpdateFollowOnMasterData(followOnMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "FollowOn Details Updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "FollowOn Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while updating FollowOn Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating FollowOn Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating FollowOn Details";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteFollowOnMasterData")]
        public IActionResult DeleteFollowOnMasterData(FollowOnMasterModel followOnMasterModel)
        {
            var jString = JsonConvert.SerializeObject(followOnMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.DeleteFollowOnMasterData(followOnMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "FollowOn Details deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "FollowOn Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while delete FollowOn Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while delete FollowOn Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while delete FollowOn Details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        #region Location Master

        [HttpPost, Route("FetchLocationMasterData")]
        public IActionResult FetchLocationMasterData(LocationMasterModel locationMasterModel)
        {
            var jString = JsonConvert.SerializeObject(locationMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.FetchLocationMasterData(locationMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("AddLocationMasterData")]
        public IActionResult AddLocationMasterData(LocationMasterModel locationMasterModel)
        {
            var jString = JsonConvert.SerializeObject(locationMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.AddLocationMasterData(locationMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "FollowOn Details added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "FollowOn Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating FollowOn Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating FollowOn Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating FollowOn Details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdateLocationMasterData")]
        public IActionResult UpdateLocationMasterData(LocationMasterModel locationMasterModel)
        {
            var jString = JsonConvert.SerializeObject(locationMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.UpdateLocationMasterData(locationMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "FollowOn Details Updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "FollowOn Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while updating FollowOn Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating FollowOn Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating FollowOn Details";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteLocationMasterData")]
        public IActionResult DeleteLocationMasterData(LocationMasterModel locationMasterModel)
        {
            var jString = JsonConvert.SerializeObject(locationMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.DeleteLocationMasterData(locationMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "FollowOn Details deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "FollowOn Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while delete FollowOn Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while delete FollowOn Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while delete FollowOn Details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        #region Section Master
        [HttpPost, Route("FetchSectionMasterData")]
        public IActionResult FetchSectionMasterData(SectionDataModel sectionModel)
        {
            var jString = JsonConvert.SerializeObject(sectionModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.FetchSectionMasterData(sectionModel);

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

        [HttpPost, Route("AddSectionMasterData")]
        public IActionResult AddSectionMasterData(SectionDataModel sectionModel)
        {
            var jString = JsonConvert.SerializeObject(sectionModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.AddSectionMasterData(sectionModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Section Details added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Section Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating Section Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Section Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating Section Details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdateSectionMasterData")]
        public IActionResult UpdateSectionMasterData(SectionDataModel sectionModel)
        {
            var jString = JsonConvert.SerializeObject(sectionModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.UpdateSectionMasterData(sectionModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Section Details Updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Section Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while updating Section Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Section Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Section Details";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteSectionMasterData")]
        public IActionResult DeleteSectionMasterData(SectionDataModel sectionModel)
        {
            var jString = JsonConvert.SerializeObject(sectionModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.DeleteSectionMasterData(sectionModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Section Details deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Section Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while delete Section Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while delete Section Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while delete Section Details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        #region About Smart Master
        [HttpPost, Route("FetchAboutSmartMaster")]
        public IActionResult FetchAboutSmartMaster(AboutSmartModel aboutSmartModel)
        {
            var jString = JsonConvert.SerializeObject(aboutSmartModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.FetchAboutSmartMaster(aboutSmartModel);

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

        [HttpPost, Route("AddAboutSmartMaster")]
        public IActionResult AddAboutSmartMaster(AboutSmartModel aboutSmartModel)
        {
            var jString = JsonConvert.SerializeObject(aboutSmartModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.AddAboutSmartMaster(aboutSmartModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "About Smart Details added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "About Smart Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating About Smart Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating About Smart Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating About Smart Details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdateAboutSmartMaster")]
        public IActionResult UpdateAboutSmartMaster(AboutSmartModel aboutSmartModel)
        {
            var jString = JsonConvert.SerializeObject(aboutSmartModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.UpdateAboutSmartMaster(aboutSmartModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "About Smart Details Updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "About Smart Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while updating About Smart Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating About Smart Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating About Smart Details";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteAboutSmartMaster")]
        public IActionResult DeleteAboutSmartMaster(AboutSmartModel aboutSmartModel)
        {
            var jString = JsonConvert.SerializeObject(aboutSmartModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.DeleteAboutSmartMaster(aboutSmartModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "About Smart Details deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "About Smart Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while delete About Smart Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while delete About Smart Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while delete About Smart Details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        #region Project Structure Master
        [HttpPost, Route("FetchProjectStructureMaster")]
        public IActionResult FetchProjectStructureMaster(ProjectStructureModel projectStructureModel)
        {
            var jString = JsonConvert.SerializeObject(projectStructureModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.FetchProjectStructureMaster(projectStructureModel);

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

        [HttpPost, Route("AddProjectStructureMaster")]
        public IActionResult AddProjectStructureMaster(ProjectStructureModel projectStructureModel)
        {
            var jString = JsonConvert.SerializeObject(projectStructureModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.AddProjectStructureMaster(projectStructureModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Project Structure Details added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Project Structure Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating Project Structure Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Project Structure Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating Project Structure Details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdateProjectStructureMaster")]
        public IActionResult UpdateProjectStructureMaster(ProjectStructureModel projectStructureModel)
        {
            var jString = JsonConvert.SerializeObject(projectStructureModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.UpdateProjectStructureMaster(projectStructureModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Project Structure Details Updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Project Structure Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while updating Project Structure Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Project Structure Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Project Structure Details";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteProjectStructureMaster")]
        public IActionResult DeleteProjectStructureMaster(ProjectStructureModel projectStructureModel)
        {
            var jString = JsonConvert.SerializeObject(projectStructureModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.DeleteProjectStructureMaster(projectStructureModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Project Structure Details deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Project Structure Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while delete Project Structure Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while delete Project Structure Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while delete Project Structure Details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        #region Project Steering Committee Master
        [HttpPost, Route("FetchProjectSteeringCommitteeMaster")]
        public IActionResult FetchProjectSteeringCommitteeMaster(ProjectSteeringCommitteeMasterModel projectSteeringCommitteeMasterModel)
        {
            var jString = JsonConvert.SerializeObject(projectSteeringCommitteeMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.FetchProjectSteeringCommitteeMaster(projectSteeringCommitteeMasterModel);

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

        [HttpPost, Route("AddProjectSteeringCommitteeMaster")]
        public IActionResult AddProjectSteeringCommitteeMaster(ProjectSteeringCommitteeMasterModel projectSteeringCommitteeMasterModel)
        {
            var jString = JsonConvert.SerializeObject(projectSteeringCommitteeMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.AddProjectSteeringCommitteeMaster(projectSteeringCommitteeMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Project Steering Committee Details added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Project Steering Committee Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating Project Steering Committee Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Project Steering Committee Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating Project Steering Committee Details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdateProjectSteeringCommitteeMaster")]
        public IActionResult UpdateProjectSteeringCommitteeMaster(ProjectSteeringCommitteeMasterModel projectSteeringCommitteeMasterModel)
        {
            var jString = JsonConvert.SerializeObject(projectSteeringCommitteeMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.UpdateProjectSteeringCommitteeMaster(projectSteeringCommitteeMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Project Steering Committee Details Updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Project Steering Committee Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while updating Project Steering Committee Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Project Steering Committee Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Project Steering Committee Details";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteProjectSteeringCommitteeMaster")]
        public IActionResult DeleteProjectSteeringCommitteeMaster(ProjectSteeringCommitteeMasterModel projectSteeringCommitteeMasterModel)
        {
            var jString = JsonConvert.SerializeObject(projectSteeringCommitteeMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.DeleteProjectSteeringCommitteeMaster(projectSteeringCommitteeMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Project Steering Committee Details deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Project Steering Committee Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while delete Project Steering Committee Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while delete Project Steering Committee Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while delete Project Steering Committee Details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        #region PCMU Team Master

        [HttpPost, Route("FetchWhosWhoPagelist")]
        public IActionResult FetchWhosWhoPagelist(PCMUTeamMasterModel pCMUTeamMasterModel)
        {
            var jString = JsonConvert.SerializeObject(pCMUTeamMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.FetchWhosWhoPagelist(pCMUTeamMasterModel);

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

        [HttpPost, Route("FetchPCMUTeamMaster")]
        public IActionResult FetchPCMUTeamMaster(PCMUTeamMasterModel pCMUTeamMasterModel)
        {
            var jString = JsonConvert.SerializeObject(pCMUTeamMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.FetchPCMUTeamMaster(pCMUTeamMasterModel);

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

        [HttpPost, Route("AddPCMUTeamMaster")]
        public IActionResult AddPCMUTeamMaster(PCMUTeamMasterModel pCMUTeamMasterModel)
        {
            var jString = JsonConvert.SerializeObject(pCMUTeamMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.AddPCMUTeamMaster(pCMUTeamMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        if (pCMUTeamMasterModel.ispcmuteam == true)
                        {
                            resultList.Message = "PCMU Team Details added successfully";
                            return Created("", UtilityHelper.SerializeObject(resultList));
                        }
                        else
                        {
                            resultList.Message = "Who's Who Details added successfully";
                            return Created("", UtilityHelper.SerializeObject(resultList));
                        }
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        if (pCMUTeamMasterModel.ispcmuteam == true)
                        {
                            resultList.Message = "PCMU Team Details already exists.";
                            resultList.IsSuccess = false;
                            return Ok(JsonConvert.SerializeObject(resultList));
                        }
                        else
                        {
                            resultList.Message = "Who's Who Details already exists.";
                            resultList.IsSuccess = false;
                            return Ok(JsonConvert.SerializeObject(resultList));
                        }
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        if (pCMUTeamMasterModel.ispcmuteam == true)
                        {
                            resultList.Message = "Error while creating Who's Who Details";
                            return Ok(UtilityHelper.SerializeObject(resultList));
                        }
                        else
                        {
                            resultList.Message = "Error while creating Who's Who Details";
                            return Ok(UtilityHelper.SerializeObject(resultList));
                        }
                    }
                    else
                    {
                        if (pCMUTeamMasterModel.ispcmuteam == true)
                        {
                            resultList.Message = "Error while creating PCMU Team Details";
                            return Ok(UtilityHelper.SerializeObject(resultList));
                        }
                        else
                        {
                            resultList.Message = "Error while creating Who's Who Details";
                            return Ok(UtilityHelper.SerializeObject(resultList));
                        }
                    }
                }
                if (pCMUTeamMasterModel.ispcmuteam == true)
                {
                    resultList.Message = "Error while creating PCMU Team Details";
                    return BadRequest(JsonConvert.SerializeObject(resultList));
                }
                else
                {
                    resultList.Message = "Error while creating Who's Who Details";
                    return BadRequest(JsonConvert.SerializeObject(resultList));
                }
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdatePCMUTeamMaster")]
        public IActionResult UpdatePCMUTeamMaster(PCMUTeamMasterModel pCMUTeamMasterModel)
        {
            var jString = JsonConvert.SerializeObject(pCMUTeamMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.UpdatePCMUTeamMaster(pCMUTeamMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        if (pCMUTeamMasterModel.ispcmuteam == true)
                        {
                            resultList.Message = "PCMU Team Details Updated successfully";
                            return Created("", UtilityHelper.SerializeObject(resultList));
                        }
                        else
                        {
                            resultList.Message = "Who's Who Details Updated successfully";
                            return Created("", UtilityHelper.SerializeObject(resultList));
                        }
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        if (pCMUTeamMasterModel.ispcmuteam == true)
                        {
                            resultList.Message = "PCMU Team Details already exists.";
                            resultList.IsSuccess = false;
                            return Ok(JsonConvert.SerializeObject(resultList));
                        }
                        else
                        {
                            resultList.Message = "Who's Who Details already exists.";
                            resultList.IsSuccess = false;
                            return Ok(JsonConvert.SerializeObject(resultList));
                        }
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        if (pCMUTeamMasterModel.ispcmuteam == true)
                        {
                            resultList.Message = "Error while updating PCMU Team Details";
                            return Ok(UtilityHelper.SerializeObject(resultList));
                        }
                        else
                        {
                            resultList.Message = "Error while updating Who's Who Details";
                            return Ok(UtilityHelper.SerializeObject(resultList));
                        }
                    }
                    else
                    {
                        if (pCMUTeamMasterModel.ispcmuteam == true)
                        {
                            resultList.Message = "Error while updating PCMU Team Details";
                            return Ok(UtilityHelper.SerializeObject(resultList));
                        }
                        else
                        {
                            resultList.Message = "Error while updating Who's Who Details";
                            return Ok(UtilityHelper.SerializeObject(resultList));
                        }
                    }
                }
                if (pCMUTeamMasterModel.ispcmuteam == true)
                {
                    resultList.Message = "Error while updating PCMU Team Details";
                    return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
                }
                else
                {
                    resultList.Message = "Error while updating Who's Who Details";
                    return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
                }
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeletePCMUTeamMaster")]
        public IActionResult DeletePCMUTeamMaster(PCMUTeamMasterModel pCMUTeamMasterModel)
        {
            var jString = JsonConvert.SerializeObject(pCMUTeamMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.DeletePCMUTeamMaster(pCMUTeamMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        if (pCMUTeamMasterModel.ispcmuteam == true)
                        {
                            resultList.Message = "PCMU Team Details deleted successfully";
                            return Created("", UtilityHelper.SerializeObject(resultList));
                        }
                        else
                        {
                            resultList.Message = "Who's Who Details deleted successfully";
                            return Created("", UtilityHelper.SerializeObject(resultList));
                        }
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        if (pCMUTeamMasterModel.ispcmuteam == true)
                        {
                            resultList.Message = "PCMU Team Details already exists.";
                            resultList.IsSuccess = false;
                            return Ok(JsonConvert.SerializeObject(resultList));
                        }
                        else
                        {
                            resultList.Message = "Who's Who Details already exists.";
                            resultList.IsSuccess = false;
                            return Ok(JsonConvert.SerializeObject(resultList));
                        }
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        if (pCMUTeamMasterModel.ispcmuteam == true)
                        {
                            resultList.Message = "Error while delete PCMU Team Details";
                            return Ok(UtilityHelper.SerializeObject(resultList));
                        }
                        else
                        {
                            resultList.Message = "Error while delete Who's Who Details";
                            return Ok(UtilityHelper.SerializeObject(resultList));
                        }
                    }
                    else
                    {
                        if (pCMUTeamMasterModel.ispcmuteam == true)
                        {
                            resultList.Message = "Error while delete PCMU Team Details";
                            return Ok(UtilityHelper.SerializeObject(resultList));
                        }
                        else
                        {
                            resultList.Message = "Error while delete Who's Who Details";
                            return Ok(UtilityHelper.SerializeObject(resultList));
                        }
                    }
                }
                if (pCMUTeamMasterModel.ispcmuteam == true)
                {
                    resultList.Message = "Error while delete PCMU Team Details";
                    return BadRequest(JsonConvert.SerializeObject(resultList));
                }
                else
                {
                    resultList.Message = "Error while delete Who's Who Details";
                    return BadRequest(UtilityHelper.SerializeObject(resultList));
                }
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        #region Press Release Master
        [HttpPost, Route("FetchPressReleaseMaster")]
        public IActionResult FetchPressReleaseMaster(PressReleaseMasterModel pressReleaseMasterModel)
        {
            var jString = JsonConvert.SerializeObject(pressReleaseMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.FetchPressReleaseMaster(pressReleaseMasterModel);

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

        [HttpPost, Route("AddPressReleaseMaster")]
        public IActionResult AddPressReleaseMaster(PressReleaseMasterModel pressReleaseMasterModel)
        {
            var jString = JsonConvert.SerializeObject(pressReleaseMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.AddPressReleaseMaster(pressReleaseMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Press Release Details added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Press Release Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating Press Release Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Press Release Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating Press Release Details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdatePressReleaseMaster")]
        public IActionResult UpdatePressReleaseMaster(PressReleaseMasterModel pressReleaseMasterModel)
        {
            var jString = JsonConvert.SerializeObject(pressReleaseMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.UpdatePressReleaseMaster(pressReleaseMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Press Release Details Updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Press Release Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while updating Press Release Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Press Release Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Press Release Details";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeletePressReleaseMaster")]
        public IActionResult DeletePressReleaseMaster(PressReleaseMasterModel pressReleaseMasterModel)
        {
            var jString = JsonConvert.SerializeObject(pressReleaseMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.DeletePressReleaseMaster(pressReleaseMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Press Release Details deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Press Release Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while delete Press Release Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while delete Press Release Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while delete Press Release Details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        #region Tender Status Master

        [HttpGet, Route("GetTenderStatusMaster")]
        public IActionResult GetTenderStatusMaster()
        {
            var jString = JsonConvert.SerializeObject("");
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.GetTenderStatusMaster();

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString);
                return BadRequest(new { message = ex.Message });
            }
        }


        [HttpGet, Route("GetTenderFormOfContractMaster")]
        public IActionResult GetTenderFormOfContractMaster()
        {
            var jString = JsonConvert.SerializeObject("");
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.GetTenderFormOfContractMaster();

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet, Route("GetTenderCategoryMaster")]
        public IActionResult GetTenderCategoryMaster()
        {
            var jString = JsonConvert.SerializeObject("");
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.GetTenderCategoryMaster();

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet, Route("GetTenderTypeMaster")]
        public IActionResult GetTenderTypeMaster()
        {
            var jString = JsonConvert.SerializeObject("");
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.GetTenderTypeMaster();

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString);
                return BadRequest(new { message = ex.Message });
            }
        }

        #endregion

        #region News Article Master
        [HttpPost, Route("FetchNewsArticleMaster")]
        public IActionResult FetchNewsArticleMaster(NewsArticleModel newsArticleModel)
        {
            var jString = JsonConvert.SerializeObject(newsArticleModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.FetchNewsArticleMaster(newsArticleModel);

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

        [HttpPost, Route("AddNewsArticleMaster")]
        public IActionResult AddNewsArticleMaster(NewsArticleModel newsArticleModel)
        {
            var jString = JsonConvert.SerializeObject(newsArticleModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.AddNewsArticleMaster(newsArticleModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "News Article Details added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "News Article Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating News Article Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating News Article Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating News Article Details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdateNewsArticleMaster")]
        public IActionResult UpdateNewsArticleMaster(NewsArticleModel newsArticleModel)
        {
            var jString = JsonConvert.SerializeObject(newsArticleModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.UpdateNewsArticleMaster(newsArticleModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "News Article Details Updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "News Article Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while updating News Article Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating News Article Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating News Article Details";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteNewsArticleMaster")]
        public IActionResult DeleteNewsArticleMaster(NewsArticleModel newsArticleModel)
        {
            var jString = JsonConvert.SerializeObject(newsArticleModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.DeleteNewsArticleMaster(newsArticleModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "News Article Details deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "News Article Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while delete News Article Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while delete News Article Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while delete News Article Details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        #region Guide Line Master
        [HttpPost, Route("FetchGuideLineMaster")]
        public IActionResult FetchGuideLineMaster(GuideLineModel guideLineModel)
        {
            var jString = JsonConvert.SerializeObject(guideLineModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.FetchGuideLineMaster(guideLineModel);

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

        [HttpPost, Route("AddGuideLineMaster")]
        public IActionResult AddGuideLineMaster(GuideLineModel guideLineModel)
        {
            var jString = JsonConvert.SerializeObject(guideLineModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.AddGuideLineMaster(guideLineModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Guide Line Details added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Guide Line Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating Guide Line Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Guide Line Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating Guide Line Details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdateGuideLineMaster")]
        public IActionResult UpdateGuideLineMaster(GuideLineModel guideLineModel)
        {
            var jString = JsonConvert.SerializeObject(guideLineModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.UpdateGuideLineMaster(guideLineModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Guide Line Details Updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Guide Line Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while updating Guide Line Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Guide Line Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Guide Line Details";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteGuideLineMaster")]
        public IActionResult DeleteGuideLineMaster(GuideLineModel guideLineModel)
        {
            var jString = JsonConvert.SerializeObject(guideLineModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.DeleteGuideLineMaster(guideLineModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Guide Line Details deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Guide Line Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while delete Guide Line Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while delete Guide Line Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while delete Guide Line Details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        [HttpPost, Route("AddFeedbackFormData")]
        public IActionResult AddFeedbackFormData(FeedbackModel feedbackModel)
        {
            var jString = JsonConvert.SerializeObject(feedbackModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.AddFeedbackFormData(feedbackModel);

                if (resultList.IsSuccess && resultList.Data != null)
                { 
                    if(feedbackModel.check == 1)
                    {
                        feedbackModel.feedbackId = resultList.Data.Rows[0][0].ToString();
                        var isSent = SendEmailNotification(feedbackModel);
                    }

                    if (resultList.Data.Rows[0][0].ToString() != string.Empty)
                    {
                        resultList.Message = "Feedback added successfully";
                        return Created("",UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Feedback";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating Feedback";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        private int SendEmailNotification(FeedbackModel feedbackModel)
        {
            int isSent = 0;

            var ToEmailIds = feedbackModel.emailAddress.ToString();

            var EmailSubject = "New Feedback Added";

            var EmailContent = "";
            EmailContent = "<HTML><BODY>Dear <b>" + feedbackModel.fullName + ",</b>";
            EmailContent = EmailContent + "<p>Feedback ID: "+ feedbackModel.feedbackId + " has been Created.</p>";
            EmailContent = EmailContent + "<p>FeedBack Details :</p>";
            EmailContent = EmailContent + "<table border=" + 1 + " cellpadding=" + 0 + " cellspacing=" + 0 + " width = " + 500 + "><tr><th>Full Name</th><th>Email Address</th><th>Mobile</th><th>Gender</th><th>Message</th></tr>" +
                "<tr><td>" + feedbackModel.fullName + "</td><td>" + feedbackModel.emailAddress + "</td><td>" + feedbackModel.mobileNo + "</td><td>" + feedbackModel.gender + "</td><td>" + feedbackModel.message + "</td></tr></table>";
            EmailContent = EmailContent + "<p>Thanks & Regards,</p>";
            EmailContent = EmailContent + "<p>Administrator.</p>";
            EmailContent = EmailContent + "</BODY></HTML>";

            try
            {
                isSent = Constant.EmailSettings.SendEmail(ToEmailIds, "", "", EmailContent, EmailSubject);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), "SendEmailNotification", "");
                return 0;
            }

            return isSent;
        }

        [HttpPost, Route("FetchFeedbackDetails")]
        public IActionResult FetchFeedbackDetails(FeedbackModel feedbackModel)
        {
            var jString = JsonConvert.SerializeObject(feedbackModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.FetchFeedbackDetails(feedbackModel);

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

        #region Common Document Master
        [HttpPost, Route("FetchMenuDetailsPageList")]
        public IActionResult FetchMenuDetailsPageList(CommonDocumentModel commonDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(commonDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.FetchMenuDetailsPageList(commonDocumentModel);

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

        [HttpPost, Route("FetchCommonDocumentMaster")]
        public IActionResult FetchCommonDocumentMaster(CommonDocumentModel commonDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(commonDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.FetchCommonDocumentMaster(commonDocumentModel);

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

        [HttpPost, Route("AddCommonDocumentMaster")]
        public IActionResult AddCommonDocumentMaster(CommonDocumentModel commonDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(commonDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.AddCommonDocumentMaster(commonDocumentModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Document Details added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Document Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating Document Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Document Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating Document Details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdateCommonDocumentMaster")]
        public IActionResult UpdateCommonDocumentMaster(CommonDocumentModel commonDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(commonDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.UpdateCommonDocumentMaster(commonDocumentModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Document Details Updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Document Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while updating Document Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Guide Line Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Document Details";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteCommonDocumentMaster")]
        public IActionResult DeleteCommonDocumentMaster(CommonDocumentModel commonDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(commonDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.DeleteCommonDocumentMaster(commonDocumentModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Document Details deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Document Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while delete Document Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while delete Document Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while delete Document Details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        #region Common Project Component Master
        [HttpPost, Route("FetchProjectComponentPageList")]
        public IActionResult FetchProjectComponentPageList(CommonProjectComponentModel commonProjectComponentModel)
        {
            var jString = JsonConvert.SerializeObject(commonProjectComponentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.FetchProjectComponentPageList(commonProjectComponentModel);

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

        [HttpPost, Route("FetchCommonProjectComponentMaster")]
        public IActionResult FetchCommonProjectComponentMaster(CommonProjectComponentModel commonProjectComponentModel)
        {
            var jString = JsonConvert.SerializeObject(commonProjectComponentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.FetchCommonProjectComponentMaster(commonProjectComponentModel);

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

        [HttpPost, Route("AddCommonProjectComponentMaster")]
        public IActionResult AddCommonProjectComponentMaster(CommonProjectComponentModel commonProjectComponentModel)
        {
            var jString = JsonConvert.SerializeObject(commonProjectComponentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.AddCommonProjectComponentMaster(commonProjectComponentModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Project Component Details added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Project Component Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating Project Component Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Project Component Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating Project Component Details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdateCommonProjectComponentMaster")]
        public IActionResult UpdateCommonProjectComponentMaster(CommonProjectComponentModel commonProjectComponentModel)
        {
            var jString = JsonConvert.SerializeObject(commonProjectComponentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.UpdateCommonProjectComponentMaster(commonProjectComponentModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Project Component Details Updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Project Component Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while updating Project Component Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Project Component Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Project Component Details";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteCommonProjectComponentMaster")]
        public IActionResult DeleteCommonProjectComponentMaster(CommonProjectComponentModel commonProjectComponentModel)
        {
            var jString = JsonConvert.SerializeObject(commonProjectComponentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.DeleteCommonProjectComponentMaster(commonProjectComponentModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Project Component Details deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Project Component Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while delete Project Component Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while delete Project Component Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while delete Project Component Details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion


        [HttpPost, Route("FetchSiteVisitCountData")]
        public IActionResult FetchSiteVisitCountData(SiteVisitModel siteVisitModel)
        {
            var jString = JsonConvert.SerializeObject(siteVisitModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.FetchSiteVisitCountData(siteVisitModel);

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

        [HttpPost, Route("AddSiteVisitCountData")]
        public IActionResult AddSiteVisitCountData(SiteVisitModel siteVisitModel)
        {
            var jString = JsonConvert.SerializeObject(siteVisitModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.AddSiteVisitCountData(siteVisitModel);
                return Ok(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("AddLoggedInUserCountData")]
        public IActionResult AddLoggedInUserCountData(SiteVisitModel siteVisitModel)
        {
            var jString = JsonConvert.SerializeObject(siteVisitModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.AddLoggedInUserCountData(siteVisitModel);
                return Ok(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        #region Infomative Master Data
        [HttpPost, Route("FetchInfomativeMasterData")]
        public IActionResult FetchInfomativeMasterData(InfomativeMasterModel infoModel)
        {
            var jString = JsonConvert.SerializeObject(infoModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.FetchInfomativeMasterData(infoModel);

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

        [HttpPost, Route("AddInfomativeMasterData")]
        public IActionResult AddInfomativeMasterData(InfomativeMasterModel infoModel)
        {
            var jString = JsonConvert.SerializeObject(infoModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.AddInfomativeMasterData(infoModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Marquee Info added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Marquee Info already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating Marquee Info";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Marquee Info";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating Marquee Info";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdateInfomativeMasterData")]
        public IActionResult UpdateInfomativeMasterData(InfomativeMasterModel infoModel)
        {
            var jString = JsonConvert.SerializeObject(infoModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.UpdateInfomativeMasterData(infoModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Marquee Info updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Marquee Info already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Marquee Info already exists";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Marquee Info";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Marquee Info";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteInfomativeMasterData")]
        public IActionResult DeleteInfomativeMasterData(InfomativeMasterModel infoModel)
        {
            var jString = JsonConvert.SerializeObject(infoModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.DeleteInfomativeMasterData(infoModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Marquee Info deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while deleting Marquee Info";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while deleting Marquee Info";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                if (resultList.Message == null)
                {
                    resultList.Message = "Error while deleting Marquee Info";
                    return BadRequest(JsonConvert.SerializeObject(resultList));
                }
                resultList.Message = "Error while deleting Marquee Info";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        #region Tender Master CBO Proposal Saction CBO Name Data
        [HttpPost, Route("FetchTenderCBOProposalSaction")]
        public IActionResult FetchTenderCBOProposalSaction(TenderMasterModel obj)
        {
            var jString = JsonConvert.SerializeObject("");
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.FetchTenderCBOProposalSaction(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString);
                return BadRequest(new { message = ex.Message });
            }
        }
        #endregion

        #region Market Reports Master
        [HttpPost, Route("GetMarketReportsDetails")]
        public IActionResult GetMarketReportsDetails(MarketReportModel commonDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(commonDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            MarketReportModel marketReportModel = new MarketReportModel();
            MarketReportDataModel marketReportData = new MarketReportDataModel();

            try
            {
                var resultList = _ICMSDashboard.GetMarketReportsDetails(commonDocumentModel);

                if (resultList.IsSuccess && resultList.Data != "[]")
                {
                    var output = JsonConvert.DeserializeObject<List<dynamic>>(resultList.Data);

                    var currentdata = output[0].currentdate;
                    marketReportData.currentDateModel = new List<CurrentDateModel>();
                    marketReportData.currentDateModel = JsonConvert.DeserializeObject<List<CurrentDateModel>>(currentdata.ToString());

                    var previousdata = output[0].previousdate;
                    marketReportData.previousDateModel = new List<PreviousDateModel>();
                    marketReportData.previousDateModel = JsonConvert.DeserializeObject<List<PreviousDateModel>>(previousdata.ToString());

                    var archievedata = output[0].archievedate;
                    marketReportData.marketReportModel = new List<MarketReportModel>();
                    marketReportData.marketReportModel = JsonConvert.DeserializeObject<List<MarketReportModel>>(archievedata.ToString());

                    result1.data = marketReportData;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);

                    //return Ok(UtilityHelper.SerializeObject(resultList));
                } else if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.data = marketReportModel;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
                //return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("AddMarketReportsMaster")]
        public IActionResult AddMarketReportsMaster(MarketReportModel commonDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(commonDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.AddMarketReportsMaster(commonDocumentModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Market reports details added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Market reports details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating Market reports details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Market reports details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating Market reports details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdateMarketReportsMaster")]
        public IActionResult UpdateMarketReportsMaster(MarketReportModel commonDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(commonDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.UpdateMarketReportsMaster(commonDocumentModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Market reports details updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Market reports details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while updating Market reports details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Market reports details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Market reports details";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteMarketReportsMaster")]
        public IActionResult DeleteMarketReportsMaster(MarketReportModel commonDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(commonDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.DeleteMarketReportsMaster(commonDocumentModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Market reports details deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Market reports details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while delete Market reports details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while delete Market reports details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while delete Market reports details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        #region Commodity Market
        [HttpPost, Route("FetchcommoditymarketMaster")]
        public IActionResult FetchcommoditymarketMaster(CommodityMarketModel commonDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(commonDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            CommodityMarketModel commodityMarketModel = new CommodityMarketModel();

            try
            {
                var resultList = _ICMSDashboard.FetchcommoditymarketMaster(commonDocumentModel);

                if (resultList.IsSuccess && resultList.Data != "[]")
                {
                    var output = JsonConvert.DeserializeObject<List<CommodityMarketModel>>(resultList.Data);
                    result1.data = output;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                    //return Ok(UtilityHelper.SerializeObject(resultList));

                } else if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.data = resultList.Data;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
                //return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("AddcommoditymarketMaster")]
        public IActionResult AddcommoditymarketMaster(CommodityMarketModel commonDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(commonDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.AddcommoditymarketMaster(commonDocumentModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Commodity market details added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Commodity market details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating Commodity market details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Commodity market details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating Commodity market details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdatecommoditymarketMaster")]
        public IActionResult UpdatecommoditymarketMaster(CommodityMarketModel commonDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(commonDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.UpdatecommoditymarketMaster(commonDocumentModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Commodity market details Updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Commodity market details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while updating Commodity market details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Commodity market details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Commodity market details";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeletecommoditymarketMaster")]
        public IActionResult DeletecommoditymarketMaster(CommodityMarketModel commonDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(commonDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.DeletecommoditymarketMaster(commonDocumentModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Commodity market details deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Commodity market details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while delete Commodity market details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while delete Commodity market details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while delete Commodity market details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        #region Early Warning
        [HttpPost, Route("FetchEarlyWarningSignalMaster")]
        public IActionResult FetchEarlyWarningSignalMaster(EarlyWarningSignals commonDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(commonDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            EarlyWarningSignals earlyWarningSignals = new EarlyWarningSignals();

            try
            {
                var resultList = _ICMSDashboard.FetchEarlyWarningSignalMaster(commonDocumentModel);

                if (resultList.IsSuccess && resultList.Data != "[]")
                {
                    var output = JsonConvert.DeserializeObject<List<EarlyWarningSignals>>(resultList.Data);
                    result1.data = output;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                    //return Ok(UtilityHelper.SerializeObject(resultList));
                } else if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.data = resultList.Data;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
                //return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("AddEarlyWarningSignalMaster")]
        public IActionResult AddEarlyWarningSignalMaster(EarlyWarningSignals commonDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(commonDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.AddEarlyWarningSignalMaster(commonDocumentModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Early warning signals added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Early warning signals already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating Early warning signals";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Early warning signals";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating Early warning signals";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdateEarlyWarningSignalMaster")]
        public IActionResult UpdateEarlyWarningSignalMaster(EarlyWarningSignals commonDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(commonDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.UpdateEarlyWarningSignalMaster(commonDocumentModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Early warning signals Updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Early warning signals already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while updating Early warning signals";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Early warning signals";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Early warning signals";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteEarlyWarningSignalMaster")]
        public IActionResult DeleteEarlyWarningSignalMaster(EarlyWarningSignals commonDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(commonDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.DeleteEarlyWarningSignalMaster(commonDocumentModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Early warning signals deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Early warning signals already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while delete Early warning signals";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while delete Early warning signals";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while delete Early warning signals";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        #region Crisis Management Plan
        [HttpPost, Route("FetchCrisisMangementPlanMaster")]
        public IActionResult FetchCrisisMangementPlanMaster(CrisisManagementPlanModel commonDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(commonDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            CrisisManagementPlanModel crisisManagementPlanModel = new CrisisManagementPlanModel();
            try
            {
                var resultList = _ICMSDashboard.FetchCrisisMangementPlanMaster(commonDocumentModel);

                if (resultList.IsSuccess && resultList.Data != "[]")
                {
                    var output = JsonConvert.DeserializeObject<List<CrisisManagementPlanModel>>(resultList.Data);
                    result1.data = output;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                    //return Ok(UtilityHelper.SerializeObject(resultList));
                } else if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.data = resultList.Data;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
                //return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("AddCrisisMangementPlanMaster")]
        public IActionResult AddCrisisMangementPlanMaster(CrisisManagementPlanModel commonDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(commonDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.AddCrisisMangementPlanMaster(commonDocumentModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Crisis management plan details added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Crisis management plan details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while Crisis management plan details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while Crisis management plan details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while Crisis management plan details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdateCrisisMangementPlanMaster")]
        public IActionResult UpdateCrisisMangementPlanMaster(CrisisManagementPlanModel commonDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(commonDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.UpdateCrisisMangementPlanMaster(commonDocumentModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Crisis management plan details Updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Crisis management plan details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while updating Crisis management plan details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Crisis mangement plan details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Crisis management plan details";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteCrisisMangementPlanMaster")]
        public IActionResult DeleteCrisisMangementPlanMaster(CrisisManagementPlanModel commonDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(commonDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.DeleteCrisisMangementPlanMaster(commonDocumentModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Crisis management plan details deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Crisis management plan details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while delete Crisis management plan details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while delete Crisis management plan details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while delete Crisis management plan details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        #region Knowledge Repository
        [HttpPost, Route("FetchKnowledgeRepositoryDetails")]
        public IActionResult FetchKnowledgeRepositoryDetails(KnowledgeRepositoryModel commonDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(commonDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            KnowledgeRepositoryModel knowledgeRepositoryModel = new KnowledgeRepositoryModel();
            try
            {
                var resultList = _ICMSDashboard.FetchKnowledgeRepositoryDetails(commonDocumentModel);

                if (resultList.IsSuccess && resultList.Data != "[]")
                {
                    var output = JsonConvert.DeserializeObject<List<KnowledgeRepositoryModel>>(resultList.Data);
                    result1.data = output;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                else if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.data = resultList.Data; //knowledgeRepositoryModel;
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
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("AddKnowledgeRepositoryMaster")]
        public IActionResult AddKnowledgeRepositoryMaster(KnowledgeRepositoryModel commonDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(commonDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.AddKnowledgeRepositoryMaster(commonDocumentModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Knowledge repository details added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Knowledge repository details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while Knowledge repository details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while Knowledge repository details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while Knowledge repository details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdateKnowledgeRepositoryMaster")]
        public IActionResult UpdateKnowledgeRepositoryMaster(KnowledgeRepositoryModel commonDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(commonDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.UpdateKnowledgeRepositoryMaster(commonDocumentModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Knowledge repository details Updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Knowledge repository details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while updating Knowledge repository details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Knowledge repository details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Knowledge repository details";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteKnowledgeRepositoryMaster")]
        public IActionResult DeleteKnowledgeRepositoryMaster(KnowledgeRepositoryModel commonDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(commonDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.DeleteKnowledgeRepositoryMaster(commonDocumentModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Knowledge repository details deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Knowledge repository details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while delete Knowledge repository details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while delete Knowledge repository details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while delete Knowledge repository details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        #region Workshop Training Master
        [HttpPost, Route("GetWorkshopTrainingDetails")]
        public IActionResult GetWorkshopTrainingDetails(WorkshopTrainingModel commonDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(commonDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            WorkshopTrainingModel workshopTrainingModel = new WorkshopTrainingModel();

            try
            {
                var resultList = _ICMSDashboard.GetWorkshopTrainingDetails(commonDocumentModel);

                if (resultList.IsSuccess && resultList.Data != "[]")
                {
                    var output = JsonConvert.DeserializeObject<List<WorkshopTrainingModel>>(resultList.Data);

                    result1.data = output;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);

                    //return Ok(UtilityHelper.SerializeObject(resultList));
                }
                else if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.data = resultList.Data; //workshopTrainingModel;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
                //return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("AddWorkshopTrainingMaster")]
        public IActionResult AddWorkshopTrainingMaster(WorkshopTrainingModel commonDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(commonDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.AddWorkshopTrainingMaster(commonDocumentModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Workshop & Training details added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Workshop & Training details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating Workshop & Training details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Workshop & Training details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating Workshop & Training details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdateWorkshopTrainingMaster")]
        public IActionResult UpdateWorkshopTrainingMaster(WorkshopTrainingModel commonDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(commonDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.UpdateWorkshopTrainingMaster(commonDocumentModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Workshop & Training details updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Workshop & Training details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while updating Workshop & Training details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Workshop & Training details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Workshop & Training details";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteWorkshopTrainingMaster")]
        public IActionResult DeleteWorkshopTrainingMaster(WorkshopTrainingModel commonDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(commonDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.DeleteWorkshopTrainingMaster(commonDocumentModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Workshop & Training details deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Workshop & Training details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while delete Workshop & Training details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while delete Workshop & Training details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while delete Workshop & Training details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpGet, Route("GetWorkshopTrainingDataMaster")]
        public IActionResult GetWorkshopTrainingDataMaster()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            try
            {
                var resultList = _ICMSDashboard.GetWorkshopTrainingDataMaster();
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
        #endregion

        #region Feedback Master
        [HttpPost, Route("GetFeedbackDetails")]
        public IActionResult GetFeedbackDetails(FeedbackMasterDetailModel commonDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(commonDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            FeedbackMasterDetailModel feedbackReportModel = new FeedbackMasterDetailModel();

            try
            {
                var resultList = _ICMSDashboard.GetFeedbackDetails(commonDocumentModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    //var output = JsonConvert.DeserializeObject<List<FeedbackMasterDetailModel>>(resultList.Data);
                    result1.data = resultList.Data;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);

                    //return Ok(UtilityHelper.SerializeObject(resultList));
                }
                /*else if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.data = feedbackReportModel;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }*/
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
                //return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("AddFeedbackMaster")]
        public IActionResult AddFeedbackMaster(FeedbackMasterDetailModel commonDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(commonDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _ICMSDashboard.AddFeedbackMaster(commonDocumentModel);

                if (resultList.Data.Rows[0][0].ToString() == "2")
                {
                    result1.ReturnStatus = false;
                    result1.ReturnMessage = "Please send feedback type.";
                    result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                    return BadRequest(result1);
                }
                else if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                    //if (resultList.Data.Rows[0][0].ToString() == "1")
                    //{
                    //    resultList.Message = "Market reports details added successfully";
                    //    return Created("", UtilityHelper.SerializeObject(resultList));
                    //}
                    //else if (resultList.Data.Rows[0][0].ToString() == "2")
                    //{
                    //    resultList.Message = "Market reports details already exists.";
                    //    resultList.IsSuccess = false;
                    //    return Ok(JsonConvert.SerializeObject(resultList));
                    //}
                    //else if (resultList.Data.Rows[0][0].ToString() == "3")
                    //{
                    //    resultList.Message = "Error while creating Market reports details";
                    //    return Ok(UtilityHelper.SerializeObject(resultList));
                    //}
                    //else
                    //{
                    //    resultList.Message = "Error while creating Market reports details";
                    //    return Ok(UtilityHelper.SerializeObject(resultList));
                    //}
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }

        //[HttpPost, Route("UpdateFeedbackMaster")]
        //public IActionResult UpdateFeedbackMaster(FeedbackMasterDetailModel commonDocumentModel)
        //{
        //    var jString = JsonConvert.SerializeObject(commonDocumentModel);
        //    string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
        //    try
        //    {
        //        var resultList = _ICMSDashboard.UpdateFeedbackMaster(commonDocumentModel);

        //        if (resultList.IsSuccess && resultList.Data != null)
        //        {
        //            if (resultList.Data.Rows[0][0].ToString() == "1")
        //            {
        //                resultList.Message = "Market reports details updated successfully";
        //                return Created("", UtilityHelper.SerializeObject(resultList));
        //            }
        //            else if (resultList.Data.Rows[0][0].ToString() == "2")
        //            {
        //                resultList.Message = "Market reports details already exists.";
        //                resultList.IsSuccess = false;
        //                return Ok(JsonConvert.SerializeObject(resultList));
        //            }
        //            else if (resultList.Data.Rows[0][0].ToString() == "3")
        //            {
        //                resultList.Message = "Error while updating Market reports details";
        //                return Ok(UtilityHelper.SerializeObject(resultList));
        //            }
        //            else
        //            {
        //                resultList.Message = "Error while updating Market reports details";
        //                return Ok(UtilityHelper.SerializeObject(resultList));
        //            }
        //        }
        //        resultList.Message = "Error while updating Market reports details";
        //        return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
        //    }
        //    catch (Exception ex)
        //    {
        //        _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
        //        return BadRequest(new { message = ex.Message, isException = true });
        //    }
        //}

        [HttpPost, Route("DeleteFeedbackMaster")]
        public IActionResult DeleteFeedbackMaster(FeedbackMasterDetailModel commonDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(commonDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.DeleteFeedbackMaster(commonDocumentModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Feedback details deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Feedback details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while delete Feedback details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while delete Feedback details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while delete Feedback details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        #region News Master
        [HttpPost, Route("GetNewsDetails")]
        public IActionResult GetNewsDetails(NewsDetailModel commonDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(commonDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            NewsDetailModel newsDetailModel = new NewsDetailModel();

            try
            {
                var resultList = _ICMSDashboard.GetNewsDetails(commonDocumentModel);

                if (resultList.IsSuccess && resultList.Data != "[]")
                {
                    var output = JsonConvert.DeserializeObject<List<NewsDetailModel>>(resultList.Data);

                    result1.data = output;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);

                    //return Ok(UtilityHelper.SerializeObject(resultList));
                }
                else if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.data = resultList.Data; //newsDetailModel;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
                //return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("AddNewsMaster")]
        public IActionResult AddNewsMaster(NewsDetailModel commonDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(commonDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.AddNewsMaster(commonDocumentModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "News details added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "News details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating News details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating News details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating News details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdateNewsMaster")]
        public IActionResult UpdateNewsMaster(NewsDetailModel commonDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(commonDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.UpdateNewsMaster(commonDocumentModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "News details updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "News details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while updating News details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating News details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating News details";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteNewsMaster")]
        public IActionResult DeleteNewsMaster(NewsDetailModel commonDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(commonDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.DeleteNewsMaster(commonDocumentModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "News details deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "News details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while delete News details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while delete News details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while delete News details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        #region Event Master
        [HttpPost, Route("GetEventDetails")]
        public IActionResult GetEventDetails(EventDetailModel commonDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(commonDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            EventDetailModel newsDetailModel = new EventDetailModel();

            try
            {
                var resultList = _ICMSDashboard.GetEventDetails(commonDocumentModel);

                if (resultList.IsSuccess && resultList.Data != "[]")
                {
                    var output = JsonConvert.DeserializeObject<List<EventDetailModel>>(resultList.Data);

                    result1.data = output;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);

                    //return Ok(UtilityHelper.SerializeObject(resultList));
                }
                else if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.data = resultList.Data; //newsDetailModel;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
                //return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("AddEventDetailMaster")]
        public IActionResult AddEventDetailMaster(EventDetailModel commonDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(commonDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.AddEventDetailMaster(commonDocumentModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Event details added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Event details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating Event details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Event details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating Event details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdateEventDetailMaster")]
        public IActionResult UpdateEventDetailMaster(EventDetailModel commonDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(commonDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.UpdateEventDetailMaster(commonDocumentModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Event details updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Event details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while updating Event details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Event details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Event details";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteEventDetailMaster")]
        public IActionResult DeleteEventDetailMaster(EventDetailModel commonDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(commonDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.DeleteEventDetailMaster(commonDocumentModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Event details deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Event details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while delete Event details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while delete Event details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while delete Event details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion

        #region Photo Gallery Master
        [HttpPost, Route("GetPhotoGalleryDetailMaster")]
        public IActionResult GetPhotoGalleryDetailMaster(PhotoGalleryModel commonDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(commonDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            PhotoGalleryModel photoGalleryModel = new PhotoGalleryModel();

            try
            {
                var resultList = _ICMSDashboard.GetPhotoGalleryDetailMaster(commonDocumentModel,true);

                if (resultList != null)
                {

                    result1.data = resultList;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                    //return Ok(UtilityHelper.SerializeObject(resultList));
                }
                else 
                {
                    result1.ReturnStatus = false;
                    result1.ReturnMessage = "Record Not Found!";
                    result1.ResponseCode = (int)HttpStatusCode.NotFound;
                    return NotFound(result1);
                }
                //return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("GetPhotoGalleryDetailMasterWeb")]
        public IActionResult GetPhotoGalleryDetailMasterWeb(PhotoGalleryModel commonDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(commonDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            PhotoGalleryModel photoGalleryModel = new PhotoGalleryModel();

            try
            {
                var resultList = _ICMSDashboard.GetPhotoGalleryDetailMaster(commonDocumentModel);

                if (resultList != null)
                {

                    result1.data = resultList;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                    //return Ok(UtilityHelper.SerializeObject(resultList));
                }
                else
                {
                    result1.ReturnStatus = false;
                    result1.ReturnMessage = "Record Not Found!";
                    result1.ResponseCode = (int)HttpStatusCode.NotFound;
                    return NotFound(result1);
                }
                //return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost, Route("AddPhotoGalleryDetailMaster")]
        public IActionResult AddPhotoGalleryDetailMaster(PhotoGalleryModel commonDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(commonDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.AddPhotoGalleryDetailMaster(commonDocumentModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Photo gallery details added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Photo gallery details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating Photo gallery details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Photo gallery details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating Photo gallery details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdatePhotoGalleryDetailMaster")]
        public IActionResult UpdatePhotoGalleryDetailMaster(PhotoGalleryModel commonDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(commonDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.UpdatePhotoGalleryDetailMaster(commonDocumentModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Photo gallery details updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Photo gallery details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while updating Photo gallery details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Photo gallery details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Photo gallery details";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeletePhotoGalleryDetailMaster")]
        public IActionResult DeletePhotoGalleryDetailMaster(PhotoGalleryModel commonDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(commonDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.DeletePhotoGalleryDetailMaster(commonDocumentModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Photo gallery details deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Photo gallery details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while delete Photo gallery details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while delete Photo gallery details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while delete Photo gallery details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion
        [Authorize]
        [HttpPost, Route("UploadAttchmentsMobile")]
        public IActionResult UploadAttchmentsMobile(IFormCollection data)
        {
            var jString = JsonConvert.SerializeObject(data);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            string path = "";
            string filename = "";
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                foreach (var file in data.Files)
                {
                    if (file.Length > 0)
                    {
                        using (var ms = new MemoryStream())
                        {
                            file.CopyTo(ms);
                            var invalidChars = new[] { "%", "$", "#", "@", "/", "_", "*" };
                            var fileBytes = ms.ToArray();
                            string fileExtension = Path.GetExtension(file.FileName);
                            string myFileName = Path.GetFileNameWithoutExtension(file.FileName);
                            var fileName = Path.GetFileName(myFileName + "_" + DateTime.Now.ToString("ddmmyyhhmmss"));
                            var sanitizedFileName = invalidChars.Aggregate(fileName,
                                        (current, c) => current.Replace(c, ""));

                            var FullFileName = sanitizedFileName + fileExtension;
                            path = SaveFileInFolderMobile(fileBytes, FullFileName, _hostingEnvironment.WebRootPath);
                            filename = FullFileName;
                        }
                    }
                }
                //return Ok(JsonConvert.SerializeObject(filename));
                result1.data = filename;
                result1.ReturnStatus = true;
                result1.ReturnMessage = "Success";
                result1.ResponseCode = (int)HttpStatusCode.OK;
                return Ok(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                //return BadRequest(new { message = ex.Message, isException = true });
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
        }

        private string SaveFileInFolderMobile(byte[] file, string fileName, string WebRootPath)
        {
            string filePath = "";
            if (!string.IsNullOrEmpty(fileName))
            {
                string checkPath = "";
                checkPath = Path.Combine(WebRootPath, "CMSAttachments");
                // var checkPath = Path.Combine(contentRootPath, Constant.folderList.VehicleDocs);
                if (!Directory.Exists(checkPath))
                {
                    DirectoryInfo di = Directory.CreateDirectory(checkPath);
                }
                // var fileNameWithType = fileName.Split('.')[0] + '_' + DateTime.Now.Ticks.ToString() + '.' + fileName.Split('.')[1];
                var destinationPath = Path.Combine(checkPath, fileName);
                filePath = Path.Combine(checkPath, fileName);
                System.IO.File.WriteAllBytes(destinationPath, file);
            }
            return filePath;
        }

        #region Mobile Application Get DropDownList

        [HttpGet, Route("GetDistrictList")]
        public IActionResult GetDistrictList()
        {
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var jString = JsonConvert.SerializeObject("");
            try
            {
                var resultList = _ICMSDashboard.GetDistrictList();
                if (resultList != null)
                {
                    result1.data = resultList;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.data = resultList;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString);
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetTalukaList")]
        public IActionResult GetTalukaList(int districtId)
        {
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var jString = JsonConvert.SerializeObject(districtId);
            try
            {
                var resultList = _ICMSDashboard.GetTalukaList(districtId);
                if (resultList != null)
                {
                    result1.data = resultList;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.data = resultList;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString);
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetVillageList")]
        public IActionResult GetVillageList(int talukaId)
        {
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var jString = JsonConvert.SerializeObject(talukaId);
            try
            {
                var resultList = _ICMSDashboard.GetVillageList(talukaId);
                if (resultList != null)
                {
                    result1.data = resultList;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.data = resultList;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString);
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpGet, Route("GetSocialcategoryMaster")]
        public IActionResult GetSocialcategoryMaster()
        {
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            var jString = JsonConvert.SerializeObject("");
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.GetSocialcategoryMaster();
                if (resultList != null)
                {
                    result1.data = resultList;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.data = resultList;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet, Route("GetGenderList")]
        public IActionResult GetGenderList()
        {
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            var jString = JsonConvert.SerializeObject("");
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.GetGenderList();
                if (resultList != null)
                {
                    result1.data = resultList;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.data = resultList;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString);
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("SaveMarketIntelligenceRegistrationDetails")]
        public IActionResult SaveMarketIntelligenceRegistrationDetails(MarketIntelligenceRegistrationModel marketIntelligenceRegistrationModel)
        {
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            var jString = JsonConvert.SerializeObject(marketIntelligenceRegistrationModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.SaveMarketIntelligenceRegistrationDetails(marketIntelligenceRegistrationModel);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        result1.ReturnStatus = true;
                        result1.ReturnMessage = "Market Intelligence Registation added successfully";
                        result1.ResponseCode = (int)HttpStatusCode.OK;
                        return Ok(result1);
                    }
                    if (resultList.Data.Rows[0]["flag"] != null && (Convert.ToInt32(resultList.Data.Rows[0]["flag"])) == 2)
                    {
                        result1.ReturnStatus = true;
                        result1.ReturnMessage = "User already exists";
                        result1.ResponseCode = (int)HttpStatusCode.OK;
                        return Ok(result1);
                    }
                    else
                    {
                        result1.ReturnStatus = true;
                        result1.ReturnMessage = "Error while creating Market Intelligence Registation.";
                        result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                        return Ok(result1);
                    }
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString);
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
       
        [HttpPost, Route("MarketIntelligenceRegistrationCreateOTP")]
        public IActionResult MarketIntelligenceRegistrationCreateOTP(string mobileno)
        {
            TransactionStatusforalldata result = new TransactionStatusforalldata();
            var jString = JsonConvert.SerializeObject(mobileno);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.MarketIntelligenceRegistrationCreateOTP(mobileno);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.IsSuccess = true;
                        result.ReturnMessage = "OTP sent Sucessfully.";
                        result.ReturnStatus = resultList.IsSuccess;
                        result.ResponseCode = 200;
                        return Ok(result);
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "OTP already sent.";
                        resultList.IsSuccess = false;
                        result.data = null;
                        result.ReturnMessage = resultList.Message;
                        result.ReturnStatus = resultList.IsSuccess;
                        result.ResponseCode = Convert.ToInt32(HttpStatusCode.Created);
                        return Ok(result);
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "User already register.";
                        resultList.IsSuccess = false;
                        result.data = null;
                        result.ReturnMessage = resultList.Message;
                        result.ReturnStatus = resultList.IsSuccess;
                        result.ResponseCode = Convert.ToInt32(HttpStatusCode.Created);
                        return Ok(result);
                    }
                    else
                    {
                        resultList.Message = "Error while Send OTP.";
                        resultList.IsSuccess = false;
                        result.data = null;
                        result.ReturnMessage = resultList.Message;
                        result.ReturnStatus = resultList.IsSuccess;
                        result.ResponseCode = Convert.ToInt32(HttpStatusCode.BadRequest);
                        return Ok(result);
                    }
                }
                resultList.Message = "Error while creating OTP.";
                result.data = null;
                result.ReturnMessage = resultList.Message;
                result.ReturnStatus = resultList.IsSuccess;
                result.ResponseCode = Convert.ToInt32(HttpStatusCode.InternalServerError);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString);
                result.data = null;
                result.ReturnMessage = ex.Message;
                result.ReturnStatus = false;
                result.ResponseCode = Convert.ToInt32(HttpStatusCode.InternalServerError);
                return Ok(result);
            }
        }

        [HttpPost, Route("MarketIntelligenceRegistrationVerifiedotpDetails")]
        public IActionResult MarketIntelligenceRegistrationVerifiedotpDetails(MarketIntelligenceOTPModel obj)
        {
            TransactionStatusforalldata result = new TransactionStatusforalldata();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.MarketIntelligenceRegistrationVerifiedotpDetails(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "OTP Verified successfully";
                        result.data = null;
                        result.ReturnMessage = resultList.Message;
                        result.ReturnStatus = resultList.IsSuccess;
                        result.ResponseCode = Convert.ToInt32(HttpStatusCode.OK);
                        return Ok(result);
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Invalid OTP.";
                        resultList.IsSuccess = false;
                        result.data = null;
                        result.ReturnMessage = resultList.Message;
                        result.ReturnStatus = resultList.IsSuccess;
                        result.ResponseCode = Convert.ToInt32(HttpStatusCode.Created);
                        return Ok(result);
                    }
                    else
                    {
                        resultList.Message = "Error while OTP Verified.";
                        result.data = null;
                        result.ReturnMessage = resultList.Message;
                        result.ReturnStatus = resultList.IsSuccess;
                        result.ResponseCode = Convert.ToInt32(HttpStatusCode.BadRequest);
                        return Ok(result);
                    }
                }
                resultList.Message = "Error while OTP Verified.";
                result.data = null;
                result.ReturnMessage = resultList.Message;
                result.ReturnStatus = resultList.IsSuccess;
                result.ResponseCode = Convert.ToInt32(HttpStatusCode.InternalServerError);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString);
                result.data = null;
                result.ReturnMessage = ex.Message;
                result.ReturnStatus = false;
                result.ResponseCode = Convert.ToInt32(HttpStatusCode.InternalServerError);
                return Ok(result);
            }
        }

        [HttpPost, Route("GetEventNotification")]
        public IActionResult GetEventNotification(string mobileNumber)
        {
            TransactionStatusforalldata result = new TransactionStatusforalldata();
            var jString = JsonConvert.SerializeObject(mobileNumber);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                EventDetailModel obj = new EventDetailModel();
                var resultList = _ICMSDashboard.GetEventDetailsUserwise(mobileNumber);

                if (resultList != null)
                {
                    result.data = resultList;
                    result.ReturnStatus = true;
                    result.ReturnMessage = "Success";
                    result.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result);
                }
                result.data = resultList;
                result.ReturnStatus = false;
                result.ReturnMessage = "Record Not Found!";
                result.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString);
                result.data = null;
                result.ReturnMessage = ex.Message;
                result.ReturnStatus = false;
                result.ResponseCode = Convert.ToInt32(HttpStatusCode.InternalServerError);
                return Ok(result);
            }
        }

        [HttpPost, Route("GetMarketList")]
        public IActionResult GetMarketList(string district)
        {
            TransactionStatusforalldata result = new TransactionStatusforalldata();
            var jString = JsonConvert.SerializeObject("");
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                EventDetailModel obj = new EventDetailModel();
                var resultList = _ICMSDashboard.GetMarketList(district);

                if (resultList != null)
                {
                    result.data = resultList;
                    result.ReturnStatus = true;
                    result.ReturnMessage = "Success";
                    result.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result);
                }
                result.data = resultList;
                result.ReturnStatus = false;
                result.ReturnMessage = "Record Not Found!";
                result.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString);
                result.data = null;
                result.ReturnMessage = ex.Message;
                result.ReturnStatus = false;
                result.ResponseCode = Convert.ToInt32(HttpStatusCode.InternalServerError);
                return Ok(result);
            }
        }

        [HttpPost, Route("GetCommodityList")]
        public IActionResult GetCommodityList(string market)
        {
            TransactionStatusforalldata result = new TransactionStatusforalldata();
            var jString = JsonConvert.SerializeObject("");
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                EventDetailModel obj = new EventDetailModel();
                var resultList = _ICMSDashboard.GetCommodityList(market);

                if (resultList != null)
                {
                    result.data = resultList;
                    result.ReturnStatus = true;
                    result.ReturnMessage = "Success";
                    result.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result);
                }
                result.data = resultList;
                result.ReturnStatus = false;
                result.ReturnMessage = "Record Not Found!";
                result.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString);
                result.data = null;
                result.ReturnMessage = ex.Message;
                result.ReturnStatus = false;
                result.ResponseCode = Convert.ToInt32(HttpStatusCode.InternalServerError);
                return Ok(result);
            }
        }

        [HttpPost, Route("GetMarketPriceList")]
        public IActionResult GetMarketPriceList(MarketPriceInput marketPriceInput)
        {
            TransactionStatusforalldata result = new TransactionStatusforalldata();
            var jString = JsonConvert.SerializeObject("");
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                EventDetailModel obj = new EventDetailModel();
                var resultList = _ICMSDashboard.GetMarketPriceList(marketPriceInput);

                if (resultList != null)
                {
                    result.data = resultList;
                    result.ReturnStatus = true;
                    result.ReturnMessage = "Success";
                    result.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result);
                }
                result.data = resultList;
                result.ReturnStatus = false;
                result.ReturnMessage = "Record Not Found!";
                result.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString);
                result.data = null;
                result.ReturnMessage = ex.Message;
                result.ReturnStatus = false;
                result.ResponseCode = Convert.ToInt32(HttpStatusCode.InternalServerError);
                return Ok(result);
            }
        }

        [HttpPost,Route("CheckUserExists")]
        public IActionResult CheckUserExists(string mobileNumber)
        {
            TransactionStatusforalldata result = new TransactionStatusforalldata();
            var jString = JsonConvert.SerializeObject(mobileNumber);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.checkuserExists(mobileNumber);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.IsSuccess = true;
                        result.ReturnMessage = "user not register.";
                        result.ReturnStatus = resultList.IsSuccess;
                        result.ResponseCode = 200;
                        return Ok(result);
                    }
                    else if(resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.IsSuccess = true;
                        result.ReturnMessage = "user already register.";
                        result.ReturnStatus = resultList.IsSuccess;
                        result.ResponseCode = 200;
                        return Ok(result);
                    }
                    else
                    {
                        resultList.Message = "Error while checking user.";
                        resultList.IsSuccess = false;
                        result.data = null;
                        result.ReturnMessage = resultList.Message;
                        result.ReturnStatus = resultList.IsSuccess;
                        result.ResponseCode = Convert.ToInt32(HttpStatusCode.BadRequest);
                        return Ok(result);
                    }
                }
                resultList.Message = "Error while checking user.";
                result.data = null;
                result.ReturnMessage = resultList.Message;
                result.ReturnStatus = resultList.IsSuccess;
                result.ResponseCode = Convert.ToInt32(HttpStatusCode.InternalServerError);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString);
                result.data = null;
                result.ReturnMessage = ex.Message;
                result.ReturnStatus = false;
                result.ResponseCode = Convert.ToInt32(HttpStatusCode.InternalServerError);
                return Ok(result);
            }
        }

        [HttpPost, Route("SavedViewedNocification")]
        public IActionResult SavedViewedNocification(List<EventTraningDetails> eventDetailsMobileModels, string mobileNumber)
        {
            TransactionStatusforalldata result = new TransactionStatusforalldata();
            var jString = JsonConvert.SerializeObject(mobileNumber);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            try
            {
                var resultList = _ICMSDashboard.SavedViewedNocification(eventDetailsMobileModels,mobileNumber);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.IsSuccess = true;
                        result.ReturnMessage = "viewed notification save sucessfully.";
                        result.ReturnStatus = resultList.IsSuccess;
                        result.ResponseCode = 200;
                        return Ok(result);
                    }
                    else
                    {
                        resultList.Message = "Error while saving details.";
                        resultList.IsSuccess = false;
                        result.data = null;
                        result.ReturnMessage = resultList.Message;
                        result.ReturnStatus = resultList.IsSuccess;
                        result.ResponseCode = Convert.ToInt32(HttpStatusCode.BadRequest);
                        return Ok(result);
                    }
                }
                resultList.Message = "Error while saving details.";
                result.data = null;
                result.ReturnMessage = resultList.Message;
                result.ReturnStatus = resultList.IsSuccess;
                result.ResponseCode = Convert.ToInt32(HttpStatusCode.InternalServerError);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString);
                result.data = null;
                result.ReturnMessage = ex.Message;
                result.ReturnStatus = false;
                result.ResponseCode = Convert.ToInt32(HttpStatusCode.InternalServerError);
                return Ok(result);
            }
        }

        [HttpGet, Route("GetversionDetail")]
        public IActionResult GetversionDetail()
        {
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            var jString = JsonConvert.SerializeObject("");
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.GetversionDetail();
                if (resultList != null)
                {
                    result1.data = resultList;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.data = resultList;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString);
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("FetchCBOCornerData")]
        public IActionResult FetchCBOCornerData(CommonDocumentModel commonDocumentModel)
        {
            TransactionStatusforalldata result = new TransactionStatusforalldata();
            var jString = JsonConvert.SerializeObject("");
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                EventDetailModel obj = new EventDetailModel();
                var resultList = _ICMSDashboard.FetchCommonDocumentMaster(commonDocumentModel);

                if (resultList != null)
                {
                    result.data = JsonConvert.DeserializeObject<List<CBOCornerDataModel>>(resultList.Data); 
                    result.ReturnStatus = true;
                    result.ReturnMessage = "Success";
                    result.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result);
                }
                result.data = resultList;
                result.ReturnStatus = false;
                result.ReturnMessage = "Record Not Found!";
                result.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString);
                result.data = null;
                result.ReturnMessage = ex.Message;
                result.ReturnStatus = false;
                result.ResponseCode = Convert.ToInt32(HttpStatusCode.InternalServerError);
                return Ok(result);
            }
        }
        #endregion

        #region Vender Registration master

        [HttpGet, Route("GetOrganizationTypeList")]
        public IActionResult GetOrganizationTypeList()
        {
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            var jString = JsonConvert.SerializeObject("");
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.GetOrganizationTypeList();
                if (resultList != null)
                {
                    result1.data = resultList;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.data = resultList;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString);
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpGet, Route("GetNatureOfBusinessList")]
        public IActionResult GetNatureOfBusinessList()
        {
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            var jString = JsonConvert.SerializeObject("");
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.GetNatureOfBusinessList();
                if (resultList != null)
                {
                    result1.data = resultList;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.data = resultList;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString);
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpGet, Route("GetMachineList")]
        public IActionResult GetMachineList()
        {
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            var jString = JsonConvert.SerializeObject("");
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.GetMachineList();
                if (resultList != null)
                {
                    result1.data = resultList;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.data = resultList;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString);
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetMachineTypeList")]
        public IActionResult GetMachineTypeList(BidderRegistrationModel bidderRegistrationModel)
        {
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            var jString = JsonConvert.SerializeObject("");
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.GetMachineTypeList(bidderRegistrationModel);
                if (resultList != null)
                {
                    result1.data = resultList;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.data = resultList;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString);
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetCapacityList")]
        public IActionResult GetCapacityList(BidderRegistrationModel bidderRegistrationModel)
        {
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            var jString = JsonConvert.SerializeObject("");
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.GetCapacityList(bidderRegistrationModel);
                if (resultList != null)
                {
                    result1.data = resultList;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.data = resultList;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString);
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("SaveVendorRegisterDetails")]
        public IActionResult SaveVendorRegisterDetails(BidderRegistrationDetails bidderRegistrationDetails)
        {
            TransactionStatusforalldata result = new TransactionStatusforalldata();
            var jString = JsonConvert.SerializeObject("");
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.SaveVendorRegisterDetails(bidderRegistrationDetails);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.IsSuccess = true;
                        result.ReturnMessage = "Registration Data save sucessfully.";
                        result.ReturnStatus = resultList.IsSuccess;
                        result.ResponseCode = 200;
                        return Ok(result);
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.IsSuccess = false;
                        result.ReturnMessage = "Register No already Register.";
                        result.ReturnStatus = resultList.IsSuccess;
                        result.ResponseCode = Convert.ToInt32(HttpStatusCode.Found);
                        return Ok(result);
                    }
                    else
                    {
                        resultList.Message = "Error while saving details.";
                        resultList.IsSuccess = false;
                        result.data = null;
                        result.ReturnMessage = resultList.Message;
                        result.ReturnStatus = resultList.IsSuccess;
                        result.ResponseCode = Convert.ToInt32(HttpStatusCode.BadRequest);
                        return Ok(result);
                    }
                }
                resultList.Message = "Error while saving details.";
                result.data = null;
                result.ReturnMessage = resultList.Message;
                result.ReturnStatus = resultList.IsSuccess;
                result.ResponseCode = Convert.ToInt32(HttpStatusCode.InternalServerError);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString);
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion
        [HttpPost, Route("UploadPhotoGalleryAttchments")]
        public IActionResult UploadAttchments(IFormCollection data, int clientid, int userid, int pageType)
        {
            var jString = JsonConvert.SerializeObject(data);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            string path = "";
            string filename = "";
            try
            {
                foreach (var file in data.Files)
                {
                    if (file.Length > 0)
                    {
                        using (var ms = new MemoryStream())
                        {
                            file.CopyTo(ms);
                            var fileBytes = ms.ToArray();

                            string fileExtension = Path.GetExtension(file.FileName);
                            string myFileName = Path.GetFileNameWithoutExtension(file.FileName);

                            var fileName = Path.GetFileName(myFileName + "_" + DateTime.Now.ToString("ddmmyyhhmmss"));
                            var FullFileName = fileName + fileExtension;

                            path = SavePhotoGelleryFile(fileBytes, FullFileName, "", "", _hostingEnvironment.WebRootPath, pageType);
                            filename = FullFileName;

                        }
                    }
                }
                return Ok(JsonConvert.SerializeObject(filename));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest();
            }
        }
        private string SavePhotoGelleryFile(byte[] file, string fileName, string Filetype, string clientName, string WebRootPath, int pageType)
        {
            string filePath = "";
            if (!string.IsNullOrEmpty(fileName))
            {
                string checkPath = "";
                checkPath = Path.Combine(WebRootPath, "PhotoGalleryImages");

                // var checkPath = Path.Combine(contentRootPath, Constant.folderList.VehicleDocs);
                if (!Directory.Exists(checkPath))
                {
                    DirectoryInfo di = Directory.CreateDirectory(checkPath);
                }

                // var fileNameWithType = fileName.Split('.')[0] + '_' + DateTime.Now.Ticks.ToString() + '.' + fileName.Split('.')[1];

                var destinationPath = Path.Combine(checkPath, fileName);
                filePath = Path.Combine(checkPath, fileName);
                System.IO.File.WriteAllBytes(destinationPath, file);
            }
            return filePath;
        }

        [HttpGet, Route("GetMarketIntelligenceMobileAppData")]
        public IActionResult GetMarketIntelligenceMobileAppData()
        {
            //var jString = JsonConvert.SerializeObject(valueChainModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.GetMarketIntelligenceMobileAppData();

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


        #region FAQ Master Data
        [HttpPost, Route("FetchFAQDepartmentListData")]
        public IActionResult FetchFAQDepartmentListData(FaqMasterModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.FetchFAQDepartmentListData(obj);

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

        [HttpPost, Route("FetchFAQMasterData")]
        public IActionResult FetchFAQMasterData(FaqMasterModel faqMasterModel)
        {
            var jString = JsonConvert.SerializeObject(faqMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.FetchFAQMasterData(faqMasterModel);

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

        [HttpPost, Route("AddFaqMasterData")]
        public IActionResult AddFaqMasterData(FaqMasterModel faqMasterModel)
        {
            var jString = JsonConvert.SerializeObject(faqMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.AddFaqMasterData(faqMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "FAQ added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Banner";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating Banner";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdateFaqMasterData")]
        public IActionResult UpdateFaqMasterData(FaqMasterModel faqMasterModel)
        {
            var jString = JsonConvert.SerializeObject(faqMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.UpdateFaqMasterData(faqMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Banner updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Banner";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Banner";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteFaqMasterData")]
        public IActionResult DeleteFaqMasterData(FaqMasterModel faqMasterModel)
        {
            var jString = JsonConvert.SerializeObject(faqMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.DeleteFaqMasterData(faqMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Banner deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while deleting Faq";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while deleting Faq";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetFAQList")]
        public IActionResult GetFAQList(FaqMasterModel faqMasterModel)
        {
            var jString = JsonConvert.SerializeObject(faqMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.GetFAQList(faqMasterModel);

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

        #endregion
    }
}
