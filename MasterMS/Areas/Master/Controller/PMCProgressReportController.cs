using MasterMS.Areas.Master.Interface;
using MasterMS.Areas.Master.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SmartMaharashtra.Business.Logger.ELK;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class PMCProgressReportController : ControllerBase
    {
       
        private readonly IPMCProgressReport _IPMCProgressReport;
        ICustomLogger _customLogger;
        string page = "Pilot Land Entitle Women";
        private IHostingEnvironment _hostingEnvironment;
        public PMCProgressReportController(IPMCProgressReport IPMCProgressReport, ICustomLogger customLogger, IHostingEnvironment environment)
        {
            _customLogger = customLogger;
            _IPMCProgressReport = IPMCProgressReport;
            _hostingEnvironment = environment;
        }
        [HttpGet, Route("GetPMCActvityList")]
        public IActionResult GetPMCActvityList()
        {
            //var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IPMCProgressReport.GetPMCActvityList();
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

        [HttpPost, Route("GetPMCActvityWiseWorkCompletionDetail")]
        public IActionResult GetPMCActvityWiseWorkCompletionDetail(PMCProgressReportModel obj)
        {
            //var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IPMCProgressReport.GetPMCActvityWiseWorkCompletionDetail(obj);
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
                            var invalidChars = new[] { "%", "$", "#", "@", "/", "_", "*" };
                            string fileExtension = Path.GetExtension(file.FileName);
                            string myFileName = Path.GetFileNameWithoutExtension(file.FileName);

                            var fileName = Path.GetFileName(myFileName + "_" + DateTime.Now.ToString("ddmmyyhhmmss"));

                            var sanitizedFileName = invalidChars.Aggregate(fileName,
                                        (current, c) => current.Replace(c, ""));


                            var FullFileName = sanitizedFileName + fileExtension;

                            // var FullFileName = fileName + fileExtension;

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
                checkPath = Path.Combine(WebRootPath, "PMCProgressReportAttachments");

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
        [HttpPost, Route("SavePMCActvityWiseWorkCompletionDetail")]
        public IActionResult SavePMCActvityWiseWorkCompletionDetail(PMCProgressReportModel obj)
        {
            //var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IPMCProgressReport.SavePMCActvityWiseWorkCompletionDetail(obj);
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

        
        [HttpGet, Route("GetPMCWorkTypeList")]
        public IActionResult GetPMCWorkTypeList()
        {
            //var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IPMCProgressReport.GetPMCWorkTypeList();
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

        
        [HttpPost, Route("GetPMCProgressReportList")]
        public IActionResult GetPMCProgressReportList(PMCProgressReportModel obj)
        {
            //var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IPMCProgressReport.GetPMCProgressReportList(obj);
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
        [HttpPost, Route("DeletePMCProgressReport")]
        public IActionResult DeletePMCProgressReport(PMCProgressReportModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IPMCProgressReport.DeletePMCProgressReport(obj);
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

        
        [HttpGet, Route("GetPMCWeeklyMarketList")]
        public IActionResult GetPMCWeeklyMarketList()
        {
            //var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IPMCProgressReport.GetPMCWeeklyMarketList();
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
        
        [HttpGet, Route("GetWeeklyMarketWorkCompletionDetails")]
        public IActionResult GetWeeklyMarketWorkCompletionDetails()
        {
            //var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IPMCProgressReport.GetWeeklyMarketWorkCompletionDetails();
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
        
        [HttpPost, Route("SavePMCWeeklyMarketDetails")]
        public IActionResult SavePMCWeeklyMarketDetails(PMCWeeklyMarketModel obj)
        {
            //var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IPMCProgressReport.SavePMCWeeklyMarketDetails(obj);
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

        [HttpPost, Route("GetPMCWeeklyMarketReportList")]
        public IActionResult GetPMCWeeklyMarketReportList(PMCWeeklyMarketModel obj)
        {
            //var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IPMCProgressReport.GetPMCWeeklyMarketReportList(obj);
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
        [HttpPost, Route("DeletePMCWeeklyMarketDetail")]
        public IActionResult DeletePMCWeeklyMarketDetail(PMCWeeklyMarketModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IPMCProgressReport.DeletePMCWeeklyMarketDetail(obj);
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
        
        [HttpGet, Route("GetCBOList")]
        public IActionResult GetCBOList()
        {
            //var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IPMCProgressReport.GetCBOList();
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
        
        [HttpPost, Route("SaveCBoWiseWeeklyMarketDetails")]
        public IActionResult SaveCBoWiseWeeklyMarketDetails(PMCWeeklyMarketModel obj)
        {
            //var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IPMCProgressReport.SaveCBoWiseWeeklyMarketDetails(obj);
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

        
        [HttpPost, Route("GetCBOWiseWeeklyMarketReportData")]
        public IActionResult GetCBOWiseWeeklyMarketReportData(PMCWeeklyMarketModel obj)
        {
            //var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IPMCProgressReport.GetCBOWiseWeeklyMarketReportData(obj);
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
        [HttpPost, Route("DeleteCBOWiseWeeklyMarketDetail")]
        public IActionResult DeleteCBOWiseWeeklyMarketDetail(PMCWeeklyMarketModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IPMCProgressReport.DeleteCBOWiseWeeklyMarketDetail(obj);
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
        
        [HttpGet, Route("GetMRLTestingCBOList")]
        public IActionResult GetMRLTestingCBOList()
        {
            //var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IPMCProgressReport.GetMRLTestingCBOList();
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

        
        [HttpPost, Route("SaveMRLTestingData")]
        public IActionResult SaveMRLTestingData(MRLTestingModel obj)
        {
            //var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IPMCProgressReport.SaveMRLTestingData(obj);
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
        [HttpPost, Route("GetMRLTestingReportData")]
        public IActionResult GetMRLTestingReportData(MRLTestingModel obj)
        {
            //var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IPMCProgressReport.GetMRLTestingReportData(obj);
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

        [HttpPost, Route("GetMRLTestingData")]
        public IActionResult GetMRLTestingData(MRLTestingModel obj)
        {
            //var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IPMCProgressReport.GetMRLTestingData(obj);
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
        
        [HttpPost, Route("DeleteMRLTestingData")]
        public IActionResult DeleteMRLTestingData(MRLTestingModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IPMCProgressReport.DeleteMRLTestingData(obj);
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
