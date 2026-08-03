using CBOModule.Areas.CBO.Interface;
using CBOModule.Areas.CBO.Models;
using CBOModule.Areas.Shared.Models;
using MasterMS.Areas.Shared.Services;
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
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Service
{
    public class CBOregistrationService : ICBOregistration
    {
        private string agricoopConnectionString = "Server=10.195.202.66;Port=2433;User Id=postgres;Password=postgres;Database=agricoop_mh";
        public HttpClient _httpClient;
        public readonly IHttpClientFactory _httpClientFactory;
        ICustomLogger _customLogger;
        string page = "CBOregistrationService";
        private readonly string _baseUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl;
        private readonly string _baseUserManageeUrl = Constant.siteConfiguration.UsermanagementAPIUrl;
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;
        private string token = string.Empty;
        private string refresh_token = string.Empty;

        public CBOregistrationService(ICustomLogger customLogger, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList, IHttpClientFactory factory, IOptions<EmailSettings> emailsettings, IOptions<SMSSettings> smsSettings)
        {
            _customLogger = customLogger;
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
            _httpClientFactory = factory;
            Constant.EmailSettings = emailsettings.Value;
            Constant.smsSettings = smsSettings.Value;
        }

        public List<UserMenuModelUI> userMenuModellist = new List<UserMenuModelUI>();
        public Result<DataTable> CreateCBOregistration(CBORegistrationModel obj)
        {
            var resultList = new Result<DataTable>();
            var existresilt = CheckCBOregistrationExist(obj.registrationid, obj.cbomobile);
            if (existresilt.IsSuccess && existresilt.Data != null)
            {
                if (existresilt.Data.Rows[0][0].ToString() == "1")
                {

                    var funobj = new CommonFunctions();
                    string userId = "";

                    KeyCloakLoginResponseModel authToken = funobj.GenerateProductAdminToken();
                    if (authToken != null)
                    {
                        token = authToken.accessToken;
                        refresh_token = authToken.refreshToken;
                    }
                    //List<MenuModel> menuUIModel = new List<MenuModel>();


                    Dictionary<string, List<string>> clientrole = new Dictionary<string, List<string>>();
                    clientrole.Add(Constant.IDAMConfigurationConfig.idmproductclientid, new List<string> { "CBO User" });


                    UserModel userModel = new UserModel()
                    {
                        employeeid = null,
                        password = obj.password,
                        username = obj.cbousername,
                        Email = obj.cboemail,
                        enabled = true,
                        realmName = "Smart_Maharashtra",
                        clientid = 13,
                        clientname = Constant.IDAMConfigurationConfig.idmproductclientid,
                        clientRoles = clientrole,
                        rolesId = "ccd29e86-d506-47f3-bf1e-17222ac614e0",
                        designation = null,
                        phoneNo = obj.cbomobile,
                        mobileNo = obj.cbomobile,
                        menuUIModel = GetRoleaccessDataByRoleId("Smart_Maharashtra", "Smart_Maharashtra"),
                        firstName = obj.cboname,
                        lastName = null

                    };
                    using (HttpClient createUserMaster = new HttpClient())
                    {
                        createUserMaster.DefaultRequestHeaders.Accept.Clear();
                        createUserMaster.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                        createUserMaster.DefaultRequestHeaders.Add("authToken", token);
                        createUserMaster.DefaultRequestHeaders.Add("refreshToken", refresh_token);
                        HttpContent httpRoleMasterContent = new StringContent(JsonConvert.SerializeObject(userModel), Encoding.UTF8, "application/json");
                        //Pass access token as authentication parameter .                                                       
                        HttpResponseMessage roleMasterResponse = createUserMaster.PostAsync((_baseUserManageeUrl + "api/UserManagement/CreateUser"), httpRoleMasterContent).Result;
                        if (roleMasterResponse.IsSuccessStatusCode)
                        {
                            userId = Convert.ToString(JsonConvert.DeserializeObject(roleMasterResponse.Content.ReadAsStringAsync().Result)).Replace("\"", "");
                            if (userId == "Failure")
                            {
                                resultList.Data = null;
                                resultList.Exception = new Exception(userId);
                                resultList.IsSuccess = false;
                                resultList.RowCount = 0;
                                resultList.Message = "User already exists";
                                return resultList;
                            }

                        }
                        else
                        {
                            resultList.Data = null;
                            resultList.Exception = new Exception(userId);
                            resultList.IsSuccess = false;
                            resultList.RowCount = 0;
                            resultList.Message = "";
                            return resultList;
                        }
                    }

                    var jString = JsonConvert.SerializeObject(obj);
                    string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
                    var param = new List<NpgsqlParameter>();


                    try
                    {
                        param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                        param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                        param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                        param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, userId));
                        param.Add(_baseRepository.PrepareCommand("@p_registrationid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.registrationid));
                        param.Add(_baseRepository.PrepareCommand("@p_district", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.district));
                        param.Add(_baseRepository.PrepareCommand("@p_taluka", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.taluka));
                        param.Add(_baseRepository.PrepareCommand("@p_village", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.village));
                        param.Add(_baseRepository.PrepareCommand("@p_farmerdetail", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.farmerdetail));
                        param.Add(_baseRepository.PrepareCommand("@p_cboname", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cboname));
                        param.Add(_baseRepository.PrepareCommand("@p_responsiblemanager", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.responsiblemanager));
                        if (obj.responsiblemanagermobile != null && obj.responsiblemanagermobile != "")
                            param.Add(_baseRepository.PrepareCommand("@p_responsiblemanagermobile", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.responsiblemanagermobile));
                        param.Add(_baseRepository.PrepareCommand("@p_cbomobilenumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbomobile));
                        param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));
                        param.Add(_baseRepository.PrepareCommand("@p_agencyid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.agencyid.ToString()));
                        if (obj.cboemail != null && obj.cboemail != "")
                            param.Add(_baseRepository.PrepareCommand("@p_cboemail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cboemail));

                        resultList = _resultListDI.InsertUpdateResult("cbo.fncboregistrationcrud", param);
                    }
                    catch (Exception ex)
                    {
                        _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                        resultList.Message = ex.Message;
                        return resultList;
                    }

                    var jStrings = JsonConvert.SerializeObject(obj);
                    string operations = System.Reflection.MethodBase.GetCurrentMethod().Name;
                    var param1 = new List<NpgsqlParameter>();
                    var resultList1 = new Result<DataTable>();
                    try
                    {
                        param1.Add(_baseRepository.PrepareCommand("@rco1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "rco1"));
                        param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                        param1.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, userId));
                        param1.Add(_baseRepository.PrepareCommand("@p_cbocode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBOAutoCode));

                        resultList1 = _resultListDI.InsertUpdateResult("CBO.fnupdatecbocodeincboregistrationuserdetails", param1);

                        System.Data.DataColumn newColumn = new System.Data.DataColumn("cbocode", typeof(System.String));
                        newColumn.DefaultValue = resultList1.Data.Rows[0][1];
                        resultList.Data.Columns.Add(newColumn);
                        ForwardEmailDetail forwardEmailDetail = new ForwardEmailDetail()
                        {
                            cboname = obj.cboname,
                            registrationid = Convert.ToString(resultList1.Data.Rows[0][1]),
                            districtname = obj.districtname,
                            numberoffarmerdetails = obj.farmerdetail,
                            username = obj.cboname,
                            email = obj.cboemail
                        };

                        int issent = SendEmailNotification(forwardEmailDetail, 1, "");
                        //string strMessage = "<p>CBO Registration completed successfuly with below Details:</ p>" + "<p><b>CBO Registration ID:</b>" + forwardEmailDetail.registrationid + " </p>" + "<p><b>District:</b>" + forwardEmailDetail.districtname + " </p>" + "<p><b>Number of farmers Details:</b>" + forwardEmailDetail.numberoffarmerdetails + " </p>" + "<p><b>CBO Name:</b>" + forwardEmailDetail.cboname + " </p>";
                        //var d = Constant.smsSettings.SendSMS(strMessage, obj.cbomobile);
                    }
                    catch (Exception ex)
                    {
                        _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operations, jStrings.ToString());
                        resultList.Message = ex.Message;
                        return resultList1;
                    }
                }
                else
                {
                    return existresilt;
                }

            }

            return resultList;
        }

        public List<MenuModel> GetRoleaccessDataByRoleId(string clientid, string realmID)
        {
            List<MenuModel> menuUIModel = new List<MenuModel>();
            //"api/RoleMenu/FetchRoleMenuMappingsofClientUser"
            //var requestUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl + "api/RoleMenu/FetchRoleMenuMappingsofClient?ClientID=" + clientid + "&RoleID=" + roleid;
            //var requestUrl = _baseUserManageeUrl + "api/UserManagement/GetAllMenuMaster?ClientID=" + clientid + "&RealmID=" + realmID;
            var requestUrl = _baseUrl + "api/RoleMenu/FetchClientMenus?ClientID=" + clientid + "&RealmID=" + realmID;
            using (HttpClient fetchClientMenus = new HttpClient())
            {

                fetchClientMenus.DefaultRequestHeaders.Accept.Clear();
                fetchClientMenus.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                //Pass access token as authentication parameter .
                fetchClientMenus.DefaultRequestHeaders.Add("Authorization", token);
                //fetchClientMenus.DefaultRequestHeaders.Add("refreshToken", refresh_token);
                // Validate user using email and password.Call Identity Management API .
                HttpResponseMessage roleMenuResponse = fetchClientMenus.GetAsync(requestUrl).Result;
                if (roleMenuResponse.IsSuccessStatusCode)
                {
                    var responseString = roleMenuResponse.Content.ReadAsStringAsync().Result.Replace("null", "0");
                    var menus = JsonConvert.DeserializeObject<List<UserMenuModelIDAM>>(responseString);
                    var menuListUI = menus.AsEnumerable()
                           .Select(x => new UserMenuModelUI
                           {
                               title = x.menuName,
                               routerlink = x.menuUrl,
                               menuID = x.menuID,
                               parentMenuID = x.parentMenuID,
                               permissions = 15, // 15 for all permissions i.e. Add, Edit, Delete
                               isParentMenu = x.isParentMenu,
                               displaySeqNo = x.displaySeqNo,
                               menumappingid = x.menumappingid,
                               icon = x.imgUrl
                           }).ToList();


                    var parentMenus = menuListUI.Where(x => x.isParentMenu == true && x.title == "CBO").FirstOrDefault();
                    userMenuModellist.Add(parentMenus);
                    //foreach (var root in parentMenus)
                    var chiddata = BuildTreeIDAM(parentMenus, menuListUI);

                    /****** START CONDITION ADDED ON 08-12-2023 FOR CBO USER MENU ASSIGN As CBO, CBO Regisration, CBO Activity & It's Child Menu    ******/
                    
                    userMenuModellist = userMenuModellist.Where(x => x.menuID == 10 || x.menuID == 25 || x.menuID == 79 || x.parentMenuID == 25 || x.parentMenuID == 141 || x.parentMenuID == 142 || x.parentMenuID == 143 || x.parentMenuID == 144 || x.parentMenuID == 145 || x.parentMenuID == 146 || x.parentMenuID == 147 || x.parentMenuID == 148).ToList();
                    
                    /************************************************  END CONDITION  *****************************************************************/
                    foreach (var item in userMenuModellist)
                    {
                        MenuModel menuModel = new MenuModel()
                        {
                            menuName = item.title,
                            menuUrl = item.routerlink,
                            menuID = item.menuID,
                            parentMenuID = item.parentMenuID,
                            Permissions = 15, // 15 for all permissions i.e. Add, Edit, Delete
                            isParentMenu = item.isParentMenu,
                            displaySeqNo = item.displaySeqNo,
                            menumappingid = item.menumappingid,
                            icon = item.icon
                        };
                        menuUIModel.Add(menuModel);
                    }


                }

            }
            return menuUIModel;
        }

        public List<UserMenuModelUI> BuildTreeIDAM(UserMenuModelUI current, List<UserMenuModelUI> allItems)
        {
            var childs = allItems.Where(c => c.parentMenuID == current.menuID).OrderBy(x => x.displaySeqNo).ToArray();
            var childsList = allItems.Where(c => c.parentMenuID == current.menuID).OrderBy(x => x.displaySeqNo).ToList();
            foreach (var item in childsList)
            {
                userMenuModellist.Add(item);
            }
            foreach (var child in childs)
            {

                child.children = BuildTreeIDAM(child, allItems);
            }
            current.children = childs;
            return childsList;
        }

        public Result<DataTable> CheckCBOregistrationExist(string registrationid, string cbomobilenumber)
        {
            var resultList = new Result<DataTable>();
            var jString = JsonConvert.SerializeObject(registrationid);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();


            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 5));
                param.Add(_baseRepository.PrepareCommand("@p_registrationid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, registrationid));
                param.Add(_baseRepository.PrepareCommand("@p_cbomobilenumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, cbomobilenumber));


                resultList = _resultListDI.InsertUpdateResult("cbo.fncboregistrationcrud", param);


            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }
        #region CBO DIU Dashboard
        public Result<string> GetCBORegisteredUserDetail(CBORegistrationModel obj, string authToken)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            string district = Convert.ToString(obj.districtid);
            if (string.IsNullOrEmpty(district))
            {
                var userDistrictList = GetDistrictListByUserId(authToken, obj.userid).Data.AsEnumerable().ToList();

                var districtList = new List<string>();
                foreach (var r in userDistrictList)
                {
                    districtList.Add(r.ItemArray[0].ToString());
                }

                district = string.Join(",", districtList);

            }
            else
            {
                district = Convert.ToString(obj.districtid);
            }

            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            if (obj.year != null && obj.year > 0)
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.year));
            if (obj.fromdate != null)
                param.Add(_baseRepository.PrepareCommand("@p_fromdate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.fromdate)));
            if (obj.todate != null)
                param.Add(_baseRepository.PrepareCommand("@p_todate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.todate)));
            if (obj.registrationid != null)
                param.Add(_baseRepository.PrepareCommand("@p_registrationid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.registrationid));
            if(!string.IsNullOrEmpty(district))
                param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, district));
            if (obj.taluka != null)
                param.Add(_baseRepository.PrepareCommand("@p_taluka", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.taluka));
            if (obj.village != null)
                param.Add(_baseRepository.PrepareCommand("@p_village", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.village));
            if (!string.IsNullOrEmpty(obj.implementingagency))
                param.Add(_baseRepository.PrepareCommand("@p_agencyid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.implementingagency));
            if (obj.riu != null && obj.riu > 0)
                param.Add(_baseRepository.PrepareCommand("@p_riu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.riu));
            var resultList = _resultListDI.SelectResult("cbo.fncboregistrationcrud", param);
            return resultList;
        }
        public Result<DataTable> GetDistrictListByUserId(string authToken, string userId)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, userId));

                resultList = _resultListDI.InsertUpdateResult("MasterMs.FnGetAllDropdownList", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, userId);
                resultList.Message = ex.Message;
            }
            return resultList;
        }
        #endregion

        private int SendEmailNotification(ForwardEmailDetail obj, int StatusId, string level)
        {
            int isSent = 0;

            var ToEmailIds = "";
            var EmailSubject = "";
            var EmailContent = "";

            if (!string.IsNullOrEmpty(obj.email))
                ToEmailIds = obj.email;
            else
                ToEmailIds = "binal@amnex.com";

            EmailContent = "<HTML><BODY>Dear " + obj.username
                + ",</b>";
            if (StatusId == 1)
            {
                //When CBO Register
                EmailSubject = "CBO Registration Sucessfully";
                //"CBO Autocode" Application Rejected from "Level Name" level "Desk name" by "Respective Designated officer" with Below  Details
                EmailContent = EmailContent + "<p>CBO Registration completed successfuly with below Details</ p>";
                EmailContent = EmailContent + "<p><b>CBO Details :</b></p>";
                EmailContent = EmailContent + "<table border=" + 1 + " cellpadding=" + 0 + " cellspacing=" + 0 + "><tr><th>Sr.No</th><th>CBO Registration ID </th><th>CBO Name</th><th>District</th><th>Number of Farmers Detail</th></tr>" +
                                              "<tr><td>" + 1 + "</td><td>" + obj.registrationid + "</td><td>" + obj.cboname + "</td><td>" + obj.districtname + "</td><td>" + obj.numberoffarmerdetails + "</td>" + "</tr></table>";
            }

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

        #region Renewable energy source infrast Detail
        public Result<string> GetMonthdetails(bool? isquarterly)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
            if (isquarterly != null)
                param.Add(_baseRepository.PrepareCommand("@p_isquarterly", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, isquarterly));

            var resultList = _resultListDI.SelectResult("cbo.fnrenewableenergysourceinfrastcrud", param);
            return resultList;
        }

        public Result<string> GetMonthdetailsMonthly(bool? ismonthly)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
            if (ismonthly != null)
                param.Add(_baseRepository.PrepareCommand("@p_ismonthly", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, ismonthly));

            var resultList = _resultListDI.SelectResult("cbo.fnrenewableenergysourceinfrastcrud_new", param);
            return resultList;
        }

        public Result<string> GetYearDetails()
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 5));

            var resultList = _resultListDI.SelectResult("cbo.fnrenewableenergysourceinfrastcrud", param);
            return resultList;
        }

        public Result<string> GetCategoryInfrastructureDetails()
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 6));

            var resultList = _resultListDI.SelectResult("cbo.fnrenewableenergysourceinfrastcrud", param);
            return resultList;
        }

        public Result<string> GetTypeofConstructiondetails()
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 7));

            var resultList = _resultListDI.SelectResult("cbo.fnrenewableenergysourceinfrastcrud", param);
            return resultList;
        }

        public Result<string> GetRenewableenergysourceinfrastDetail(RnewableenergysourceinfrastModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbouserid));
            param.Add(_baseRepository.PrepareCommand("@p_yearid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.yearid));
            param.Add(_baseRepository.PrepareCommand("@p_monthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.monthid));

            var resultList = _resultListDI.SelectResult("cbo.fnrenewableenergysourceinfrastcrud", param);
            return resultList;
        }

        public Result<string> GetRenewableenergysourceinfrastDetailNew(RnewableenergysourceinfrastModelNew obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbouserid));
            param.Add(_baseRepository.PrepareCommand("@p_yearid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.yearid));
            if(obj.monthid > 0)
                param.Add(_baseRepository.PrepareCommand("@p_monthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.monthid));

            var resultList = _resultListDI.SelectResult("cbo.fnrenewableenergysourceinfrastcrud_new", param);
            return resultList;
        }

        public Result<DataTable> CreateUpdateRenewableenergysourceinfrastDetail(RnewableenergysourceinfrastModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbouserid));
            param.Add(_baseRepository.PrepareCommand("@p_yearid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.yearid));
            param.Add(_baseRepository.PrepareCommand("@p_monthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.monthid));
            param.Add(_baseRepository.PrepareCommand("@p_nameofpiu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.nameofpiu));
            param.Add(_baseRepository.PrepareCommand("@p_approvedsubjectid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.approvedsubjectid));
            param.Add(_baseRepository.PrepareCommand("@p_nameofcbo", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.nameofcbo));
            param.Add(_baseRepository.PrepareCommand("@p_typeofcbo", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.typeofcbo));
            param.Add(_baseRepository.PrepareCommand("@p_categoryinfrastructureid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.categoryinfrastructureid));
            param.Add(_baseRepository.PrepareCommand("@p_typeofconstructionid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.typeofconstructionid));
            param.Add(_baseRepository.PrepareCommand("@p_electricityconsumerbillnocbo", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.electricityconsumerbillnocbo));
            param.Add(_baseRepository.PrepareCommand("@p_monthlyelectricityconsumption", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.monthlyelectricityconsumption));
            param.Add(_baseRepository.PrepareCommand("@p_capacityofsolarpanel", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.capacityofsolarpanel));
            param.Add(_baseRepository.PrepareCommand("@p_monthlysolarenergyconsumption", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.monthlysolarenergyconsumption));
            param.Add(_baseRepository.PrepareCommand("@p_surpluselectricitygeneratedthroughsolarpanels", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.surpluselectricitygeneratedthroughsolarpanels));
            param.Add(_baseRepository.PrepareCommand("@p_approxcostsavedthroughsolargeneration", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.approxcostsavedthroughsolargeneration));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.createdon)));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.modifiedon)));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnrenewableenergysourceinfrastcrud", param);
            return resultList;
        }

        public Result<DataTable> CreateUpdateRenewableenergysourceinfrastDetailNew(RnewableenergysourceinfrastModelNew obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbouserid));
            param.Add(_baseRepository.PrepareCommand("@p_yearid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.yearid));
            param.Add(_baseRepository.PrepareCommand("@p_monthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.monthid));
            param.Add(_baseRepository.PrepareCommand("@p_nameofpiu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.nameofpiu));
            param.Add(_baseRepository.PrepareCommand("@p_approvedsubjectid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.approvedsubjectid));
            param.Add(_baseRepository.PrepareCommand("@p_nameofcbo", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.nameofcbo));
            param.Add(_baseRepository.PrepareCommand("@p_typeofcbo", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.typeofcbo));
            param.Add(_baseRepository.PrepareCommand("@p_membersorshareholders", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.membersorshareholders));
            param.Add(_baseRepository.PrepareCommand("@p_subprojectapprovedundertheproject", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.subprojectapprovedundertheproject));
            param.Add(_baseRepository.PrepareCommand("@p_typeofconstructionid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.typeofconstructionid));
            param.Add(_baseRepository.PrepareCommand("@p_electricityconsumerbillnocbo", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.electricityconsumerbillnocbo));
            param.Add(_baseRepository.PrepareCommand("@p_capacityofsolarpanel", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.capacityofsolarpanel));
            param.Add(_baseRepository.PrepareCommand("@p_monthlyelectricityconsumption", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.monthlyelectricityconsumption));
            param.Add(_baseRepository.PrepareCommand("@p_monthlysolarenergyconsumption", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.monthlysolarenergyconsumption));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_iseditable", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.iseditable));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.createdon)));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.modifiedon)));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnrenewableenergysourceinfrastcrud_new", param);
            return resultList;
        }

        #endregion

        #region GHG Emissions(Agri Value chain)
        public Result<string> GetDropdownlist(int tableid, int? id)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 5));
            if (id != null)
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, id));
            param.Add(_baseRepository.PrepareCommand("@p_talbeid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, tableid));

            var resultList = _resultListDI.SelectResult("cbo.fnghgemissionsofAgriculturevaluechaincrud", param);
            return resultList;
        }

        public Result<string> GetGHGEmissionsAgriValueChainDetails(GHGEmissionsAgriValueChainModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbouserid));
            param.Add(_baseRepository.PrepareCommand("@p_yearid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.yearid));
            param.Add(_baseRepository.PrepareCommand("@p_monthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.monthid));


            var resultList = _resultListDI.SelectResult("cbo.fnghgemissionsofAgriculturevaluechaincrud", param);
            return resultList;
        }

        public Result<DataTable> CreateUpdateGHGEmissionsAgriValueChainDetails(GHGEmissionsAgriValueChainModel obj)
        {
            var resultList = new Result<DataTable>();
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbouserid));
            param.Add(_baseRepository.PrepareCommand("@p_yearid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.yearid));
            param.Add(_baseRepository.PrepareCommand("@p_monthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.monthid));
            param.Add(_baseRepository.PrepareCommand("@p_nameofpiu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.nameofpiu));
            param.Add(_baseRepository.PrepareCommand("@p_approvedsubjectid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.approvedsubjectid));
            param.Add(_baseRepository.PrepareCommand("@p_nameofcbo", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.nameofcbo));
            param.Add(_baseRepository.PrepareCommand("@p_typeofcbo", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.typeofcbo));

            param.Add(_baseRepository.PrepareCommand("@p_targetcropmasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.targetcrop));
            param.Add(_baseRepository.PrepareCommand("@p_methodadoptedmasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.methodadopted));
            param.Add(_baseRepository.PrepareCommand("@p_areaunderproduction", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.areaunderproduction));
            param.Add(_baseRepository.PrepareCommand("@p_tillagepracticesadoptedmasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tillagepracticesadopted));
            param.Add(_baseRepository.PrepareCommand("@p_averagequantityproduced", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.averagequantityproduced));
            param.Add(_baseRepository.PrepareCommand("@p_irrigationtypemasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.irrigationtype));
            param.Add(_baseRepository.PrepareCommand("@p_sourceirrrigationmasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.sourceirrrigation));
            param.Add(_baseRepository.PrepareCommand("@p_averagewaterrequirement", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.averagewaterrequirement));
            param.Add(_baseRepository.PrepareCommand("@p_methodplantprotectionmasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.methodplantprotection));
            param.Add(_baseRepository.PrepareCommand("@p_typeofmeasureadoptedmasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.typeofmeasureadopted));
            param.Add(_baseRepository.PrepareCommand("@p_nameoftheinput", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.nameoftheinputmethod));
            param.Add(_baseRepository.PrepareCommand("@p_nameofthetargetpest", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.nameofthetargetpest));
            param.Add(_baseRepository.PrepareCommand("@p_frequencyofattack", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.frequencyofattack));
            param.Add(_baseRepository.PrepareCommand("@p_chemicalmethodmasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chemicalmethod));
            param.Add(_baseRepository.PrepareCommand("@p_quantityapplied", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.quantityapplied));////
            param.Add(_baseRepository.PrepareCommand("@p_price", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.price));
            param.Add(_baseRepository.PrepareCommand("@p_mrl", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.mrl));
            param.Add(_baseRepository.PrepareCommand("@p_typeoffertilizermasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.fertilizerType));
            param.Add(_baseRepository.PrepareCommand("@p_nameoffertilizer", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.nameofthefertilizer));
            param.Add(_baseRepository.PrepareCommand("@p_quantityapplied1", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.quantityapplied1));////
            param.Add(_baseRepository.PrepareCommand("@p_price1", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.price1));/////

            param.Add(_baseRepository.PrepareCommand("@p_whethersoilhealthcardissued", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.soilhealthcard));
            param.Add(_baseRepository.PrepareCommand("@p_whetherfertigationdoneaspersoilhealthcard", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.fertigationdoneasperSoilHealthCard));

            param.Add(_baseRepository.PrepareCommand("@p_agricultureequipmentname", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.agricultureEquipment));
            param.Add(_baseRepository.PrepareCommand("@p_energyequipmentmasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.energyequipment));

            param.Add(_baseRepository.PrepareCommand("@p_quantityofenergysourceused", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.quantityofenergy));

            param.Add(_baseRepository.PrepareCommand("@p_typeofwastegeneratedmasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.typeofWasteGenerated));///////
            param.Add(_baseRepository.PrepareCommand("@p_quantityproduced", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.quantityproduced));
            param.Add(_baseRepository.PrepareCommand("@p_reusedonfield", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.reusedonfield));
            param.Add(_baseRepository.PrepareCommand("@p_purposereuse", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.purposereuse));
            param.Add(_baseRepository.PrepareCommand("@p_disposalmethod", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.disposalmethod));
            param.Add(_baseRepository.PrepareCommand("@p_postharvestactivity", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.postHarvestActivity));
            param.Add(_baseRepository.PrepareCommand("@p_dieselpetrolconsumed", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.dieselpetrolconsumed));
            param.Add(_baseRepository.PrepareCommand("@p_electricityconsumed", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.electricityconsumed));
            param.Add(_baseRepository.PrepareCommand("@p_sourceofelectricity", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.sourceofElectricity));
            param.Add(_baseRepository.PrepareCommand("@p_purposetransportation", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.purposetransportation));
            param.Add(_baseRepository.PrepareCommand("@p_modeoftransportation", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.modeofTransportation));
            param.Add(_baseRepository.PrepareCommand("@p_averagedistancetravelled", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.averagedistancetravelled));

            param.Add(_baseRepository.PrepareCommand("@p_typeoffuel", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.typeofFuel));
            param.Add(_baseRepository.PrepareCommand("@p_quantityoffuelused", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.quantityoffuelused));
            param.Add(_baseRepository.PrepareCommand("@p_averagepriceofthefuel", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.averagepriceofthefuel));
            param.Add(_baseRepository.PrepareCommand("@p_processingactivity", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.processingActivity));
            param.Add(_baseRepository.PrepareCommand("@p_storageinformation", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.storageinformation));
            param.Add(_baseRepository.PrepareCommand("@p_dayinstorage", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.dayinstorage));
            param.Add(_baseRepository.PrepareCommand("@p_totalvolume", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.totalvolume));
            param.Add(_baseRepository.PrepareCommand("@p_oilconsumed", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.oilconsumed));
            param.Add(_baseRepository.PrepareCommand("@p_electricityconsumedin", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.electricityconsumedin));
            param.Add(_baseRepository.PrepareCommand("@p_nameofthemachinery", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.nameofthemachinery));
            param.Add(_baseRepository.PrepareCommand("@p_electricityconsumed1", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.electricityconsumed1));
            param.Add(_baseRepository.PrepareCommand("@p_waterusedforprocessing", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.waterUsedforProcessing));
            param.Add(_baseRepository.PrepareCommand("@p_sourceofelectricityprocessactivity", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.sourceofElectricityprocessactivity));

            param.Add(_baseRepository.PrepareCommand("@p_quantityofwasteproduced", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.quantityofwasteproduced));
            param.Add(_baseRepository.PrepareCommand("@p_quantityofwastewaterproducedinprocessingactivities", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.quantityofwastewaterproducedinprocessingactivities));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.createdon)));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.modifiedon)));
            resultList = _resultListDI.InsertUpdateResult("cbo.fnghgemissionsofAgriculturevaluechaincrud", param);
            return resultList;
        }

        public Result<string> GetGHGEmissionsAgriList(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.SelectResult("cbo.fnghgemissionsofAgriculturevaluechaincrud", param);
            return resultList;
        }

        public Result<DataTable> DeleteGHGEmissionsAgriDetail(PostImplementationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
            param.Add(_baseRepository.PrepareCommand("@p_cbouserid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_monthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));
            param.Add(_baseRepository.PrepareCommand("@p_yearid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.yearid));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnghgemissionsofAgriculturevaluechaincrud", param);
            return resultList;
        }


        #endregion


        public Result<string> GetSeasonData(AgriDashboardAPIModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));

            var resultList = _resultListDI.SelectResultCustom("pmfby.fngetdashboarddata", param, agricoopConnectionString);
            return resultList;
        }

        public Result<string> GetYearData(AgriDashboardAPIModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));

            var resultList = _resultListDI.SelectResultCustom("pmfby.fngetdashboarddata", param, agricoopConnectionString);
            return resultList;
        }
        public Result<string> GetDashboardData(AgriDashboardAPIModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));
            if (obj.year != null)
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
            if (obj.season != null)
                param.Add(_baseRepository.PrepareCommand("@p_season", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.season));

            var resultList = _resultListDI.SelectResultCustom("pmfby.fngetdashboarddata", param, agricoopConnectionString);
            return resultList;
        }
        public Result<string> GetApplicationDashboardData(AgriDashboardAPIModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));
            if (obj.district != null)
                param.Add(_baseRepository.PrepareCommand("@p_district", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.district));

            var resultList = _resultListDI.SelectResultCustom("pmfby.fngetapplicationdashboarddata", param, agricoopConnectionString);
            return resultList;
        }

        public Result<string> GetCboUserMandependencyReportDetails(MandependencyReportModel obj, string authToken)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            string district = Convert.ToString(obj.district);
            if (string.IsNullOrEmpty(district))
            {
                var userDistrictList = GetDistrictListByUserId(authToken, obj.userid).Data.AsEnumerable().ToList();

                var districtList = new List<string>();
                foreach (var r in userDistrictList)
                {
                    districtList.Add(r.ItemArray[0].ToString());
                }

                district = string.Join(",", districtList);

            }
            else
            {
                district = Convert.ToString(obj.district);
            }

            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            if (obj.yearid != null && obj.yearid > 0)
                param.Add(_baseRepository.PrepareCommand("@p_yearid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.yearid));
            if (obj.monthid != null && obj.monthid > 0)
                param.Add(_baseRepository.PrepareCommand("@p_monthid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.monthid));
            param.Add(_baseRepository.PrepareCommand("@p_district", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, district));
            if (obj.piu != null)
                param.Add(_baseRepository.PrepareCommand("@p_piu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.piu));
            if (obj.riu != null)
                param.Add(_baseRepository.PrepareCommand("@p_riu", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.riu));
            if (!string.IsNullOrEmpty(obj.projecttype))
                param.Add(_baseRepository.PrepareCommand("@p_projecttype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.projecttype));

            var resultList = _resultListDI.SelectResult("cbo.fngetcbousermandependencyreportdetails", param);
            return resultList;
        }

        public Result<string> GetCropNameListData()
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 19));

            var resultList = _resultListDI.SelectResult("cbo.fngetalldropdownlist", param);
            return resultList;
        }
    }
}
