using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SmartMaharashtra.Business.Helpers;
using SmartMaharashtra.Business.Interfaces.Repository;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Database.Domain.Common;
using TrainingModule.Interface;
using TrainingModule.Models;

namespace TrainingModule.Classes
{
    [Route("api/[controller]")]
    [ApiController]
    public class TrainingModuleController : ControllerBase
    {
        //Created by Maharshi on 27-11-2022
        private readonly IBaseRepository baseRepository = new BaseRepository();
        private readonly ITrainingModule _ITrainingModule;
        ICustomLogger _customLogger;
        private IHostingEnvironment _hostingEnvironment;
        string page = "TrainingModuleController";

        public TrainingModuleController(ICustomLogger customLogger, ITrainingModule trainingModule, IHostingEnvironment environment)
        {
            _customLogger = customLogger;
            _hostingEnvironment = environment;
            _ITrainingModule = trainingModule;
        }

        [HttpPost, Route("GetAllDropDownForTrainingModule")]
        public IActionResult GetAllDropDownForTrainingModule(DropDownModule obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.GetAllDropDownForTrainingModule(obj);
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

        [HttpPost, Route("GetPlanEventDetails")]
        public IActionResult GetPlanEventDetails(TrainingModuleModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.GetPlanEventDetails(obj);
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

        [HttpPost, Route("AddUpdatePlanEvent")]
        public IActionResult AddUpdatePlanEvent(TrainingModuleModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.AddUpdatePlanEvent(obj);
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

        [HttpPost, Route("DeletePlanEvent")]
        public IActionResult DeletePlanEvent(TrainingModuleModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.DeletePlanEvent(obj);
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

        [HttpPost, Route("AddScheduleOfPlannedEvent")]
        public IActionResult AddScheduleOfPlannedEvent(ViewPlannedEventModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.AddScheduleOfPlannedEvent(obj);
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

        [HttpPost, Route("GetScheduledEventDashboardCount")]
        public IActionResult GetScheduledEventDashboardCount(TrainingModuleModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.GetScheduledEventDashboardCount(obj);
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

        [HttpPost, Route("GetScheduledEventDetails")]
        public IActionResult GetScheduledEventDetails(TrainingModuleModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.GetScheduledEventDetails(obj);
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

        [HttpPost, Route("CancelScheduleEvent")]
        public IActionResult CancelScheduleEvent(ViewPlannedEventModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.CancelScheduleEvent(obj);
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

        #region Upload Attchments
        [HttpPost, Route("UploadAttchments")]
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

                            path = SaveFileInFolder(fileBytes, FullFileName, _hostingEnvironment.WebRootPath);
                            filename = FullFileName;

                        }
                    }
                }
                return Ok(JsonConvert.SerializeObject(filename));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        private string SaveFileInFolder(byte[] file, string fileName, string WebRootPath)
        {
            string filePath = "";
            if (!string.IsNullOrEmpty(fileName))
            {
                string checkPath = "";
                checkPath = Path.Combine(WebRootPath, "TrainingModuleAttachments");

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
        #endregion

        #region Add Nominee
        [HttpPost, Route("AddParticipantDetail")]
        public IActionResult AddParticipantDetail(Nomination obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.AddParticipantDetail(obj);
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

        [HttpPost, Route("ReplaceParticipantDetail")]
        public IActionResult ReplaceParticipantDetail(Nomination obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.ReplaceParticipantDetail(obj);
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

        [HttpPost, Route("GetScheduleEventWiseParticipantDetail")]
        public IActionResult GetScheduleEventWiseParticipantDetail(Nomination obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.GetScheduleEventWiseParticipantDetail(obj);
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
        [HttpPost, Route("GetNominationList")]
        public IActionResult GetNominationList(Nomination obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.GetNominationList(obj);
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

        [HttpPost, Route("RemoveNomination")]
        public IActionResult RemoveNomination(ParticipantDetail obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.RemoveNomination(obj);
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

        [HttpPost, Route("GetImplementingUnitWiseAccountCenter")]
        public IActionResult GetImplementingUnitWiseAccountCenter(Nomination model)
        {
            //var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.GetImplementingUnitWiseAccountCenter(model);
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

        [HttpPost, Route("AddEventImplementUnitAccountCenterMapping")]
        public IActionResult AddEventImplementUnitAccountCenterMapping(Nomination model)
        {
            //var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.AddEventImplementUnitAccountCenterMapping(model);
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

        [HttpGet, Route("GetImplementationUnitList")]
        public IActionResult GetImplementationUnitList(bool iscbotype)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.GetImplementationUnitList(iscbotype);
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

        [HttpGet, Route("GetImplementAgencyWithEventTitle")]
        public IActionResult GetImplementAgencyWithEventTitle()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.GetImplementAgencyWithEventTitle();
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

        [HttpPost, Route("GetDesignationListBasedonImplementationUnit")]
        public IActionResult GetDesignationListBasedonImplementationUnit(ImplementationUnitDetails obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.GetDesignationListBasedonImplementationUnit(obj);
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

        [HttpPost, Route("GetTrainingAttedance")]
        public IActionResult GetTrainingAttedance(AttedanceModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.GetTrainingAttedance(obj);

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

        [HttpPost, Route("AddUpdateTrainingAttedance")]
        public IActionResult AddUpdateTrainingAttedance(AttedanceModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.AddUpdateTrainingAttedance(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Attedance filled successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Attedance filled successfully.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while filling Attedance.";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while filling Attedance.";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while filling Attedance.";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("SaveAndForwardScheduleEvent")]
        public IActionResult SaveAndForwardScheduleEvent(saveAndForwardModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            string authToken = Request.Headers["authToken"].ToString();
            try
            {
                var resultList = _ITrainingModule.SaveAndForwardScheduleEvent(obj, authToken);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    //return Ok(JsonConvert.SerializeObject(resultList));
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Save & Forward successfully";
                        ///return Created("", UtilityHelper.SerializeObject(resultList));
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Save & Forward successfully";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Save & Forward successfully";
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while Save & Forward";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while Save & Forward";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("GetApprovalScheduledEventDetails")]
        public IActionResult GetApprovalScheduledEventDetails(TrainingModuleModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.GetApprovalScheduledEventDetails(obj);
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
        [HttpPost, Route("GetApprovalScheduleEventWiseParticipantDetail")]
        public IActionResult GetApprovalScheduleEventWiseParticipantDetail(Nomination obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.GetApprovalScheduleEventWiseParticipantDetail(obj);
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
        [HttpPost, Route("ChangeParticipantDetailStatus")]
        public IActionResult ChangeParticipantDetailStatus(changestatusnominee obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.ChangeParticipantDetailStatus(obj);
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

        [HttpGet, Route("GetRatingMasterData")]
        public IActionResult GetRatingMasterData()
        {
            var jString = JsonConvert.SerializeObject(null);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.GetRatingMasterData();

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
        [HttpGet, Route("GetGeneralRatingMasterData")]
        public IActionResult GetGeneralRatingMasterData()
        {
            var jString = JsonConvert.SerializeObject(null);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.GetGeneralRatingMasterData();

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



        [HttpPost, Route("AddFeedback")]
        public IActionResult AddFeedback(FeedbackModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.AddFeedback(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Feedback added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Feedback already filled.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while filling Feedback.";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while filling Feedback.";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while filling Feedback.";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("CheckExistsFeedback")]
        public IActionResult CheckExistsFeedback(FeedbackModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.CheckExistsFeedback(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Feedback added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Feedback already submmited.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Time over for Feedback.";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while filling Feedback.";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while filling Feedback.";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("Generatefeedbacklink")]
        public IActionResult Generatefeedbacklink(GeneratefeedbackModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.Generatefeedbacklink(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Feedback link send successfully to all Participant!";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Feedback link already generated.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Time over for Feedback.";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while generating Feedback link.";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while generating Feedback link.";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetRatingFeedbackData")]
        public IActionResult GetRatingFeedbackData(GeneratefeedbackModel obj)
        {
            var jString = JsonConvert.SerializeObject(null);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.GetRatingFeedbackData(obj);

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


        [HttpPost, Route("SendNotificationToParticipantList")]
        public IActionResult SendNotificationToParticipantList(EventWiseNotificationDetail obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.SendNotificationToParticipantList(obj);
                if (resultList.IsSuccess)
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

        [HttpPost, Route("AddAttendanceAndPrePostEvaluationDocument")]
        public IActionResult AddAttendanceAndPrePostEvaluationDocument(uploadEventDocumentModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.AddAttendanceAndPrePostEvaluationDocument(obj);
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

        [HttpPost, Route("GetNominationApprovalTimePeriod")]
        public IActionResult GetNominationApprovalTimePeriod(ActivityBufferTimeModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.GetNominationApprovalTimePeriod(obj);
                if (resultList.IsSuccess)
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

        [HttpPost, Route("GetImplementationwiseDesignation")]
        public IActionResult GetImplementationwiseDesignation(ImplementationwiseDesignationModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.GetImplementationwiseDesignation(obj);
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

        [HttpPost, Route("GetPlaneventReportData")]
        public IActionResult GetPlaneventReportData(ReportModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.GetPlaneventReportData(obj);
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

        [HttpPost, Route("GetEventAttadanceAttachment")]
        public IActionResult GetEventAttadanceAttachment(EventAttadanceAttachmentModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.GetEventAttadanceAttachment(obj);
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

        [HttpPost, Route("AddUpdateEventAttadanceAttachment")]
        public IActionResult AddUpdateEventAttadanceAttachment(EventAttadanceAttachmentModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.AddUpdateEventAttadanceAttachment(obj);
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

        [HttpPost, Route("DeleteEventAttadanceAttachment")]
        public IActionResult DeleteEventAttadanceAttachment(EventAttadanceAttachmentModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.DeleteEventAttadanceAttachment(obj);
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

        [HttpPost, Route("GetYearWiseTrainingReportData")]
        public IActionResult GetYearWiseTrainingReportData(yearWiseTrainingReportModel obj)
        {
           var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.GetYearWiseTrainingReportData(obj);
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

        [HttpPost, Route("GetRametiWiseTrainingReportData")]
        public IActionResult GetRametiWiseTrainingReportData(yearWiseTrainingReportModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.GetRametiWiseTrainingReportData(obj);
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

        [HttpPost, Route("GetTrainingDashbaordData")]
        public IActionResult GetTrainingDashbaordData(trainingDashboardData obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.GetTrainingDashbaordData(obj);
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

        #region other training module start

        [HttpGet, Route("GetOtherTrainingImplementAgencyWithEventTitle")]
        public IActionResult GetOtherTrainingImplementAgencyWithEventTitle()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.GetOtherTrainingImplementAgencyWithEventTitle();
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

        [HttpPost, Route("AttendanceUpload")]
        public async Task<IActionResult> AttendanceUpload()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.AttendanceUpload(Request.Form);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("AddUpdateOtherTrainingDetails")]
        public IActionResult AddUpdateOtherTrainingDetails(OtherTrainingModuleModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.AddUpdateOtherTrainingDetails(obj);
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

        [HttpPost, Route("GetOtherPlanEventList")]
        public IActionResult GetOtherPlanEventList(OtherTrainingModuleModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.GetOtherPlanEventList(obj);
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

        [HttpPost, Route("DeleteOtherPlanEventDetails")]
        public IActionResult DeleteOtherPlanEventDetails(OtherTrainingModuleModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.DeleteOtherPlanEventDetails(obj);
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


        [HttpPost, Route("DeleteAttendanceFile")]
        public IActionResult DeleteAttendanceFile(OtherTrainingModuleModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.DeleteAttendanceFile(obj);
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

        [HttpPost, Route("UploadOtherTrainingAttchments")]
        public IActionResult UploadOtherTrainingAttchments(IFormCollection data, int clientid, int userid, int pageType)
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

                            path = SaveOtherTrainingModuleFile(fileBytes, FullFileName, "", "", _hostingEnvironment.WebRootPath, pageType);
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
        private string SaveOtherTrainingModuleFile(byte[] file, string fileName, string Filetype, string clientName, string WebRootPath, int pageType)
        {
            string filePath = "";
            if (!string.IsNullOrEmpty(fileName))
            {
                string checkPath = "";
                checkPath = Path.Combine(WebRootPath, "OtherTrainingModuleAttendance");

                if (!Directory.Exists(checkPath))
                {
                    DirectoryInfo di = Directory.CreateDirectory(checkPath);
                }

                var destinationPath = Path.Combine(checkPath, fileName);
                filePath = Path.Combine(checkPath, fileName);
                System.IO.File.WriteAllBytes(destinationPath, file);
            }
            return filePath;
        }
        [HttpPost, Route("GetCBOWiseTrainingOtherEventReportData")]
        public IActionResult GetCBOWiseTrainingOtherEventReportData(OtherTrainingEventReportModel obj)
         {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.GetCBOWiseTrainingOtherEventReportData(obj);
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
        [HttpPost, Route("GetComprehensiveCapacityBuildingReportData")]
        public IActionResult GetComprehensiveCapacityBuildingReportData(OtherTrainingEventReportModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.GetComprehensiveCapacityBuildingReportData(obj);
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

        [HttpPost, Route("GetUniqueCboDetails")]
        public IActionResult GetUniqueCboDetails(OtherTrainingEventReportModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ITrainingModule.GetUniqueCboDetails(obj);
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
        #endregion other training module end
    }
}