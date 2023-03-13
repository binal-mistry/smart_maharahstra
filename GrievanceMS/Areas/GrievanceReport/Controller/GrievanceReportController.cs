using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GrievanceMS.Areas.GrievanceLodgeStatus.Interface;
using GrievanceMS.Areas.GrievanceReport.Interface;
using GrievanceMS.Areas.GrievanceReport.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SmartMaharashtra.Business.Interfaces.Repository;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;

namespace GrievanceMS.Areas.GrievanceReport.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class GrievanceReportController : ControllerBase
    {
        //Created by Maharshi on 13-03-2023
        private readonly IBaseRepository baseRepository = new BaseRepository();
        private readonly IGrievanceReport _IGrievanceReport;
        ICustomLogger _customLogger;
        string page = "Grievance Report";

        public GrievanceReportController(ICustomLogger customLogger, IGrievanceReport igrievanceReport)
        {
            _customLogger = customLogger;
            _IGrievanceReport = igrievanceReport;
        }

        [HttpPost, Route("GetGrievanceReportData")]
        public IActionResult GetGrievanceReportData(GrievanceReportModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IGrievanceReport.GetGrievanceReportData(obj);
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