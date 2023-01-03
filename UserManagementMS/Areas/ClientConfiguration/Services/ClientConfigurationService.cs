using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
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
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http.Results;
using UserManagementMS.Areas.AuditTrail.Model;
using UserManagementMS.Areas.ClientConfiguration.Interface;
using UserManagementMS.Areas.ClientConfiguration.Model;
using UserManagementMS.Areas.Login.Models;
using UserManagementMS.Areas.Master.Models;
using UserManagementMS.Areas.Shared;

namespace UserManagementMS.Areas.ClientConfiguration.Services
{
    public class ClientConfigurationService : IClientConfigurationService
    {
        private DataSet ds;
        public readonly IHttpClientFactory _httpClientFactory;
        public HttpClient _httpClient;
        private readonly string _baseUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl;
        private readonly string _baseMasterUrl = Constant.siteConfiguration.MasterAPIUrl;
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;
        //private readonly IUserEntityMaster _IUserEntityMaster;
        ICustomLogger _customLogger;
        public ClientConfigurationService(ICustomLogger customLogger, IHttpClientFactory factory, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList)
        {
            _httpClientFactory = factory;
            _customLogger = customLogger;
            //_IUserEntityMaster = IUserEntityMaster;
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database

        }

        public Result<string> FetchUsernameAndRealmFromEmail(string userName)
        {
            var resultList = new Result<string>();
            var response = CallGetAsyncAPI0<object>("api/Identity/FetchRealm?email=" + userName);
            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                resultList.Data = JsonConvert.SerializeObject(response);
                resultList.IsSuccess = true;
                resultList.Message = response.StatusCode.ToString();
                return resultList;
            }
            resultList.IsSuccess = false;
            resultList.Message = response.StatusCode.ToString();
            return resultList;
        }

        public Result<string> FetchRealmFromUsername(string userName)
        {
            var resultList = new Result<string>();
            try
            {
                Console.WriteLine("---inside FetchRealmFromUsername");
                var response = CallGetAsyncAPI0<object>("api/Identity/FetchRealmFromUsername?username=" + userName.ToLower());
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    resultList.Data = response.Content.ReadAsStringAsync().Result;
                    resultList.IsSuccess = true;
                    resultList.Message = response.StatusCode.ToString();
                    return resultList;
                }
                resultList.IsSuccess = false;
                resultList.Message = response.StatusCode.ToString();
            }
            catch (Exception ex)
            {
                Console.WriteLine("---Inside LoginWithIDAM" + ex.Message);
                Console.WriteLine("---Inside LoginWithIDAM" + ex.StackTrace);
                _customLogger.Errorlog("FetchRealmFromUsername", ex.StackTrace.ToString(), ex.Message.ToString(), "CallGetAsyncAPI0", JsonConvert.SerializeObject(ex.ToString()));

            }

