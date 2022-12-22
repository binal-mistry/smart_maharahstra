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
using SmartMaharashtra.Business.Common;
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
                string authToken = Request.Headers["authToken"].ToString();
                string refreshTokens = Request.Headers["refreshToken"].ToString();

                //authToken = "eyJhbGciOiJSUzI1NiIsInR5cCIgOiAiSldUIiwia2lkIiA6ICJrOEhBMDdsOVk2QmF0cjdjR0xGdzhlV25rcEJ4SmV5LUF2SXlQWkFfX2ljIn0.eyJleHAiOjE2NzE1OTg0MDYsImlhdCI6MTY3MTU5NjYwNiwianRpIjoiYzVlZjExMDItNjEyNi00OTE2LWE2MGMtN2M1NjU5MDc0NzE4IiwiaXNzIjoiaHR0cDovLzEwLjAuMi45NDo4MDgwL2F1dGgvcmVhbG1zL1NtYXJ0X01haGFyYXNodHJhIiwiYXVkIjoiYWNjb3VudCIsInN1YiI6ImExN2JmMGM2LWY1ZTYtNDRjYi04ZGUwLTcxZmE4NmU0NzY3NCIsInR5cCI6IkJlYXJlciIsImF6cCI6IlNtYXJ0X01haGFyYXNodHJhIiwic2Vzc2lvbl9zdGF0ZSI6ImE1MjFkMzRkLWQyMzgtNGUxNC05MTczLTc5MWRlNmFhNGE4NyIsImFjciI6IjEiLCJyZWFsbV9hY2Nlc3MiOnsicm9sZXMiOlsib2ZmbGluZV9hY2Nlc3MiLCJ1bWFfYXV0aG9yaXphdGlvbiIsImRlZmF1bHQtcm9sZXMtc21hcnRfbWFoYXJhc2h0cmEiXX0sInJlc291cmNlX2FjY2VzcyI6eyJTbWFydF9NYWhhcmFzaHRyYSI6eyJyb2xlcyI6WyJESVUgUmVkcmVzc2FsIl19LCJhY2NvdW50Ijp7InJvbGVzIjpbIm1hbmFnZS1hY2NvdW50IiwibWFuYWdlLWFjY291bnQtbGlua3MiLCJ2aWV3LXByb2ZpbGUiXX19LCJzY29wZSI6InByb2ZpbGUgZW1haWwiLCJzaWQiOiJhNTIxZDM0ZC1kMjM4LTRlMTQtOTE3My03OTFkZTZhYTRhODciLCJlbWFpbF92ZXJpZmllZCI6ZmFsc2UsIm5hbWUiOiJNYWhhcnNoaSBQcmFqYXBhdGkiLCJwcmVmZXJyZWRfdXNlcm5hbWUiOiJtYWhhcnNoaSIsImdpdmVuX25hbWUiOiJNYWhhcnNoaSIsImZhbWlseV9uYW1lIjoiUHJhamFwYXRpIiwiZW1haWwiOiJtYWhhcnNoaTJAYW1uZXguY29tIn0.ObjeLIulTWqzFlDiaFQOgdMi181oUDJfC-WgEiF6ekJajpB6roMM-QUKrfnLBTGv3KcJQWEM4kvsGXd8KoQmM1aSntTY7eh2_YjzuS-EdH9XLiVqHIkHu3vKMtu1-MJMPba-I4Irb0yMbN5fmbnkehJmsp3vOY3kJdI5t0ClYs1hjjXI2C15DIBcDEfo0Ivjs7AMGOSfz9lTZWvvrLaXdVGxEfKh0jTSaR0RdSg3_zQv3u7iuFZ9w1DmRKsflGqk6WJku6AJfZtpgdJ-4QmsJifKzfa6pYs6p9LBuwazmRq8S-8jE6l0aP-V8HDnlK_9vCUgKrzuFfskTCXaGaHeVw";
                //refreshTokens = "eyJhbGciOiJIUzI1NiIsInR5cCIgOiAiSldUIiwia2lkIiA6ICIyZWU4NTBlZS1hZmU2LTQ2YTEtYTkwNS1hM2RkZjQ2NTZkYzUifQ.eyJleHAiOjE2NzE1OTg0MDYsImlhdCI6MTY3MTU5NjYwNiwianRpIjoiZTZkY2U3YmItNzE1MS00NTcxLWIwNDUtM2VlMWQ0NTkzMzgzIiwiaXNzIjoiaHR0cDovLzEwLjAuMi45NDo4MDgwL2F1dGgvcmVhbG1zL1NtYXJ0X01haGFyYXNodHJhIiwiYXVkIjoiaHR0cDovLzEwLjAuMi45NDo4MDgwL2F1dGgvcmVhbG1zL1NtYXJ0X01haGFyYXNodHJhIiwic3ViIjoiYTE3YmYwYzYtZjVlNi00NGNiLThkZTAtNzFmYTg2ZTQ3Njc0IiwidHlwIjoiUmVmcmVzaCIsImF6cCI6IlNtYXJ0X01haGFyYXNodHJhIiwic2Vzc2lvbl9zdGF0ZSI6ImE1MjFkMzRkLWQyMzgtNGUxNC05MTczLTc5MWRlNmFhNGE4NyIsInNjb3BlIjoicHJvZmlsZSBlbWFpbCIsInNpZCI6ImE1MjFkMzRkLWQyMzgtNGUxNC05MTczLTc5MWRlNmFhNGE4NyJ9.o5Cr8-OO5yBX841-lHGkjmhpj04BFnjN2GoW1leZZ8c";

                var resultList = _IGrievanceLodge.AddRaisedGrievance(obj, authToken, refreshTokens);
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