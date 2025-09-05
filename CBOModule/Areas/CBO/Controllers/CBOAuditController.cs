using CBOModule.Areas.CBO.Interface;
using CBOModule.Areas.CBO.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using SmartMaharashtra.Business.Logger.ELK;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CBOAuditController : ControllerBase
    {
        private readonly ICBOAudit _ICBOAudit;
        private readonly ICustomLogger _customLogger;
        private IHostingEnvironment _hostingEnvironment;
        string page = "CBO Audit";
        public CBOAuditController(ICBOAudit icboaudit, ICustomLogger customLogger, IHostingEnvironment environment)
        {
            _ICBOAudit = icboaudit;
            _customLogger = customLogger;
            _hostingEnvironment = environment;
        }

        [HttpGet, Route("GetAuditTypeList")]
        public IActionResult GetAuditTypeList()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAudit.GetAuditTypeList();
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetSpecialAuditDetails")]
        public IActionResult GetSpecialAuditDetails(CBOAuditModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAudit.GetSpecialAuditDetails(obj);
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

        [HttpPost, Route("GetPendingCBOList")]
        public IActionResult GetPendingCBOList(CBOAuditModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAudit.GetPendingCBOList(obj);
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

        [HttpPost, Route("GetPreAuditOneMasterData")]
        public IActionResult GetPreAuditOneMasterData(CBOAuditModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAudit.GetPreAuditOneMasterData(obj);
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

        [HttpPost, Route("GetCBOLevelRevertMessage")]
        public IActionResult GetCBOLevelRevertMessage(CBOAuditModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAudit.GetCBOLevelRevertMessage(obj);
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

        private string SaveFileInFolder(byte[] file, string fileName, string WebRootPath)
        {
            string filePath = "";
            if (!string.IsNullOrEmpty(fileName))
            {
                string checkPath = "";
                checkPath = Path.Combine(WebRootPath, "CBOAuditAttachments");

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

        [HttpPost, Route("SavePreAuditOneDetails")]
        public IActionResult SavePreAuditOneDetails(PreAuditOneModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAudit.SavePreAuditOneDetails(obj);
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

        [HttpPost, Route("GetAuditOneMasterData")]
        public IActionResult GetAuditOneMasterData(CBOAuditModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            AuditOneModel auditOneModel = new AuditOneModel();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var PartOneList = _ICBOAudit.GetAuditOneMasterData(obj);
                if (PartOneList.IsSuccess && PartOneList.Data != null)
                {
                    auditOneModel.PartOneDetails = JsonConvert.DeserializeObject<List<PartOneDetails>>(PartOneList.Data);
                }

                obj.pcheck = 2;

                var PartTwoList = _ICBOAudit.GetAuditOneMasterData(obj);
                if (PartTwoList.IsSuccess && PartTwoList.Data != null)
                {
                    auditOneModel.PartTwoDetails = JsonConvert.DeserializeObject<List<PartTwoDetails>>(PartTwoList.Data);
                }

                result1.data = auditOneModel;
                result1.ReturnStatus = true;
                result1.ReturnMessage = "Success";
                result1.ResponseCode = (int)HttpStatusCode.OK;
                return Ok(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("SaveAuditOneDetails")]
        public IActionResult SaveAuditOneDetails(AuditOneModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAudit.SaveAuditOneDetails(obj);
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

        [HttpPost, Route("GetAuditOneCBOList")]
        public IActionResult GetAuditOneCBOList(CBOAuditModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAudit.GetAuditOneCBOList(obj);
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

        [HttpPost, Route("GetAuditOneStatus")]
        public IActionResult GetAuditOneStatus(CBOAuditModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAudit.GetAuditOneStatus(obj);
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

        [HttpPost, Route("GetCBOAuditReportData")]
        public IActionResult GetCBOAuditReportData(CBOAuditModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAudit.GetCBOAuditReportData(obj);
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

        [HttpPost, Route("GetAuditOneComplianceLog")]
        public IActionResult GetAuditOneComplianceLog(AuditOneModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAudit.GetAuditOneComplianceLog(obj);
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

        [HttpPost, Route("GetPreAuditTwoPendingCBOList")]
        public IActionResult GetPreAuditTwoPendingCBOList(CBOAuditModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAudit.GetPreAuditTwoPendingCBOList(obj);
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

        [HttpPost, Route("GetPreAuditTwoMasterData")]
        public IActionResult GetPreAuditTwoMasterData(CBOAuditModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAudit.GetPreAuditTwoMasterData(obj);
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
       

        [HttpPost, Route("SavePreAuditTwoDetails")]
        public IActionResult SavePreAuditTwoDetails(PreAuditOneModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAudit.SavePreAuditTwoDetails(obj);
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

        [HttpPost, Route("GetAuditTwoMasterData")]
        public IActionResult GetAuditTwoMasterData(CBOAuditModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            AuditOneModel auditOneModel = new AuditOneModel();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var PartOneList = _ICBOAudit.GetAuditTwoMasterData(obj);
                if (PartOneList.IsSuccess && PartOneList.Data != null)
                {
                    auditOneModel.PartOneDetails = JsonConvert.DeserializeObject<List<PartOneDetails>>(PartOneList.Data);
                }

                obj.pcheck = 2;

                var PartTwoList = _ICBOAudit.GetAuditTwoMasterData(obj);
                if (PartTwoList.IsSuccess && PartTwoList.Data != null)
                {
                    auditOneModel.PartTwoDetails = JsonConvert.DeserializeObject<List<PartTwoDetails>>(PartTwoList.Data);
                }

                result1.data = auditOneModel;
                result1.ReturnStatus = true;
                result1.ReturnMessage = "Success";
                result1.ResponseCode = (int)HttpStatusCode.OK;
                return Ok(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("SaveAuditTwoDetails")]
        public IActionResult SaveAuditTwoDetails(AuditOneModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAudit.SaveAuditTwoDetails(obj);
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

        [HttpPost, Route("GetAuditTwoCBOList")]
        public IActionResult GetAuditTwoCBOList(CBOAuditModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAudit.GetAuditTwoCBOList(obj);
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

        [HttpPost, Route("GetAuditTwoStatus")]
        public IActionResult GetAuditTwoStatus(CBOAuditModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAudit.GetAuditTwoStatus(obj);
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


        [HttpPost, Route("GetAuditTwoComplianceLog")]
        public IActionResult GetAuditTwoComplianceLog(AuditOneModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAudit.GetAuditTwoComplianceLog(obj);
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

        [HttpPost, Route("GetCBOAuditorMappingData")]
        public IActionResult GetCBOAuditorMappingData(CBOAuditModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAudit.GetCBOAuditorMappingData(obj);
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

        [HttpPost, Route("SaveCBOAuditorMappingData")]
        public IActionResult SaveCBOAuditorMappingData(cboAuditorMappingModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAudit.SaveCBOAuditorMappingData(obj);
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
        [Authorize]
        [HttpGet, Route("DownloadCBOAuditTemplates")]
        public async Task<IActionResult> DownloadCBOAuditTemplates([FromQuery] string file)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var folderName = Path.Combine(_hostingEnvironment.WebRootPath, "CBOAuditAttachments/CBOAuditTemplates");
                var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);
                var filePath = Path.Combine(pathToSave, file);
                if (!System.IO.File.Exists(filePath))
                    return NotFound();
                var memory = new MemoryStream();
                using (var stream = new FileStream(filePath, FileMode.Open))
                {
                    await stream.CopyToAsync(memory);
                }
                memory.Position = 0;
                return File(memory, GetContentType(filePath), file);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message });
            }
        }

        private string GetContentType(string path)
        {
            var provider = new FileExtensionContentTypeProvider();
            string contentType;
            if (!provider.TryGetContentType(path, out contentType))
            {
                contentType = "application/octet-stream";
            }
            return contentType;
        }

        [HttpPost, Route("GetSpecialPreAuditPendingCBOList")]
        public IActionResult GetSpecialPreAuditPendingCBOList(CBOAuditModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAudit.GetSpecialPreAuditPendingCBOList(obj);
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

        [HttpPost, Route("GetSpecialPreAuditMasterData")]
        public IActionResult GetSpecialPreAuditMasterData(CBOAuditModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAudit.GetSpecialPreAuditMasterData(obj);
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


        [HttpPost, Route("SaveSpecialPreAuditDetails")]
        public IActionResult SaveSpecialPreAuditDetails(PreAuditOneModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAudit.SaveSpecialPreAuditDetails(obj);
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

        [HttpPost, Route("GetSpecialAuditMasterData")]
        public IActionResult GetSpecialAuditMasterData(CBOAuditModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            AuditOneModel auditOneModel = new AuditOneModel();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var PartOneList = _ICBOAudit.GetSpecialAuditMasterData(obj);
                if (PartOneList.IsSuccess && PartOneList.Data != null)
                {
                    auditOneModel.PartOneDetails = JsonConvert.DeserializeObject<List<PartOneDetails>>(PartOneList.Data);
                }

                obj.pcheck = 2;

                var PartTwoList = _ICBOAudit.GetSpecialAuditMasterData(obj);
                if (PartTwoList.IsSuccess && PartTwoList.Data != null)
                {
                    auditOneModel.PartTwoDetails = JsonConvert.DeserializeObject<List<PartTwoDetails>>(PartTwoList.Data);
                }

                result1.data = auditOneModel;
                result1.ReturnStatus = true;
                result1.ReturnMessage = "Success";
                result1.ResponseCode = (int)HttpStatusCode.OK;
                return Ok(result1);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("SaveSpecialAuditDetails")]
        public IActionResult SaveSpecialAuditDetails(AuditOneModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAudit.SaveSpecialAuditDetails(obj);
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

        [HttpPost, Route("GetSpecialAuditCBOList")]
        public IActionResult GetSpecialAuditCBOList(CBOAuditModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAudit.GetSpecialAuditCBOList(obj);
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

        [HttpPost, Route("GetSpecialAuditStatus")]
        public IActionResult GetSpecialAuditStatus(CBOAuditModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAudit.GetSpecialAuditStatus(obj);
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


        [HttpPost, Route("GetSpecialAuditComplianceLog")]
        public IActionResult GetSpecialAuditComplianceLog(AuditOneModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAudit.GetSpecialAuditComplianceLog(obj);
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
