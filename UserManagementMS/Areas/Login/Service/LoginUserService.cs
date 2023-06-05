using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Npgsql;
using SmartMaharashtra.Business.Common;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using UserManagementMS.Areas.Login.Interface;
using UserManagementMS.Areas.Login.Model;
using UserManagementMS.Areas.Shared;
using UserManagementMS.Areas.Shared.Models;

namespace UserManagementMS.Areas.Login.Service
{
    public class LoginUserService : ILoginUserService
    {
        string page = "LoginUserService";
        ICustomLogger _customLogger;
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;

        public LoginUserService(ICustomLogger customLogger, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList, IOptions<SMSSettings> smsSettings, IOptions<EmailSettings> emailsettings)
        {
            _customLogger = customLogger;
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
            Constant.EmailSettings = emailsettings.Value;
            Constant.smsSettings = smsSettings.Value;
        }

        public List<LoginActiveUserModel> LoginActiveUser()
        {
            //var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var funobj = new CommonFunctions();
            var param = new List<NpgsqlParameter>();
            //var resultList = "";
            var resultList = new Result<DataTable>();
            DataTable dt = new DataTable();
            List<LoginActiveUserModel> UserList = new List<LoginActiveUserModel>();
            //var requestUrl = "";
            try
            {
                var authToken = funobj.GenerateProductAdminToken();

                var requestUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl + "api/Identity/GetActiveLoginUserData";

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
                            var data = JsonConvert.DeserializeObject<string>(apiResponse);
                            UserList = JsonConvert.DeserializeObject<List<LoginActiveUserModel>>(data);

                            //return data;

                            //string v_AssignUsers = "";
                            //var properties = new List<string>();
                            //for (int i = 0; i < menus.Count; i++)
                            //{
                            //    properties.Add(menus[i].id);
                            //}
                            //v_AssignUsers = string.Join(",", properties);

                            //param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                            //param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                            //param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                            //param.Add(_baseRepository.PrepareCommand("@p_grievanceid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.GrievanceID));
                            //param.Add(_baseRepository.PrepareCommand("@p_statusid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.StatusId));
                            //param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));
                            //if (obj.DistrictId != 0)
                            //    param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.DistrictId));

                            //if (!string.IsNullOrEmpty(obj.ExpertUserId))
                            //    param.Add(_baseRepository.PrepareCommand("@p_expertuserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ExpertUserId));

                            //if (!string.IsNullOrEmpty(obj.Attachment))
                            //    param.Add(_baseRepository.PrepareCommand("@p_attachments", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Attachment));

                            //param.Add(_baseRepository.PrepareCommand("@p_assignusers", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, v_AssignUsers));

                            //resultList = _resultListDI.InsertUpdateResult("Grievance.FnUpdateGrievanceStatus", param);


                        }
                    }
                }
                return UserList;
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "");
                //resultList.Message = ex.Message;
                return null;
            }
            return UserList;
        }
        public bool forgotpassword(string emailid)
        {
            bool result = false;

            //var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var funobj = new CommonFunctions();
            var param = new List<NpgsqlParameter>();
            //var resultList = "";
            var resultList = new Result<DataTable>();
            DataTable dt = new DataTable();
            List<LoginActiveUserModel> UserList = new List<LoginActiveUserModel>();
            //var requestUrl = "";
            try
            {
                var authToken = funobj.GenerateProductAdminToken();

                var requestUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl + "api/Identity/ResetPassword?email=" + emailid;

                var httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUrl);

                httpWebRequest.Headers.Add("Authorization", "Bearer " + authToken);
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";

                using (HttpWebResponse httpResponse = (HttpWebResponse)httpWebRequest.GetResponse())
                {
                    if (httpResponse.StatusCode == HttpStatusCode.OK)
                    {
                        using (var reader = new StreamReader(httpResponse.GetResponseStream()))
                        {
                            var apiResponse = reader.ReadToEnd();
                            var data = JsonConvert.DeserializeObject<string>(apiResponse);

                            result = true;
                        }
                    }
                }
                return result;
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "");
                //resultList.Message = ex.Message;
                return false;
            }

            return false;
        }


        public Result<DataTable> CreateotpDetails(otpModel obj)
        {
            var resultList = new Result<DataTable>();
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            int emailresponse;
            bool isSent = false;
            var EmailSubject = "Send OTP for Forgot Password";
            var EmailContent = "";
            var funobj = new CommonFunctions();
            try
            {
                var authToken = funobj.GenerateProductAdminToken();

                var requestUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl + "api/Identity/getUsetId?email=" + obj.email;

                var httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUrl);

                httpWebRequest.Headers.Add("Authorization", "Bearer " + authToken);
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";

                using (HttpWebResponse httpResponse = (HttpWebResponse)httpWebRequest.GetResponse())
                {
                    if (httpResponse.StatusCode == HttpStatusCode.OK)
                    {
                        using (var reader = new StreamReader(httpResponse.GetResponseStream()))
                        {
                            var apiResponse = reader.ReadToEnd();
                            var data = JsonConvert.DeserializeObject<string>(apiResponse);
                            if (!String.IsNullOrEmpty(data))
                            {
                                obj.userid = data;
                            }
                            else
                            {

                                resultList.Message = "User not found";
                                resultList.IsSuccess = false;
                                return resultList;
                            }

                        }
                    }
                }

            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "");
                //resultList.Message = ex.Message;
                resultList.Message = ex.Message;
                resultList.IsSuccess = false;
                return resultList;
            }


            var jString = JsonConvert.SerializeObject(obj);
            var param = new List<NpgsqlParameter>();

            ///Generate 6 Digit OTP for send on email.
            Random r = new Random();
            int randNum = r.Next(1000000);
            string sixDigitNumber = randNum.ToString("D6");

            obj.otpcode = Convert.ToInt32(sixDigitNumber);
            obj.isvarified = false;

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param.Add(_baseRepository.PrepareCommand("@p_emailid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.email));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
                param.Add(_baseRepository.PrepareCommand("@p_otpcode", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.otpcode));
                param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(DateTime.Now)));

                resultList = _resultListDI.InsertUpdateResult("usermanagement.otpmastercrud", param);


            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }

            try
            {
                EmailContent = EmailContent + "The one time password (" + obj.otpcode + ") to reset your password, This OTP will be expired in 2 minutes.";
                EmailContent = EmailContent + "<p>Thanks & Regards,</p>";
                EmailContent = EmailContent + "<p>Administrator.</p>";
                var getresponse = Constant.EmailSettings.SendEmail(obj.email, "", "", EmailContent, EmailSubject);
                if (getresponse == 1)
                {
                    isSent = true;
                }
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), "SendEmailNotification", "");
                resultList.Message = ex.Message;
                resultList.IsSuccess = false;
                return resultList;
            }

            return resultList;
        }

        public Result<DataTable> VerifiedotpDetails(otpModel obj)
        {
            var resultList = new Result<DataTable>();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var funobj = new CommonFunctions();
            var authToken = funobj.GenerateProductAdminToken();
            try
            {


                var requestUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl + "api/Identity/getUsetId?email=" + obj.email;

                var httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUrl);

                httpWebRequest.Headers.Add("Authorization", "Bearer " + authToken);
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";

                using (HttpWebResponse httpResponse = (HttpWebResponse)httpWebRequest.GetResponse())
                {
                    if (httpResponse.StatusCode == HttpStatusCode.OK)
                    {
                        using (var reader = new StreamReader(httpResponse.GetResponseStream()))
                        {
                            var apiResponse = reader.ReadToEnd();
                            var data = JsonConvert.DeserializeObject<string>(apiResponse);
                            if (!String.IsNullOrEmpty(data))
                            {
                                obj.userid = data;
                            }
                            else
                            {

                                resultList.Message = "User not found";
                                resultList.IsSuccess = false;
                                return resultList;
                            }

                        }
                    }
                }

            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "");
                //resultList.Message = ex.Message;
                resultList.Message = ex.Message;
                resultList.IsSuccess = false;
                return resultList;
            }



            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
                param.Add(_baseRepository.PrepareCommand("@p_emailid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.email));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
                param.Add(_baseRepository.PrepareCommand("@p_otpcode", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.otpcode));
                param.Add(_baseRepository.PrepareCommand("@p_isvarified", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isvarified));
                param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(DateTime.Now)));///For check current date time
                param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(DateTime.Now)));

                resultList = _resultListDI.InsertUpdateResult("usermanagement.otpmastercrud", param);



            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<DataTable> ResetUserPassword(otpModel obj)
        {
            var resultList = new Result<DataTable>();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var funobj = new CommonFunctions();
            var authToken = funobj.GenerateProductAdminToken();
            try
            {


                var requestUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl + "api/Identity/getUsetId?email=" + obj.email;

                var httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUrl);

                httpWebRequest.Headers.Add("Authorization", "Bearer " + authToken);
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";

                using (HttpWebResponse httpResponse = (HttpWebResponse)httpWebRequest.GetResponse())
                {
                    if (httpResponse.StatusCode == HttpStatusCode.OK)
                    {
                        using (var reader = new StreamReader(httpResponse.GetResponseStream()))
                        {
                            var apiResponse = reader.ReadToEnd();
                            var data = JsonConvert.DeserializeObject<string>(apiResponse);
                            if (!String.IsNullOrEmpty(data))
                            {
                                obj.userid = data;
                            }
                            else
                            {

                                resultList.Message = "User not found";
                                resultList.IsSuccess = false;
                                return resultList;
                            }

                        }
                    }
                }

            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "");
                //resultList.Message = ex.Message;
                resultList.Message = ex.Message;
                resultList.IsSuccess = false;
                return resultList;
            }

            try
            {

                var requestUrl1 = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl + "api/Identity/ResetUserPassword";

                var httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUrl1);

                httpWebRequest.Headers.Add("Authorization", "Bearer " + authToken);
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string data = JsonConvert.SerializeObject(new
                    {
                        obj.userid,
                        //LogData.UserName,
                        obj.newpassword,
                        obj.confirmpassword,
                        obj.email,
                    });
                    object dataObj = JsonConvert.DeserializeObject(data);

                    streamWriter.Write(dataObj);
                    streamWriter.Flush();
                    streamWriter.Close();
                }

                int finnalresult;
                using (HttpWebResponse httpResponse = (HttpWebResponse)httpWebRequest.GetResponse())
                {
                    if (httpResponse.StatusCode == HttpStatusCode.OK)
                    {
                        using (var reader = new StreamReader(httpResponse.GetResponseStream()))
                        {
                            var apiResponse = reader.ReadToEnd();
                            var data = JsonConvert.DeserializeObject<int>(apiResponse);
                            if (data > 0)
                            {
                                finnalresult = data;

                                DataTable dt = new DataTable();
                                dt.Columns.Add(new DataColumn("flag", typeof(Int32)));
                                DataRow row = dt.NewRow();
                                dt.Rows.Add(row);
                                row["flag"] = data;
                                resultList.Data = dt;
                                resultList.Message = "Reset Password Successfully";
                                resultList.IsSuccess = true;
                                return resultList;
                            }
                            else
                            {

                                resultList.Message = "User not found";
                                resultList.IsSuccess = false;
                                return resultList;
                            }

                        }
                    }
                }


            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }


    }
}
