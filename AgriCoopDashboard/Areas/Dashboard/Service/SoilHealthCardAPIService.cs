using AgriCoopDashboard.Areas.Dashboard.Interface;
using AgriCoopDashboard.Areas.Dashboard.Model;
using AgriCoopDashboard.Areas.Shared.Services;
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

namespace AgriCoopDashboard.Areas.Dashboard.Service
{
    public class SoilHealthCardAPIService : ISoilHealthCardAPI
    {
        private readonly string _baseSoilTestLabAPIUrl = Constant.siteConfiguration.SoilTestLabAPIUrl;
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;
        ICustomLogger _customLogger;
        string page = "ISoilHealthCardServices";

        public SoilHealthCardAPIService(ICustomLogger customLogger, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList)
        {
            _customLogger = customLogger;
            _baseRepository = baseRepository.ElementAt(0);
            _resultListDI = resultList.ElementAt(0);
        }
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
                foreach(var res in result.dataContent)
                {
                    res.schemeName = "Soil Testing Lab";
                }

                var param = new List<NpgsqlParameter>();
                var resultList1 = new Result<DataTable>();

                var jString = JsonConvert.SerializeObject(obj);
                string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

                try
                {
                    param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                    param.Add(_baseRepository.PrepareCommand("@p_schemename", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, "Soil Testing Lab"));
                    param.Add(_baseRepository.PrepareCommand("@datajson_soilhealthdetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(result.dataContent)));
                    
                    resultList1 = _resultListDI.InsertUpdateResult("soilhealthcard.fnsoilhealthcarddetail", param);
                }
                catch (Exception ex)
                {
                    _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                    //resultList.Message = ex.Message;
                   
                }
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

        public Result<DataTable> getSHCFarmerAPIData(SHCFarmerAPIModel obj)
        {
            var resultList1 = new Result<DataTable>();
            List<SHCDDataByFarmerId> SHCDDataByFarmerId = new List<SHCDDataByFarmerId>();
            HTTPRequestModel objhttp = new HTTPRequestModel();
            objhttp.URL = _baseSoilTestLabAPIUrl + "Reverse/CommonAPI/SHCFarmerLatLong";
            objhttp.MethodType = "POST";
            var apidata = Task.Run(() => GetRESTAPIResponse(objhttp, obj, "text/plain"));
            apidata.Wait();
            //var apidata = APICommons.GetRESTAPIResponse(objhttp, model, "text/plain");
            SoilSHCFarmerData result = JsonConvert.DeserializeObject<SoilSHCFarmerData>(apidata.Result);
            List<TestLabData> SoilTestLabDataLstObj = new List<TestLabData>();
            TestLabData SoilTestLabDataObj = new TestLabData();
            if (result != null && result.data != null && result.data.Count > 0)
            {
                foreach (var farmerData in result.data)
                {
                    SoilTestLabDataObj.schemeName = "SHC-Farmer";
                    SoilTestLabDataObj.latitude = farmerData.coordinatesLatitude;
                    SoilTestLabDataObj.longitude = farmerData.coordinateslogitude;
                    SoilTestLabDataObj.farmerID = farmerData.farmerId;
                    SoilTestLabDataLstObj.Add(SoilTestLabDataObj);
                }
            }
                    //Farmer farmerObj = new Farmer();
                    //List<SHCDDataByFarmerId> SoilSHCDetailLst = new List<SHCDDataByFarmerId>();
                    //if (result != null && result.data != null && result.data.Count > 0)
                    //{
                    //    foreach (var farmerData in result.data)
                    //    {
                    //        farmerObj.farmerId = farmerData.farmerId;
                    //        HTTPRequestModel httpobj = new HTTPRequestModel();
                    //        httpobj.URL = _baseSoilTestLabAPIUrl + "Reverse/CommonAPI/SHCFarmerDetailsbyFarmerID";
                    //        httpobj.MethodType = "POST";
                    //        var apidataObj = Task.Run(() => GetRESTAPIResponse(httpobj, farmerObj, "text/plain"));
                    //        apidata.Wait();
                    //        //var apidata = APICommons.GetRESTAPIResponse(objhttp, model, "text/plain");
                    //        SoilSHCDetail result1 = JsonConvert.DeserializeObject<SoilSHCDetail>(apidataObj.Result);

                    //        foreach (var res in result1.data)
                    //        {
                    //            res.schemeName = "SHC-Farmer";
                    //            res.farmerID = farmerObj.farmerId;
                    //            res.latitude = res.coordinatesLatitude;
                    //            res.longitude = res.coordinatesLongitude;
                    //            foreach (var crop in res.fertilizerRecommendation)
                    //            {
                    //                res.fertilizerName = crop.fertilizerName;
                    //            }
                    //        }
                    //        SoilSHCDetailLst.Add(result1.data[0]);

                    //        // return resultList1;
                    //    }
                    //}
                    var param = new List<NpgsqlParameter>();


                var jString = JsonConvert.SerializeObject(obj);
                string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

                try
                {
                    param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                param.Add(_baseRepository.PrepareCommand("@p_schemename", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, "SHC-Farmer"));
                param.Add(_baseRepository.PrepareCommand("@datajson_soilhealthdetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(SoilTestLabDataLstObj)));

                 resultList1 = _resultListDI.InsertUpdateResult("soilhealthcard.fnsoilhealthcarddetail", param);
                }
                catch (Exception ex)
                {
                    _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                    //resultList.Message = ex.Message;

                }
            
            return resultList1;
        }

        public Result<DataTable> getPDMCAPIData(PDMCAPIModel obj)
        {
            HTTPRequestModel objhttp = new HTTPRequestModel();
            objhttp.URL = _baseSoilTestLabAPIUrl + "Nature/FarmerDetails/getFarmerDetailsList";
            objhttp.MethodType = "POST";
            var apidata = Task.Run(() => GetRESTAPIResponse(objhttp, obj, "text/plain"));
            apidata.Wait();
            //var apidata = APICommons.GetRESTAPIResponse(objhttp, model, "text/plain");
            SoilTestLabData result = JsonConvert.DeserializeObject<SoilTestLabData>(apidata.Result);

            foreach(var res in result.dataContent)
            {
                foreach (var crop in res.farmerCropDetailsExtsList)
                {
                    res.cropName = crop.cropName;
                    res.cropVarietyName = crop.cropVarietyName;
                    res.finYear = crop.finYear;
                    res.seasonName = crop.seasonName;
                }
                foreach (var img in res.farmerCropSurveyImageList)
                {
                    res.attPath = img.attPath;
                    res.latitude = img.surveyorLat;
                    res.longitude = img.surveyorLong;
                }

            }
            var param = new List<NpgsqlParameter>();
            var resultList1 = new Result<DataTable>();

            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                param.Add(_baseRepository.PrepareCommand("@p_schemename", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.schemeCode == 1 ? "Per Drop More Crop(PDMC)" : "Rainfed Area Development"));
                param.Add(_baseRepository.PrepareCommand("@datajson_soilhealthdetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(result.dataContent)));

                resultList1 = _resultListDI.InsertUpdateResult("soilhealthcard.fnsoilhealthcarddetail", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                //resultList.Message = ex.Message;

            }
            return resultList1;
        }

        public Result<string> GetSoilTestLabDashboardData(soilDashboardData obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));
            if (obj.schemename != null)
                param.Add(_baseRepository.PrepareCommand("@p_schemename", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.schemename));
            if (obj.district != null)
                param.Add(_baseRepository.PrepareCommand("@p_district", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.district));
            if (obj.taluka != null)
                param.Add(_baseRepository.PrepareCommand("@p_taluka", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.taluka));
            if (obj.village != null)
                param.Add(_baseRepository.PrepareCommand("@p_village", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.village));

            var resultList = _resultListDI.SelectResult("soilhealthcard.fnsoilhealthcarddetail", param);
            return resultList;
        }
        public List<ditrictData> GetDistrictList()
        {
            //soilDashboardFilterData soilDashboardFilterDataobj = new soilDashboardFilterData();
            //soilDashboardFilterDataobj.stateCode = 27;
            filterData filterDataobj = new filterData();
            filterDataobj.stateCode = 27;
            var resultList1 = new Result<DataTable>();
            List<SHCDDataByFarmerId> SHCDDataByFarmerId = new List<SHCDDataByFarmerId>();
            HTTPRequestModel objhttp = new HTTPRequestModel();
            objhttp.URL = _baseSoilTestLabAPIUrl + "district";
            objhttp.MethodType = "POST";
            var apidata = Task.Run(() => GetRESTAPIResponse(objhttp, filterDataobj, "text/plain"));
            apidata.Wait();
            //var apidata = APICommons.GetRESTAPIResponse(objhttp, model, "text/plain");
            filterData result = JsonConvert.DeserializeObject<filterData>(apidata.Result);
            return result.dataContent;
        }

        public List<subDitrictData> GetSubDistrictList(soilDashboardFilterData obj)
        {

            SubDistrictLstData SubDistrictLstDataObj = new SubDistrictLstData();
            SubDistrictLstDataObj.districtcode = obj.districtcode;

            HTTPRequestModel objhttp = new HTTPRequestModel();
            objhttp.URL = _baseSoilTestLabAPIUrl + "subdistrict";
            objhttp.MethodType = "POST";
            var apidata = Task.Run(() => GetRESTAPIResponse(objhttp, SubDistrictLstDataObj, "text/plain"));
            apidata.Wait();
            //var apidata = APICommons.GetRESTAPIResponse(objhttp, model, "text/plain");
            SubDistrictLstData result = JsonConvert.DeserializeObject<SubDistrictLstData>(apidata.Result);
            return result.dataContent;
        }

        public List<talukaData> GetTalukaList(soilDashboardFilterData obj)
        {
            talukatLstData talukatLstDataObj = new talukatLstData();
            talukatLstDataObj.districtcode = obj.districtcode;
            talukatLstDataObj.subdistrictcode = obj.subdistrictcode;

            HTTPRequestModel objhttp = new HTTPRequestModel();
            objhttp.URL = _baseSoilTestLabAPIUrl + "block";
            objhttp.MethodType = "POST";
            var apidata = Task.Run(() => GetRESTAPIResponse(objhttp, talukatLstDataObj, "text/plain"));
            apidata.Wait();
            //var apidata = APICommons.GetRESTAPIResponse(objhttp, model, "text/plain");
            talukatLstData result = JsonConvert.DeserializeObject<talukatLstData>(apidata.Result);
            return result.dataContent;
        }

        public List<villageData> GetVillageList(soilDashboardFilterData obj)
        {
            villageLstData villageLstDataObj = new villageLstData();
            villageLstDataObj.blockcode = obj.blockcode;

            HTTPRequestModel objhttp = new HTTPRequestModel();
            objhttp.URL = _baseSoilTestLabAPIUrl + "village";
            objhttp.MethodType = "POST";
            var apidata = Task.Run(() => GetRESTAPIResponse(objhttp, villageLstDataObj, "text/plain"));
            apidata.Wait();
            //var apidata = APICommons.GetRESTAPIResponse(objhttp, model, "text/plain");
            villageLstData result = JsonConvert.DeserializeObject<villageLstData>(apidata.Result);
            return result.dataContent;
        }

        public List<SHCDDataByFarmerId> getSHCFarmerDataByFarmerId(Farmer obj)
        {
            HTTPRequestModel httpobj = new HTTPRequestModel();
            httpobj.URL = _baseSoilTestLabAPIUrl + "Reverse/CommonAPI/SHCFarmerDetailsbyFarmerID";
            httpobj.MethodType = "POST";
            var apidataObj = Task.Run(() => GetRESTAPIResponse(httpobj, obj, "text/plain"));
            apidataObj.Wait();
            //var apidata = APICommons.GetRESTAPIResponse(objhttp, model, "text/plain");
            SoilSHCDetail result1 = JsonConvert.DeserializeObject<SoilSHCDetail>(apidataObj.Result);
            
            foreach (var res in result1.data)
            {
                res.schemeName = "SHC-Farmer";
                res.farmerID = obj.farmerId;
                res.latitude = res.coordinatesLatitude;
                res.longitude = res.coordinatesLongitude;
                foreach (var crop in res.fertilizerRecommendation)
                {
                    res.fertilizerName = crop.fertilizerName;
                }
            }
            return result1.data;
        }
    }  
}
