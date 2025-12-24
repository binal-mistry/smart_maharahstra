using AgriCoopDashboard.Areas.Dashboard.Interface;
using AgriCoopDashboard.Areas.Dashboard.Model;
using AgriCoopDashboard.Areas.Shared.Services;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Npgsql;
using SmartMaharashtra.Business.Common;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace AgriCoopDashboard.Areas.Dashboard.Service
{
    public class ERMSDashboardAPIService : IERMSDashboardAPI
    {
        private readonly string _baseERMSAPIUrl = Constant.siteConfiguration.PMFBYAPIUrl;
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;
        private readonly IConfiguration _configuration;
        ICustomLogger _customLogger;
        string page = "IERMSDashboardServices";

        public ERMSDashboardAPIService(ICustomLogger customLogger, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList, IConfiguration configuration)
        {
            _customLogger = customLogger;
            _baseRepository = baseRepository.ElementAt(0);
            _resultListDI = resultList.ElementAt(0);
            _configuration = configuration;
        }

        public Result<string> GetStateConsolidatedMPR(ERMSDashboardModel obj)
        {
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            var authToken = GetAuthToken();
            
            string apiUrl = _configuration["ERMSConfiguration:apiUrl"];

            HTTPRequestModel httpobj = new HTTPRequestModel();
            httpobj.URL = apiUrl + "/mhapi/api/StateConsolidatedMPR/GetStateConsolidatedMPR";
            httpobj.MethodType = "POST";

            var apidataObj = Task.Run(() => GetRESTAPIResponse(httpobj, obj, "application/json", "Bearer " + authToken));
            apidataObj.Wait();

            if (apidataObj.Result != null)
            {
                resultList.Data = apidataObj.Result;
                resultList.IsSuccess = true;
            }


            return resultList;
        }
        public string GetRESTAPIResponse(HTTPRequestModel model, object postData = null, string ContentType = null, string authToken = null)
        {
            var content = string.Empty;
            try
            {
                var request1 = (HttpWebRequest)WebRequest.Create(model.URL);
                request1.Timeout = System.Threading.Timeout.Infinite;
                request1.Method = model.MethodType;
                request1.Headers.Add("fromService", "true");
                request1.Headers.Add("Authorization", authToken);
                request1.ContentType = "application/json"; //
                if (postData != null)
                {
                    using (var streamWriter = new StreamWriter(request1.GetRequestStream()))
                    {
                        string json = JsonConvert.SerializeObject(postData);

                        streamWriter.Write(json);
                        streamWriter.Flush();
                        streamWriter.Close();
                    }
                }
                using (var response = (HttpWebResponse)request1.GetResponse())
                {
                    using (var stream = response.GetResponseStream())
                    {
                        using (var sr = new StreamReader(stream))
                        {
                            content = sr.ReadToEnd();
                        }
                    }
                }
                return content;
                //reservationList = JsonConvert.DeserializeObject<T>(content);
            }
            catch (Exception ex)
            {

                //LogHelper.Logger.Error(string.Concat(new object[] { "APICommons - GetRESTAPIResponse " + ex.Message, " , ", ex.Source, " , ", ex.TargetSite, " , ", ex.StackTrace }));

            }

            return content;
        }

        public Result<string> GetManPowerList(ERMSDashboardModel obj)
        {
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            var authToken = GetAuthToken();

            string apiUrl = _configuration["ERMSConfiguration:apiUrl"];

            HTTPRequestModel httpobj = new HTTPRequestModel();
            httpobj.URL = apiUrl + "/mhapi/api/StateManpower/GetManPowerList";
            httpobj.MethodType = "POST";

            var apidataObj = Task.Run(() => GetRESTAPIResponse(httpobj, obj, "application/json", "Bearer " + authToken));
            apidataObj.Wait();

            if (apidataObj.Result != null)
            {
                resultList.Data = apidataObj.Result;
                resultList.IsSuccess = true;
            }


            return resultList;
        }

        public Result<string> GetDistrictWiseManpowerEntriesStatus()
        {
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            string apiUrl = _configuration["ERMSConfiguration:apiUrl"];

            HTTPRequestModel httpobj = new HTTPRequestModel();
            httpobj.URL = apiUrl + "/mhapi/api/DistrictWiseManpowerEntriesStatus/GetDistrictWiseManpowerEntriesStatus";
            httpobj.MethodType = "GET";

            var apidataObj = Task.Run(() => GetRESTAPIResponse(httpobj, null, "application/json", null));
            apidataObj.Wait();

            if (apidataObj.Result != null)
            {
                resultList.Data = apidataObj.Result;
                resultList.IsSuccess = true;
            }


            return resultList;
        }

        public Result<string> GetOpeningBalance(ERMSDashboardModel obj)
        {
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            var authToken  = GetAuthToken();

            string apiUrl = _configuration["ERMSConfiguration:apiUrl"];

            HTTPRequestModel httpobj = new HTTPRequestModel();
            httpobj.URL = apiUrl + "/mhapi/api/OpeningBalance/GetOpeningBalance";
            httpobj.MethodType = "POST";

            var apidataObj = Task.Run(() => GetRESTAPIResponse(httpobj, obj, "application/json", "Bearer " + authToken));
            apidataObj.Wait();

            if (apidataObj.Result != null)
            {
                resultList.Data = apidataObj.Result;
                resultList.IsSuccess = true;
            }


            return resultList;
        }

        public Result<string> GetManPowerPayment(ManPowerPaymentModel obj)
        {
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            var authToken  = GetAuthToken();

            string apiUrl = _configuration["ERMSConfiguration:apiUrl"];

            HTTPRequestModel httpobj = new HTTPRequestModel();
            httpobj.URL = apiUrl + "/mhapi/api/ManPowerPayment/GetManPowerPayment";
            httpobj.MethodType = "POST";

            var apidataObj = Task.Run(() => GetRESTAPIResponse(httpobj, obj, "application/json", "Bearer " + authToken));
            apidataObj.Wait();

            if (apidataObj.Result != null)
            {
                resultList.Data = apidataObj.Result;
                resultList.IsSuccess = true;
            }


            return resultList;
        }

        public Result<string> GetDeactivatedPersonDetailsList(ManPowerPaymentModel obj)
        {
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            var authToken  = GetAuthToken();

            string apiUrl = _configuration["ERMSConfiguration:apiUrl"];

            HTTPRequestModel httpobj = new HTTPRequestModel();
            httpobj.URL = apiUrl + "/mhapi/api/DeactivatedPersonDetails/GetDeactivatedPersonDetailsList";
            httpobj.MethodType = "POST";

            var apidataObj = Task.Run(() => GetRESTAPIResponse(httpobj, obj, "application/json", "Bearer " +  authToken));
            apidataObj.Wait();

            if (apidataObj.Result != null)
            {
                resultList.Data = apidataObj.Result;
                resultList.IsSuccess = true;
            }


            return resultList;
        }

        public string GetAuthToken()
        {
            var content = string.Empty;
            try
            {
                string apiUrl = _configuration["ERMSConfiguration:apiUrl"];
                HTTPRequestModel httpobj = new HTTPRequestModel();
                httpobj.URL = apiUrl + "/mhapi/api/JwtAuth/login";
                httpobj.MethodType = "POST";

                var request1 = (HttpWebRequest)WebRequest.Create(httpobj.URL);
                request1.Timeout = System.Threading.Timeout.Infinite;
                request1.Method = httpobj.MethodType;
                request1.Headers.Add("fromService", "true");
                //request1.Headers.Add("Authorization", authToken);
                request1.ContentType = "application/json"; //

                AuthorizationData authObj = new AuthorizationData();
                authObj.username = _configuration["ERMSConfiguration:username"]; 
                authObj.password = _configuration["ERMSConfiguration:password"]; 
                if (authObj != null)
                {
                    using (var streamWriter = new StreamWriter(request1.GetRequestStream()))
                    {
                        string json = JsonConvert.SerializeObject(authObj);

                        streamWriter.Write(json);
                        streamWriter.Flush();
                        streamWriter.Close();
                    }
                }
                using (var response = (HttpWebResponse)request1.GetResponse())
                {
                    using (var stream = response.GetResponseStream())
                    {
                        using (var sr = new StreamReader(stream))
                        {
                            content = sr.ReadToEnd();
                            var tokenResponse = JsonConvert.DeserializeObject<AuthToken>(content);
                            return tokenResponse?.token ?? string.Empty;
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                //LogHelper.Logger.Error(string.Concat(new object[] { "APICommons - GetRESTAPIResponse " + ex.Message, " , ", ex.Source, " , ", ex.TargetSite, " , ", ex.StackTrace }));

            }

            return content;
        }

    }
}
