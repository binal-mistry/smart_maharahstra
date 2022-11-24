using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GrievanceMS.Areas.GrievanceLodgeAppeal.Interface;
using GrievanceMS.Areas.GrievanceLodgeAppeal.Models;
using GrievanceMS.Areas.GrievanceLodgeStatus.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SmartMaharashtra.Business.Interfaces.Repository;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;

namespace GrievanceMS.Areas.GrievanceLodgeAppeal.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class LodgeGrievanceAppealController : ControllerBase
    {
        //Created by Maharshi on 23-11-2022
        private readonly IBaseRepository baseRepository = new BaseRepository();
        private readonly IGrievanceAppeal _IGrievanceAppeal;
        ICustomLogger _customLogger;
        private IHostingEnvironment _hostingEnvironment;
        string page = "Lodge Grievance Appeal";

        public LodgeGrievanceAppealController(ICustomLogger customLogger, IGrievanceAppeal grievanceAppeal, IHostingEnvironment environment)
        {
            _customLogger = customLogger;
            _hostingEnvironment = environment;
            _IGrievanceAppeal = grievanceAppeal;
        }

        [HttpPost, Route("GetCloasedGrievance")]
        public IActionResult GetCloasedGrievance(GrievanceStatusModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IGrievanceAppeal.GetUserwiseGrievanceList(obj);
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

        [HttpPost, Route("LodgeAppealGrievance")]
        public IActionResult LodgeAppealGrievance(GrievanceAppealModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IGrievanceAppeal.LodgeAppealGrievance(obj);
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