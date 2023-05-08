using SmartMaharashtra.Business.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;
using ServiceStack;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.IdentityModel.Tokens.Jwt;

namespace MasterMS.Areas.Master.Models
{
    public class CustomeAuthorization : Attribute, IAuthorizationFilter
    {
        private readonly string _baseUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl;
        private readonly string _baseUsermanagementAPIUrl = Constant.siteConfiguration.UsermanagementAPIUrl;

        public void OnAuthorization(AuthorizationFilterContext filterContext)
        {

            try
            {
                if (filterContext != null)
                {
                    //To get token from header  By Sunny Raval 13 - 10 - 2020
                    Microsoft.Extensions.Primitives.StringValues authTokens;
                    Microsoft.Extensions.Primitives.StringValues refreshTokens;
                    filterContext.HttpContext.Request.Headers.TryGetValue("authToken", out authTokens);
                    filterContext.HttpContext.Request.Headers.TryGetValue("refreshToken", out refreshTokens);

                    // assign tokan value to variable  By Sunny Raval 13 - 10 - 2020
                    var _token = authTokens.FirstOrDefault();
                    var re_token = refreshTokens.FirstOrDefault();
                    if (!string.IsNullOrEmpty(_token) && !string.IsNullOrEmpty(re_token))
                    {
                        ClsTokenValidationinfo tokenvaidationinfo = new ClsTokenValidationinfo();
                        string authToken = _token;

                        tokenvaidationinfo = IsValidToken(authToken, re_token); //IsValidToken() is method to call identity server api to check given token is valid or not.
                        if (authToken != null)
                        {
                            if (tokenvaidationinfo != null && tokenvaidationinfo.result == true) // 
                            {
                                // pass token as response in header.
                                //filterContext.HttpContext.Response.Headers.Add("authToken", tokenvaidationinfo.accessToken);
                                //filterContext.HttpContext.Response.Headers.Add("refreshToken", tokenvaidationinfo.refreshToken);
                                //filterContext.HttpContext.Response.Headers.Add("AuthStatus", "Authorized");
                                //filterContext.HttpContext.Response.Headers.Add("storeAccessiblity", "Authorized");
                                if (tokenvaidationinfo.accessToken != authToken && tokenvaidationinfo.accessToken != null)
                                {
                                    var headers = filterContext.HttpContext.Response.GetTypedHeaders();
                                    headers.Append("authToken", tokenvaidationinfo.accessToken);
                                    headers.Append("refreshToken", tokenvaidationinfo.refreshToken);
                                }

                                //filterContext.Result = new ObjectResult(null) { StatusCode = 200 };
                                //filterContext.aut = true;

                                return;
                            }
                            else
                            {
                                filterContext.HttpContext.Response.Headers.Add("authToken", tokenvaidationinfo.accessToken);
                                filterContext.HttpContext.Response.Headers.Add("refreshToken", tokenvaidationinfo.refreshToken);
                                filterContext.HttpContext.Response.Headers.Add("AuthStatus", "NotAuthorized");

                                filterContext.HttpContext.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                                filterContext.HttpContext.Response.HttpContext.Features.Get<IHttpResponseFeature>().ReasonPhrase = "Invalid Token";
                                filterContext.Result = new JsonResult("NotAuthorized")
                                {
                                    Value = new
                                    {
                                        Status = "Error",
                                        ErrorMessage = "Invalid Token"
                                    },
                                };
                            }

                        }

                    }
                    else
                    {
                        //filterContext.HttpContext.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        filterContext.HttpContext.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                        filterContext.HttpContext.Response.HttpContext.Features.Get<IHttpResponseFeature>().ReasonPhrase = "Token Not Found";
                        filterContext.Result = new JsonResult("Please Login")
                        {
                            Value = new
                            {
                                Status = "Error",
                                ErrorMessage = "Please Login for system access"
                            },
                        };
                    }
                }
            }
            catch (Exception ex)
            {

                filterContext.HttpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                filterContext.HttpContext.Response.HttpContext.Features.Get<IHttpResponseFeature>().ReasonPhrase = "Error in custom authorization filter";
                filterContext.Result = new JsonResult("Please Provide authToken")
                {
                    Value = new
                    {
                        Status = "Error",
                        ErrorMessage = "Error in authorization"
                    },
                };
            }
        }


