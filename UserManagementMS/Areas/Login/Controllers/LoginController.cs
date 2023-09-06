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
using UserManagementMS.Areas.AuditTrail.Model;
using UserManagementMS.Areas.ClientConfiguration.Interface;
using UserManagementMS.Areas.Login.Interface;
using UserManagementMS.Areas.Login.Model;
//using UserManagementMS.Areas.Login.Model;
using UserManagementMS.Areas.Login.Models;
using UserManagementMS.Areas.Master.Models;

namespace UserManagementMS.Areas.Login.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        ICustomLogger _customLogger;
        private IClientConfigurationService _ClientConfigurationService;
        string page = "Login";
        private readonly IBaseRepository baseRepository = new BaseRepository();
        public readonly IHttpClientFactory _httpClientFactory;
        public HttpClient _httpClient;
        string IPAddress = string.Empty;
        private readonly ILoginUserService _ILoginUserService;

        public LoginController(ICustomLogger customLogger, IClientConfigurationService ClientConfigurationService, IHttpClientFactory factory, ILoginUserService loginUserService)
        {
            _customLogger = customLogger;
            _ClientConfigurationService = ClientConfigurationService;
            _httpClientFactory = factory;
            _ILoginUserService = loginUserService;
        }

        [HttpPost, Route("Login")]
        public IActionResult LoginWithIDAM([FromBody] LoginModel user)
        {
            user.email = user.UserName;
            var jString = JsonConvert.SerializeObject(user);
            //var password = DecryptString("5euTqV22N4AfFKZ+5JEnAh6sT34U8KtBqf1E0bmFxuE=");
            var password = DecryptString(user.Password);
            user.Password = password;

            string operation = null;
            IActionResult response;
            operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            response = Unauthorized();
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


                                response = Ok(new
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
                                    masterrole = masterRole,
                                    rolename = roleName,
                                    //logindatetime = logindatetime,
                                    IPAddress = GetIPAddress()
                                });
                            }
                            else if (loginResponse.Result.Message == Convert.ToString(HttpStatusCode.Unauthorized))
                            {
                                response = Ok(new { message = "Invalid Credentials" });
                            }
                            else if (loginResponse.Result.Message == Convert.ToString(HttpStatusCode.Locked))
                            {
                                response = Ok(new { message = "User Locked" });
                            }
                            else if (loginResponse.Result.Message == Convert.ToString(HttpStatusCode.InternalServerError))
                            {
                                response = Ok(new { message = "Server Error" });
                            }
                        }
                        else
                        {
                            response = Ok(new { message = "Error" });
                        }
                    }
                    else if (userRealmDataJson.Message == HttpStatusCode.NotFound.ToString())
                    {
                        response = Ok(new { message = "Invalid Credentials" });
                    }
                    else
                    {
                        response = BadRequest(new { message = "Error" });
                        _customLogger.Errorlog(page, "", "", operation, userRealmDataJson.ToString());
                    }
                }
                return response;
            }
            catch (Exception ex)
            {
                //ErrorLog.InsertErrorLog(1233, "", ex);                
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest();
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

        [HttpPost, Route("Logout")]
        public IActionResult LogoutWithIDAM([FromBody] KeyCloakLogoutModel logoutModel)
        {

            var jString = JsonConvert.SerializeObject(logoutModel);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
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
                        return Ok(new { message = "Logged Out" });

                    }

                    else
                    {
                        return BadRequest(new { message = "Error" });
                    }
                }
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = "Error" });
            }
            //return BadRequest(new { message = "" });
        }

        private Result<DataTable> GetMenuListByLicence(string staffID)
        {
            List<MenuListModel> model = new List<MenuListModel>();
            var param = new List<NpgsqlParameter>();

            param.Add(baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(baseRepository.PrepareCommand("@p_staffid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(staffID)));

            var resultList = baseRepository.ExecuteDataTableResult("master.fngetmenulistbystaff_licence_nmdc", param);

            return resultList;
        }

        private Result<DataTable> GetLatLongDetails(int userid)
        {
            List<MenuListModel> model = new List<MenuListModel>();
            var param = new List<NpgsqlParameter>();

            param.Add(baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, userid));

            var resultList = baseRepository.ExecuteDataTableResult("master.fngetlatlongdetails", param);

            return resultList;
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

        private LoggedInUserModel GetUserId(string idamUserId)
        {
            LoggedInUserModel loggedInUser = new LoggedInUserModel();
            try
            {

                var param = new List<NpgsqlParameter>();

                param.Add(baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                param.Add(baseRepository.PrepareCommand("@p_idamuserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, idamUserId));

                var resultList = baseRepository.ExecuteDataTableResult("usermanagement.fngetuserinfofromidamuser", param);

                if (resultList.IsSuccess && resultList.Data != null)
                {
                    loggedInUser.isClientAdmin = Convert.ToBoolean(resultList.Data.Rows[0]["isclientadmin"]);
                    loggedInUser.userId = Convert.ToInt32(resultList.Data.Rows[0]["user_entity_master_id"]);
                    loggedInUser.clientId = Convert.ToInt32(resultList.Data.Rows[0]["clientid"]);
                    loggedInUser.loginusername = Convert.ToString(resultList.Data.Rows[0]["loginusername"]);
                    loggedInUser.firstName = Convert.ToString(resultList.Data.Rows[0]["first_name"]);
                    loggedInUser.lastName = Convert.ToString(resultList.Data.Rows[0]["last_name"]);
                    //loggedInUser.employeecode = Convert.ToString(resultList.Data.Rows[0]["employeecode"]);
                    //loggedInUser.orgid = Convert.ToInt32(resultList.Data.Rows[0]["orgid"]);
                    //loggedInUser.orgids = Convert.ToString(resultList.Data.Rows[0]["orgids"]);
                    //loggedInUser.logindatetime = Convert.ToString(resultList.Data.Rows[0]["logindatetime"]);
                    //loggedInUser.staffid = Convert.ToInt32(resultList.Data.Rows[0]["staffid"]);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("---Inside GetUserId exception" + ex.Message);
                Console.WriteLine("---Inside GetUserId exception StackTrace" + ex.StackTrace);
            }
            return loggedInUser;
        }

        private Result<string> GetLandingpageData(string idamUserId)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(baseRepository.PrepareCommand("@p_idamuserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, idamUserId));

            return ResultList.SelectResult("master.fngetuserinfofromidamuserid_nmdc", param);
        }

        private Result<string> GetClientsystemmappingListByClient(int clientid)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
            //param.Add(baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(User.Identity.Name)));
            param.Add(baseRepository.PrepareCommand("@p_clientid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, clientid));

            return ResultList.SelectResult("master.fnclientsystemmapping", param);
        }

        [HttpPost, Route("ResetPassword")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult ResetPassword([FromBody] LoginModel UserData)
        {
            IActionResult response = Unauthorized();
            bool realmstatus;
            DataTable dtUserinfo = new DataTable();
            try
            {

                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    var httpContent = new StringContent(JsonConvert.SerializeObject(UserData), Encoding.UTF8, "application/json");

                    // API to give realmid based on Email from IDM API
                    //HttpResponseMessage resetuserresponse = client.GetAsync(Constant.IDAMConfigurationConfig.IDAMWebAPIUrl + "Identity/FetchRealm?email=" + UserData).Result;
                    var resetuserresponse = _ClientConfigurationService.FetchRealmFromUsername(UserData.UserName);

                    if (resetuserresponse.IsSuccess)
                    {
                        var realmdetails = JsonConvert.DeserializeObject<KeyCloakLoginModel>(resetuserresponse.Data);

                        // Get client secret from database
                        KeyCloakLoginModel keyCloakLogin = new KeyCloakLoginModel();
                        var clientSecret = keyCloakLogin.GetClientSecret(realmdetails.realm_name, "MASTER");

                        IDMClientDetails idmclientinfo = new IDMClientDetails();
                        idmclientinfo.realm_id = realmdetails.realm_name;
                        idmclientinfo.client_id = "MASTER";
                        idmclientinfo.client_secret = clientSecret;
                        idmclientinfo.grant_type = "client_credentials";

                        // Calling Get access IDM API to Get the token for reset password using grant_type client credentials
                        var httpcontenntToken = new StringContent(JsonConvert.SerializeObject(idmclientinfo), Encoding.UTF8, "application/json");
                        HttpResponseMessage tokenresponse = client.PostAsync(Constant.IDAMConfigurationConfig.IDAMWebAPIUrl + "api/token/GenerateAccess", httpcontenntToken).Result;

                        if (tokenresponse.IsSuccessStatusCode)
                        {

                            string tokenstateInfo = tokenresponse.Content.ReadAsStringAsync().Result;
                            ResetPasswordTokenInfo tokendetails = JsonConvert.DeserializeObject<ResetPasswordTokenInfo>(tokenstateInfo);

                            client.DefaultRequestHeaders.Accept.Clear();
                            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/x-www-form-urlencoded"));

                            //Pass access token as authentication parameter .
                            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokendetails.accessToken);

                            var httpContentReset = new StringContent(JsonConvert.SerializeObject(UserData.UserName), Encoding.UTF8, "application/x-www-form-urlencoded");

                            // After getting token from api will call Reset Password IDM API 

                            HttpResponseMessage resetresponse = client.PostAsync(Constant.IDAMConfigurationConfig.IDAMWebAPIUrl + "api/Identity/ResetPassword?email=" + realmdetails.email, httpContentReset).Result;

                            if (resetresponse.IsSuccessStatusCode)
                            {
                                response = Ok(new
                                {
                                    result = "Email Sent.",
                                    status = 1,
                                });


                                // return StatusCode((int)HttpStatusCode.OK);
                            }
                            else
                            {
                                response = Ok(new
                                {
                                    result = "Email not Sent.",
                                    status = 0,
                                });

                                // return StatusCode((int)HttpStatusCode.Unauthorized);
                            }

                        }
                        else
                        {
                            response = Ok(new
                            {
                                result = "Email not Sent.",
                                status = 0,
                            });
                            //  return StatusCode((int)tokenresponse.StatusCode);
                        }
                    }
                    else
                    {
                        response = Ok(new
                        {
                            result = "Email not Sent.",
                            status = 0,
                        });
                        //  return StatusCode((int)tokenresponse.StatusCode);
                    }
                }

                return response;
            }
            catch (Exception ex)
            {

                string jstring = JsonConvert.SerializeObject(UserData);
                string Operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
                _customLogger.Errorlog(page, Convert.ToString(ex.StackTrace), Convert.ToString(ex.Message), Operation, Convert.ToString(jstring));
                return StatusCode((int)HttpStatusCode.InternalServerError);


            }
        }

        private async Task<long> InsertLoginTransAction(int userid, int SesstionStatue, int? clientid, long login_srno, string username = null, string ip = null, string org_struct = null, string accessToken = null)
        {
            try
            {
                if (userid != 0)
                {
                    //var httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUrl);
                    string APIUrl = "Login/LoginTransAction?userid=" + userid + "&username=" + username + "&clientid=" + clientid + "&SesstionStatue=" + SesstionStatue + "&ip=" + ip + "&org_struct=" + org_struct + "&login_srno=" + login_srno;

                    _httpClient = _httpClientFactory.CreateClient();
                    _httpClient.BaseAddress = new Uri(Constant.siteConfiguration.ReportsiteURL);
                    _httpClient.DefaultRequestHeaders.Accept.Clear();
                    _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    var response = await _httpClient.GetAsync(APIUrl);

                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        var data = JsonConvert.DeserializeObject<Result<string>>(response.Content.ReadAsStringAsync().Result);

                        if (data.Data != null)
                            login_srno = Convert.ToInt64(data.Data);
                    }
                }
            }
            catch (Exception Ex)
            {

            }

            return login_srno;
        }
        private string GetIP()
        {
            string ipAddress = string.Empty;
            string macAddress = string.Empty;
            System.Net.IPAddress[] IPAdderesses = System.Net.Dns.GetHostEntry(Environment.MachineName).AddressList;
            try
            {
                foreach (System.Net.IPAddress a in IPAdderesses)
                {
                    if (a.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                    {
                        byte[] ab = new byte[6];
                        int len = ab.Length;
                        ipAddress = a.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                //ErrorLog.InsertErrorLog(1233, "", ex);
            }
            return ipAddress;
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

        #region Generate and Verify Captcha
        /// <summary>
        /// Return Captcha image encoded form base64string , also return captcha key for validating captcha.
        /// </summary>
        /// /// <remarks>
        ///    Method : POST
        /// 
        ///    URL : */api/UserLogin/GenerateCaptcha
        ///    
        ///    Sample Request Body : 
        ///    
        ///    {
        ///  
        ///    }
        ///
        /// </remarks>
        /// <response code="200">OK</response>
        /// <response code="400">Bad Request</response>  
        /// <response code="500">Internal Server Error</response>
        [HttpGet, Route("GenerateCaptcha_old")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult GetCaptcha()
        {
            dynamic objdata = new ExpandoObject();
            CaptchaHelper captchacreate = new CaptchaHelper();
            try
            {
                string captchaData = captchacreate.GenerateRandomString(6);
                string CaptchaImage = captchacreate.CreateCaptchaImage(captchaData);
                string captchaChiper = captchacreate.encodedCipher(captchaData);
                if (!string.IsNullOrEmpty(captchaChiper))
                {
                    objdata.CaptchaImage = CaptchaImage;
                    objdata.key = captchaChiper;
                    objdata.status = true;

                }
                else
                {
                    return StatusCode((int)HttpStatusCode.BadRequest);
                }

                return new JsonResult(objdata);
            }
            catch (Exception ex)
            {

                objdata.result = ex.Message.ToString();
                return StatusCode((int)HttpStatusCode.InternalServerError, objdata);
            }
        }


        /// <summary>
        /// Return Status Code 200 if Captcha verify Successfully.
        /// </summary>
        /// /// <remarks>
        ///    Method : POST
        /// 
        ///    URL : */api/UserLogin/VerifyCaptcha
        ///    
        ///    Sample Request Body : 
        ///    
        ///    {
        ///    captchacode:"string",
        ///    Key:"string"
        ///  
        ///    }
        /////
        /// </remarks>
        /// <response code="200">OK</response>
        /// <response code="400">Bad Request</response>  
        /// <response code="401">Unauthorized</response>  
        /// <response code="500">Internal Server Error</response>
        [HttpPost, Route("VerifyCaptcha")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult VerifyCaptcha(UserCaptchaInfo usercaptchadetail)
        {
            dynamic objdata = new ExpandoObject();
            CaptchaHelper captchacreate = new CaptchaHelper();
            try
            {

                IActionResult response = Unauthorized();
                string captchaChiper = captchacreate.decodedCipher(usercaptchadetail.Key);
                if (!string.IsNullOrEmpty(captchaChiper))
                {

                    if (usercaptchadetail.captchacode == captchaChiper)
                    {
                        response = Ok(new
                        {
                            result = "Captcha verified",
                            status = 1,
                        });
                    }
                    else
                    {
                        response = Ok(new
                        {
                            result = "Invalid Captcha",
                            status = 0,
                        });
                    }
                }
                else
                {
                    response = Ok(new
                    {
                        result = "Invalid Captcha",
                        status = 0,
                    });

                }
                return response;
            }
            catch (Exception ex)
            {
                objdata.result = ex.Message.ToString();
                return StatusCode((int)HttpStatusCode.InternalServerError, objdata);
            }
        }


        /////////-----Alternate-----\\\\\\\\\
        [HttpGet, Route("GenerateCaptcha")]
        public IActionResult GetCaptchaImage()
        {
            int width = 250;
            int height = 80;

            dynamic objdata = new ExpandoObject();
            CaptchaHelper Captcha = new CaptchaHelper();
            try
            {

                var captchaCode = Captcha.GenerateCaptchaCode();
                var result = Captcha.GenerateCaptchaImage(width, height, captchaCode);
                string captchaChiper = Captcha.encodedCipher(result.CaptchaCode);
                //HttpContext.Session.SetString("CaptchaCode", result.CaptchaCode);
                //SessionWrapper.Instance.CaptchaCode = captchaCode;
                //Stream s = new MemoryStream(result.CaptchaByteData);
                //return new FileStreamResult(s, "image/png");

                if (!string.IsNullOrEmpty(captchaChiper))
                {
                    objdata.CaptchaImage = $"data:image/png;base64,{result.CaptchBase64Data}";
                    objdata.key = captchaChiper;
                    objdata.status = true;

                }
                else
                {
                    return StatusCode((int)HttpStatusCode.BadRequest);
                }

                return new JsonResult(objdata);
            }
            catch (Exception ex)
            {

                objdata.result = ex.Message.ToString();
                return StatusCode((int)HttpStatusCode.InternalServerError, objdata);
            }
        }


        #endregion

        /// <summary>
        /// Return Status Code 200 if Get Module Data Successfully.
        /// </summary>
        /// /// <remarks>
        ///    Method : POST
        /// 
        ///    URL : */api/UserLogin/GetModuleData
        ///    
        ///    Sample Request Body : 
        ///    
        ///    {
        ///    
        ///    p_chk:"string"
        ///  
        ///    }
        /////
        /// </remarks>
        /// <response code="200">OK</response>
        /// <response code="400">Bad Request</response>  
        /// <response code="401">Unauthorized</response>  
        /// <response code="500">Internal Server Error</response>
        [HttpPost, Route("GetModuleData")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        private Result<string> GetModuleData()
        {
            var param = new List<NpgsqlParameter>();
            param.Add(baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));

            return ResultList.SelectResult("master.fngetmoduleinformation", param);
        }

        [HttpPost, Route("GetClientSecret")]
        public IActionResult GetClientSecret(string realmid, string clientid)
        {
            var jString = JsonConvert.SerializeObject(realmid);

            string operation = null;
            IActionResult response;
            operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            response = Unauthorized();
            try
            {
                KeyCloakLoginModel keyCloakLogin = new KeyCloakLoginModel();
                var clientSecret = keyCloakLogin.GetClientSecret(realmid, clientid);

                response = Ok(new { clientSecret });


                return response;
            }
            catch (Exception ex)
            {
                //ErrorLog.InsertErrorLog(1233, "", ex);                
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest();
            }
        }

        [HttpGet, Route("LoginActiveUsersCount")]
        public IActionResult LoginActiveUsersCount()
        {
            //var jString = JsonConvert.SerializeObject();
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _ILoginUserService.LoginActiveUser();
                if (resultList != null)
                {
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }


        [HttpPost, Route("forgotpasswordotp")]
        public IActionResult CreateotpDetails(string emailid, string mobileno, bool iscbouser)
        {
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
                            return Created("", UtilityHelper.SerializeObject(resultList));
                        }
                        else if (resultList.Data.Rows[0][0].ToString() == "2")
                        {
                            resultList.Message = "OTP already sent.";
                            resultList.IsSuccess = false;
                            return Ok(JsonConvert.SerializeObject(resultList));
                        }
                        else if (resultList.Data.Rows[0][0].ToString() == "3")
                        {
                            resultList.Message = "Error while Send OTP.";
                            return Ok(UtilityHelper.SerializeObject(resultList));
                        }
                        else
                        {
                            resultList.Message = "Error while Send OTP.";
                            return Ok(UtilityHelper.SerializeObject(resultList));
                        }
                    }
                    resultList.Message = "User not found.";
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
                else {
                    var resultList = _ILoginUserService.CreatecbouserotpDetails(new otpModel { mobileno = mobileno });

                    if (resultList.IsSuccess && resultList.Data != null)
                    {
                        if (resultList.Data.Rows[0][0].ToString() == "1")
                        {
                            resultList.Message = "OTP Send successfully";
                            return Created("", UtilityHelper.SerializeObject(resultList));
                        }
                        else if (resultList.Data.Rows[0][0].ToString() == "2")
                        {
                            resultList.Message = "OTP already sent.";
                            resultList.IsSuccess = false;
                            return Ok(JsonConvert.SerializeObject(resultList));
                        }
                        else if (resultList.Data.Rows[0][0].ToString() == "3")
                        {
                            resultList.Message = "Error while Send OTP.";
                            return Ok(UtilityHelper.SerializeObject(resultList));
                        }
                        else
                        {
                            resultList.Message = "Error while Send OTP.";
                            return Ok(UtilityHelper.SerializeObject(resultList));
                        }
                    }
                    resultList.Message = "User not found.";
                    return Ok(JsonConvert.SerializeObject(resultList));
                }
              
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }


        [HttpPost, Route("VerifiedotpDetails")]
        public IActionResult VerifiedotpDetails(otpModel obj)
        {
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
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Invalid OTP.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while OTP Verified.";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while OTP Verified.";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "User not found.";
                return Ok(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("ResetUserPassword")]
        public IActionResult ResetUserPassword(otpModel obj)
        {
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
                        return Created("", UtilityHelper.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        resultList.Message = "Invalid OTP.";
                        resultList.IsSuccess = false;
                        return Ok(JsonConvert.SerializeObject(resultList));
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "3")
                    {
                        resultList.Message = "Error while Reset Password.";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                    else
                    {
                        resultList.Message = "Error while Reset Password.";
                        return Ok(UtilityHelper.SerializeObject(resultList));
                    }
                }
                resultList.Message = "User not found.";
                return Ok(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, "");
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("GeneratekWebToken")]
        public async Task<IActionResult> GeneratekWebToken(GenerateTokenModel obj)
        {
            //obj.UserName = "smartpcmu.fin@gmail.com";
            //obj.Password = "Pcmu@12345";
            obj.realmid = "Smart_Maharashtra";

            try
            {
                if (obj.UserName == "")
                {
                    return BadRequest(new { message = "UserName is Required" });
                }
                if (obj.Password == "")
                {
                    return BadRequest(new { message = "Password is Required" });
                }

                var loginResponse = await _ClientConfigurationService.GenerateKeyCloakWebToken(obj.UserName, obj.Password, obj.realmid);
                if (loginResponse != null)
                {
                    //return Ok(UtilityHelper.SerializeObject(loginResponse));
                    //dynamic customersList = JsonConvert.DeserializeObject(json);
                    //var data = JsonConvert.SerializeObject(loginResponse);
                    //dynamic customersList = JsonConvert.DeserializeObject(data);
                    //return Ok(customersList);
                    return Ok(loginResponse);
                }
                //return BadRequest(UtilityHelper.SerializeObject(loginResponse));
                return BadRequest(loginResponse);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }
    }
}
