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
    }
}
