using MasterMS.Areas.Classes;
using MasterMS.Areas.Master.Interface;
using MasterMS.Areas.Master.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SmartMaharashtra.Business.Interfaces.Repository;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class MonthlyReportController : ControllerBase
    {
        private readonly IBaseRepository baseRepository = new BaseRepository();
        private readonly IWebHostEnvironment _hostingEnvironment;
        ICustomLogger _customLogger;
        string page = "Monthly Report";
        private readonly IMonthlyReport _IMonthlyReport;

        public MonthlyReportController(ICustomLogger customLogger, IWebHostEnvironment hostingEnvironment, IMonthlyReport iMonthlyReport)
        {
            _customLogger = customLogger;
            _hostingEnvironment = hostingEnvironment;
            _IMonthlyReport = iMonthlyReport;
        }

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


        [HttpPost, Route("SaveMonthlyReport")]
        public IActionResult SaveMonthlyReport(MonthlyReportModel monthlyReportModel)
        {
            var jString = JsonConvert.SerializeObject(monthlyReportModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            try
            {
                var resultList = _IMonthlyReport.SaveMonthlyReport(monthlyReportModel);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Data Save sucessfully.";
                    }
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return Ok(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetMonthlyReportData")]
        public IActionResult GetMonthlyReportData(MonthlyReportModel monthlyReportModel)
        {
            var jString = JsonConvert.SerializeObject(monthlyReportModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result = new TransactionStatusforalldata();
            try
            {
                var resultList = _IMonthlyReport.GetMonthlyReportData(monthlyReportModel);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result.data = JsonConvert.DeserializeObject<List<MonthlyReportModel>>(resultList.Data);
                    result.ReturnStatus = true;
                    result.ReturnMessage = "Success";
                    result.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result);
                }
                result.ReturnStatus = false;
                result.ReturnMessage = "Success";
                result.ResponseCode = (int)HttpStatusCode.NoContent;
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                result.ReturnStatus = false;
                result.ReturnMessage = "Fail";
                result.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result);
            }
        }

        [HttpPost, Route("GetMonthlyTimeSheetData")]
        public IActionResult GetMonthlyTimeSheetData(MonthlyReportModel monthlyReportModel)
        {
            var jString = JsonConvert.SerializeObject(monthlyReportModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata result = new TransactionStatusforalldata();
            try
            {
                var resultList = _IMonthlyReport.GetMonthlyTimeSheetData(monthlyReportModel);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result.data = JsonConvert.DeserializeObject<List<MonthlyReportModel>>(resultList.Data);
                    result.ReturnStatus = true;
                    result.ReturnMessage = "Success";
                    result.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result);
                }
                result.ReturnStatus = false;
                result.ReturnMessage = "Success";
                result.ResponseCode = (int)HttpStatusCode.NoContent;
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                result.ReturnStatus = false;
                result.ReturnMessage = "Fail";
                result.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result);
            }
        }

        private string SaveFileInFolder(byte[] file, string fileName, string WebRootPath)
        {
            string filePath = "";
            if (!string.IsNullOrEmpty(fileName))
            {
                string checkPath = "";
                checkPath = Path.Combine(WebRootPath, "MonthlyReports");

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
    }
}