        public ClsTokenValidationinfo IsValidToken(string authToken, string refreshToken)
        {
            ClsTokenValidationinfo tokenvalidation = new ClsTokenValidationinfo();


            ClsTokeninfo tokeninfo = new ClsTokeninfo();
            tokeninfo.access_Token = authToken;
            tokeninfo.refresh_Token = refreshToken;
            tokeninfo.grant_type = "refresh_token"; // require when accesstoken is expire and generate new acess token based on refresh token .
            bool result = false;


            bool status;


            // Get Details from DataBase ssl.ClientMaster Table 
            //DataTable Dt = TIDA.GetRealmDetails(authToken, out status);
            var tokenParams = ParseToken(authToken);


            // Check if Status is false or true 
            //if (status == true)
            //{
            // Add Data intpo IDMClient for refreshtoken  call 
            //if (Dt.Rows.Count > 0)
            //{
            //tokeninfo.realm_id = Convert.ToString(Dt.Rows[0]["realmid"]);
            //tokeninfo.client_id = Convert.ToString(Dt.Rows[0]["clientid"]);
            //tokeninfo.client_secret = Convert.ToString(Dt.Rows[0]["clientsecret"]);
            //tokeninfo.realm_id = "ITMS-Amnex-Dev-Test";
            //tokeninfo.client_id = "MASTER";
            //tokeninfo.client_secret = "c42d6d6c-d9cc-46a4-8d46-0fdd83ae6fc2";
            //tokeninfo.realm_id = "master";
            //tokeninfo.client_id = "ITMS_Product";
            //tokeninfo.client_secret = "95bc489c-df3a-4f18-9665-26ca7e61e8ae";

            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                //    createRole.DefaultRequestHeaders.Add("authToken", authToken);
                //    createRole.DefaultRequestHeaders.Add("refreshToken", refreshTokens);
                var httpContent = new StringContent(JsonConvert.SerializeObject(tokeninfo), Encoding.UTF8, "application/json");
                HttpResponseMessage response1 = client.PostAsync(_baseUsermanagementAPIUrl + "api/Login/GetClientSecret?realmid=" + tokenParams.realm_name + "&clientid=" + tokenParams.client_id, httpContent).Result;

                if (response1.IsSuccessStatusCode)
                {
                    tokenvalidation.result = true;
                    string getclientSecret = response1.Content.ReadAsStringAsync().Result;
                    var value = JsonConvert.DeserializeObject(getclientSecret);

                    getClientSecrate data = JsonConvert.DeserializeObject<getClientSecrate>(Convert.ToString(value));
                    if (data.clientSecret != "")
                    {
                        tokeninfo.realm_id = tokenParams.realm_name;
                        tokeninfo.client_id = tokenParams.client_id;
                        tokeninfo.client_secret = data.clientSecret;
                    }
                }
                else
                {

                }
            }


            //KeyCloakLoginModel keyCloakLogin = new KeyCloakLoginModel();
            //var clientSecret = keyCloakLogin.GetClientSecret(tokenParams.realm_name, tokenParams.client_id);
            //if (clientSecret != "")
            //{
            //    tokeninfo.realm_id = tokenParams.realm_name;
            //    tokeninfo.client_id = tokenParams.client_id;
            //    tokeninfo.client_secret = clientSecret;
            //}
            //}
            //}




            //validate Token here  
            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                var httpContent = new StringContent(JsonConvert.SerializeObject(tokeninfo), Encoding.UTF8, "application/json");
                HttpResponseMessage response1 = client.PostAsync(_baseUrl + "api/token/validate", httpContent).Result;

                if (response1.IsSuccessStatusCode)
                {
                    tokenvalidation.result = true;

                }
                else
                {
                    // IF Access Token is not valid then generate new access token based on refresh token 


                    var httpContentRefresh = new StringContent(JsonConvert.SerializeObject(tokeninfo), Encoding.UTF8, "application/json");
                    HttpResponseMessage refreshTokenResponse = client.PostAsync(_baseUrl + "api/token/RefreshAccess", httpContentRefresh).Result;

                    if (refreshTokenResponse.IsSuccessStatusCode)
                    {
                        string stateInfo = refreshTokenResponse.Content.ReadAsStringAsync().Result;
                        var value = JsonConvert.DeserializeObject(stateInfo);
                        // pass new generated token from refresh token in header response
                        tokenvalidation = JsonConvert.DeserializeObject<ClsTokenValidationinfo>(Convert.ToString(value));
                        tokenvalidation.result = true;

                    }
                    else
                    {

                        tokenvalidation.result = false;
                    }



                }
            }

            return tokenvalidation;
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

    }
    public class ClsTokeninfo
    {

        public string refresh_Token { get; set; }
        public string access_Token { get; set; }
        public string realm_id { get; set; }
        public string client_id { get; set; }
        public string client_secret { get; set; }
        public string grant_type { get; set; }
    }


    public class ClsTokenValidationinfo
    {

        public string refreshToken { get; set; }
        public string accessToken { get; set; }
        public bool result { get; set; }
    }
    public class getClientSecrate
    {
        public string clientSecret { get; set; }
    }
}
