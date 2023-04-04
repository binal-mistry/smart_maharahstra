using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GrievanceMS.Areas.AdminGrievance.Interface;
using GrievanceMS.Areas.AdminGrievance.Models;
using GrievanceMS.Areas.GrievanceLodgeStatus.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SmartMaharashtra.Business.Interfaces.Repository;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using static GrievanceMS.Areas.Classes.CommonModels;

namespace GrievanceMS.Areas.AdminGrievance.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class GrievanceAdminPanelController : ControllerBase
    {
        //Created by Maharshi on 17-11-2022
        private readonly IBaseRepository baseRepository = new BaseRepository();
        private readonly IGrievanceAdminPanel _IGrievanceAdminPanel;
        private readonly ILodgeGrievanceStatus _ILodgeGrievanceStatus;
        ICustomLogger _customLogger;
        string page = "Grievance Admin Panel";

        public GrievanceAdminPanelController(ICustomLogger customLogger, IGrievanceAdminPanel grievanceAdminPanel, ILodgeGrievanceStatus ilodgeGrievanceStatus)
        {
            _customLogger = customLogger;
            _IGrievanceAdminPanel = grievanceAdminPanel;
            _ILodgeGrievanceStatus = ilodgeGrievanceStatus;
        }

        [HttpPost, Route("GetAssignedGrievanceList")]
        public IActionResult GetAssignedGrievanceList(CommonGetListModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IGrievanceAdminPanel.GetUserwiseGrievanceList(obj);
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

        [HttpPost, Route("GetAssignedGrievanceCount")]
        public IActionResult GetAssignedGrievanceCount(CommonGetListModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IGrievanceAdminPanel.GetAssignedGrievanceCount(obj);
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

        [HttpPost, Route("GetGrievanceHistoryLog")]
        public IActionResult GetGrievanceHistoryLog(CommonGetListModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IGrievanceAdminPanel.GetGrievanceHistoryLog(obj);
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

        [HttpPost, Route("GetPopupNotificationData")]
        public IActionResult GetPopupNotificationData(CommonGetListModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IGrievanceAdminPanel.GetPopupNotificationData(obj);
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

        [HttpPost, Route("UpdateGrievanceStatus")]
        public IActionResult UpdateGrievanceStatus(UpdateGrievanceStatusModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                string authToken = Request.Headers["authToken"].ToString();
                string refreshTokens = Request.Headers["refreshToken"].ToString();

                var resultList = _IGrievanceAdminPanel.UpdateGrievanceStatus(obj, authToken, refreshTokens);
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