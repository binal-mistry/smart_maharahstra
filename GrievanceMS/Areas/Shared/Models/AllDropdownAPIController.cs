using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using GrievanceMS.Areas.GrievanceLodge.Models;
using GrievanceMS.Areas.Shared.Models;
using MasterMS.Areas.Shared.Models;
using MasterMS.Areas.Shared.Services;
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
using SmartMaharashtra.Database.Domain;
using SmartMaharashtra.Database.Domain.Common;
using static GrievanceMS.Areas.Classes.CommonModels;
using static GrievanceMS.Areas.GrievanceLodge.Models.GrievanceModel;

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
        private readonly IResultListDI _resultListDI;

        //private string KeycloakConnectionString = "Server=10.195.202.66;Port=2433;User Id=postgres;Password=postgres;Database=smart_ms_keycloak;ApplicationName=SmartMaharastra";
        private string KeycloakConnectionString = "Server=10.45.30.101;Port=2433;User Id=postgres;Password=postgres;Database=masterms";

        public AllDropdownAPIController(ICustomLogger customLogger, IOptions<EmailSettings> emailsettings, IOptions<SMSSettings> smsSettings, IEnumerable<IResultListDI> resultList)
        {
            _customLogger = customLogger;
            Constant.EmailSettings = emailsettings.Value;
            Constant.smsSettings = smsSettings.Value;
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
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
                //param.Add(baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

                var resultList = ResultList.SelectResult("Grievance.FnGetAllDropdownList", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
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
                if (!string.IsNullOrEmpty(obj.userid))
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
                if (!string.IsNullOrEmpty(obj.userid))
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
                if (!string.IsNullOrEmpty(obj.userid))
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
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("VerifyOTP")]
        public IActionResult VerifyOTP(OTPVerificationModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            var name = "Web form Application - SMART Project";
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var param = new List<NpgsqlParameter>();

                param.Add(baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(obj.userid)));

                if (!string.IsNullOrEmpty(obj.mobileno))
                    param.Add(baseRepository.PrepareCommand("@p_mobileno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.mobileno));

                if (!string.IsNullOrEmpty(obj.emailid))
                    param.Add(baseRepository.PrepareCommand("@p_emailid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.emailid));

                param.Add(baseRepository.PrepareCommand("@p_otpcode", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.otpcode));

                var resultList = ResultList.InsertUpdateResult("Grievance.FnGetVerifyOTP", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (obj.check == 1)
                    {
                        //string strMessage = resultList.Data.Rows[0]["mobileno"].ToString() + " to complete your registration process. Please DO NOT Share this OTP with anyone. " + name;
                        string strMessage = "Dear Candidate, the one time password " + resultList.Data.Rows[0]["v_otpcode"].ToString() + " to reset your password, This OTP will be expired in 5 minutes. SMART_AMNEX";
                        var d = Constant.smsSettings.SendSMS(strMessage, resultList.Data.Rows[0]["p_mobileno"].ToString());
                        //var isSent = SendEmailNotification(resultList.Data);
                    }
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetExpertList")]
        public IActionResult GetExpertList(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var funobj = new CommonFunctions();
            var RealmID = "Smart_Maharashtra";
            var requestUrl = "";
            var resultList = new Result<string>();
            try
            {
                List<ExpertListModel> ResultData = new List<ExpertListModel>();
                List<ExpertListModel> ResultData2 = new List<ExpertListModel>();
                dynamic lstVehicles = "";
                var authToken = funobj.GenerateProductAdminToken();
                var ExpertRoleName = "Expert";

                //requestUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl + "api/RoleMenu/FetchUsersinRole?Rolename=" + obj.naturename + "&RealmID=" + RealmID;
                requestUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl + "api/RoleMenu/FetchUsersinRole?Rolename=" + ExpertRoleName + "&RealmID=" + RealmID;

                var httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUrl);

                httpWebRequest.Headers.Add("Authorization", "Bearer " + authToken);
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "GET";

                using (HttpWebResponse httpResponse = (HttpWebResponse)httpWebRequest.GetResponse())
                {
                    if (httpResponse.StatusCode == HttpStatusCode.OK)
                    {
                        using (var reader = new StreamReader(httpResponse.GetResponseStream()))
                        {
                            var apiResponse = reader.ReadToEnd();
                            var menus = Conversion.ConvertJSonToObject<List<UserMenuModelIDAM>>(apiResponse).ToList();

                            string v_AssignUsers = "";
                            string v_AssignUsersName = "";
                            var properties = new List<string>();
                            var Names = new List<string>();
                            var AllData = new List<string>();
                            for (int i = 0; i < menus.Count; i++)
                            {
                                var FullName = menus[i].firstName + " " + menus[i].last_name;
                                properties.Add(menus[i].id);
                                Names.Add(FullName);
                            }
                            var d = properties.Concat(Names);
                            v_AssignUsers = string.Join(",", properties);
                            //v_AssignUsersName = string.Join(",", properties, Names);

                            if (menus.Count > 0)
                            {
                                var finalresult = (from m in menus
                                                       //from rp in ResultData.Where(rp => m.id == rp.expertid).DefaultIfEmpty()
                                                   select new ExpertListModel
                                                   {
                                                       expertid = m.id, //rp.expertid,
                                                       expertname = m.firstName + " " + m.last_name
                                                   });

                                resultList.Data = JsonConvert.SerializeObject(finalresult);

                                return Ok(JsonConvert.SerializeObject(resultList));
                            }


                            //if (!string.IsNullOrEmpty(v_AssignUsers))
                            //{
                            //    param.Add(baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                            //    param.Add(baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                            //    param.Add(baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

                            //    if (obj.grievanceid != null)
                            //        param.Add(baseRepository.PrepareCommand("@p_grievanceid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.grievanceid));

                            //    param.Add(baseRepository.PrepareCommand("@p_assignusers", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, v_AssignUsers));
                            //    //param.Add(baseRepository.PrepareCommand("@v_assignusersname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, v_AssignUsersName));

                            //    resultList = ResultList.SelectResult("Grievance.FnGetAllDropdownList", param);
                            //    if (resultList.IsSuccess && resultList.Data != null)
                            //    {
                            //        ResultData = JsonConvert.DeserializeObject<List<ExpertListModel>>(resultList.Data);

                            //        if (ResultData.Count > 0) //&& ds.Tables[1] != null && ds.Tables[2] != null && ds.Tables[3] != null
                            //        {
                            //            var finalresult = (from m in menus
                            //                               from rp in ResultData.Where(rp => m.id == rp.expertid).DefaultIfEmpty()
                            //                               select new ExpertListModel
                            //                               {
                            //                                   expertid = rp.expertid,
                            //                                   expertname = m.firstName + " " + m.last_name
                            //                               });

                            //            resultList.Data = JsonConvert.SerializeObject(finalresult);
                            //        }
                            //        return Ok(JsonConvert.SerializeObject(resultList));
                            //    }
                            //    return BadRequest(JsonConvert.SerializeObject(resultList));
                            //}
                        }
                    }
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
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
                param.Add(baseRepository.PrepareCommand("@p_roleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.roleid));

                var resultList = _resultListDI.InsertUpdateResultCustom("Public.FnGetUserRoleDetails", param, KeycloakConnectionString);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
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
                param.Add(baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

                var resultList = ResultList.SelectResult("CBO.FnGetAllDropdownList", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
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
                
                if(!string.IsNullOrEmpty(obj.userid))
                    param.Add(baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

                var resultList = ResultList.SelectResult("CBO.FnGetAllDropdownList", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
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
                param.Add(baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

                var resultList = ResultList.SelectResult("CBO.FnGetAllDropdownList", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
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
                param.Add(baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

                var resultList = ResultList.SelectResult("CBO.FnGetAllDropdownList", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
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
                param.Add(baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

                var resultList = ResultList.SelectResult("CBO.FnGetAllDropdownList", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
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
                param.Add(baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

                var resultList = ResultList.SelectResult("CBO.FnGetAllDropdownList", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("CheckLoginUserOrgId")]
        public IActionResult CheckLoginUserOrgId(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var param = new List<NpgsqlParameter>();

                param.Add(baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

                var resultList = ResultList.SelectResult("grievance.FnGetAllDropdownList", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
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

            var EmailSubject = "Smart Maharashtra :: OTP Verification";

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
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), "SendEmailNotification", "");
                return 0;
            }

            return isSent;
        }

        [HttpGet, Route("GetDIUDistrictList")]
        public IActionResult GetDIUDistrictList()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var param = new List<NpgsqlParameter>();

                param.Add(baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 12));

                var resultList = ResultList.SelectResult("grievance.fngetalldropdownlist", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpGet, Route("GetPIUList")]
        public IActionResult GetPIUList()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var param = new List<NpgsqlParameter>();

                param.Add(baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 13));

                var resultList = ResultList.SelectResult("grievance.fngetalldropdownlist", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetImplementingAgencyList")]
        public IActionResult GetImplementingAgencyList(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var param = new List<NpgsqlParameter>();

                param.Add(baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 11));

                var resultList = ResultList.SelectResult("CBO.FnGetAllDropdownList", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetDistrictListForCBO")]
        public IActionResult GetDistrictListForCBO(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var param = new List<NpgsqlParameter>();

                param.Add(baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 7));

                var resultList = ResultList.SelectResult("CBO.FnGetAllDropdownList", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetSubDistrictListForCBO")]
        public IActionResult GetSubDistrictListForCBO(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var param = new List<NpgsqlParameter>();

                param.Add(baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 8));
                param.Add(baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.districtid));

                var resultList = ResultList.SelectResult("CBO.FnGetAllDropdownList", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetVillageListForCBO")]
        public IActionResult GetVillageListForCBO(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var param = new List<NpgsqlParameter>();

                param.Add(baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 9));
                param.Add(baseRepository.PrepareCommand("@p_talukaid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.talukaid));

                var resultList = ResultList.SelectResult("CBO.FnGetAllDropdownList", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpGet, Route("GetAuditAccountCenterList")]
        public IActionResult GetAuditAccountCenterList()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var param = new List<NpgsqlParameter>();

                param.Add(baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 13));

                var resultList = ResultList.SelectResult("masterms.fngetalldropdownlist", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpGet, Route("GetAuditQuarterList")]
        public IActionResult GetAuditQuarterList()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var param = new List<NpgsqlParameter>();

                param.Add(baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 14));

                var resultList = ResultList.SelectResult("masterms.fngetalldropdownlist", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpGet, Route("GetAuditTypeList")]
        public IActionResult GetAuditTypeList()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var param = new List<NpgsqlParameter>();

                param.Add(baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 15));

                var resultList = ResultList.SelectResult("masterms.fngetalldropdownlist", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        [HttpPost, Route("GetDistrictListForTraining")]
        public IActionResult GetDistrictListForTraining(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var param = new List<NpgsqlParameter>();

                param.Add(baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                if (obj.loginuser != null)
                    param.Add(baseRepository.PrepareCommand("@p_username", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.loginuser));

                var resultList = ResultList.SelectResult("masterms.fngetalldropdownlist", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
            
        [HttpPost, Route("GetTalukaListByDistrictName")]
        public IActionResult GetTalukaListByDistrictName(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var param = new List<NpgsqlParameter>();

                param.Add(baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 18));
                param.Add(baseRepository.PrepareCommand("@p_district", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.district));

                var resultList = ResultList.SelectResult("CBO.FnGetAllDropdownList", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetTalukaListByDistrictId")]
        public IActionResult GetTalukaListByDistrictId(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var param = new List<NpgsqlParameter>();

                param.Add(baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 21));
                param.Add(baseRepository.PrepareCommand("@p_district", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.district));

                var resultList = ResultList.SelectResult("CBO.FnGetAllDropdownList", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GetVillageListByTalukaId")]
        public IActionResult GetVillageListByTalukaId(DropdownModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var param = new List<NpgsqlParameter>();

                param.Add(baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 22));
                param.Add(baseRepository.PrepareCommand("@p_taluka", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.taluka));

                var resultList = ResultList.SelectResult("CBO.FnGetAllDropdownList", param);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    return Ok(UtilityHelper.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
        //[HttpGet, Route("GetCodefromAuditCenter")]
        //public IActionResult GetCodefromAuditCenter(int auditcenterid)
        //{
        //    string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
        //    try
        //    {
        //        var param = new List<NpgsqlParameter>();

        //        param.Add(baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
        //        param.Add(baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 16));
        //        param.Add(baseRepository.PrepareCommand("@p_activityid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, auditcenterid));
        //        var resultList = ResultList.SelectResult("masterms.fngetalldropdownlist", param);
        //        if (resultList.IsSuccess && resultList.Data != null)
        //        {
        //            return Ok(UtilityHelper.SerializeObject(resultList));
        //        }
        //        return BadRequest(JsonConvert.SerializeObject(resultList));
        //    }
        //    catch (Exception ex)
        //    {
        //        _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, null);
        //        return BadRequest(new { message = ex.Message, isException = true });
        //    }
        //}
    }
}