using MasterMS.Areas.Shared.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Npgsql;
using SmartMaharashtra.Business.Common;
using SmartMaharashtra.Business.Helpers;
using SmartMaharashtra.Business.Interfaces.Repository;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Models;
using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Database.Domain;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
//using System.Web.Http;
using UserManagementMS.Areas.AuditTrail.Model;
using UserManagementMS.Areas.ClientConfiguration.Interface;
using UserManagementMS.Areas.Login.Interface;
using UserManagementMS.Areas.Login.Model;
//using UserManagementMS.Areas.Login.Model;
using UserManagementMS.Areas.Login.Models;
using UserManagementMS.Areas.Master.Models;
using System.Net;

namespace UserManagementMS.Areas.Login.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MobileLoginController : ControllerBase
    {
        //public IActionResult Index()
        //{
        //    return View();
        //}
        ICustomLogger _customLogger;
        private IClientConfigurationService _ClientConfigurationService;
        string page = "Login";
        private readonly IBaseRepository baseRepository = new BaseRepository();
        public readonly IHttpClientFactory _httpClientFactory;
        public HttpClient _httpClient;
        string IPAddress = string.Empty;
        private readonly ILoginUserService _ILoginUserService;

        public MobileLoginController(ICustomLogger customLogger, IClientConfigurationService ClientConfigurationService, IHttpClientFactory factory, ILoginUserService loginUserService)
        {
            _customLogger = customLogger;
            _ClientConfigurationService = ClientConfigurationService;
            _httpClientFactory = factory;
            _ILoginUserService = loginUserService;
        }
        //public class TransactionStatusforalldata
        //{
        //    public bool ReturnStatus { get; set; }
        //    public string ReturnMessage { get; set; }
        //}
        //[HttpPost, Route("Login")]
        //[HttpPost]
        //public HttpResponseMessage LoginWithIDAM([FromBody] LoginModel user)
        //{
        //    user.email = user.UserName;
        //    var jString = JsonConvert.SerializeObject(user);
        //    //var password = DecryptString("5euTqV22N4AfFKZ+5JEnAh6sT34U8KtBqf1E0bmFxuE=");
        //    var password = DecryptString(user.Password);
        //    user.Password = "Smartmaharashtra_admin";

        //    string operation = null;
        //    //IActionResult response;
        //    //IActionResult response;
        //    operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
        //    //response = Unauthorized();
        //    LoginResponse response = new LoginResponse();
        //    try
        //    {
        //        if (user != null)
        //        {
        //            Console.WriteLine("---Inside LoginWithIDAM");
        //            var userRealmDataJson = _ClientConfigurationService.FetchRealmFromUsername(user.UserName);
        //            if (userRealmDataJson.IsSuccess)
        //            {

        //                //if (user.isLocalStorageData)
        //                //{
        //                //    user.Password = AesCryptographyHelper.Decrypt(user.Password).Split('_')[0];
        //                //}

        //                var userRealmData = JsonConvert.DeserializeObject<KeyCloakLoginModel>(userRealmDataJson.Data);
        //                var loginResponse = _ClientConfigurationService.GenerateKeyCloakWebToken(user.UserName, user.Password, userRealmData.realm_name);

        //                if (loginResponse != null)
        //                {
        //                    if (loginResponse.Result.Message == Convert.ToString(HttpStatusCode.OK))
        //                    {

        //                        string datetimenow = Convert.ToString(DateTime.Now.Ticks.ToString());
        //                        string rsdx = AesCryptographyHelper.Encrypt(user.Password + "_" + datetimenow);

        //                        //Get IDAM values from access token
        //                        var tokenParams = ParseToken(loginResponse.Result.Data.accessToken);

        //                        var masterMenuResultstring = new Result<string>();

        //                        masterMenuResultstring = GetIDAMRoleAssignment(tokenParams.sub, "Smart_Maharashtra", loginResponse.Result.Data.accessToken, false);
        //                        //Get Role for ELK role wise logs : START
        //                        string masterRole = "";
        //                        string roleName = "";
        //                        var response0 = _ClientConfigurationService.GetUserData(loginResponse.Result.Data.accessToken, tokenParams.realm_name, tokenParams.preferred_username).Result;
        //                        UserModelLinq userLinq = JsonConvert.DeserializeObject<UserModelLinq>(response0.Data);
        //                        if (response0.IsSuccess && response0.Data != null)
        //                        {

        //                            if (userLinq.clientRoles != null && userLinq.clientRoles != "")
        //                                masterRole = userLinq.Roleid;
        //                            userLinq.clientRoles0 = JsonConvert.DeserializeObject<ClientRoles>(userLinq.clientRoles);
        //                            if (userLinq.clientRoles0 != null && userLinq.clientRoles0.Smart_Maharashtra != null)
        //                            {
        //                                foreach (var role in userLinq.clientRoles0.Smart_Maharashtra)
        //                                    roleName += (roleName == "" ? role : string.Format(", {0}", role));
        //                            }
        //                        }
        //                        //Get Role for ELK role wise logs : END


        //                        response = (new LoginResponse()
        //                        {
        //                            token = loginResponse.Result.Data.accessToken,
        //                            refreshToken = loginResponse.Result.Data.refreshToken,
        //                            idamUserId = tokenParams.sub,
        //                            id = userLinq.id,
        //                            firstname=userLinq.firstname,
        //                            lastname=userLinq.lastname,
        //                            realmName = tokenParams.realm_name,
        //                            userName = user.UserName,
        //                            userMenu = masterMenuResultstring?.Data ?? "[]",
        //                            systemId = tokenParams.client_id,
        //                            clientId = 13,
        //                            standardDateFormat = "dd/MM/yyyy HH:mm:ss",
        //                            loginusername = userLinq.userName,
        //                            rsdx=rsdx,
        //                            masterrole = masterRole,
        //                            rolename = roleName,
        //                            //logindatetime = logindatetime,
        //                            IPAddress = GetIPAddress()
        //                        });
        //                    }
        //                    else if (loginResponse.Result.Message == Convert.ToString(HttpStatusCode.Unauthorized))
        //                    {
        //                        //response = Ok(new { message = "Invalid Credentials" });
        //                        response.ReturnStatus = false;
        //                        response.ReturnMessage = "Invalid Credentials";
        //                    }
        //                    else if (loginResponse.Result.Message == Convert.ToString(HttpStatusCode.Locked))
        //                    {
        //                        //response = Ok(new { message = "User Locked" });
        //                        response.ReturnStatus = false;
        //                        response.ReturnMessage = "User Locked";
        //                    }
        //                    else if (loginResponse.Result.Message == Convert.ToString(HttpStatusCode.InternalServerError))
        //                    {
        //                        //response = Ok(new { message = "Server Error" });
        //                        response.ReturnStatus = false;
        //                        response.ReturnMessage = "Server Error";
        //                    }
        //                }
        //                else
        //                {
        //                    //response = Ok(new { message = "Error" });
        //                    response.ReturnStatus = false;
        //                    response.ReturnMessage = "Error";
        //                }
        //            }
        //            else if (userRealmDataJson.Message == HttpStatusCode.NotFound.ToString())
        //            {
        //                //response = Ok(new { message = "Invalid Credentials" });
        //                response.ReturnStatus = false;
        //                response.ReturnMessage = "Invalid Credentials";
        //            }
        //            else
        //            {
        //                //response = BadRequest(new { message = "Error" });
        //                response.ReturnStatus = false;
        //                response.ReturnMessage = "Error";
        //                _customLogger.Errorlog(page, "", "", operation, userRealmDataJson.ToString());
        //            }
        //        }
        //        //return response;
        //        return Request.CreateResponse<LoginResponse>(HttpStatusCode.OK, response);
        //    }
        //    catch (Exception ex)
        //    {
        //        //ErrorLog.InsertErrorLog(1233, "", ex);                
        //        _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
        //        //return BadRequest();
        //        return Request.CreateResponse<LoginResponse>(HttpStatusCode.BadRequest, response);
        //    }
        //}

        [HttpPost, Route("Login")]
        public IActionResult LoginWithIDAM([FromBody] LoginModel user)
        {
            user.email = user.UserName;
            var jString = JsonConvert.SerializeObject(user);
            //var password = DecryptString("5euTqV22N4AfFKZ+5JEnAh6sT34U8KtBqf1E0bmFxuE=");
            //var password = DecryptString(user.Password);
            var password = user.Password;
            user.Password = password;

            string operation = null;
            //IActionResult response;
            //IActionResult response;
            operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            //response = Unauthorized();
            //LoginResponse response = new LoginResponse();
            //LoginResponseView response = new LoginResponseView();
            var cbonumber = "";
            var cboname = "";
            TransactionStatusforalldata response = new TransactionStatusforalldata();
            try
            {
                if (user != null)
                {
                    Console.WriteLine("---Inside LoginWithIDAM");
                    var userRealmDataJson = _ClientConfigurationService.FetchRealmFromUsername(user.UserName);
                    if (userRealmDataJson.IsSuccess)
                    {

                        //if (user.isLocalStorageData)
                        //{
                        //    user.Password = AesCryptographyHelper.Decrypt(user.Password).Split('_')[0];
                        //}

                        var userRealmData = JsonConvert.DeserializeObject<KeyCloakLoginModel>(userRealmDataJson.Data);
                        var loginResponse = _ClientConfigurationService.GenerateKeyCloakWebToken(user.UserName, user.Password, userRealmData.realm_name);

                        if (loginResponse != null)
                        {
                            if (loginResponse.Result.Message == Convert.ToString(HttpStatusCode.OK))
                            {

                                string datetimenow = Convert.ToString(DateTime.Now.Ticks.ToString());
                                string rsdx = AesCryptographyHelper.Encrypt(user.Password + "_" + datetimenow);
                                string rsdxp = EncryptString(user.Password);

                                //Get IDAM values from access token
                                var tokenParams = ParseToken(loginResponse.Result.Data.accessToken);

                                var masterMenuResultstring = new Result<string>();

                                masterMenuResultstring = GetIDAMRoleAssignment(tokenParams.sub, "Smart_Maharashtra", loginResponse.Result.Data.accessToken, false);
                                //Get Role for ELK role wise logs : START
                                string masterRole = "";
                                string roleName = "";
                                var response0 = _ClientConfigurationService.GetUserData(loginResponse.Result.Data.accessToken, tokenParams.realm_name, tokenParams.preferred_username).Result;
                                UserModelLinq userLinq = JsonConvert.DeserializeObject<UserModelLinq>(response0.Data);
                                if (response0.IsSuccess && response0.Data != null)
                                {

                                    if (userLinq.clientRoles != null && userLinq.clientRoles != "")
                                        masterRole = userLinq.Roleid;
                                    userLinq.clientRoles0 = JsonConvert.DeserializeObject<ClientRoles>(userLinq.clientRoles);
                                    if (userLinq.clientRoles0 != null && userLinq.clientRoles0.Smart_Maharashtra != null)
                                    {
                                        foreach (var role in userLinq.clientRoles0.Smart_Maharashtra)
                                            roleName += (roleName == "" ? role : string.Format(", {0}", role));
                                    }
                                }
                                //Get Role for ELK role wise logs : END


                                //response.result = (new LoginResponse()
                                //{
                                //    token = loginResponse.Result.Data.accessToken,
                                //    refreshToken = loginResponse.Result.Data.refreshToken,
                                //    idamUserId = tokenParams.sub,
                                //    id = userLinq.id,
                                //    firstname = userLinq.firstname,
                                //    lastname = userLinq.lastname,
                                //    realmName = tokenParams.realm_name,
                                //    userName = user.UserName,
                                //    userMenu = masterMenuResultstring?.Data ?? "[]",
                                //    systemId = tokenParams.client_id,
                                //    clientId = 13,
                                //    standardDateFormat = "dd/MM/yyyy HH:mm:ss",
                                //    loginusername = userLinq.userName,
                                //    rsdx = rsdx,
                                //    masterrole = masterRole,
                                //    rolename = roleName,
                                //    //logindatetime = logindatetime,
                                //    IPAddress = GetIPAddress()
                                //});
                                //response.data = Ok(new
                                //{
                                //    token = loginResponse.Result.Data.accessToken,
                                //    loginResponse.Result.Data.refreshToken,
                                //    idamUserId = tokenParams.sub,
                                //    userLinq.id,
                                //    userLinq.firstname,
                                //    userLinq.lastname,
                                //    realmName = tokenParams.realm_name,
                                //    userName = user.UserName,
                                //    userMenu = masterMenuResultstring?.Data ?? "[]",
                                //    systemId = tokenParams.client_id,
                                //    clientId = 13,
                                //    standardDateFormat = "dd/MM/yyyy HH:mm:ss",
                                //    loginusername = userLinq.userName,
                                //    rsdx,
                                //    masterrole = masterRole,
                                //    rolename = roleName,
                                //    //logindatetime = logindatetime,
                                //    IPAddress = GetIPAddress()
                                //});
                                if (tokenParams.sub != null && roleName.ToLower().Contains("cbo"))
                                {
                                    var resultList = _ILoginUserService.GetcbouserRegistrationDetails(tokenParams.sub);
                                    if (resultList.IsSuccess && resultList.Data != null)
                                    {
                                        var output = JsonConvert.DeserializeObject<List<dynamic>>(resultList.Data);
                                        cbonumber = output[0].cbonumber;
                                        cboname = output[0].cboname;
                                    }
                                }
                                response.data = (new
                                {
                                    token = loginResponse.Result.Data.accessToken,
                                    loginResponse.Result.Data.refreshToken,
                                    idamUserId = tokenParams.sub,
                                    userLinq.id,
                                    userLinq.firstname,
                                    userLinq.lastname,
                                    realmName = tokenParams.realm_name,
                                    userName = user.UserName,
                                    userMenu = masterMenuResultstring?.Data ?? "[]",
                                    systemId = tokenParams.client_id,
                                    clientId = 13,
                                    standardDateFormat = "dd/MM/yyyy HH:mm:ss",
                                    loginusername = userLinq.userName,
                                    rsdx,
                                    rsdxp,
                                    masterrole = masterRole,
                                    rolename = roleName,
                                    //logindatetime = logindatetime,
                                    IPAddress = GetIPAddress(),
                                    cbonumber = cbonumber,
                                    cboname = cboname,
                                    userLinq.mobileNo,
                                    userLinq.email
                                });
                            }
                            else if (loginResponse.Result.Message == Convert.ToString(HttpStatusCode.Unauthorized))
                            {
                                //response = Ok(new { message = "Invalid Credentials" });
                                response.ReturnStatus = false;
                                response.ReturnMessage = "Invalid username and password";
                                response.ResponseCode = (int)HttpStatusCode.Unauthorized;
                                return Unauthorized(response);
                            }
                            else if (loginResponse.Result.Message == Convert.ToString(HttpStatusCode.Locked))
                            {
                                //response = Ok(new { message = "User Locked" });
                                response.ReturnStatus = false;
                                response.ReturnMessage = "User Locked";
                                response.ResponseCode = (int)HttpStatusCode.Locked;
                                return BadRequest(response);
                            }
                            else if (loginResponse.Result.Message == Convert.ToString(HttpStatusCode.InternalServerError))
                            {
                                //response = Ok(new { message = "Server Error" });
                                response.ReturnStatus = false;
                                response.ReturnMessage = "Server Error";
                                response.ResponseCode = (int)HttpStatusCode.InternalServerError;
                                return BadRequest(response);
                            }
                        }
                        else
                        {
                            //response = Ok(new { message = "Error" });
                            response.ReturnStatus = false;
                            response.ReturnMessage = "Error";
                            response.ResponseCode = (int)HttpStatusCode.InternalServerError;
                            return BadRequest(response);
                        }
                    }
                    else if (userRealmDataJson.Message == HttpStatusCode.NotFound.ToString())
                    {
                        //response = Ok(new { message = "Invalid Credentials" });
                        response.ReturnStatus = false;
                        response.ReturnMessage = "Invalid username and password";
                        response.ResponseCode = (int)HttpStatusCode.Unauthorized;
                        return Unauthorized(response);
                    }
                    else
                    {
                        //response = BadRequest(new { message = "Error" });
                        response.ReturnStatus = false;
                        response.ReturnMessage = "Error";
                        response.ResponseCode = (int)HttpStatusCode.InternalServerError;
                        _customLogger.Errorlog(page, "", "", operation, userRealmDataJson.ToString());
                        return BadRequest(response);
                    }
                }
                //return response;
                //return Request.CreateResponse<LoginResponse>(HttpStatusCode.OK, response);
                response.ReturnStatus = true;
                response.ReturnMessage = "Success";
                response.ResponseCode = (int)HttpStatusCode.OK;
                //return CreatedAtRoute("data", new { id = newEmployeeId }, user);
                return Ok(response);
            }
            catch (Exception ex)
            {
                //ErrorLog.InsertErrorLog(1233, "", ex);                
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                //return BadRequest();
                response.ReturnStatus = false;
                response.ReturnMessage = "Error";
                response.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(response);
            }
        }
        private string DecryptString(string cipherText)
        {
            string operation = null;
            operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var jString = JsonConvert.SerializeObject(cipherText);
            try
            {
                Aes aes = GetEncryptionAlgorithm();
                byte[] buffer = Convert.FromBase64String(cipherText);
                MemoryStream memoryStream = new MemoryStream(buffer);
                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
                CryptoStream cryptoStream = new CryptoStream(memoryStream, decryptor, CryptoStreamMode.Read);
                StreamReader streamReader = new StreamReader(cryptoStream);
                return streamReader.ReadToEnd();
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return "Exception";
            }
        }
        private string GetIPAddress()
        {
            IPHostEntry Host = default(IPHostEntry);
            string Hostname = null;
            Hostname = System.Environment.MachineName;
            Host = Dns.GetHostEntry(Hostname);
            foreach (IPAddress IP in Host.AddressList)
            {
                if (IP.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                {
                    IPAddress = Convert.ToString(IP);
                }
            }
            return IPAddress;
        }
        private Aes GetEncryptionAlgorithm()
        {
            var key = "1203199320052021";
            var IV = "1203199320052021";
            Aes aes = Aes.Create();
            var secret_key = Encoding.UTF8.GetBytes(key);
            var initialization_vector = Encoding.UTF8.GetBytes(IV);
            aes.Key = secret_key;
            aes.IV = initialization_vector;
            return aes;
        }
        public static TokenParameters ParseToken(string accessToken)
        {
            try
            {
                JwtSecurityTokenHandler handler = new JwtSecurityTokenHandler();
                var tokenData = handler.ReadToken(accessToken) as JwtSecurityToken;

                string tokenJson = tokenData.ToString();
                tokenJson = tokenJson.Substring(80);
                TokenParameters parameters = JsonConvert.DeserializeObject<TokenParameters>(tokenJson);
                parameters.realm_name = tokenData.Issuer.Substring(tokenData.Issuer.LastIndexOf('/') + 1);
                parameters.client_id = parameters.azp;

                return parameters;
            }
            catch (Exception ex)
            {
                // To Do: Log error in Logging module
                return null;
            }
            //}
        }
        private Result<string> GetIDAMRoleAssignment(string userID, string clientId, string accessToken, bool isClientAdmin)
        {
            var menuresultList = new Result<string>();
            var requestUrl = "";
            if (isClientAdmin)
            {
                requestUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl + "api/RoleMenu/FetchClientMenus?ClientID=" + clientId;
            }
            else
            {
                requestUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl + "api/RoleMenu/FetchRoleMenuMappingsofClientUser?ClientID=" + clientId + "&UserID=" + userID;
            }
            var httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUrl);

            httpWebRequest.Headers.Add("Authorization", "Bearer " + accessToken);
            httpWebRequest.ContentType = "application/json";
            httpWebRequest.Method = "GET";

            try
            {
                using (HttpWebResponse httpResponse = (HttpWebResponse)httpWebRequest.GetResponse())
                {
                    if (httpResponse.StatusCode == HttpStatusCode.OK)
                    {
                        using (var reader = new StreamReader(httpResponse.GetResponseStream()))
                        {
                            var apiResponse = reader.ReadToEnd();

                            var menus = Conversion.ConvertJSonToObject<List<UserMenuModelIDAM>>(apiResponse).ToList();


                            var menuListUI = menus.AsEnumerable()
                            .Select(x => new UserMenuModelUI
                            {
                                title = x.menuName,
                                routerlink = x.menuUrl,
                                menuID = x.menuID,
                                parentMenuID = x.parentMenuID,
                                permissions = isClientAdmin ? 15 : x.permissions, // 15 for all permissions i.e. Add, Edit, Delete
                                isParentMenu = x.isParentMenu,
                                displaySeqNo = x.displaySeqNo,
                                menumappingid = x.menumappingid,
                                icon = x.imgUrl
                            }).ToList();


                            //var parentMenus = menuListUI.Where(x => x.isParentMenu == true && x.parentMenuID == null);
                            var parentMenus = menuListUI.Where(x => x.isParentMenu == true && x.parentMenuID == null).GroupBy(x => x.menuID).Select(g => g.First()).ToList();

                            foreach (var root in parentMenus)
                                BuildTreeIDAM(root, menuListUI);

                            menuresultList.Data = JsonConvert.SerializeObject(parentMenus.OrderBy(x => x.displaySeqNo), Formatting.Indented);

                            return menuresultList;
                        }
                    }
                }
            }
            catch (WebException webEx)
            {
                return null;
            }
            return null;
        }
        //Build Tree for Menu Structure
        public static IEnumerable<UserMenuModelUI> BuildTreeIDAM(UserMenuModelUI current, List<UserMenuModelUI> allItems)
        {
            //var childs = allItems.Where(c => c.parentMenuID == current.menuID).OrderBy(x => x.displaySeqNo).ToArray();
            var childs = allItems.Where(c => c.parentMenuID == current.menuID).GroupBy(x => x.menuID).Select(g => g.First()).OrderBy(x => x.displaySeqNo).ToArray();
            foreach (var child in childs)
            {
                child.children = BuildTreeIDAM(child, allItems);
            }
            current.children = childs;
            return childs;
        }

        [HttpPost, Route("forgotpasswordotp")]
        public IActionResult CreateotpDetails(string emailid, string mobileno, bool iscbouser)
        {
            TransactionStatusforalldata result = new TransactionStatusforalldata();
            var jString = JsonConvert.SerializeObject(emailid);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                if (!iscbouser)
                {
                    var resultList = _ILoginUserService.CreateotpDetails(new otpModel { email = emailid });

                    if (resultList.IsSuccess && resultList.Data != null)
                    {
                        if (resultList.Data.Rows[0][0].ToString() == "1")
                        {
                            resultList.Message = "OTP Send successfully";
                            result.data = resultList.Data;
                            result.ReturnMessage = resultList.Message;
                            result.ReturnStatus = resultList.IsSuccess;
                            result.ResponseCode = Convert.ToInt32(HttpStatusCode.OK);
                            return Ok(result);
                        }
                        else if (resultList.Data.Rows[0][0].ToString() == "2")
                        {
                            resultList.Message = "OTP already sent.";
                            resultList.IsSuccess = false;
                            result.data = null;
                            result.ReturnMessage = resultList.Message;
                            result.ReturnStatus = resultList.IsSuccess;
                            result.ResponseCode = Convert.ToInt32(HttpStatusCode.Created);
                            return Ok(result);
                        }
                        else if (resultList.Data.Rows[0][0].ToString() == "3")
                        {
                            resultList.Message = "Error while Send OTP.";
                            result.data = null;
                            result.ReturnMessage = resultList.Message;
                            result.ReturnStatus = resultList.IsSuccess;
                            result.ResponseCode = Convert.ToInt32(HttpStatusCode.BadRequest);
                            return Ok(result);
                        }
                        else
                        {
                            resultList.Message = "Error while Send OTP.";
                            result.data = null;
                            result.ReturnMessage = resultList.Message;
                            result.ReturnStatus = resultList.IsSuccess;
                            result.ResponseCode = Convert.ToInt32(HttpStatusCode.BadRequest);
                            return Ok(result);
                        }
                    }
                    resultList.Message = "User not found.";
                    result.data = resultList.Data;
                    result.ReturnMessage = resultList.Message;
                    result.ReturnStatus = false;
                    result.ResponseCode = Convert.ToInt32(HttpStatusCode.NotFound);
                    return Ok(result);
                }
                else
                {
                    var resultList = _ILoginUserService.CreatecbouserotpDetails(new otpModel { mobileno = mobileno });

                    if (resultList.IsSuccess && resultList.Data != null)
                    {
                        var output = resultList.Data.Rows[0][1];
                        if (resultList.Data.Rows[0][0].ToString() == "1")
                        {
                            resultList.Message = "OTP Send successfully";
                            resultList.IsSuccess = true;

                            result.data = (new { output });
                            result.ReturnMessage = resultList.Message;
                            result.ReturnStatus = resultList.IsSuccess;
                            result.ResponseCode = 200;
                            return Ok(result);
                        }
                        else if (resultList.Data.Rows[0][0].ToString() == "2")
                        {
                            resultList.Message = "OTP already sent.";
                            resultList.IsSuccess = false;

                            result.data = null;
                            result.ReturnMessage = resultList.Message;
                            result.ReturnStatus = resultList.IsSuccess;
                            result.ResponseCode = Convert.ToInt32(HttpStatusCode.Created);
                            return Ok(result);
                        }
                        else if (resultList.Data.Rows[0][0].ToString() == "3")
                        {
                            resultList.Message = "Error while Send OTP.";
                            resultList.IsSuccess = false;

                            result.data = null;
                            result.ReturnMessage = resultList.Message;
                            result.ReturnStatus = resultList.IsSuccess;
                            result.ResponseCode = Convert.ToInt32(HttpStatusCode.BadRequest);
                            return Ok(result);
                        }
                        else
                        {
                            resultList.Message = "Error while Send OTP.";
                            resultList.IsSuccess = false;

                            result.data = null;
                            result.ReturnMessage = resultList.Message;
                            result.ReturnStatus = resultList.IsSuccess;
                            result.ResponseCode = Convert.ToInt32(HttpStatusCode.BadRequest);
                            return Ok(result);
                        }
                    }
                    resultList.Message = "User not found.";

                    result.data = null;
                    result.ReturnMessage = resultList.Message;
                    result.ReturnStatus = resultList.IsSuccess;
                    result.ResponseCode = Convert.ToInt32(HttpStatusCode.BadRequest);
                    return Ok(result);
                }

            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "");
                //return BadRequest(new { message = ex.Message, isException = true });
                result.data = null;
                result.ReturnMessage = ex.Message;
                result.ReturnStatus = false;
                result.ResponseCode = Convert.ToInt32(HttpStatusCode.InternalServerError);
                return Ok(result);
            }
        }


        [HttpPost, Route("VerifiedotpDetails")]
        public IActionResult VerifiedotpDetails(otpModel obj)
        {
            TransactionStatusforalldata result = new TransactionStatusforalldata();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {

                var resultList = _ILoginUserService.VerifiedotpDetails(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "OTP Verified successfully";

                        result.data = null;
                        result.ReturnMessage = resultList.Message;
                        result.ReturnStatus = resultList.IsSuccess;
                        result.ResponseCode = Convert.ToInt32(HttpStatusCode.OK);
                        return Ok(result);
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Invalid OTP.";
                        resultList.IsSuccess = false;
                        result.data = null;
                        result.ReturnMessage = resultList.Message;
                        result.ReturnStatus = resultList.IsSuccess;
                        result.ResponseCode = Convert.ToInt32(HttpStatusCode.Created);
                        return Ok(result);
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while OTP Verified.";
                        result.data = null;
                        result.ReturnMessage = resultList.Message;
                        result.ReturnStatus = resultList.IsSuccess;
                        result.ResponseCode = Convert.ToInt32(HttpStatusCode.BadRequest);
                        return Ok(result);
                    }
                    else
                    {
                        resultList.Message = "Error while OTP Verified.";
                        result.data = null;
                        result.ReturnMessage = resultList.Message;
                        result.ReturnStatus = resultList.IsSuccess;
                        result.ResponseCode = Convert.ToInt32(HttpStatusCode.BadRequest);
                        return Ok(result);
                    }
                }
                resultList.Message = "User not found.";
                result.data = null;
                result.ReturnMessage = resultList.Message;
                result.ReturnStatus = resultList.IsSuccess;
                result.ResponseCode = Convert.ToInt32(HttpStatusCode.BadRequest);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "");
                //return BadRequest(new { message = ex.Message, isException = true });
                result.data = null;
                result.ReturnMessage = ex.Message;
                result.ReturnStatus = false;
                result.ResponseCode = Convert.ToInt32(HttpStatusCode.InternalServerError);
                return Ok(result);
            }
        }

        [HttpPost, Route("ResetUserPassword")]
        public IActionResult ResetUserPassword(otpModel obj)
        {
            TransactionStatusforalldata result = new TransactionStatusforalldata();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {

                var resultList = _ILoginUserService.ResetUserPassword(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        resultList.Message = "Password Reset successfully";

                        result.data = null;
                        result.ReturnMessage = resultList.Message;
                        result.ReturnStatus = resultList.IsSuccess;
                        result.ResponseCode = Convert.ToInt32(HttpStatusCode.OK);
                        return Ok(result);
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Invalid OTP.";
                        resultList.IsSuccess = false;

                        result.data = null;
                        result.ReturnMessage = resultList.Message;
                        result.ReturnStatus = resultList.IsSuccess;
                        result.ResponseCode = Convert.ToInt32(HttpStatusCode.Created);
                        return Ok(result);
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while Reset Password.";
                        result.data = null;
                        result.ReturnMessage = resultList.Message;
                        result.ReturnStatus = resultList.IsSuccess;
                        result.ResponseCode = Convert.ToInt32(HttpStatusCode.BadRequest);
                    }
                    else
                    {
                        resultList.Message = "Error while Reset Password.";
                        result.data = null;
                        result.ReturnMessage = resultList.Message;
                        result.ReturnStatus = resultList.IsSuccess;
                        result.ResponseCode = Convert.ToInt32(HttpStatusCode.BadRequest);
                    }
                }
                resultList.Message = "User not found.";
                result.data = null;
                result.ReturnMessage = resultList.Message;
                result.ReturnStatus = resultList.IsSuccess;
                result.ResponseCode = Convert.ToInt32(HttpStatusCode.BadRequest);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "");
                //return BadRequest(new { message = ex.Message, isException = true });
                result.data = null;
                result.ReturnMessage = ex.Message;
                result.ReturnStatus = false;
                result.ResponseCode = Convert.ToInt32(HttpStatusCode.InternalServerError);
                return Ok(result);
            }
        }
        [HttpPost, Route("Logout")]
        public IActionResult LogoutWithIDAM([FromBody] KeyCloakLogoutModel logoutModel)
        {

            var jString = JsonConvert.SerializeObject(logoutModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            TransactionStatusforalldata response = new TransactionStatusforalldata();
            try
            {
                //string authToken = Request.Headers["authToken"];
                string authToken = logoutModel.access_token;
                var tokenParams = ParseToken(authToken);

                //var logout_response = InsertLoginTransAction(logoutModel.userid, 0, logoutModel.clientid, logoutModel.login_srno, null, GetIP(), null, null);

                KeyCloakLoginModel keyCloakLogin = new KeyCloakLoginModel();
                var clientSecret = keyCloakLogin.GetClientSecret(tokenParams.realm_name, tokenParams.client_id);
                if (clientSecret != "")
                {
                    logoutModel.realm_id = tokenParams.realm_name;
                    logoutModel.client_id = tokenParams.client_id;
                    logoutModel.client_secret = clientSecret;
                }

                // Calling Identity Management API for revoke token . 

                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    var httpContent = new StringContent(JsonConvert.SerializeObject(logoutModel), Encoding.UTF8, "application/json");
                    HttpResponseMessage logoutresponse = client.PostAsync(Constant.IDAMConfigurationConfig.IDAMWebAPIUrl + "api/token/Revoke", httpContent).Result;

                    if (logoutresponse.StatusCode == HttpStatusCode.NoContent)
                    {
                        //return Ok(new { message = "Logged Out" });
                        response.ReturnStatus = true;
                        response.ReturnMessage = "Success";
                        response.ResponseCode = (int)HttpStatusCode.OK;
                        //return CreatedAtRoute("data", new { id = newEmployeeId }, user);
                        return Ok(response);
                    }

                    else
                    {
                        //return BadRequest(new { message = "Error" });
                        response.ReturnStatus = false;
                        response.ReturnMessage = "Error";
                        response.ResponseCode = (int)HttpStatusCode.InternalServerError;
                        return BadRequest(response);
                    }
                }
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                //return BadRequest(new { message = "Error" });
                response.ReturnStatus = false;
                response.ReturnMessage = "Error";
                response.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(response);
            }
            //return BadRequest(new { message = "" });
        }

        private string EncryptString(string cipherText)
        {
            string operation = null;
            operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var jString = JsonConvert.SerializeObject(cipherText);
            byte[] array;
            try
            {
                Aes aes = GetEncryptionAlgorithm();
                //byte[] buffer = Convert.FromBase64String(cipherText);
                byte[] buffer = Encoding.UTF8.GetBytes(cipherText);
                //MemoryStream memoryStream = new MemoryStream(buffer);
                ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
                //CryptoStream cryptoStream = new CryptoStream(memoryStream, decryptor, CryptoStreamMode.Read);
                //StreamReader streamReader = new StreamReader(cryptoStream);
                //return streamReader.ReadToEnd();
                using (MemoryStream memoryStream = new MemoryStream())
                {
                    using (CryptoStream cryptoStream = new CryptoStream((Stream)memoryStream, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter streamWriter = new StreamWriter((Stream)cryptoStream))
                        {
                            streamWriter.Write(cipherText);
                        }

                        array = memoryStream.ToArray();
                    }
                }
                return Convert.ToBase64String(array);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return "Exception";
            }
        }
    }
}
