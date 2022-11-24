using GrievanceMS.Areas.GrievanceLodgeStatus.Interface;
using GrievanceMS.Areas.GrievanceLodgeStatus.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SmartMaharashtra.Business.Interfaces.Repository;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using System;

namespace GrievanceMS.Areas.GrievanceLodgeStatus
{
    [Route("api/[controller]")]
    [ApiController]
    public class LodgeGrievanceStatusController : ControllerBase
    {
        //Created by Maharshi on 22-11-2022
        private readonly IBaseRepository baseRepository = new BaseRepository();
        private readonly ILodgeGrievanceStatus _ILodgeGrievanceStatus;
        ICustomLogger _customLogger;
        private IHostingEnvironment _hostingEnvironment;
        string page = "Lodge Grievance Status";

        public LodgeGrievanceStatusController(ICustomLogger customLogger, ILodgeGrievanceStatus lodgeGrievanceStatus, IHostingEnvironment environment)
        {
            _customLogger = customLogger;
            _hostingEnvironment = environment;
            _ILodgeGrievanceStatus = lodgeGrievanceStatus;
        }

        //[Authorize]
        [HttpPost, Route("GetUserWiseGrievances")]
        public IActionResult GetUserWiseGrievances(GrievanceStatusModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ILodgeGrievanceStatus.GetUserWiseGrievances(obj);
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