using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GrievanceMS.Areas.GrievanceLodge.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SmartMaharashtra.Business.Interfaces.Repository;
using SmartMaharashtra.Business.Logger.ELK;
//using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using static GrievanceMS.Areas.Classes.CommonModels;
using static GrievanceMS.Areas.GrievanceLodge.Models.GrievanceModel;

namespace GrievanceMS.Areas.GrievanceLodge.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LogeGrievanceController : ControllerBase
    {
        //Created by Maharshi on 16-11-2022
        private readonly IBaseRepository baseRepository = new BaseRepository();
        private readonly IGrievanceLodge _IGrievanceLodge;
        ICustomLogger _customLogger;
        string page = "Lodge Grievance";

        public LogeGrievanceController(ICustomLogger customLogger, IGrievanceLodge grievanceLodge)
        {
            _customLogger = customLogger;
            _IGrievanceLodge = grievanceLodge;
        }

        //[Authorize]
        [HttpPost, Route("LodgeUserGrievance")]
        public IActionResult LodgeUserGrievance(LodgeGrievanceModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IGrievanceLodge.AddRaisedGrievance(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                // ErrorLog.InsertErrorLog(Convert.ToInt64(User.Identity.Name), "", ex);
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }

        }

        [HttpPost, Route("GetOTPCode")]
        public IActionResult GetOTPCode(OTPVerificationModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IGrievanceLodge.GetOTPCode(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                // ErrorLog.InsertErrorLog(Convert.ToInt64(User.Identity.Name), "", ex);
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }

        }
        
        [HttpPost, Route("GetVerifyOTPCode")]
        public IActionResult GetVerifyOTPCode(OTPVerificationModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IGrievanceLodge.GetVerifyOTPCode(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                // ErrorLog.InsertErrorLog(Convert.ToInt64(User.Identity.Name), "", ex);
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }

        }
    }
}