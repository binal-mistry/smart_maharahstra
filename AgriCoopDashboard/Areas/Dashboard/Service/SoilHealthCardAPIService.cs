using AgriCoopDashboard.Areas.Dashboard.Interface;
using AgriCoopDashboard.Areas.Dashboard.Model;
using Newtonsoft.Json;
using SmartMaharashtra.Business.Common;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace AgriCoopDashboard.Areas.Dashboard.Service
{
    public class SoilHealthCardAPIService : ISoilHealthCardAPI
    {
        private readonly string _baseSoilTestLabAPIUrl = Constant.siteConfiguration.SoilTestLabAPIUrl;
        public  List<TestLabData> getSoilTestLabAPIData(SoilHealthCardAPIModel obj)
        {
            try
            {
                HTTPRequestModel objhttp = new HTTPRequestModel();
                objhttp.URL = _baseSoilTestLabAPIUrl + "SHC/STLDetails/getSTLDetailsList";
                objhttp.MethodType = "POST";
                var apidata = Task.Run(() => GetRESTAPIResponse(objhttp, obj, "text/plain"));
                apidata.Wait();
                //var apidata = APICommons.GetRESTAPIResponse(objhttp, model, "text/plain");
                SoilTestLabData result = JsonConvert.DeserializeObject<SoilTestLabData>(apidata.Result);
                return result.dataContent;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public  string GetRESTAPIResponse(HTTPRequestModel model, object postData = null, string ContentType = null)
        {
            var content = string.Empty;
            try
            {

                var request1 = (HttpWebRequest)WebRequest.Create(model.URL);
                request1.Timeout = System.Threading.Timeout.Infinite;
                request1.Method = model.MethodType;
                request1.Headers.Add("fromService", "true");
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

        public List<SHCFarmerDetail> getSHCFarmerAPIData(SHCFarmerAPIModel obj)
        {
            List<SHCDDataByFarmerId> SHCDDataByFarmerId = new List<SHCDDataByFarmerId>();
            HTTPRequestModel objhttp = new HTTPRequestModel();
            objhttp.URL = _baseSoilTestLabAPIUrl + "Reverse/CommonAPI/SHCFarmerLatLong";
            objhttp.MethodType = "POST";
            var apidata = Task.Run(() => GetRESTAPIResponse(objhttp, obj, "text/plain"));
            apidata.Wait();
            //var apidata = APICommons.GetRESTAPIResponse(objhttp, model, "text/plain");
            SoilSHCFarmerData result = JsonConvert.DeserializeObject<SoilSHCFarmerData>(apidata.Result);
            Farmer farmerObj = new Farmer();
            if (result != null && result.data != null && result.data.Count > 0)
            {
                foreach(var farmerData in result.data)
                {
                    farmerObj.farmerId = farmerData.farmerId;
                    HTTPRequestModel httpobj = new HTTPRequestModel();
                    httpobj.URL = _baseSoilTestLabAPIUrl + "Reverse/CommonAPI/SHCFarmerDetailsbyFarmerID";
                    httpobj.MethodType = "POST";
                    var apidataObj = Task.Run(() => GetRESTAPIResponse(httpobj, farmerObj, "text/plain"));
                    apidata.Wait();
                    //var apidata = APICommons.GetRESTAPIResponse(objhttp, model, "text/plain");
                    SoilSHCDetail result1 = JsonConvert.DeserializeObject<SoilSHCDetail>(apidataObj.Result);
                }
            }
            return result.data;
        }

        public List<TestLabData> getPDMCAPIData(PDMCAPIModel obj)
        {
            HTTPRequestModel objhttp = new HTTPRequestModel();
            objhttp.URL = _baseSoilTestLabAPIUrl + "Nature/FarmerDetails/getFarmerDetailsList";
            objhttp.MethodType = "POST";
            var apidata = Task.Run(() => GetRESTAPIResponse(objhttp, obj, "text/plain"));
            apidata.Wait();
            //var apidata = APICommons.GetRESTAPIResponse(objhttp, model, "text/plain");
            SoilTestLabData result = JsonConvert.DeserializeObject<SoilTestLabData>(apidata.Result);
            return result.dataContent;
        }
    }
}
