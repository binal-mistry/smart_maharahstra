using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using MasterMS.Areas.Shared.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Npgsql;
using SmartMaharashtra.Business.Common;
using SmartMaharashtra.Business.Helpers;
using SmartMaharashtra.Business.Interfaces.Repository;
using SmartMaharashtra.Business.Logger.ELK;
//using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using static GrievanceMS.Areas.Classes.CommonModels;

namespace GrievanceMS.Areas.Shared
{
    [Route("api/[controller]")]
    [ApiController]
    public class AllDropdownAPIController : ControllerBase
    {
        //Created by Maharshi on 16-11-2022
        private readonly IBaseRepository baseRepository = new BaseRepository();
        ICustomLogger _customLogger;
        string page = "All Dropdown API";

        public AllDropdownAPIController(ICustomLogger customLogger, IOptions<EmailSettings> emailsettings)
        {
            _customLogger = customLogger;
            Constant.EmailSettings = emailsettings.Value;
        }

        //[Authorize]
        [HttpPost, Route("GetStateList")]
        public IActionResult GetStateList(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var param = new List<NpgsqlParameter>();

                param.Add(baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                //param.Add(baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.userid));

                var resultList = ResultList.SelectResult("Grievance.FnGetAllDropdownList", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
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

        [HttpPost, Route("GetDistrictList")]
        public IActionResult GetDistrictList(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var param = new List<NpgsqlParameter>();

                param.Add(baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                param.Add(baseRepository.PrepareCommand("@p_stateid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.stateid));

                var resultList = ResultList.SelectResult("Grievance.FnGetAllDropdownList", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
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

        [HttpPost, Route("GetTalukaList")]
        public IActionResult GetTalukaList(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var param = new List<NpgsqlParameter>();

                param.Add(baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                param.Add(baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.districtid));

                var resultList = ResultList.SelectResult("Grievance.FnGetAllDropdownList", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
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

        [HttpPost, Route("GetVillageList")]
        public IActionResult GetVillageList(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var param = new List<NpgsqlParameter>();

                param.Add(baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                param.Add(baseRepository.PrepareCommand("@p_talukaid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.talukaid));

                var resultList = ResultList.SelectResult("Grievance.FnGetAllDropdownList", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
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

        [HttpPost, Route("GrievanceNatureList")]
        public IActionResult GrievanceNatureList(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var param = new List<NpgsqlParameter>();

                param.Add(baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

                var resultList = ResultList.SelectResult("Grievance.FnGetAllDropdownList", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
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

        [HttpPost, Route("VerifyOTP")]
        public IActionResult VerifyOTP(OTPVerificationModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var param = new List<NpgsqlParameter>();

                param.Add(baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(obj.userid)));
                
                if(!string.IsNullOrEmpty(obj.mobileno))
                    param.Add(baseRepository.PrepareCommand("@p_mobileno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.mobileno));
                
                if(!string.IsNullOrEmpty(obj.emailid))
                    param.Add(baseRepository.PrepareCommand("@p_emailid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.emailid));

                param.Add(baseRepository.PrepareCommand("@p_otpcode", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.otpcode));

                var resultList = ResultList.InsertUpdateResult("Grievance.FnGetVerifyOTP", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if(obj.check == 1)
                    {
                        var isSent = SendEmailNotification(resultList.Data);
                    }
                    return Ok(UtilityHelper.SerializeObject(resultList));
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

        [HttpPost, Route("GetExpertList")]
        public IActionResult GetExpertList(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var param = new List<NpgsqlParameter>();

                param.Add(baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                
                if (obj.grievanceid != null)
                    param.Add(baseRepository.PrepareCommand("@p_grievanceid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.grievanceid));

                var resultList = ResultList.SelectResult("Grievance.FnGetAllDropdownList", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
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

        [HttpPost, Route("GetLoginUserRole")]
        public IActionResult GetLoginUserRole(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var param = new List<NpgsqlParameter>();

                param.Add(baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

                var resultList = ResultList.SelectResult("Grievance.FnGetAllDropdownList", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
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

        [HttpPost, Route("GetCBOType")]
        public IActionResult GetCBOType(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var param = new List<NpgsqlParameter>();

                param.Add(baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.userid));

                var resultList = ResultList.SelectResult("CBO.FnGetAllDropdownList", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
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

        [HttpPost, Route("GetCBODetailType")]
        public IActionResult GetCBODetailType(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var param = new List<NpgsqlParameter>();

                param.Add(baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.userid));

                var resultList = ResultList.SelectResult("CBO.FnGetAllDropdownList", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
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

        [HttpPost, Route("GetPromotedByList")]
        public IActionResult GetPromotedByList(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var param = new List<NpgsqlParameter>();

                param.Add(baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.userid));

                var resultList = ResultList.SelectResult("CBO.FnGetAllDropdownList", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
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

        [HttpPost, Route("GetCommunityBasedOrganisationList")]
        public IActionResult GetCommunityBasedOrganisationList(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var param = new List<NpgsqlParameter>();

                param.Add(baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.userid));

                var resultList = ResultList.SelectResult("CBO.FnGetAllDropdownList", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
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

        [HttpPost, Route("GovernmentAgencyList")]
        public IActionResult GovernmentAgencyList(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var param = new List<NpgsqlParameter>();

                param.Add(baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.userid));

                var resultList = ResultList.SelectResult("CBO.FnGetAllDropdownList", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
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

        [HttpPost, Route("GetSocialCategoryList")]
        public IActionResult GetSocialCategoryList(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var param = new List<NpgsqlParameter>();

                param.Add(baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.userid));

                var resultList = ResultList.SelectResult("CBO.FnGetAllDropdownList", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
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

        private int SendEmailNotification(DataTable Data)
        {
            int isSent = 0;

            var Name = "User";
            var OPTCode = Data.Rows[0]["v_otpcode"].ToString();
            var MobileNo = Data.Rows[0]["p_mobileno"].ToString();

            var ToEmailIds = Data.Rows[0]["p_emailid"].ToString();

            var EmailSubject = "Smart Maharashtra :: OTP Verification" ;

            var EmailContent = "";
            EmailContent = "<HTML><BODY>Dear <b>" + Name + ",</b>";
            EmailContent = EmailContent + "<p></p>";
            EmailContent = EmailContent + "<p></p>";
            EmailContent = EmailContent + "<p>The one time password " + OPTCode + " to reset your password, This OTP will be expired in 5 minutes.</p>";

            EmailContent = EmailContent + "<p>Thanks & Regards,</p>";
            EmailContent = EmailContent + "<p>Administrator.</p>";
            EmailContent = EmailContent + "</BODY></HTML>";

            try
            {
                isSent = Constant.EmailSettings.SendEmail(ToEmailIds, "", "", EmailContent, EmailSubject);
            }
            catch (Exception ex)
            {
                return 0;
            }

            return isSent;
        }
    }
}