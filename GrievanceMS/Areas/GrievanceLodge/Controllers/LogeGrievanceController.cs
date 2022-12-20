using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using GrievanceMS.Areas.GrievanceLodge.Interface;
using Microsoft.AspNetCore.Hosting;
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
        private IHostingEnvironment _hostingEnvironment;
        string page = "Lodge Grievance";

        public LogeGrievanceController(ICustomLogger customLogger, IGrievanceLodge grievanceLodge, IHostingEnvironment environment)
        {
            _customLogger = customLogger;
            _hostingEnvironment = environment;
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

        #region Upload Attchments
        [HttpPost, Route("UploadAttchments")]
        public IActionResult UploadAttchments(IFormCollection data, int clientid, int userid, int pageType)
        {
            //var obj = new CommonFunctions();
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

                            path = SaveFileInFolder(fileBytes, FullFileName, "", "", _hostingEnvironment.WebRootPath, pageType);
                            filename = FullFileName;

                        }
                    }
                }
                return Ok(JsonConvert.SerializeObject(filename));
            }
            catch (Exception ex)
            {
                return BadRequest();
            }
        }
        #endregion

        private string SaveFileInFolder(byte[] file, string fileName, string Filetype, string clientName, string WebRootPath, int pageType)
        {
            string filePath = "";
            if (!string.IsNullOrEmpty(fileName))
            {
                string checkPath = "";
                if(pageType == 1)
                {
                    checkPath = Path.Combine(WebRootPath, "Attachments");
                } 
                else if(pageType == 2)
                {
                    checkPath = Path.Combine(WebRootPath, "CBOFormatOneAttachment");
                }
                else
                {
                    checkPath = Path.Combine(WebRootPath, "Attachments");
                }
                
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
    }
}