            return resultList;
        }

        public async Task<Result<KeyCloakLoginResponseModel>> GenerateKeyCloakWebToken(string userName, string password, string realmid)
        {
            var resultList = new Result<KeyCloakLoginResponseModel>();
            KeyCloakLoginModel keyCloakLoginModel = new KeyCloakLoginModel();
            keyCloakLoginModel.realm_id = realmid;

            if (realmid == "master")
            {
                keyCloakLoginModel.client_id = "master";
            }
            else if (realmid == "Smart_Maharashtra")
            {
                keyCloakLoginModel.client_id = "Smart_Maharashtra";
            }
            else if (realmid == "NMDC_Stagging")
            {
                keyCloakLoginModel.client_id = "NMDC_Stagging";
            }
            else
            {
                keyCloakLoginModel.client_id = "MASTER";
            }
            //Get Client Secret based on client id and relam id of IDAM

            var clientSecret = keyCloakLoginModel.GetClientSecret(keyCloakLoginModel.realm_id, keyCloakLoginModel.client_id);

            if (clientSecret != "")
            {
                //keyCloakLoginModel.client_secret = "95bc489c-df3a-4f18-9665-26ca7e61e8ae";
                keyCloakLoginModel.client_secret = clientSecret;
                keyCloakLoginModel.grant_type = "password";
                keyCloakLoginModel.username = userName.ToLower();
                keyCloakLoginModel.password = password;
                //keyCloakLoginModel.email = password;

                KeyCloakLoginResponseModel responseObj = new KeyCloakLoginResponseModel();

                var jsonObj = JsonConvert.DeserializeObject(JsonConvert.SerializeObject(keyCloakLoginModel));
                var response = await CallPostAsyncAPI<object>("api/token/GenerateAccess", jsonObj);
                if (response.IsSuccessStatusCode)
                {
                    var contents = await response.Content.ReadAsStringAsync();
                    responseObj = JsonConvert.DeserializeObject<KeyCloakLoginResponseModel>(contents);
                    resultList.Data = responseObj;
                    resultList.Message = response.StatusCode.ToString();
                    return resultList;
                }
                resultList.Message = response.StatusCode.ToString();
                return resultList;
            }
            resultList.Message = StatusCodes.Status500InternalServerError.ToString();
            return resultList;
        }

        public async Task<Result<string>> SaveClient(string realmname, string displayName, string authToken)
        {
            var resultList = new Result<string>();
            var requestModel = new CreateClientRequestModel();
            requestModel.realmName = realmname;
            requestModel.displayName = displayName;
            requestModel.enabled = true;
            requestModel.userManagedAccessAllowed = true;
            requestModel.accessTokenLifespan = 1800; //in secs, default 30 mins
            requestModel.loginWithEmailAllowed = true;

            var jsonObj = JsonConvert.DeserializeObject(JsonConvert.SerializeObject(requestModel));
            var response = await CallPostAsyncAPI<object>(authToken, "api/Identity/CreateRealm/", jsonObj);
            if (!response.IsSuccessStatusCode)
            {
                resultList.Data = jsonObj.ToString();
                resultList.IsSuccess = false;
                //resultList.RowCount = lstClientModel.Client.Count;
                resultList.Message = "Conflict in adding client.";
                return resultList;
            }
            //return true;
            resultList.Data = JsonConvert.SerializeObject(requestModel);
            resultList.IsSuccess = true;
            //resultList.RowCount = lstClientModel.Client.Count;
            resultList.Message = "Successfully added";
            return resultList;
        }

        public async Task<Result<string>> SaveClientModules(ClientList lstClientModel, string authToken)
        {
            var resultList = new Result<string>();
            for (int i = 0; i < lstClientModel.Client.Count; i++)
            {
                var jsonObj = JsonConvert.DeserializeObject(JsonConvert.SerializeObject(lstClientModel.Client[i]));
                var response = await CallPostAsyncAPI<object>(authToken, "api/RoleMenu/CreateMenu/", jsonObj);
                if (!response.IsSuccessStatusCode)
                {
                    resultList.Data = jsonObj.ToString();
                    resultList.IsSuccess = false;
                    resultList.RowCount = lstClientModel.Client.Count;
                    resultList.Message = "Error in added";
                    return resultList;
                }
            }
            //return true;
            resultList.Data = JsonConvert.SerializeObject(lstClientModel);
            resultList.IsSuccess = true;
            resultList.RowCount = lstClientModel.Client.Count;
            resultList.Message = "Successfully added";
            return resultList;
        }

        public async Task<Result<string>> SaveRoleClientMenu(List<createmodulemaster> clientrolelist, string authToken)
        {
            var resultList = new Result<string>();
            for (int i = 0; i < clientrolelist.Count; i++)
            {
                var jsonObj = JsonConvert.DeserializeObject(JsonConvert.SerializeObject(clientrolelist[i]));
                //var jsonObj = JsonConvert.SerializeObject(clientrolelist);
                var response = await CallPostAsyncAPI<object>(authToken, "api/RoleMenu/CreateMenu", jsonObj);
                if (!response.IsSuccessStatusCode)
                {
                    resultList.Data = response.ToString();
                    resultList.IsSuccess = false;
                    //  resultList.RowCount = rolelist.role.Count;
                    resultList.Message = "Error in added";
                    return resultList;
                }
            }
            //return true;
            resultList.Data = JsonConvert.SerializeObject(clientrolelist);
            resultList.IsSuccess = true;
            //resultList.RowCount = rolelist.role.Count;
            resultList.Message = "Successfully added";
            return resultList;
        }

        public async Task<Result<string>> UpdateRoleClientMenu(List<savemodulemaster> clientrolelist, string authToken)
        {
            var resultList = new Result<string>();
            for (int i = 0; i < clientrolelist.Count; i++)
            {
                var jsonObj = JsonConvert.DeserializeObject(JsonConvert.SerializeObject(clientrolelist[i]));
                //var jsonObj = JsonConvert.SerializeObject(clientrolelist);
                var response = await CallPutAsyncAPI<object>(authToken, "api/RoleMenu/UpdateMenu", jsonObj);
                if (!response.IsSuccessStatusCode)
                {
                    resultList.Data = response.ToString();
                    resultList.IsSuccess = false;
                    //  resultList.RowCount = rolelist.role.Count;
                    resultList.Message = "Error in added";
                    return resultList;
                }
            }
            //return true;
            resultList.Data = JsonConvert.SerializeObject(clientrolelist);
            resultList.IsSuccess = true;
            //resultList.RowCount = rolelist.role.Count;
            resultList.Message = "Successfully udated";
            return resultList;
        }


        public async Task<Result<string>> SaveRoleMenu(List<Userroleassignment> rolelist, string authToken)
        {
            var resultList = new Result<string>();

            //var jsonObj = JsonConvert.DeserializeObject(JsonConvert.SerializeObject(rolelist));
            var jsonObj = JsonConvert.SerializeObject(rolelist);
            var response = await CallPostAsyncAPI<List<Userroleassignment>>(authToken, "api/rolemenu/createrolemappings/", rolelist);
            if (!response.IsSuccessStatusCode)
            {
                resultList.Data = response.ToString();
                resultList.IsSuccess = false;
                //  resultList.RowCount = rolelist.role.Count;
                resultList.Message = "An Internal Server Error Occured";
                return resultList;
            }

            //return true;
            resultList.Data = JsonConvert.SerializeObject(rolelist);
            resultList.IsSuccess = true;
            //resultList.RowCount = rolelist.role.Count;
            resultList.Message = "Successfully added";
            return resultList;
        }

        public async Task<Result<string>> SaveRoleClientChildMenu(List<createmodulemaster> clientrolelist, string authToken)
        {
            var resultList = new Result<string>();
            for (int i = 0; i < clientrolelist.Count; i++)
            {
                var jsonObj = JsonConvert.DeserializeObject(JsonConvert.SerializeObject(clientrolelist[i]));
                //var jsonObj = JsonConvert.SerializeObject(clientrolelist);
                var response = await CallPostAsyncAPI<object>(authToken, "api/RoleMenu/CreateMenu", jsonObj);
                if (!response.IsSuccessStatusCode)
                {
                    resultList.Data = response.ToString();
                    resultList.IsSuccess = false;
                    //  resultList.RowCount = rolelist.role.Count;
                    resultList.Message = "An Internal Server Error Occured";
                    return resultList;
                }
            }
            //return true;
            resultList.Data = JsonConvert.SerializeObject(clientrolelist);
            resultList.IsSuccess = true;
            //resultList.RowCount = rolelist.role.Count;
            resultList.Message = "Successfully added";
            return resultList;
        }

        public async Task<Result<string>> UpdateRoleMenu(List<UserroleassignmentUpdate> rolelist, string authToken)
        {
            var resultList = new Result<string>();

            //var jsonObj = JsonConvert.DeserializeObject(JsonConvert.SerializeObject(rolelist));
            var jsonObj = JsonConvert.SerializeObject(rolelist);
            var response = await CallPutAsyncAPI<List<UserroleassignmentUpdate>>(authToken, "api/rolemenu/UpdateRoleMappings/", rolelist);
            if (!response.IsSuccessStatusCode)
            {
                resultList.Data = response.ToString();
                resultList.IsSuccess = false;
                //  resultList.RowCount = rolelist.role.Count;
                resultList.Message = "An Internal Server Error Occured";
                return resultList;
            }

            //return true;
            resultList.Data = JsonConvert.SerializeObject(rolelist);
            resultList.IsSuccess = true;
            //resultList.RowCount = rolelist.role.Count;
            resultList.Message = "Successfully updated";
            return resultList;
        }


        public async Task<Result<string>> SaveClientSystems(ClientSystemList lstClientSystem, string authToken)
        {
            var resultList = new Result<string>();
            for (int i = 0; i < lstClientSystem.ClientSystem.Count; i++)
            {
                var jsonObj = JsonConvert.DeserializeObject(JsonConvert.SerializeObject(lstClientSystem.ClientSystem[i]));
                var response = await CallPostAsyncAPI<object>(authToken, "api/Client/", jsonObj);
                if (!response.IsSuccessStatusCode)
                {
                    resultList.Data = jsonObj.ToString();
                    resultList.IsSuccess = false;
                    resultList.RowCount = lstClientSystem.ClientSystem.Count;
                    resultList.Message = "Error in added";
                    return resultList;
                }
            }
            //return true;
            resultList.Data = JsonConvert.SerializeObject(lstClientSystem);
            resultList.IsSuccess = true;
            resultList.RowCount = lstClientSystem.ClientSystem.Count;
            resultList.Message = "Successfully added";
            return resultList;
        }
        //public async Task<Result<string>> SaveUserData(UserModel userModel, string authToken, string tokenParameters)
        //{
        //    List<string> clientRole = new List<string>();
        //    clientRole.Add("clientadmin");

        //    var apireqparameters = "{" +
        //        "\"username\":" + "\"" + userModel.username + "\"" +
        //             ",\"enabled\":true" +
        //             ",\"firstName\":" + "\"" + userModel.firstname + "\"" +
        //             ",\"lastName\":" + "\"" + userModel.lastname + "\"";

        //    if (userModel.emailid != null)
        //        apireqparameters += ",\"email\":" + "\"" + userModel.emailid + "\"";

        //    if (userModel.mobileNo != null)
        //        apireqparameters += ",\"mobileno\":" + "\"" + userModel.mobileNo + "\"";

        //    apireqparameters += ",\"access\":" + "{\"maproles\":true" + ",\"manage\":true" + ",\"view\":true" + "}" +
        //    ",\"password\":" + "\"" + userModel.password + "\"" +
        //    ",\"clientRoles\":{\"realm-management\":[\"realm-admin\"]"; // for role creation need to add role realm-admin

        //    if (userModel.reqfrom == 0)
        //        apireqparameters += ",\"MASTER\":" + JsonConvert.SerializeObject(clientRole);

        //    //if (userModel.MASTER != null && userModel.MASTER.Count > 0)
        //    //    apireqparameters += ",\"NMDC_Rohan\":" + JsonConvert.SerializeObject(userModel.MASTER);

        //    if (userModel.NMDC != null && userModel.NMDC.Count > 0)
        //        apireqparameters += ",\"" + userModel.idam_realmid + "\":" + JsonConvert.SerializeObject(userModel.NMDC);

        //    /*if (userModel.AVLS != null && userModel.AVLS.Count > 0)
        //        apireqparameters += ",\"AVLS\":" + JsonConvert.SerializeObject(userModel.AVLS);

        //    if (userModel.AFCS != null && userModel.AFCS.Count > 0)
        //        apireqparameters += ",\"AFCS\":" + JsonConvert.SerializeObject(userModel.AFCS);

        //    if (userModel.PNS != null && userModel.PNS.Count > 0)
        //        apireqparameters += ",\"PNS\":" + JsonConvert.SerializeObject(userModel.PNS);*/

        //    //if (userModel.MASTER != null || userModel.AVLS != null)
        //    //    apireqparameters += "}";
        //    //else
        //    //    apireqparameters += "}";

        //    apireqparameters += "}}";

        //    var resultList = new Result<string>();
        //    var response = await CallPostAsyncAPI<Object>(authToken, "api/User/" + tokenParameters, JsonConvert.DeserializeObject(apireqparameters));
        //    //var response = await CallPostAsyncAPI<Object>(authToken, "/api/User/", JsonConvert.DeserializeObject(apireqparameters));
        //    if (!response.IsSuccessStatusCode)
        //    {
        //        //var newRes = JsonConvert.DeserializeObject(response);
        //        resultList.Data = response.StatusCode.ToString();
        //        resultList.IsSuccess = false;
        //        resultList.RowCount = 1;

        //        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        //            resultList.Message = "Data Not exists";
        //        else if (response.StatusCode == System.Net.HttpStatusCode.Forbidden || response.StatusCode == System.Net.HttpStatusCode.BadRequest)
        //            resultList.Message = "Error while updating data";
        //        else if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
        //            resultList.Message = "Data already exists";
        //        else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        //            resultList.Message = "Session Expired";
        //        else if (response.StatusCode == System.Net.HttpStatusCode.InternalServerError)
        //            resultList.Message = "An Internal Server Error Occured";

        //        return resultList;
        //    }
        //    var model = response.Content.ReadAsAsync<object>();
        //    resultList.Data = model.Result.ToString();
        //    resultList.IsSuccess = true;
        //    resultList.RowCount = 1;
        //    resultList.Message = "Successfully added";
        //    return resultList;
        //}
        public async Task<Result<string>> UpdateClientSecurityMappingData(ClientSecurityMapping clientSecurityMappingModel, string authToken)
        {
            var apireqparameters = "{" +
                     "\"realmName\":" + "\"" + clientSecurityMappingModel.realmName + "\"" +
                     ",\"accessTokenLifespan\":" + Convert.ToInt64(clientSecurityMappingModel.accessTokenLifespan) +
                     ",\"bruteForceProtected\": true" +
                     ",\"failureFactor\":" + Convert.ToInt64(clientSecurityMappingModel.failureFactor) +
                     ",\"maxDeltaTimeSeconds\":" + Convert.ToInt64(clientSecurityMappingModel.maxDeltaTimeSeconds) +
                     ",\"actionLifespanInSeconds\":" + Convert.ToInt64(clientSecurityMappingModel.actionLifespanInSeconds) +
                    "}";

            var resultList = new Result<string>();
            var response = await CallPostAsyncAPI<Object>(authToken, "api/Identity/UpdateRealmSecurityParam", JsonConvert.DeserializeObject(apireqparameters));
            if (!response.IsSuccessStatusCode)
            {
                //var newRes = JsonConvert.DeserializeObject(response);
                resultList.Data = response.StatusCode.ToString();
                resultList.IsSuccess = false;
                resultList.RowCount = 1;
                resultList.Message = response.StatusCode.ToString();
                return resultList;
            }
            //var model = response.Content.ReadAsAsync<object>();
            resultList.Data = response.Content.ToString();
            resultList.IsSuccess = true;
            resultList.RowCount = 1;
            resultList.Message = "Successfully updated";
            return resultList;
        }
        //public async Task<Result<string>> UpdateUserData(UserModel userModel, string authToken, string tokenParameters)
        //{
        //    List<string> clientRole = new List<string>();
        //    clientRole.Add("clientadmin");

        //    var apireqparameters = "{ \"ID\":" + "\"" + userModel.id + "\"" +
        //        ",\"username\":" + "\"" + userModel.username + "\"" +
        //             ",\"enabled\":true" +
        //             ",\"firstName\":" + "\"" + userModel.firstname + "\"";

        //    if (userModel.lastname != null && userModel.lastname != "")
        //        apireqparameters += ",\"lastName\":" + "\"" + userModel.lastname + "\"";
        //    else
        //        apireqparameters += ",\"lastName\":" + "\"\"";

        //    if (userModel.emailid != null)
        //        apireqparameters += ",\"email\":" + "\"" + userModel.emailid + "\"";

        //    if (userModel.mobileNo != null && userModel.mobileNo != "")
        //        apireqparameters += ",\"mobileno\":" + "\"" + userModel.mobileNo + "\"";

        //    apireqparameters += ",\"access\":" + "{\"maproles\":true" + ",\"manage\":true" + ",\"view\":true" + "}" +
        //         ",\"clientRoles\":{\"realm-management\":[\"realm-admin\"]"; // for role creation need to add role realm-admin

        //    if (userModel.reqfrom == 0)
        //        apireqparameters += ",\"MASTER\":" + JsonConvert.SerializeObject(clientRole);

        //    if (userModel.NMDC != null && userModel.NMDC.Count > 0)
        //        apireqparameters += ",\"NMDC\":" + JsonConvert.SerializeObject(userModel.NMDC);

        //    if (userModel.MASTER != null && userModel.MASTER.Count > 0)
        //        apireqparameters += ",\"MASTER\":" + JsonConvert.SerializeObject(userModel.MASTER);

        //    if (userModel.AVLS != null && userModel.AVLS.Count > 0)
        //        apireqparameters += ",\"AVLS\":" + JsonConvert.SerializeObject(userModel.AVLS);

        //    if (userModel.AFCS != null && userModel.AFCS.Count > 0)
        //        apireqparameters += ",\"AFCS\":" + JsonConvert.SerializeObject(userModel.AFCS);

        //    if (userModel.PNS != null && userModel.PNS.Count > 0)
        //        apireqparameters += ",\"PNS\":" + JsonConvert.SerializeObject(userModel.PNS);

        //    apireqparameters += "}}";

        //    var resultList = new Result<string>();
        //    var response = await CallPutAsyncAPI<Object>(authToken, "api/User/" + tokenParameters, JsonConvert.DeserializeObject(apireqparameters));
        //    if (!response.IsSuccessStatusCode)
        //    {
        //        //var newRes = JsonConvert.DeserializeObject(response);
        //        resultList.Data = response.StatusCode.ToString();
        //        resultList.IsSuccess = false;
        //        resultList.RowCount = 1;
        //        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        //            resultList.Message = "Data Not exists";
        //        else if (response.StatusCode == System.Net.HttpStatusCode.Forbidden || response.StatusCode == System.Net.HttpStatusCode.BadRequest)
        //            resultList.Message = "Error while updating data";
        //        else if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
        //            resultList.Message = "Data already exists";
        //        else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        //            resultList.Message = "Session Expired";
        //        else if (response.StatusCode == System.Net.HttpStatusCode.InternalServerError)
        //            resultList.Message = "An Internal Server Error Occured";

        //        return resultList;
        //    }
        //    resultList.Data = JsonConvert.SerializeObject(response);
        //    resultList.IsSuccess = true;
        //    resultList.RowCount = 1;
        //    resultList.Message = "Successfully added";
        //    return resultList;
        //}

        public async Task<Result<string>> UpdateUserPassword(UserModel userModel, string authToken, string tokenParameters)
        {
            var apireqparameters = "{ \"ID\":" + "\"" + userModel.id + "\"" +
                     ",\"password\":" + "\"" + userModel.password + "\"";

            apireqparameters += "}";

            var resultList = new Result<string>();
            var response = await CallPutAsyncAPI<Object>(authToken, "api/User/" + tokenParameters, JsonConvert.DeserializeObject(apireqparameters));
            if (!response.IsSuccessStatusCode)
            {
                //var newRes = JsonConvert.DeserializeObject(response);
                resultList.Data = response.StatusCode.ToString();
                resultList.IsSuccess = false;
                resultList.RowCount = 1;
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    resultList.Message = "Data Not exists";
                else if (response.StatusCode == System.Net.HttpStatusCode.Forbidden || response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                    resultList.Message = "Error while updating data";
                else if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
                    resultList.Message = "Data already exists";
                else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    resultList.Message = "Session Expired";
                else if (response.StatusCode == System.Net.HttpStatusCode.InternalServerError)
                    resultList.Message = "An Internal Server Error Occured";

                return resultList;
            }
            resultList.Data = JsonConvert.SerializeObject(response);
            resultList.IsSuccess = true;
            resultList.RowCount = 1;
            resultList.Message = "Data Updated Successfully";
            return resultList;
        }
        public async Task<Result<string>> GetUserData(string authToken, string tokenParameters, string userName)
        {
            var resultList = new Result<string>();

            //var jsonObj = JsonConvert.DeserializeObject(JsonConvert.SerializeObject(lstClientSystem.ClientSystem[i]));
            string api_url_param = "";
            if (userName != "")
                api_url_param = "api/user/" + tokenParameters + "?Username=" + userName;
            else
                api_url_param = "api/identity/fetchusers?realmname=" + tokenParameters;

            var response = await CallGetAsyncAPI0<object>(authToken, api_url_param);

            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                resultList.Data = response.Content.ReadAsStringAsync().Result;
                resultList.IsSuccess = true;
            }

            else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                resultList.IsSuccess = false;
                resultList.Message = "Data Not exists";
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.Forbidden || response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                resultList.IsSuccess = false;
                resultList.Message = "Error while updating data";
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                resultList.IsSuccess = false;
                resultList.Message = "Session Expired";
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.InternalServerError)
            {
                resultList.IsSuccess = false;
                resultList.Message = "An Internal Server Error Occured";
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
                resultList.Message = "Data already exists";

            return resultList;
        }
        public async Task<Result<string>> GetRoleData(string authToken, string clientid)
        {
            var resultList = new Result<string>();

            //var jsonObj = JsonConvert.DeserializeObject(JsonConvert.SerializeObject(lstClientSystem.ClientSystem[i]));
            var response = await CallGetAsyncAPI0<object>(authToken, "api/RoleMenu/FetchRoleDetails?ClientID=" + clientid);

            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                resultList.Data = response.Content.ReadAsStringAsync().Result;
                resultList.IsSuccess = true;
            }

            else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                resultList.IsSuccess = false;
                resultList.Message = "Data Not exists";
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.Forbidden || response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                resultList.IsSuccess = false;
                resultList.Message = "Error while updating data";
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                resultList.IsSuccess = false;
                resultList.Message = "Session Expired";
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.InternalServerError)
            {
                resultList.IsSuccess = false;
                resultList.Message = "An Internal Server Error Occured";
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
                resultList.Message = "Data already exists";

            return resultList;
        }
        public async Task<Result<string>> GetRealmSecurityParam(string authToken, string realm_id)
        {
            var resultList = new Result<string>();

            var apireqparameters = "{ \"realmName\":" + "\"" + realm_id + "\"" + "}";

            var jsonObj = JsonConvert.DeserializeObject(apireqparameters);
            var response = await CallPostAsyncAPI<Object>(authToken, "api/Identity/FetchRealmSecurityParam", jsonObj);
            if (!response.IsSuccessStatusCode)
            {
                resultList.IsSuccess = false;
                resultList.Message = response.StatusCode.ToString();
            }
            else
            {
                resultList.IsSuccess = true;
                resultList.Message = "Successful";
            }
            var model = response.Content.ReadAsAsync<object>().Result;

            resultList.Data = JsonConvert.SerializeObject(model);
            return resultList;
        }
        //public async Task<Result<string>> GetRoleModules(string authToken)

        public async Task<Result<string>> GetEditRoleData(string authToken, string clientid, string roleid)
        {
            var resultList = new Result<string>();

            //var jsonObj = JsonConvert.DeserializeObject(JsonConvert.SerializeObject(lstClientSystem.ClientSystem[i]));
            var response = await CallGetAsyncAPI<object>(authToken, "api/RoleMenu/FetchRoleMenuMappingsofClient?ClientID=" + clientid + "&RoleID=" + roleid);

            resultList.Data = JsonConvert.SerializeObject(response);
            resultList.IsSuccess = true;
            //   resultList.RowCount = lstClientSystem.ClientSystem.Count;
            // resultList.Message = "Successfully added";
            return resultList;
        }

        public async Task<Result<string>> GetFetchClientRoleData(string authToken, string clientid, string realmid)
        {
            var resultList = new Result<string>();

            //var jsonObj = JsonConvert.DeserializeObject(JsonConvert.SerializeObject(lstClientSystem.ClientSystem[i]));
            var response = await CallGetAsyncAPI<object>(authToken, "api/RoleMenu/FetchClientMenus?ClientID=" + clientid + "&RealmID=" + realmid);

            resultList.Data = JsonConvert.SerializeObject(response);
            resultList.IsSuccess = true;
            //   resultList.RowCount = lstClientSystem.ClientSystem.Count;
            // resultList.Message = "Successfully added";
            return resultList;
        }

        public async Task<Result<string>> GetRoleModules(string authToken, string clientId)
        {
            var resultList = new Result<string>();

            var response = await CallGetAsyncAPI<object>(authToken, "api/rolemenu/FetchRoleDetails?ClientID=" + clientId);


            //return true;
            resultList.Data = JsonConvert.SerializeObject(response);
            resultList.IsSuccess = true;
            //   resultList.RowCount = lstClientSystem.ClientSystem.Count;
            //resultList.Message = "Successfully Get";
            return resultList;
        }

        public async Task<Result<string>> GetRoleMenuModules(string authToken, string clientid)
        {
            var resultList = new Result<string>();

            var response = await CallGetAsyncAPI<object>(authToken, "api/rolemenu/fetchclientmenus?ClientID=" + clientid);


            //return true;
            resultList.Data = JsonConvert.SerializeObject(response);
            resultList.IsSuccess = true;

            return resultList;
        }

        public async Task<Result<string>> GetUserRole(string authToken, string systemid)
        {
            var resultList = new Result<string>();

            var response = await CallGetAsyncAPI<object>(authToken, "api/RoleMenu/FetchRoleDetails?ClientID=" + systemid);


            //return true;
            resultList.Data = JsonConvert.SerializeObject(response);
            resultList.IsSuccess = true;

            return resultList;
        }

        public async Task<Result<string>> DeleteUserData(string authToken, string userid, string tokenParameters)
        {
            var resultList = new Result<string>();

            var response = await CallDeleteAsyncAPI<object>(authToken, "api/user/" + tokenParameters + "?UserID=" + userid);

            if (!response.IsSuccessStatusCode)
            {
                //var newRes = JsonConvert.DeserializeObject(response);
                resultList.Data = response.StatusCode.ToString();
                resultList.IsSuccess = false;
                resultList.RowCount = 1;
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    resultList.Message = "Data Not exists";
                else if (response.StatusCode == System.Net.HttpStatusCode.Forbidden || response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                    resultList.Message = "Error while updating data";
                else if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
                    resultList.Message = "Data already exists";
                else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    resultList.Message = "Session Expired";
                else if (response.StatusCode == System.Net.HttpStatusCode.InternalServerError)
                    resultList.Message = "An Internal Server Error Occured";

                return resultList;
            }
            resultList.Data = JsonConvert.SerializeObject(response);
            resultList.IsSuccess = true;
            resultList.RowCount = 1;
            resultList.Message = "Successfully deleted";
            return resultList;
        }

        public async Task<Result<string>> DeleteRoleData(List<Userroleassignment> DeleteRoleList, string authToken)
        {
            var resultList = new Result<string>();
            for (var i = 0; i < DeleteRoleList.Count; i++)
            {
                var response = await CallDeleteAsyncAPI<object>(authToken, "api/RoleMenu/DeleteRoleMapping?RoleMenuID=" + DeleteRoleList[i].RoleMenuId);
                if (!response.IsSuccessStatusCode)
                {
                    //var newRes = JsonConvert.DeserializeObject(response);
                    resultList.Data = response.StatusCode.ToString();
                    resultList.IsSuccess = false;
                    resultList.RowCount = 1;
                    resultList.Message = "Data already exists";
                    return resultList;
                }
            }
            resultList.Data = JsonConvert.SerializeObject(DeleteRoleList);
            resultList.IsSuccess = true;
            resultList.RowCount = 1;
            resultList.Message = "Successfully deleted";
            return resultList;
        }

        public async Task<Result<string>> DeleteClientRoleMenu(List<deleteModules> clientrolelist, string authToken)
        {
            var resultList = new Result<string>();

            for (int i = 0; i < clientrolelist.Count; i++)
            {
                var response = await CallDeleteAsyncAPI<object>(authToken, "api/RoleMenu/DeleteMenu?MenuID=" + clientrolelist[i].menuID);
                if (!response.IsSuccessStatusCode)
                {
                    //var newRes = JsonConvert.DeserializeObject(response);
                    resultList.Data = response.StatusCode.ToString();
                    resultList.IsSuccess = false;
                    resultList.RowCount = 1;
                    resultList.Message = "Data already exists";
                    return resultList;
                }
            }
            resultList.Data = JsonConvert.SerializeObject("Successfully deleted");
            resultList.IsSuccess = true;
            resultList.RowCount = 1;
            resultList.Message = "Successfully deleted";
            return resultList;
        }

        public async Task<Result<string>> DeleteRoleMenu(DeleteRole role, string authToken)
        {
            var resultList = new Result<string>();
            //var parameters = "{ \"ID\":" + "\"" + role.roleName + "\"" + "}";
            var jsonObj = JsonConvert.DeserializeObject(JsonConvert.SerializeObject(role));
            var response = await CallPostAsyncAPI<Object>(authToken, "api/RoleMenu/DeleteRole?roleName=" + role.roleName, null);
            if (!response.IsSuccessStatusCode)
            {
                //var newRes = JsonConvert.DeserializeObject(response);
                resultList.Data = response.StatusCode.ToString();
                resultList.IsSuccess = false;
                resultList.RowCount = 1;
                resultList.Message = "Data already exists";
                return resultList;
            }
            resultList.Data = JsonConvert.SerializeObject(response);
            resultList.IsSuccess = true;
            resultList.RowCount = 1;
            resultList.Message = "Successfully deleted";
            return resultList;
        }

        private async Task<HttpResponseMessage> CallPostAsyncAPI<T>(string accesstoken, string APIUrl, T request)
        {
            _httpClient = _httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri(_baseUrl);
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accesstoken);
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            return await _httpClient.PostAsJsonAsync<object>(APIUrl, request);
        }

        private async Task<HttpResponseMessage> CallPostQueryAsyncAPI<T>(string accesstoken, string APIUrl, T request)
        {
            _httpClient = _httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri(_baseUrl);
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accesstoken);
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            return await _httpClient.PostAsJsonAsync<object>(APIUrl, request);
        }
        private async Task<HttpResponseMessage> CallPostAsync<T>(string accesstoken, string APIUrl, List<Userroleassignment> request)
        {
            StringContent content = new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json");
            _httpClient = _httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri(_baseUrl);
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accesstoken);
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            return await _httpClient.PostAsync(APIUrl, content);
        }

        private async Task<HttpResponseMessage> CallPostAsyncAPI<T>(string APIUrl, T request)
        {
            _httpClient = _httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri(_baseUrl);
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            return await _httpClient.PostAsJsonAsync(APIUrl, request);
        }

        private async Task<T> CallGetAsyncAPI<T>(string accesstoken, string APIUrl)
        {
            _httpClient = _httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri(_baseUrl);
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accesstoken);
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            var response = await _httpClient.GetStreamAsync(APIUrl);
            using (var sread = new StreamReader(response))
            using (var jsonText = new JsonTextReader(sread))
            {
                var serialiser = new JsonSerializer();
                return serialiser.Deserialize<T>(jsonText);
            }
        }
        private async Task<HttpResponseMessage> CallGetAsyncAPI0<T>(string accesstoken, string APIUrl)
        {
            _httpClient = _httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri(_baseUrl);
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accesstoken);
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            var response = await _httpClient.GetAsync(APIUrl);
            //using (var sread = new StreamReader(response))
            //using (var jsonText = new JsonTextReader(sread))
            //{
            //    var serialiser = new JsonSerializer();
            //    return serialiser.Deserialize<T>(jsonText);
            //}
            return response;
        }
        private async Task<HttpResponseMessage> CallPutAsyncAPI<T>(string accesstoken, string APIUrl, T data)
        {
            _httpClient = _httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri(_baseUrl);
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accesstoken);
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            return await _httpClient.PutAsJsonAsync(APIUrl, data);
        }
        private async Task<HttpResponseMessage> CallDeleteAsyncAPI<T>(string accesstoken, string APIUrl)
        {
            _httpClient = _httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri(_baseUrl);
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accesstoken);
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            return await _httpClient.DeleteAsync(APIUrl);
        }

        private T CallGetAsyncAPI<T>(string APIUrl)
        {
            try
            {
                _httpClient = _httpClientFactory.CreateClient();
                _httpClient.BaseAddress = new Uri(_baseUrl);
                _httpClient.DefaultRequestHeaders.Accept.Clear();
                _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                var response = _httpClient.GetStreamAsync(APIUrl).Result;
                using (var sread = new StreamReader(response))
                using (var jsonText = new JsonTextReader(sread))
                {
                    var serialiser = new JsonSerializer();
                    return serialiser.Deserialize<T>(jsonText);
                }
            }
            catch (Exception ex)
            {
                string error = ex.ToString();
                var serialiser = new JsonSerializer();
                return serialiser.Deserialize<T>(null);
            }
        }

        private HttpResponseMessage CallGetAsyncAPI0<T>(string APIUrl)
        {
            try
            {
                Console.WriteLine("---inside HttpResponseMessage");

                HttpClient h = _httpClientFactory.CreateClient();
                h.BaseAddress = new Uri(_baseUrl);
                h.DefaultRequestHeaders.Accept.Clear();
                //_httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accesstoken);
                h.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                var response = h.GetAsync(APIUrl).Result;
                //using (var sread = new StreamReader(response))
                //using (var jsonText = new JsonTextReader(sread))
                //{
                //    var serialiser = new JsonSerializer();
                //    return serialiser.Deserialize<T>(jsonText);
                //}
                return response;
            }
            catch (Exception ex)
            {
                Console.WriteLine("---inside HttpResponseMessage" + ex.Message);
                Console.WriteLine("---inside HttpResponseMessage StackTrace:" + ex.StackTrace);
            }
            return null;
        }

        //public Task<Result<string>> SaveRoleMenu(List<Userroleassignment> rolelist, string authToken)
        //{
        //    throw new NotImplementedException();
        //}

        #region "Clientsystemmapping"
        public async Task<string> CreateNewToken()
        {
            KeyCloakLoginModel keyCloakLoginModel = new KeyCloakLoginModel();
            keyCloakLoginModel.grant_type = "password";
            keyCloakLoginModel.username = "bmtcsuperadmin";
            keyCloakLoginModel.password = "Bmtc@2021";
            keyCloakLoginModel.realm_id = "master";
            keyCloakLoginModel.client_id = "ITMS_Product";
            var clientSecret = keyCloakLoginModel.GetClientSecret(keyCloakLoginModel.realm_id, keyCloakLoginModel.client_id);
            keyCloakLoginModel.client_secret = clientSecret;

            KeyCloakLoginResponseModel responseObj = new KeyCloakLoginResponseModel();

            var jsonObj = JsonConvert.DeserializeObject(JsonConvert.SerializeObject(keyCloakLoginModel));
            var response = await CallPostAsyncAPI<object>("api/token/GenerateAccess", jsonObj);
            if (response.IsSuccessStatusCode)
            {
                var contents = await response.Content.ReadAsStringAsync();
                responseObj = JsonConvert.DeserializeObject<KeyCloakLoginResponseModel>(contents);
                return responseObj.accessToken;
            }
            return "";
        }


        public async Task<Result<string>> SaveClientSystems(ClientSystem ClientSystem, string authToken)
        {
            var resultList = new Result<string>();
            var jsonObj = JsonConvert.DeserializeObject(JsonConvert.SerializeObject(ClientSystem));
            var response = await CallPostAsyncAPI<object>(authToken, "api/Client/", jsonObj);
            if (!response.IsSuccessStatusCode && response.StatusCode == System.Net.HttpStatusCode.Conflict)
            {
                resultList.Data = jsonObj.ToString();
                resultList.IsSuccess = false;
                resultList.RowCount = 1;
                resultList.Message = "Conflict in adding system.";
            }
            else if (!response.IsSuccessStatusCode && response.StatusCode == System.Net.HttpStatusCode.Forbidden)
            {
                resultList.Data = jsonObj.ToString();
                resultList.IsSuccess = false;
                resultList.RowCount = 1;
                resultList.Message = "Session expired.";
            }
            else if (!response.IsSuccessStatusCode)
            {
                resultList.Data = jsonObj.ToString();
                resultList.IsSuccess = false;
                resultList.Message = "Error in added";
            }
            else
            {
                var model = response.Content.ReadAsAsync<object>();
                resultList.Data = model.Result.ToString();
                resultList.IsSuccess = true;
                resultList.RowCount = 1;
                resultList.Message = "Successfully added";
                if (ClientSystem.name.ToUpper() == "MASTER")
                {
                    RoleMasterModel roleMasterModel = new RoleMasterModel
                    {
                        id = null,
                        name = "clientadmin",
                        clientId = ClientSystem.name,
                        description = "",
                        oldname = null
                    };
                    var responserole = await SaveRole(roleMasterModel, authToken, ClientSystem.realmName);
                }
            }

            return resultList;
        }
        public async Task<Result<string>> UpdateClientSystems(ClientSystem ClientSystem, string authToken)
        {
            var resultList = new Result<string>();
            var jsonObj = JsonConvert.DeserializeObject(JsonConvert.SerializeObject(ClientSystem));
            var response = await CallPutAsyncAPI<object>(authToken, "api/Client/", jsonObj);
            if (!response.IsSuccessStatusCode && response.StatusCode == System.Net.HttpStatusCode.Conflict)
            {
                resultList.Data = jsonObj.ToString();
                resultList.IsSuccess = false;
                resultList.RowCount = 1;
                resultList.Message = "Conflict in adding system.";
            }
            else if (!response.IsSuccessStatusCode && response.StatusCode == System.Net.HttpStatusCode.Forbidden)
            {
                resultList.Data = jsonObj.ToString();
                resultList.IsSuccess = false;
                resultList.RowCount = 1;
                resultList.Message = "Session expired.";
            }
            else if (!response.IsSuccessStatusCode)
            {
                resultList.Data = jsonObj.ToString();
                resultList.IsSuccess = false;
                resultList.Message = "Error in update client system";
            }
            else
            {

                resultList.Data = JsonConvert.SerializeObject(ClientSystem);
                resultList.IsSuccess = true;
                resultList.RowCount = 1;
                resultList.Message = "Client system Successfully updated.";
            }
            return resultList;
        }

        #endregion


        public async Task<HttpResponseMessage> SaveRole(RoleMasterModel roleMasterModel, string authToken, string realmName = "")
        {
            roleMasterModel.description = string.IsNullOrEmpty(roleMasterModel.description) ? "" : roleMasterModel.description;
            var jsonObj = JsonConvert.DeserializeObject(JsonConvert.SerializeObject(roleMasterModel));
            var response = await CallPostAsyncAPI<object>(authToken, "api/RoleMenu/CreateRole" + (string.IsNullOrEmpty(realmName) ? "" : "?realmName=" + realmName), jsonObj);
            return response;
        }

        public async Task<HttpResponseMessage> UpdateRole(RoleMasterModel roleMasterModel, string authToken)
        {
            roleMasterModel.description = string.IsNullOrEmpty(roleMasterModel.description) ? "" : roleMasterModel.description;
            var jsonObj = JsonConvert.DeserializeObject(JsonConvert.SerializeObject(roleMasterModel));
            var response = await CallPostAsyncAPI<object>(authToken, "api/RoleMenu/UpdateRole?currentRoleName=" + roleMasterModel.oldname, jsonObj);
            return response;

            //if (!response.IsSuccessStatusCode && response.StatusCode == System.Net.HttpStatusCode.NotFound)
            //{
            //    resultList.Data = JsonConvert.SerializeObject(response);
            //    resultList.IsSuccess = false;
            //    resultList.Message = "Role not found";
            //    return BadRequest(UtilityHelper.SerializeObject(response));
            //}
            //else if (!response.IsSuccessStatusCode && response.StatusCode == System.Net.HttpStatusCode.Conflict)
            //{
            //    resultList.Data = JsonConvert.SerializeObject(response);
            //    resultList.IsSuccess = false;
            //    resultList.Message = "Role already exists.";
            //    return resultList;
            //}
            //else if (!response.IsSuccessStatusCode && response.StatusCode == System.Net.HttpStatusCode.Forbidden)
            //{
            //    resultList.Data = JsonConvert.SerializeObject(response);
            //    resultList.IsSuccess = false;
            //    resultList.Message = "Token is expired.";
            //    return resultList;
            //}
            //else if (!response.IsSuccessStatusCode && response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            //{
            //    resultList.Data = JsonConvert.SerializeObject(response);
            //    resultList.IsSuccess = false;
            //    resultList.Message = "You are not authorized to create role";
            //    return resultList;
            //}
            //else if (!response.IsSuccessStatusCode)
            //{
            //    resultList.Data = JsonConvert.SerializeObject(response);
            //    resultList.IsSuccess = false;
            //    resultList.Message = "Error in update Role";
            //}
            //else
            //{
            //    resultList.Data = JsonConvert.SerializeObject(response);
            //    resultList.IsSuccess = true;
            //    resultList.Message = "Role updated successfully";
            //}
            //return resultList;
        }

        private async Task<HttpResponseMessage> CallQueryPostAsyncAPI<T>(string accesstoken, string APIUrl, Dictionary<string, string> queryString, T data)
        {
            _httpClient = _httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri(_baseUrl);
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            var requestUri = QueryHelpers.AddQueryString(APIUrl, queryString);
            var request = new HttpRequestMessage(HttpMethod.Post, requestUri);
            request.Headers.Add("Accept", "application/json");
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accesstoken);
            request.Content = new StringContent(
                data.ToString(),
                Encoding.UTF8,
                "application/json"
            );
            return await _httpClient.SendAsync(request);
        }

        private async Task<HttpResponseMessage> CallQueryPostAsyncAPIRes<T>(string accesstoken, string APIUrl, Dictionary<string, string> queryString, T data)
        {
            _httpClient = _httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri(_baseUrl);
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            var requestUri = QueryHelpers.AddQueryString(APIUrl, queryString);
            var request = new HttpRequestMessage(HttpMethod.Post, requestUri);
            request.Headers.Add("Accept", "application/json");
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accesstoken);
            request.Content = new StringContent(
                data.ToString(),
                Encoding.UTF8,
                "application/json"
            );
            return await _httpClient.SendAsync(request);
            //var response = _httpClient.SendAsync(request).Result;
            //using (var sread = new StreamReader(response))
            //using (var jsonText = new JsonTextReader(sread))
            //{
            //    var serialiser = new JsonSerializer();
            //    return serialiser.Deserialize<T>(jsonText);
            //}
        }

        public async Task<HttpResponseMessage> DeleteRole(string roleName, string clientname, string roleId, string authToken)
        {

            var jsonObj = JsonConvert.DeserializeObject(JsonConvert.SerializeObject(new { roleName = roleName, roleId = roleId, clientname = clientname }));
            var queryString = new Dictionary<string, string>()
            {
                { "roleName", roleName },
                 { "roleId", roleId },
                { "clientId", clientname }
            };
            var response = await CallQueryPostAsyncAPI<object>(authToken, "api/RoleMenu/DeleteRole", queryString, jsonObj);
            return response;
        }

        public string CreateRole(RoleModel roleModel, string authToken, string refreshTokens)
        {
            //HttpResponseMessage httpResponse = new HttpResponseMessage();
            DataTable dt = new DataTable();

            //ds = new DataSet();
            //status = true;
            string Operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            //dbConnection = new BaseDataAccess();
            var requestRoleModel = new RequestRoleModel();
            requestRoleModel.clientId = roleModel.clientId;
            requestRoleModel.name = String.IsNullOrEmpty(roleModel.name) ? null : roleModel.name.Trim();
            requestRoleModel.description = String.IsNullOrEmpty(roleModel.description) ? null : roleModel.description.Trim();
            bool isRoleCreated = false;
            //var roleIdResponse = string.Empty;
            var jstring = JsonConvert.SerializeObject(requestRoleModel);
            try
            {
                string RoleAPIUrl = string.Empty;
                //var jsonObj = JsonConvert.SerializeObject(roleModel);
                if (!String.IsNullOrEmpty(roleModel.realmName))
                {
                    RoleAPIUrl = _baseUrl + "api/RoleMenu/CreateRole?realmName=" + roleModel.realmName;
                }
                else
                {
                    RoleAPIUrl = _baseUrl + "api/RoleMenu/CreateRole";
                }

                using (HttpClient createRole = new HttpClient())
                {
                    createRole.DefaultRequestHeaders.Accept.Clear();
                    createRole.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    HttpContent httpRoleContent = new StringContent(jstring, Encoding.UTF8, "application/json");
                    //Pass access token as authentication parameter .
                    createRole.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authToken);
                    // Validate user using email and password.Call Identity Management API .
                    //roleModel.menuModel = roleModel.menuModel.OrderBy(x => x.parentid).ToList();
                    HttpResponseMessage roleResponse = createRole.PostAsync(RoleAPIUrl, httpRoleContent).Result;
                    if (roleResponse.IsSuccessStatusCode)
                    {
                        isRoleCreated = true;
                        string roleIdResponse = roleResponse.Content.ReadAsStringAsync().Result.Replace("\"", "");
                        roleModel.roleID = roleIdResponse;
                        List<RoleMenuMapping> lstRequestMenuModel = new List<RoleMenuMapping>();
                        var RoleMenumappingUrl = _baseUrl + "api/RoleMenu/CreateRoleMappings";
                        //count of menus
                        for (int i = 0; i < roleModel.menuUIModel.Count; i++)
                        {
                            RoleMenuMapping requestMenuModel = new RoleMenuMapping();
                            requestMenuModel.RoleID = roleModel.roleID;
                            requestMenuModel.RoleName = String.IsNullOrEmpty(roleModel.name) ? null : roleModel.name.Trim();
                            requestMenuModel.IsParentMenu = roleModel.menuUIModel[i].isParentMenu;
                            requestMenuModel.MenuID = roleModel.menuUIModel[i].menuID;
                            requestMenuModel.MenuName = String.IsNullOrEmpty(roleModel.menuUIModel[i].menuName) ? null : roleModel.menuUIModel[i].menuName.Trim();
                            requestMenuModel.ParentMenuID = roleModel.menuUIModel[i].parentMenuID;
                            requestMenuModel.Permissions = roleModel.menuUIModel[i].Permissions;
                            requestMenuModel.MenuUrl = String.IsNullOrEmpty(roleModel.menuUIModel[i].menuUrl) ? null : roleModel.menuUIModel[i].menuUrl.Trim();
                            requestMenuModel.ImgUrl = String.IsNullOrEmpty(roleModel.menuUIModel[i].imgUrl) ? null : roleModel.menuUIModel[i].imgUrl.Trim();
                            requestMenuModel.DisplaySeqNo = roleModel.menuUIModel[i].displaySeqNo;
                            //var jsonObj = JsonConvert.DeserializeObject(JsonConvert.SerializeObject(requestMenuModel));
                            //var jsonObj = JsonConvert.SerializeObject(clientrolelist);

                            lstRequestMenuModel.Add(requestMenuModel);
                        }

                        var jsonMenuItem = JsonConvert.SerializeObject(lstRequestMenuModel);
                        using (HttpClient createRoleMenu = new HttpClient())
                        {
                            createRoleMenu.DefaultRequestHeaders.Accept.Clear();
                            createRoleMenu.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                            HttpContent httpRoleMenuContent = new StringContent(jsonMenuItem, Encoding.UTF8, "application/json");
                            //Pass access token as authentication parameter .
                            createRole.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authToken);
                            // Validate user using email and password.Call Identity Management API .
                            HttpResponseMessage roleMenuResponse = createRole.PostAsync(RoleMenumappingUrl, httpRoleMenuContent).Result;
                            if (roleMenuResponse.IsSuccessStatusCode)
                            {
                                string roleMappingResponse = roleMenuResponse.Content.ReadAsStringAsync().Result;
                            }
                        }

                        //var CreateRoleMasterUrl = _baseMasterUrl + "KeycloakRoleMaster/AddKeycloakRole";

                        KeycloakRoleModel keycloakRoleModel = new KeycloakRoleModel()
                        {
                            roleId = roleModel.roleID,
                            isParent = roleModel.isparent,
                            name = roleModel.name,
                            status = false,
                            parentroleId = roleModel.parent_role_id,
                            createdBy = roleModel.clientId,
                            createdon = DateTime.Now,
                            modifiedby = roleModel.clientId,
                            modifiedon = DateTime.Now
                        };
                        //var createrolemastermodel = JsonConvert.SerializeObject(keycloakRoleModel);
                        //using (HttpClient createRoleMaster = new HttpClient())
                        //{
                        //    createRole.DefaultRequestHeaders.Accept.Clear();
                        //    createRole.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                        //    createRole.DefaultRequestHeaders.Add("authToken", authToken);
                        //    createRole.DefaultRequestHeaders.Add("refreshToken", refreshTokens);
                        //    HttpContent httpRoleMasterContent = new StringContent(createrolemastermodel, Encoding.UTF8, "application/json");
                        //    //Pass access token as authentication parameter .                                                       
                        //    HttpResponseMessage roleMasterResponse = createRole.PostAsync(CreateRoleMasterUrl, httpRoleMasterContent).Result;
                        //    if (roleMasterResponse.IsSuccessStatusCode)
                        //    {
                        //        string roleMappingResponse = roleMasterResponse.Content.ReadAsStringAsync().Result;
                        //        return roleIdResponse;
                        //    }
                        //}
                        var param = new List<NpgsqlParameter>();

                        param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                        param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                        param.Add(_baseRepository.PrepareCommand("@p_role_id", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, keycloakRoleModel.roleId));
                        param.Add(_baseRepository.PrepareCommand("@p_is_parent", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, keycloakRoleModel.isParent));
                        param.Add(_baseRepository.PrepareCommand("@p_name", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, keycloakRoleModel.name));
                        param.Add(_baseRepository.PrepareCommand("@p_status", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, keycloakRoleModel.status));
                        param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, keycloakRoleModel.createdon));
                        param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, keycloakRoleModel.createdBy));
                        param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, keycloakRoleModel.modifiedon));
                        param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, keycloakRoleModel.modifiedby));
                        if (keycloakRoleModel.parentroleId != null)
                        {
                            param.Add(_baseRepository.PrepareCommand("@p_parent_role_id", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, keycloakRoleModel.parentroleId));
                        }
                        else
                        {
                            param.Add(_baseRepository.PrepareCommand("@p_parent_role_id", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, DBNull.Value));
                        }
                        var resultList = _resultListDI.InsertUpdateResult("usermanagement.parentRolemappingcrud_v1", param);
                        //string roleMappingResponse = roleMasterResponse.Content.ReadAsStringAsync().Result;
                        if (resultList.Data.Rows[0]["flag"] != null && (Convert.ToInt32(resultList.Data.Rows[0]["flag"])) == 1)
                        {
                            return roleIdResponse;
                        }

                    }


                }

            }
            catch (Exception ex)
            {
                RollBackRoleAndMenus(roleModel, authToken);

            }
            return "Failure";

            //var jsonObj = JsonConvert.DeserializeObject(JsonConvert.SerializeObject(new { roleName = roleName, roleId = roleId, clientname = clientname }));
            //var queryString = new Dictionary<string, string>()
            //{
            //    { "roleName", roleName },
            //     { "roleId", roleId },
            //    { "clientId", clientname }
            //};
            //var response = await CallQueryPostAsyncAPI<object>(authToken, "api/RoleMenu/DeleteRole", queryString, jsonObj);
            //return response;
        }
        public bool RollBackRoleAndMenus(RoleModel roleModel, string authToken)
        {
            string RoleRollBackAPIUrl = _baseUrl + "api/RoleMenu/DeleteRole?roleName=" + roleModel.name + "&roleID=" + roleModel.roleID;
            using (HttpClient rollbackRole = new HttpClient())
            {
                rollbackRole.DefaultRequestHeaders.Accept.Clear();
                rollbackRole.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                rollbackRole.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authToken);
                HttpContent httpContent = new StringContent(JsonConvert.SerializeObject(roleModel), Encoding.UTF8, "application/json");
                HttpResponseMessage roleDeleteResponse = rollbackRole.PostAsync(RoleRollBackAPIUrl, httpContent).Result;
                if (roleDeleteResponse.IsSuccessStatusCode)
                {
                    return true;
                }
            }


            return false;

        }

        public string UpdateRole(RoleModel roleModel, string currentRoleName, string authToken, string refreshTokens)
        {

            DataTable dt = new DataTable();

            ds = new DataSet();
            string Operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var requestRoleModel = new RequestRoleModel();
            requestRoleModel.roleID = roleModel.roleID;
            requestRoleModel.clientId = roleModel.clientId;
            requestRoleModel.name = String.IsNullOrEmpty(roleModel.name) ? null : roleModel.name.Trim();
            requestRoleModel.description = String.IsNullOrEmpty(roleModel.description) ? null : roleModel.description.Trim();
            //var roleIdResponse = string.Empty;
            var jstring = JsonConvert.SerializeObject(requestRoleModel);
            try
            {
                //var jsonObj = JsonConvert.SerializeObject(roleModel);
                string RoleAPIUrl = _baseUrl + "api/RoleMenu/UpdateRole?currentRoleName=" + currentRoleName;
                using (HttpClient createRole = new HttpClient())
                {
                    createRole.DefaultRequestHeaders.Accept.Clear();
                    createRole.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    HttpContent httpRoleContent = new StringContent(jstring, Encoding.UTF8, "application/json");
                    //Pass access token as authentication parameter .
                    createRole.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authToken);
                    // Validate user using email and password.Call Identity Management API .
                    //roleModel.menuModel = roleModel.menuModel.OrderBy(x => x.parentid).ToList();
                    HttpResponseMessage roleResponse = createRole.PostAsync(RoleAPIUrl, httpRoleContent).Result;
                    if (roleResponse.IsSuccessStatusCode)
                    {
                        //string roleIdResponse = roleResponse.Content.ReadAsStringAsync().Result.Replace("\"", "");
                        List<RoleMenuMapping> lstUpdateRequestMenuModel = new List<RoleMenuMapping>();
                        List<MenuModel> updateRoleList = roleModel.menuUIModel.Where(item => item.RoleMenuID > 0).ToList();
                        List<MenuModel> createRoleList = roleModel.menuUIModel.Where(item => item.RoleMenuID == 0).ToList();
                        //createapi to create new menus
                        List<RoleMenuMapping> lstRequestMenuModel = new List<RoleMenuMapping>();
                        var RoleMenumappingCreateUrl = _baseUrl + "api/RoleMenu/CreateRoleMappings";
                        for (int i = 0; i < createRoleList.Count; i++)
                        {
                            RoleMenuMapping requestMenuModel = new RoleMenuMapping();
                            requestMenuModel.RoleID = roleModel.roleID;
                            requestMenuModel.RoleMenuID = createRoleList[i].RoleMenuID;
                            requestMenuModel.RoleName = String.IsNullOrEmpty(roleModel.name) ? null : roleModel.name.Trim();
                            requestMenuModel.IsParentMenu = createRoleList[i].isParentMenu;
                            requestMenuModel.MenuID = createRoleList[i].menuID;
                            requestMenuModel.MenuName = String.IsNullOrEmpty(createRoleList[i].menuName) ? null : createRoleList[i].menuName.Trim();
                            requestMenuModel.ParentMenuID = createRoleList[i].parentMenuID;
                            requestMenuModel.Permissions = createRoleList[i].Permissions;
                            requestMenuModel.MenuUrl = String.IsNullOrEmpty(createRoleList[i].menuUrl) ? null : createRoleList[i].menuUrl.Trim();
                            requestMenuModel.ImgUrl = String.IsNullOrEmpty(createRoleList[i].imgUrl) ? null : createRoleList[i].imgUrl.Trim();
                            requestMenuModel.DisplaySeqNo = createRoleList[i].displaySeqNo;
                            //var jsonObj = JsonConvert.DeserializeObject(JsonConvert.SerializeObject(requestMenuModel));
                            //var jsonObj = JsonConvert.SerializeObject(clientrolelist);

                            lstRequestMenuModel.Add(requestMenuModel);
                        }

                        var jsonCreateMenuItem = JsonConvert.SerializeObject(lstRequestMenuModel);
                        using (HttpClient createRoleMenu = new HttpClient())
                        {
                            createRoleMenu.DefaultRequestHeaders.Accept.Clear();
                            createRoleMenu.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                            HttpContent httpRoleMenuContent = new StringContent(jsonCreateMenuItem, Encoding.UTF8, "application/json");
                            //Pass access token as authentication parameter .
                            createRole.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authToken);
                            // Validate user using email and password.Call Identity Management API .
                            HttpResponseMessage roleMenuResponse = createRole.PostAsync(RoleMenumappingCreateUrl, httpRoleMenuContent).Result;
                            if (roleMenuResponse.IsSuccessStatusCode)
                            {
                                //return roleMenuResponse.Content.ReadAsStringAsync().Result;
                            }
                        }

                        //update api to update existing menus
                        var RoleMenumappingUrl = _baseUrl + "api/RoleMenu/UpdateRoleMappings";
                        for (int i = 0; i < updateRoleList.Count; i++)
                        {
                            RoleMenuMapping requestMenuModel = new RoleMenuMapping();
                            requestMenuModel.RoleID = roleModel.roleID;
                            requestMenuModel.RoleMenuID = updateRoleList[i].RoleMenuID;
                            requestMenuModel.RoleName = roleModel.name;
                            requestMenuModel.IsParentMenu = updateRoleList[i].isParentMenu;
                            requestMenuModel.MenuID = updateRoleList[i].menuID;
                            requestMenuModel.MenuName = updateRoleList[i].menuName;
                            requestMenuModel.ParentMenuID = updateRoleList[i].parentMenuID;
                            requestMenuModel.Permissions = updateRoleList[i].Permissions;
                            requestMenuModel.MenuUrl = updateRoleList[i].menuUrl;
                            requestMenuModel.ImgUrl = updateRoleList[i].imgUrl;
                            requestMenuModel.DisplaySeqNo = updateRoleList[i].displaySeqNo;
                            //var jsonObj = JsonConvert.DeserializeObject(JsonConvert.SerializeObject(requestMenuModel));
                            //var jsonObj = JsonConvert.SerializeObject(clientrolelist);

                            lstUpdateRequestMenuModel.Add(requestMenuModel);
                        }


                        var jsonMenuItem = JsonConvert.SerializeObject(lstUpdateRequestMenuModel);
                        using (HttpClient createRoleMenu = new HttpClient())
                        {
                            createRoleMenu.DefaultRequestHeaders.Accept.Clear();
                            createRoleMenu.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                            HttpContent httpRoleMenuContent = new StringContent(jsonMenuItem, Encoding.UTF8, "application/json");
                            //Pass access token as authentication parameter .
                            createRole.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authToken);
                            // Validate user using email and password.Call Identity Management API .
                            HttpResponseMessage roleMenuResponse = createRole.PutAsync(RoleMenumappingUrl, httpRoleMenuContent).Result;
                            if (roleMenuResponse.IsSuccessStatusCode)
                            {

                                //var CreateRoleMasterUrl = _baseMasterUrl + "KeycloakRoleMaster/UpdateKeycloakRole";
                                KeycloakRoleModel obj = new KeycloakRoleModel()
                                {
                                    roleId = roleModel.roleID,
                                    isParent = roleModel.isparent,
                                    name = roleModel.name,
                                    status = false,
                                    parentroleId = roleModel.parent_role_id,
                                    createdBy = roleModel.clientId,
                                    createdon = DateTime.Now,
                                    modifiedby = roleModel.clientId,
                                    modifiedon = DateTime.Now
                                };
                                //var createrolemastermodel = JsonConvert.SerializeObject(keycloakRoleModel);
                                //using (HttpClient createRoleMaster = new HttpClient())
                                //{
                                //    createRole.DefaultRequestHeaders.Accept.Clear();
                                //    createRole.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                                //    createRole.DefaultRequestHeaders.Add("authToken", authToken);
                                //    createRole.DefaultRequestHeaders.Add("refreshToken", refreshTokens);
                                //    HttpContent httpRoleMasterContent = new StringContent(createrolemastermodel, Encoding.UTF8, "application/json");
                                //    //Pass access token as authentication parameter .                                                       
                                //    HttpResponseMessage roleMasterResponse = createRole.PostAsync(CreateRoleMasterUrl, httpRoleMasterContent).Result;
                                //    if (roleMasterResponse.IsSuccessStatusCode)
                                //    {
                                //        string roleMappingResponse = roleMasterResponse.Content.ReadAsStringAsync().Result;

                                //    }
                                //}
                                var param = new List<NpgsqlParameter>();

                                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
                                param.Add(_baseRepository.PrepareCommand("@p_role_id", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.roleId));
                                param.Add(_baseRepository.PrepareCommand("@p_is_parent", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isParent));
                                param.Add(_baseRepository.PrepareCommand("@p_name", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.name));
                                param.Add(_baseRepository.PrepareCommand("@p_status", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.status));
                                param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now)); //Convert.ToDateTime(obj.createdon).ToString("dd-MM-yyyy")
                                param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.createdBy));
                                param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));
                                param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.modifiedby));
                                if (obj.parentroleId != null)
                                {
                                    param.Add(_baseRepository.PrepareCommand("@p_parent_role_id", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.parentroleId));
                                }
                                else
                                {
                                    param.Add(_baseRepository.PrepareCommand("@p_parent_role_id", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, DBNull.Value));
                                }

                                var resultList = _resultListDI.InsertUpdateResult("usermanagement.parentRolemappingcrud_v1", param);
                                if (resultList.Data.Rows[0]["flag"] != null && (Convert.ToInt32(resultList.Data.Rows[0]["flag"])) == 1)
                                {
                                    return roleMenuResponse.Content.ReadAsStringAsync().Result;
                                }
                            }
                        }



                    }


                }

            }
            catch (Exception ex)
            {
                //CDA.Errorlog(page, Convert.ToString(ex.StackTrace), Convert.ToString(ex.Message), Operation, Convert.ToString(jstring));
                //status = false;
            }
            return "Failure";
        }

        public string GetAllMenuMaster(string ClientID, string RealmID, string authToken)
        {
            bool status;
            string menuTree = null;
            // TO do API call to fetch Menu deta
            var clientFetchMenuUrl = _baseUrl + "api/RoleMenu/FetchRoleMenuMappingsofClientUser";
            //var clientFetchMenuUrl = "https://localhost:44332/api/RoleMenu/FetchClientMenus?ClientID=New_client2&RealmID=New_client2";
            using (HttpClient fetchClientMenus = new HttpClient())
            {

                fetchClientMenus.DefaultRequestHeaders.Accept.Clear();
                fetchClientMenus.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                //Pass access token as authentication parameter .
                fetchClientMenus.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authToken);
                // Validate user using email and password.Call Identity Management API .
                HttpResponseMessage roleMenuResponse = fetchClientMenus.GetAsync(clientFetchMenuUrl).Result;
                if (roleMenuResponse.IsSuccessStatusCode)
                {

                    //var menus = Conversion.ConvertJSonToObject<List<OrgStructureModel>>(dt).ToList();
                    //var serObj = JsonConvert.SerializeObject(roleMenuResponse.Content.ReadAsStringAsync().Result);
                    var responseString = roleMenuResponse.Content.ReadAsStringAsync().Result.Replace("null", "0");
                    var menus = JsonConvert.DeserializeObject<List<UserManagementModel>>(responseString);
                    //var parentMenus = menus.Where(x => x.isparent && x.parentseqno == 0);
                    var parentMenus = menus.Where(x => x.isParentMenu && x.parentMenuID == 0);
                    foreach (var root in parentMenus)
                        BuildTree(root, menus);
                    menuTree = JsonConvert.SerializeObject(parentMenus, Formatting.Indented);
                    //dynamic json = JsonConvert.DeserializeObject(menuTree);
                    status = true;
                }
                else
                {
                    status = false;
                }

            }

            if (status == false)
            {
                menuTree = Convert.ToString(HttpStatusCode.InternalServerError);
            }
            //httpResponse.Content = new StringContent(JsonConvert.SerializeObject(menuTree));
            return menuTree;
        }

        public string FetchRoleMenuMappingsofClient(string ClientID, string RoleID, string authToken)
        {
            bool status;
            //string authToken = Request.Headers["authToken"].ToString();
            string menuTree = null;
            // TO do API call to fetch Menu deta
            var clientFetchMenuUrl = _baseUrl + "api/RoleMenu/FetchRoleMenuMappingsofClient?ClientID=" + ClientID + "&RoleID=" + RoleID;
            using (HttpClient fetchClientMenus = new HttpClient())
            {

                fetchClientMenus.DefaultRequestHeaders.Accept.Clear();
                fetchClientMenus.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                //Pass access token as authentication parameter .
                fetchClientMenus.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authToken);
                // Validate user using email and password.Call Identity Management API .
                HttpResponseMessage roleMenuResponse = fetchClientMenus.GetAsync(clientFetchMenuUrl).Result;
                if (roleMenuResponse.IsSuccessStatusCode)
                {

                    //var menus = Conversion.ConvertJSonToObject<List<OrgStructureModel>>(dt).ToList();
                    //var serObj = JsonConvert.SerializeObject(roleMenuResponse.Content.ReadAsStringAsync().Result);
                    var responseString = roleMenuResponse.Content.ReadAsStringAsync().Result.Replace("null", "0");
                    var menus = JsonConvert.DeserializeObject<List<UserManagementModel>>(responseString);
                    //var parentMenus = menus.Where(x => x.isparent && x.parentseqno == 0);
                    var parentMenus = menus.Where(x => x.isParentMenu && x.parentMenuID == 0);
                    foreach (var root in parentMenus)
                        BuildTree(root, menus);
                    menuTree = JsonConvert.SerializeObject(parentMenus, Formatting.Indented);
                    //dynamic json = JsonConvert.DeserializeObject(menuTree);
                    status = true;
                }
                else
                {
                    status = false;
                }

            }

            if (status == false)
            {
                menuTree = Convert.ToString((int)HttpStatusCode.InternalServerError);
            }
            return menuTree;
        }

        public IEnumerable<UserManagementModel> BuildTree(UserManagementModel current, List<UserManagementModel> allItems)
        {
            var childs = allItems.Where(c => c.parentMenuID == current.menuID).ToArray();
            foreach (var child in childs)
            {
                child.items = BuildTree(child, allItems);
            }
            current.items = childs;
            return childs;
            // return "";
        }

        #region Create User
        public string CreateUser(UserModel userModel, string authToken, string refreshTokens)
        {

            DataTable dt = new DataTable();

            ds = new DataSet();
            string Operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var jstring = JsonConvert.SerializeObject(userModel);
            try
            {
                //foreach (var item in userModel.id)
                //{ 
                //var jsonObj = JsonConvert.SerializeObject(userModel);
                string UserAPIUrl = _baseUrl + "api/User/" + userModel.realmName;
                using (HttpClient createUser = new HttpClient())
                {
                    createUser.DefaultRequestHeaders.Accept.Clear();
                    createUser.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    HttpContent httpUserContent = new StringContent(jstring, Encoding.UTF8, "application/json");
                    //Pass access token as authentication parameter .
                    createUser.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authToken);
                    // Validate user using email and password.Call Identity Management API .
                    HttpResponseMessage UserResponse = createUser.PostAsync(UserAPIUrl, httpUserContent).Result;

                    UserEntityModel keycloakRoleModel = new UserEntityModel()
                    {
                        user_entity_Master_id = 0,
                        user_entity_id = UserResponse.Content.ReadAsStringAsync().Result.Replace("\"", ""),
                        role_id = userModel.rolesId,
                        email = userModel.Email,
                        email_constraint = userModel.Email,
                        email_verified = false,
                        enabled = true,
                        federation_link = "",
                        first_name = userModel.firstName,
                        last_name = userModel.lastName,
                        realm_id = userModel.realmName,
                        username = userModel.username,
                        clientid = userModel.clientid,
                        isclientadmin = false

                    };
                    //var createrolemastermodel = JsonConvert.SerializeObject(keycloakRoleModel);
                    //var CreateUserMasterUrl = _baseMasterUrl + "UserEntityMaster/AddUserMasterData";
                    if (UserResponse.IsSuccessStatusCode)
                    {

                        userModel.menuUIModel.ForEach(x => x.userID = UserResponse.Content.ReadAsStringAsync().Result.Replace("\"", ""));
                        using (HttpClient createUserMenuMapping = new HttpClient())
                        {
                            var jMenuString = JsonConvert.SerializeObject(userModel.menuUIModel);
                            string UserMenuMappingAPIUrl = _baseUrl + "api/RoleMenu/CreateCustomUserMenuMappings";
                            createUserMenuMapping.DefaultRequestHeaders.Accept.Clear();
                            createUserMenuMapping.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                            HttpContent httpUserMenuContent = new StringContent(jMenuString, Encoding.UTF8, "application/json");
                            //Pass access token as authentication parameter .
                            createUserMenuMapping.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authToken);
                            // Validate user using email and password.Call Identity Management API .
                            HttpResponseMessage UserMenuResponse = createUserMenuMapping.PostAsync(UserMenuMappingAPIUrl, httpUserMenuContent).Result;

                        }

                        var param = new List<NpgsqlParameter>();

                        param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                        param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                        param.Add(_baseRepository.PrepareCommand("@p_user_entity_master_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                        param.Add(_baseRepository.PrepareCommand("@p_user_entity_id", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, keycloakRoleModel.user_entity_id));
                        param.Add(_baseRepository.PrepareCommand("@p_role_id", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, keycloakRoleModel.role_id));
                        param.Add(_baseRepository.PrepareCommand("@p_email", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, keycloakRoleModel.email));
                        param.Add(_baseRepository.PrepareCommand("@p_email_constraint", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, keycloakRoleModel.email_constraint));
                        param.Add(_baseRepository.PrepareCommand("@p_email_verified", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, keycloakRoleModel.email_verified));
                        param.Add(_baseRepository.PrepareCommand("@p_enabled", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, keycloakRoleModel.enabled));
                        param.Add(_baseRepository.PrepareCommand("@p_federation_link", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, keycloakRoleModel.federation_link));
                        param.Add(_baseRepository.PrepareCommand("@p_first_name", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, keycloakRoleModel.first_name));
                        param.Add(_baseRepository.PrepareCommand("@p_last_name", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, keycloakRoleModel.last_name));
                        param.Add(_baseRepository.PrepareCommand("@p_realm_id", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, keycloakRoleModel.realm_id));
                        param.Add(_baseRepository.PrepareCommand("@p_username", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, keycloakRoleModel.username));
                        param.Add(_baseRepository.PrepareCommand("@p_isclientadmin", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, keycloakRoleModel.isclientadmin));
                        param.Add(_baseRepository.PrepareCommand("@p_clientid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, keycloakRoleModel.clientid));
                        var resultList = _resultListDI.InsertUpdateResult("usermanagement.usermastercrud_v1", param);
                        //using (HttpClient createUserMaster = new HttpClient())
                        //{
                        //    createUserMaster.DefaultRequestHeaders.Accept.Clear();
                        //    createUserMaster.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                        //    createUserMaster.DefaultRequestHeaders.Add("authToken", authToken);
                        //    createUserMaster.DefaultRequestHeaders.Add("refreshToken", refreshTokens);
                        //    HttpContent httpRoleMasterContent = new StringContent(createrolemastermodel, Encoding.UTF8, "application/json");
                        //    //Pass access token as authentication parameter .                                                       
                        //    HttpResponseMessage roleMasterResponse = createUserMaster.PostAsync(CreateUserMasterUrl, httpRoleMasterContent).Result;
                        //    if (roleMasterResponse.IsSuccessStatusCode)
                        //    {
                        //        string roleMappingResponse = roleMasterResponse.Content.ReadAsStringAsync().Result;
                        //    }
                        //}
                        return UserResponse.Content.ReadAsStringAsync().Result;

                    }


                }

                //}
            }
            catch (Exception ex)
            {
                //CDA.Errorlog(page, Convert.ToString(ex.StackTrace), Convert.ToString(ex.Message), Operation, Convert.ToString(jstring));
                return "Failure";
            }
            return "Failure";
        }
        #endregion
    }
}
