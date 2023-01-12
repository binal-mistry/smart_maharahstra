using MasterMS.Areas.Master.Interface;
using MasterMS.Areas.Master.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SmartMaharashtra.Business.Helpers;
using SmartMaharashtra.Business.Interfaces.Repository;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class CMSDashboardController : ControllerBase
    {
        private readonly IBaseRepository baseRepository = new BaseRepository();
        private readonly ICMSDashboard _ICMSDashboard;
        ICustomLogger _customLogger;
        string page = "CMS Dashboard";

        public CMSDashboardController(ICustomLogger customLogger, ICMSDashboard ICMSDashboard)
        {
            _customLogger = customLogger;
            _ICMSDashboard = ICMSDashboard;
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
                        return Conflict(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Banner";
                        return Conflict(UtilityHelper.SerializeObject(resultList));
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
                        return Conflict(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Banner already exists";
                        return Conflict(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Banner";
                        return Conflict(UtilityHelper.SerializeObject(resultList));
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
                        return Conflict(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while deleting Shift";
                        return Conflict(UtilityHelper.SerializeObject(resultList));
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
                        return Conflict(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Value Chain";
                        return Conflict(UtilityHelper.SerializeObject(resultList));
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
                        return Conflict(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Value Chain already exists";
                        return Conflict(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Value Chain";
                        return Conflict(UtilityHelper.SerializeObject(resultList));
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
                        return Conflict(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while deleting Value Chain";
                        return Conflict(UtilityHelper.SerializeObject(resultList));
                    }
                }
                if (resultList.Message == null)
                {
                    resultList.Message = "Error while deleting Value Chain";
                    return BadRequest(JsonConvert.SerializeObject(resultList));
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
                        return Conflict(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Agency";
                        return Conflict(UtilityHelper.SerializeObject(resultList));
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
                        return Conflict(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Agency already exists";
                        return Conflict(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Agency";
                        return Conflict(UtilityHelper.SerializeObject(resultList));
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
                        return Conflict(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while deleting Agency";
                        return Conflict(UtilityHelper.SerializeObject(resultList));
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
                        return Conflict(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating External link";
                        return Conflict(UtilityHelper.SerializeObject(resultList));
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
                        return Conflict(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "External link already exists";
                        return Conflict(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating External link";
                        return Conflict(UtilityHelper.SerializeObject(resultList));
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
                        return Conflict(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while deleting External link";
                        return Conflict(UtilityHelper.SerializeObject(resultList));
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

        #region Footer Master Data for FooterLocationandFollowOnMaster, ContactDetailsMaster

        [HttpGet, Route("FetchMediaLinkDetails")]
        public IActionResult FetchMediaLinkDetails()
        {
            var jString = JsonConvert.SerializeObject("");
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.FetchMediaLinkDetails(new MediaLinkModel { });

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
                        return Conflict(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Media link";
                        return Conflict(UtilityHelper.SerializeObject(resultList));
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
                        return Conflict(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Media link already exists";
                        return Conflict(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Media link";
                        return Conflict(UtilityHelper.SerializeObject(resultList));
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
                        return Conflict(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while deleting Media link";
                        return Conflict(UtilityHelper.SerializeObject(resultList));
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

        [HttpGet, Route("FatchContactDetails")]
        public IActionResult FatchContactDetails()
        {
            var jString = JsonConvert.SerializeObject("");
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.FatchContactDetails(new ContactDetailsModel { });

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
                        return Conflict(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Contact Details";
                        return Conflict(UtilityHelper.SerializeObject(resultList));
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
                        return Conflict(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Contact Details";
                        return Conflict(UtilityHelper.SerializeObject(resultList));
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
                        return Conflict(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Contact Details";
                        return Conflict(UtilityHelper.SerializeObject(resultList));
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

        [HttpGet, Route("FetchEventDetails")]
        public IActionResult FetchEventDetails()
        {
            var jString = JsonConvert.SerializeObject("");
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.FetchEventDetails(new EventMasterModel { });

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
                        return Conflict(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Event Details";
                        return Conflict(UtilityHelper.SerializeObject(resultList));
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
                        resultList.Message = "Error while creating Event Details";
                        return Conflict(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Event Details";
                        return Conflict(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating Event Details";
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
                        resultList.Message = "Error while creating Event Details";
                        return Conflict(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Event Details";
                        return Conflict(UtilityHelper.SerializeObject(resultList));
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
        #endregion

        #region Tender Master Data

        [HttpGet, Route("FetchTenderDetails")]
        public IActionResult FetchTenderDetails()
        {
            var jString = JsonConvert.SerializeObject("");
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.FetchEventDetails(new EventMasterModel { });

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
                        return Conflict(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Tender Details";
                        return Conflict(UtilityHelper.SerializeObject(resultList));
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
                        return Conflict(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Tender Details";
                        return Conflict(UtilityHelper.SerializeObject(resultList));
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
                        return Conflict(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Tender Details";
                        return Conflict(UtilityHelper.SerializeObject(resultList));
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
        #endregion

        #region News letter Master Data

        [HttpGet, Route("FetchNewsletterDetails")]
        public IActionResult FetchNewsletterDetails()
        {
            var jString = JsonConvert.SerializeObject("");
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSDashboard.FetchEventDetails(new EventMasterModel { });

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
                        return Conflict(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Newsletter Details";
                        return Conflict(UtilityHelper.SerializeObject(resultList));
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
                        return Conflict(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Newsletter Details";
                        return Conflict(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating Newsletter Details";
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
                        return Conflict(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Newsletter Details";
                        return Conflict(UtilityHelper.SerializeObject(resultList));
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
        #endregion





    }
}
