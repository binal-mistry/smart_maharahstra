using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CBOModule.Areas.CBO.Interface;
using CBOModule.Areas.CBO.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SmartMaharashtra.Business.Interfaces.Repository;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;

namespace CBOModule.Areas.CBO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CBOAPIListController : ControllerBase
    {
        //Created by Maharshi on 01-12-2022
        private readonly IBaseRepository baseRepository = new BaseRepository();
        private readonly ICBOAPIList _ICBOAPIList;
        ICustomLogger _customLogger;
        string page = "CBO API List";
        private IHostingEnvironment _hostingEnvironment;

        public CBOAPIListController(ICustomLogger customLogger, ICBOAPIList icboapiList, IHostingEnvironment environment)
        {
            _customLogger = customLogger;
            _ICBOAPIList = icboapiList;
            _hostingEnvironment = environment;
        }

        [HttpPost, Route("GenerateUniqueCBOCOde")]
        public IActionResult GenerateUniqueCBOCOde(CBOAPIModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GenerateUniqueCBOCOde(obj);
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

        [HttpPost, Route("InsertCBOFormatOneDetails")]
        public IActionResult InsertCBOFormatOneDetails(CBOAPIModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.InsertCBOFormatOneDetails(obj);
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

        [HttpPost, Route("InsertCBOFormatTwoDetails")]
        public IActionResult InsertCBOFormatTwoDetails(CBOFormat2Model obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.InsertCBOFormatTwoDetails(obj);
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

        [HttpPost, Route("InsertCBOFormat4Details")]
        public IActionResult InsertCBOFormat4Details(CBOFormat4Model obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.InsertCBOFormat4Details(obj);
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

        #region Upload Attchments
        [HttpPost, Route("UploadAttchments")]
        public IActionResult UploadAttchments(IFormCollection data)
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
        #endregion

        private string SaveFileInFolder(byte[] file, string fileName, string WebRootPath)
        {
            string filePath = "";
            if (!string.IsNullOrEmpty(fileName))
            {
                string checkPath = "";
                checkPath = Path.Combine(WebRootPath, "CBOFormatOneAttachment");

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

        #region Proposal Submission Checklist
        [HttpPost, Route("GetProposalSubmissionChecklistMasterData")]
        public IActionResult GetProposalSubmissionChecklistMasterData(ProposalSubmissionChecklistMasterModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetProposalSubmissionChecklistMasterData(obj);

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

        [HttpPost, Route("GetProposalSubmissionChecklist")]
        public IActionResult GetProposalSubmissionChecklist(ProposalSubmissionChecklistModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetProposalSubmissionChecklist(obj);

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

        [HttpPost, Route("InsertProposalSubmissionChecklist")]
        public IActionResult InsertProposalSubmissionChecklist(ProposalSubmissionChecklistModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.InsertProposalSubmissionChecklist(obj);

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
        #endregion

        #region
        [HttpPost, Route("GetProposalSubmissionProposalData")]
        public IActionResult GetProposalSubmissionProposalData(ProposalSubmissionProposalModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.GetProposalSubmissionProposalData(obj);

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

        [HttpPost, Route("InsertProposalSubmissionProposal")]
        public IActionResult InsertProposalSubmissionProposal(ProposalSubmissionProposalModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ICBOAPIList.InsertProposalSubmissionProposal(obj);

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
        #endregion
    }
}