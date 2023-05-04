using FinanceModule.Interface;
using MasterMS.Areas.Shared.Services;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using FinanceModule.Models;
using Newtonsoft.Json;
using Npgsql;
using SmartMaharashtra.Database.Domain.Common;
using SmartMaharashtra.Business.Common;
using System.Data;
using FinanceModule.Shared.Models;
using System.Net.Http.Headers;
using System.Text;
using System.Security.Cryptography;
using GrievanceMS.Areas.GrievanceLodge.Models;
using static GrievanceMS.Areas.GrievanceLodge.Models.GrievanceModel;

namespace FinanceModule.Service
{
    public class AuditRegistrationService: IAuditRegistration
    {
        string page = "Audit Registration Services";
        ICustomLogger _customLogger;

        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;
        public readonly IHttpClientFactory _httpClientFactory;
        public HttpClient _httpClient;

        private readonly string _baseUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl;
        private readonly string _baseUserManageeUrl = Constant.siteConfiguration.UsermanagementAPIUrl;
        string token = string.Empty;
        string refresh_token = string.Empty;

        public AuditRegistrationService(ICustomLogger customLogger, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList)
        {
            _customLogger = customLogger;
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
        }
        public Result<DataTable> SaveAuditorRegistationDetails(AuditorRegistrationModel obj)
        {
            var resultList = new Result<DataTable>();
            //var existresilt = CheckCBOregistrationExist(obj.registrationid);
            //if (existresilt.IsSuccess && existresilt.Data != null)
            //{
            //    if (existresilt.Data.Rows[0][0].ToString() == "1")
            //    {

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
                    clientrole.Add(Constant.IDAMConfigurationConfig.idmproductclientid, new List<string> { "Auditor User" });
                    obj.password = GenerateRandomPassword();
                    UserModel userModel = new UserModel()
                    {
                        employeeid = null,
                        password = obj.password,
                        username = obj.auditorusername,
                        Email = obj.auditoremail,
                        enabled = true,
                        realmName = "Smart_Maharashtra",
                        clientid = 13,
                        clientname = Constant.IDAMConfigurationConfig.idmproductclientid,
                        clientRoles = clientrole,
                        rolesId = "ccd29e86-d506-47f3-bf1e-17222ac614e0",
                        designation = null,
                        phoneNo = obj.auditormobilenumber,
                        mobileNo = obj.auditormobilenumber,
                        menuUIModel = GetRoleaccessDataByRoleId("Smart_Maharashtra", "Smart_Maharashtra"),
                        firstName = obj.auditorusername,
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
                        param.Add(_baseRepository.PrepareCommand("@p_contactpersonname", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.contactpersonname));
                        param.Add(_baseRepository.PrepareCommand("@p_organizationname", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.organizationname));
                        param.Add(_baseRepository.PrepareCommand("@p_designation", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.designation));
                        param.Add(_baseRepository.PrepareCommand("@p_auditorusername", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.auditorusername));
                        param.Add(_baseRepository.PrepareCommand("@p_auditorpassword", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.password));
                        param.Add(_baseRepository.PrepareCommand("@p_auditortypeid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.auditortypeid));
                        param.Add(_baseRepository.PrepareCommand("@p_auditormobilenumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.auditormobilenumber));
                        param.Add(_baseRepository.PrepareCommand("@p_auditoremail", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.auditoremail));
                        //param.Add(_baseRepository.PrepareCommand("@p_responsiblemanagermobile", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.responsiblemanagermobile));
                        //param.Add(_baseRepository.PrepareCommand("@p_cbomobilenumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbomobile));
                        param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));

                        resultList = _resultListDI.InsertUpdateResult("masterms.fnauditorregistrationcrud", param);
                    }
                    catch (Exception ex)
                    {
                        _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                        resultList.Message = ex.Message;
                        return resultList;
                    }

                    //var jStrings = JsonConvert.SerializeObject(obj);
                    //string operations = System.Reflection.MethodBase.GetCurrentMethod().Name;
                    //var param1 = new List<NpgsqlParameter>();
                    //var resultList1 = new Result<DataTable>();
                    //try
                    //{
                    //    param1.Add(_baseRepository.PrepareCommand("@rco1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "rco1"));
                    //    param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                    //    param1.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, userId));
                    //    param1.Add(_baseRepository.PrepareCommand("@p_cbocode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.CBOAutoCode));

                    //    resultList1 = _resultListDI.InsertUpdateResult("CBO.fnupdatecbocodeincboregistrationuserdetails", param1);
                    //}
                    //catch (Exception ex)
                    //{
                    //    _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operations, jStrings.ToString());
                    //    resultList.Message = ex.Message;
                    //    return resultList1;
                    //}
                //}
                //else
                //{
                //    return existresilt;
                //}
            //}
            return resultList;
        }
        public string GenerateRandomPassword()
        {
            var bytes = new byte[4];
            var rng = RandomNumberGenerator.Create();
            rng.GetBytes(bytes);
            uint random = BitConverter.ToUInt32(bytes, 0) % 100000000;
            return String.Format("{0:D8}", random);
        }
        public List<UserMenuModelUI> userMenuModellist = new List<UserMenuModelUI>();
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
                    var menus = JsonConvert.DeserializeObject<List<UserMenuAuditModelIDAM>>(responseString);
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


                    var parentMenus = menuListUI.Where(x => x.isParentMenu == true && x.title == "Audit").FirstOrDefault();
                    userMenuModellist.Add(parentMenus);
                    //foreach (var root in parentMenus)
                    var chiddata = BuildTreeIDAM(parentMenus, menuListUI);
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
    }
}
