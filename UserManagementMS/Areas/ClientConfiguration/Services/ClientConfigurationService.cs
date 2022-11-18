using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.WebUtilities;
using Newtonsoft.Json;
using SmartMaharashtra.Business.Common;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using UserManagementMS.Areas.AuditTrail.Model;
using UserManagementMS.Areas.ClientConfiguration.Interface;
using UserManagementMS.Areas.ClientConfiguration.Model;
using UserManagementMS.Areas.Login.Models;
using UserManagementMS.Areas.Master.Models;

namespace UserManagementMS.Areas.ClientConfiguration.Services
{
    public class ClientConfigurationService : IClientConfigurationService
    {
        public readonly IHttpClientFactory _httpClientFactory;
        public HttpClient _httpClient;
        private readonly string _baseUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl;
        ICustomLogger _customLogger;
        public ClientConfigurationService(ICustomLogger customLogger, IHttpClientFactory factory)
        {
            _httpClientFactory = factory;
            _customLogger = customLogger;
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
        public async Task<Result<string>> SaveUserData(UserModel userModel, string authToken, string tokenParameters)
        {
            List<string> clientRole = new List<string>();
            clientRole.Add("clientadmin");

            var apireqparameters = "{" +
                "\"username\":" + "\"" + userModel.username + "\"" +
                     ",\"enabled\":true" +
                     ",\"firstName\":" + "\"" + userModel.firstname + "\"" +
                     ",\"lastName\":" + "\"" + userModel.lastname + "\"";

            if (userModel.emailid != null)
                apireqparameters += ",\"email\":" + "\"" + userModel.emailid + "\"";

            if (userModel.mobileNo != null)
                apireqparameters += ",\"mobileno\":" + "\"" + userModel.mobileNo + "\"";

            apireqparameters += ",\"access\":" + "{\"maproles\":true" + ",\"manage\":true" + ",\"view\":true" + "}" +
            ",\"password\":" + "\"" + userModel.password + "\"" +
            ",\"clientRoles\":{\"realm-management\":[\"realm-admin\"]"; // for role creation need to add role realm-admin

            if (userModel.reqfrom == 0)
                apireqparameters += ",\"MASTER\":" + JsonConvert.SerializeObject(clientRole);

            //if (userModel.MASTER != null && userModel.MASTER.Count > 0)
            //    apireqparameters += ",\"NMDC_Rohan\":" + JsonConvert.SerializeObject(userModel.MASTER);

            if (userModel.NMDC != null && userModel.NMDC.Count > 0)
                apireqparameters += ",\"" + userModel.idam_realmid + "\":" + JsonConvert.SerializeObject(userModel.NMDC);

            /*if (userModel.AVLS != null && userModel.AVLS.Count > 0)
                apireqparameters += ",\"AVLS\":" + JsonConvert.SerializeObject(userModel.AVLS);

            if (userModel.AFCS != null && userModel.AFCS.Count > 0)
                apireqparameters += ",\"AFCS\":" + JsonConvert.SerializeObject(userModel.AFCS);

            if (userModel.PNS != null && userModel.PNS.Count > 0)
                apireqparameters += ",\"PNS\":" + JsonConvert.SerializeObject(userModel.PNS);*/

            //if (userModel.MASTER != null || userModel.AVLS != null)
            //    apireqparameters += "}";
            //else
            //    apireqparameters += "}";

            apireqparameters += "}}";

            var resultList = new Result<string>();
            var response = await CallPostAsyncAPI<Object>(authToken, "api/User/" + tokenParameters, JsonConvert.DeserializeObject(apireqparameters));
            //var response = await CallPostAsyncAPI<Object>(authToken, "/api/User/", JsonConvert.DeserializeObject(apireqparameters));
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
            var model = response.Content.ReadAsAsync<object>();
            resultList.Data = model.Result.ToString();
            resultList.IsSuccess = true;
            resultList.RowCount = 1;
            resultList.Message = "Successfully added";
            return resultList;
        }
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
        public async Task<Result<string>> UpdateUserData(UserModel userModel, string authToken, string tokenParameters)
        {
            List<string> clientRole = new List<string>();
            clientRole.Add("clientadmin");

            var apireqparameters = "{ \"ID\":" + "\"" + userModel.id + "\"" +
                ",\"username\":" + "\"" + userModel.username + "\"" +
                     ",\"enabled\":true" +
                     ",\"firstName\":" + "\"" + userModel.firstname + "\"";

            if (userModel.lastname != null && userModel.lastname != "")
                apireqparameters += ",\"lastName\":" + "\"" + userModel.lastname + "\"";
            else
                apireqparameters += ",\"lastName\":" + "\"\"";

            if (userModel.emailid != null)
                apireqparameters += ",\"email\":" + "\"" + userModel.emailid + "\"";

            if (userModel.mobileNo != null && userModel.mobileNo != "")
                apireqparameters += ",\"mobileno\":" + "\"" + userModel.mobileNo + "\"";

            apireqparameters += ",\"access\":" + "{\"maproles\":true" + ",\"manage\":true" + ",\"view\":true" + "}" +
                 ",\"clientRoles\":{\"realm-management\":[\"realm-admin\"]"; // for role creation need to add role realm-admin

            if (userModel.reqfrom == 0)
                apireqparameters += ",\"MASTER\":" + JsonConvert.SerializeObject(clientRole);

            if (userModel.NMDC != null && userModel.NMDC.Count > 0)
                apireqparameters += ",\"NMDC\":" + JsonConvert.SerializeObject(userModel.NMDC);

            if (userModel.MASTER != null && userModel.MASTER.Count > 0)
                apireqparameters += ",\"MASTER\":" + JsonConvert.SerializeObject(userModel.MASTER);

            if (userModel.AVLS != null && userModel.AVLS.Count > 0)
                apireqparameters += ",\"AVLS\":" + JsonConvert.SerializeObject(userModel.AVLS);

            if (userModel.AFCS != null && userModel.AFCS.Count > 0)
                apireqparameters += ",\"AFCS\":" + JsonConvert.SerializeObject(userModel.AFCS);

            if (userModel.PNS != null && userModel.PNS.Count > 0)
                apireqparameters += ",\"PNS\":" + JsonConvert.SerializeObject(userModel.PNS);

            apireqparameters += "}}";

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
            resultList.Message = "Successfully added";
            return resultList;
        }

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
    }
}
