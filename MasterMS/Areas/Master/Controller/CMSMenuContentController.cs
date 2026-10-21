using MasterMS.Areas.Master.Interface;
using MasterMS.Areas.Master.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SmartMaharashtra.Business.Helpers;
using SmartMaharashtra.Business.Logger.ELK;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class CMSMenuContentController : ControllerBase
    {
        private readonly ICMSMenuContent _ICMSMenuContent;
        ICustomLogger _customLogger;
        string page = "CMS Menu Content";
        public CMSMenuContentController(ICMSMenuContent ICMSMenuContent, ICustomLogger customLogger)
        {
            _customLogger = customLogger;
            _ICMSMenuContent = ICMSMenuContent;
        }

        [HttpGet, Route("getAllMouType")]
        public IActionResult getAllMouType()
        {
            var resultList = _ICMSMenuContent.getAllMouType();

            if (resultList.IsSuccess && resultList.Data != null)
            {
                return Ok(UtilityHelper.SerializeObject(resultList));
            }
            return BadRequest(JsonConvert.SerializeObject(resultList));

        }

        [HttpGet, Route("GetMouMasterDetails")]
        public IActionResult GetMouMasterDetails()
        {
            var resultList = _ICMSMenuContent.GetMouMasterDetails();
            if (resultList.IsSuccess && resultList.Data != null)
            {
                return Ok(UtilityHelper.SerializeObject(resultList));
            }
            return BadRequest(JsonConvert.SerializeObject(resultList));
        }

        [HttpPost, Route("AddMouDetails")]
        public IActionResult AddMouDetails(MouMasterModel mouMasterModel)
        {
            var jString = JsonConvert.SerializeObject(mouMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {

                var resultList = _ICMSMenuContent.AddMouDetails(mouMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Mou Details added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Mou Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating Mou Details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        
        [HttpPost, Route("UpdateMouDetails")]
        public IActionResult UpdateMouDetails(MouMasterModel mouMasterModel)
        {
            var jString = JsonConvert.SerializeObject(mouMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSMenuContent.UpdateMouDetails(mouMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Mou Details Updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Mou Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while updating Mou Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Mou Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Mou Details";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }


        [HttpPost, Route("DeleteMouDetails")]
        public IActionResult DeleteMouDetails(MouMasterModel mouMasterModel)
        {
            var jString = JsonConvert.SerializeObject(mouMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSMenuContent.DeleteMouDetails(mouMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Mou Details added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Mou Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating Mou Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Mou Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating Mou Details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        
        [HttpGet, Route("GetMouMasterDetailById")]
        public IActionResult GetMouMasterDetailById(int id)
        {
            var resultList = _ICMSMenuContent.GetMouMasterDetailById(id);
            if (resultList.IsSuccess && resultList.Data != null)
            {
                return Ok(UtilityHelper.SerializeObject(resultList));
            }
            return BadRequest(JsonConvert.SerializeObject(resultList));
        }

        #region Work With Us

        [HttpGet, Route("GetWorkWithUSCategory")]
        public IActionResult GetWorkWithUSCategory()
        {
            var jString = JsonConvert.SerializeObject("");
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSMenuContent.FetchWorkWithUsCategory();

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
          
        [HttpPost, Route("FetchWorkWithUSDetails")]
        public IActionResult FetchWorkWithUSDetails(WorkWithUsMasterModel WorkWithUSMasterModel)
        {
            var jString = JsonConvert.SerializeObject("");
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSMenuContent.FetchWorkWithUsDetails(WorkWithUSMasterModel);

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

        [HttpPost, Route("AddWorkWithUSDetails")]
        public IActionResult AddWorkWithUSDetails(WorkWithUsMasterModel WorkWithUSMasterModel)
        {
            var jString = JsonConvert.SerializeObject(WorkWithUSMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSMenuContent.AddWorkWithUsDetails(WorkWithUSMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Details added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating WorkWithUS Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating WorkWithUS Details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdateWorkWithUSDetails")]
        public IActionResult UpdateWorkWithUSDetails(WorkWithUsMasterModel WorkWithUSMasterModel)
        {
            var jString = JsonConvert.SerializeObject(WorkWithUSMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSMenuContent.UpdateWorkWithUsDetails(WorkWithUSMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Details Updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    } 
                    else
                    {
                        resultList.Message = "Error while creating WorkWithUS Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating WorkWithUS Details";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteWorkWithUSDetails")]
        public IActionResult DeleteWorkWithUSDetails(WorkWithUsMasterModel WorkWithUSMasterModel)
        {
            var jString = JsonConvert.SerializeObject(WorkWithUSMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSMenuContent.DeleteWorkWithUsDetails(WorkWithUSMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Details Updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating WorkWithUS Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating WorkWithUS Details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion


        #region Project Document
        [HttpGet, Route("GetProjectDocumentDetails")]
        public IActionResult GetProjectDocumentDetails()
        {
            var resultList = _ICMSMenuContent.GetProjectDocumentDetails();
            if (resultList.IsSuccess && resultList.Data != null)
            {
                return Ok(UtilityHelper.SerializeObject(resultList));
            }
            return BadRequest(JsonConvert.SerializeObject(resultList));
        }

        [HttpPost, Route("AddProjectDocumentDetails")]
        public IActionResult AddProjectDocumentDetails(ProjectDocumentModel projectDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(projectDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {

                var resultList = _ICMSMenuContent.AddProjectDocumentDetails(projectDocumentModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Project Document Details added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Project Document Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating Project Document Details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdateProjectDocumentDetails")]
        public IActionResult UpdateProjectDocumentDetails(ProjectDocumentModel projectDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(projectDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSMenuContent.UpdateProjectDocumentDetails(projectDocumentModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Project Document Details Updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Project Document Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while updating Project Document Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Project Document Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Project Document Details";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteProjectDocumentDetails")]
        public IActionResult DeleteProjectDocumentDetails(ProjectDocumentModel projectDocumentModel)
        {
            var jString = JsonConvert.SerializeObject(projectDocumentModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSMenuContent.DeleteProjectDocumentDetails(projectDocumentModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Project Document Details added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Project Document Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating Project Document Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Project Document Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating Project Document Details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        #endregion


        #region General Publication
        [HttpPost, Route("GetGeneralPublicationDetails")]
        public IActionResult GetGeneralPublicationDetails(GeneralPublicationMasterModel obj)
        {
            var resultList = _ICMSMenuContent.GetGeneralPublicationDetails(obj);
            if (resultList.IsSuccess && resultList.Data != null)
            {
                return Ok(UtilityHelper.SerializeObject(resultList));
            }
            return BadRequest(JsonConvert.SerializeObject(resultList));
        }
        [HttpPost, Route("AddGeneralPublicationDetails")]
        public IActionResult AddGeneralPublicationDetails(GeneralPublicationMasterModel generalPublicationModel)
        {
            var jString = JsonConvert.SerializeObject(generalPublicationModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {

                var resultList = _ICMSMenuContent.AddGeneralPublicationDetails(generalPublicationModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "General Publication Details added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating General Publication Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating General Publication Details";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdateGeneralPublicationDetails")]
        public IActionResult UpdateGeneralPublicationDetails(GeneralPublicationMasterModel generalPublicationModel)
        {
            var jString = JsonConvert.SerializeObject(generalPublicationModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSMenuContent.UpdateGeneralPublicationDetails(generalPublicationModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "General Publication Details Updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "General Publication Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while updating General Publication Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating General Publication Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating General Publication Details";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteGeneralPublicationDetails")]
        public IActionResult DeleteGeneralPublicationDetails(GeneralPublicationMasterModel generalPublicationModel)
        {
            var jString = JsonConvert.SerializeObject(generalPublicationModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICMSMenuContent.DeleteGeneralPublicationDetails(generalPublicationModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "General Publication Details added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "General Publication Details already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while creating General Publication Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating General Publication Details";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating General Publication Details";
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
