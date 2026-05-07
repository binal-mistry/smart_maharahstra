using GrievanceMS.Areas.GrievanceDetailMaster.Interface;
using GrievanceMS.Areas.GrievanceDetailMaster.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SmartMaharashtra.Business.Helpers;
using SmartMaharashtra.Business.Logger.ELK;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GrievanceMS.Areas.GrievanceDetailMaster.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class GrievanceDetailMasterController : ControllerBase
    {
        private readonly IGrievanceDetailMaster _IGrievanceDetail;
        ICustomLogger _customLogger;
        string page = "Grievance Detail Master";
        public GrievanceDetailMasterController(IGrievanceDetailMaster IGrievanceDetail, ICustomLogger customLogger)
        {
            _customLogger = customLogger;
            _IGrievanceDetail = IGrievanceDetail;
        }

        #region Grievance Detail Master
        [HttpGet, Route("GetGrievanceDetailMaster")]
        public IActionResult GetGrievanceDetailMaster()
        {
            var resultList = _IGrievanceDetail.GetGrievanceDetailMaster();
            if (resultList.IsSuccess && resultList.Data != null)
            {
                return Ok(UtilityHelper.SerializeObject(resultList));
            }
            return BadRequest(JsonConvert.SerializeObject(resultList));
        }

        [HttpPost, Route("AddGrievanceDetailMaster")]
        public IActionResult AddGrievanceDetailMaster(GrievanceDetailMasterModel grievanceDetailMasterModel)
        {
            var jString = JsonConvert.SerializeObject(grievanceDetailMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {

                var resultList = _IGrievanceDetail.AddGrievanceDetailMaster(grievanceDetailMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Grievance Detail Master added successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while creating Grievance Detail Master";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while creating Grievance Detail Master";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("UpdateGrievanceDetailMaster")]
        public IActionResult UpdateGrievanceDetailMaster(GrievanceDetailMasterModel grievanceDetailMasterModel)
        {
            var jString = JsonConvert.SerializeObject(grievanceDetailMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IGrievanceDetail.UpdateGrievanceDetailMaster(grievanceDetailMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Grievance Detail Master Updated successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Grievance Detail Master already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while updating Grievance Detail Master";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while updating Grievance Detail Master";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while updating Grievance Detail Master";
                return BadRequest(JsonConvert.SerializeObject(new { message = resultList.Message }));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("DeleteGrievanceDetailMaster")]
        public IActionResult DeleteGrievanceDetailMaster(GrievanceDetailMasterModel grievanceDetailMasterModel)
        {
            var jString = JsonConvert.SerializeObject(grievanceDetailMasterModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IGrievanceDetail.DeleteGrievanceDetailMaster(grievanceDetailMasterModel);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Grievance Detail Master deleted successfully";
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Grievance Detail Master already exists.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while deleting Grievance Detail Master";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while deleting Grievance Detail Master";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "Error while deleting Grievance Detail Master";
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }


        [HttpPost, Route("GetGrievanceTabDetailMaster")]
        public IActionResult GetGrievanceTabDetailMaster(GrievanceDetailMasterModel grievanceDetailMasterModel)
        {
            var resultList = _IGrievanceDetail.GetGrievanceTabDetailMaster(grievanceDetailMasterModel);
            if (resultList.IsSuccess && resultList.Data != null)
            {
                return Ok(UtilityHelper.SerializeObject(resultList));
            }
            return BadRequest(JsonConvert.SerializeObject(resultList));
        }

        [HttpPost, Route("GetGrievanceOrgList")]
        public IActionResult GetGrievanceOrgList(GrievanceDetailMasterModel grievanceDetailMasterModel)
        {
            var resultList = _IGrievanceDetail.GetGrievanceOrgList(grievanceDetailMasterModel);
            if (resultList.IsSuccess && resultList.Data != null)
            {
                return Ok(UtilityHelper.SerializeObject(resultList));
            }
            return BadRequest(JsonConvert.SerializeObject(resultList));
        }
        #endregion

        [HttpPost, Route("GetGrievanceDashboardData")]
        public IActionResult GetGrievanceDashboardData(GrievanceDashboardDataModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {

                var resultList = _IGrievanceDetail.GetGrievanceDashboardData(obj);

                if (resultList.IsSuccess && resultList.Data != null)
                {                   
                        return Ok(UtilityHelper.SerializeObject(resultList));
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
