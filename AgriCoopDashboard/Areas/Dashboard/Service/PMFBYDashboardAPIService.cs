using AgriCoopDashboard.Areas.Dashboard.Interface;
using AgriCoopDashboard.Areas.Dashboard.Model;
using AgriCoopDashboard.Areas.Models;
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
using System.Net.Http.Headers;
using System.Net.Http;
using System.Threading.Tasks;
using ServiceStack;
using ServiceStack.Web;
using System.Security.Policy;
using Microsoft.Extensions.Configuration;

namespace AgriCoopDashboard.Areas.Dashboard.Service
{
    public class PMFBYDashboardAPIService : IPMFBYDashboardAPI
    {
        private readonly string _basePMFBYAPIUrl = Constant.siteConfiguration.PMFBYAPIUrl;
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;
        private readonly IConfiguration _configuration;

        ICustomLogger _customLogger;
        string page = "IPMFBYDashboardServices";

        public PMFBYDashboardAPIService(ICustomLogger customLogger, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList, IConfiguration configuration)
        {
            _customLogger = customLogger;
            _baseRepository = baseRepository.ElementAt(0);
            _resultListDI = resultList.ElementAt(0);
            _configuration = configuration;
        }

        public List<StateData> GePMFBYStateData(PMFBYAPIModel obj)
        {
            HTTPRequestModel httpobj = new HTTPRequestModel();
            httpobj.URL = _basePMFBYAPIUrl + "get_states?year=" + obj.year + "&seasonCode=" + obj.seasonCode + "&schemeCode=" + obj.schemeCode;
            httpobj.MethodType = "GET";
            var apidataObj = Task.Run(() => GetRESTAPIResponse(httpobj, null, "text/plain"));
            apidataObj.Wait();
            //var apidata = APICommons.GetRESTAPIResponse(objhttp, model, "text/plain");
            PMFBYAPIData result1 = JsonConvert.DeserializeObject<PMFBYAPIData>(apidataObj.Result);

            if(result1.Data.Count > 0)
            {
                var param = new List<NpgsqlParameter>();
                var resultList1 = new Result<DataTable>();

                var jString = JsonConvert.SerializeObject(obj);
                string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
                try
                {
                    param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                    param.Add(_baseRepository.PrepareCommand("@datajson_pmfbydetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(result1.Data)));

                    resultList1 = _resultListDI.InsertUpdateResult("pmfby.fnpmfbydashboarddetail", param);
                }
                catch (Exception ex)
                {
                    _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                    //resultList.Message = ex.Message;

                }
            }
            
            return result1.Data;
        }

        public List<StateData> GePMFBYDistrictData(PMFBYAPIModel obj)
        {
            var subDistrictArr = new List<StateData>();
            var blockArr = new List<StateData>();
            var grampanchayatArr = new List<StateData>();
            var villageArr = new List<StateData>();

            HTTPRequestModel httpobj = new HTTPRequestModel();
            httpobj.URL = _basePMFBYAPIUrl + "get_districts?year=" + obj.year + "&seasonCode=" + obj.seasonCode + "&schemeCode=" + obj.schemeCode + "&stateCode=" + obj.stateCode;
            httpobj.MethodType = "GET";
            var apidataObj = Task.Run(() => GetRESTAPIResponse(httpobj, null, "text/plain"));
            apidataObj.Wait();
            //var apidata = APICommons.GetRESTAPIResponse(objhttp, model, "text/plain");
            PMFBYAPIData result1 = JsonConvert.DeserializeObject<PMFBYAPIData>(apidataObj.Result);
            if (result1 != null && result1.Data != null && result1.Data.Count > 0)
            {
                foreach (var districtData in result1.Data)
                {
                    //subdistrict data
                    HTTPRequestModel subdisthttpobj = new HTTPRequestModel();
                    subdisthttpobj.URL = _basePMFBYAPIUrl + "get_subdistricts?year=" + obj.year + "&seasonCode=" + obj.seasonCode + "&schemeCode=" + obj.schemeCode + "&stateCode=" + obj.stateCode + "&levelNo=" + 3 + "&levelCode=" + districtData.districtCode;
                    subdisthttpobj.MethodType = "GET";
                    var apidatasubdistObj = Task.Run(() => GetRESTAPIResponse(subdisthttpobj, null, "text/plain"));
                    apidatasubdistObj.Wait();
                    //var apidata = APICommons.GetRESTAPIResponse(objhttp, model, "text/plain");
                    PMFBYAPIData subdistresult1 = JsonConvert.DeserializeObject<PMFBYAPIData>(apidatasubdistObj.Result);
                    if (subdistresult1 != null && subdistresult1.Data != null && subdistresult1.Data.Count > 0)
                    {
                        foreach (var subdistData in subdistresult1.Data)
                        {
                            subdistData.districtCode = districtData.districtCode;
                            subdistData.stateCode = obj.stateCode.ToString();
                            subdistData.scheme = obj.schemeCode;
                            subdistData.year = obj.year.ToString();
                            subdistData.season = obj.seasonCode;
                            subDistrictArr.Add(subdistData);

                            HTTPRequestModel blockhttpobj = new HTTPRequestModel();
                            blockhttpobj.URL = _basePMFBYAPIUrl + "get_blocks?year=" + obj.year + "&seasonCode=" + obj.seasonCode + "&schemeCode=" + obj.schemeCode + "&stateCode=" + obj.stateCode + "&levelNo=" + 4 + "&level_3_code=" + districtData.districtCode + "&levelCode=" + subdistData.level4Code;
                            blockhttpobj.MethodType = "GET";
                            var blockapidataObj = Task.Run(() => GetRESTAPIResponse(blockhttpobj, null, "text/plain"));
                            blockapidataObj.Wait();
                            //var apidata = APICommons.GetRESTAPIResponse(objhttp, model, "text/plain");
                            PMFBYAPIData blockresult = JsonConvert.DeserializeObject<PMFBYAPIData>(blockapidataObj.Result);
                            if (blockresult != null && blockresult.Data != null && blockresult.Data.Count > 0)
                            {
                                foreach (var blockData in blockresult.Data)
                                {
                                    blockData.stateCode = obj.stateCode.ToString();
                                    blockData.stateName = null;
                                    blockData.year = obj.year.ToString();
                                    blockData.season = obj.seasonCode.ToString();
                                    blockData.scheme = obj.schemeCode;
                                    blockData.level4Code = subdistData.level4Code;
                                    blockData.districtCode = districtData.districtCode.ToString();
                                    blockArr.Add(blockData);

                                    HTTPRequestModel grampanchayathttpobj = new HTTPRequestModel();
                                    grampanchayathttpobj.URL = _basePMFBYAPIUrl + "get_grampanchayats?year=" + obj.year + "&seasonCode=" + obj.seasonCode + "&schemeCode=" + obj.schemeCode + "&stateCode=" + obj.stateCode + "&levelNo=" + 5 + "&level_3_code=" + districtData.districtCode + "&level_4_code=" + subdistData.level4Code + "&levelCode=" + blockData.level5Code;
                                    grampanchayathttpobj.MethodType = "GET";
                                    var apidatagrampanchayatObj = Task.Run(() => GetRESTAPIResponse(grampanchayathttpobj, null, "text/plain"));
                                    apidatagrampanchayatObj.Wait();
                                    //var apidata = APICommons.GetRESTAPIResponse(objhttp, model, "text/plain");
                                    PMFBYAPIData grampanchayatresult = JsonConvert.DeserializeObject<PMFBYAPIData>(apidatagrampanchayatObj.Result);
                                    if (grampanchayatresult != null && grampanchayatresult.Data != null && grampanchayatresult.Data.Count > 0)
                                    {
                                        foreach (var grampanchayatData in grampanchayatresult.Data)
                                        {
                                            grampanchayatData.stateCode = obj.stateCode.ToString();
                                            grampanchayatData.year = obj.year.ToString();
                                            grampanchayatData.season = obj.seasonCode.ToString();
                                            grampanchayatData.districtCode = districtData.districtCode.ToString();
                                            grampanchayatData.level4Code = subdistData.level4Code;
                                            grampanchayatData.level5Code = blockData.level5Code;
                                            grampanchayatData.scheme = obj.schemeCode;
                                            grampanchayatArr.Add(grampanchayatData);

                                            HTTPRequestModel villagehttpobj = new HTTPRequestModel();
                                            villagehttpobj.URL = _basePMFBYAPIUrl + "get_villages?year=" + obj.year + "&seasonCode=" + obj.seasonCode + "&schemeCode=" + obj.schemeCode + "&stateCode=" + obj.stateCode + "&levelNo=" + 6 + "&level_3_code=" + districtData.districtCode + "&level_4_code=" + subdistData.level4Code + "&level_5_code=" + blockData.level5Code + "&levelCode=" + grampanchayatData.level6Code;
                                            villagehttpobj.MethodType = "GET";
                                            var villageapidataObj = Task.Run(() => GetRESTAPIResponse(villagehttpobj, null, "text/plain"));
                                            villageapidataObj.Wait();
                                            //var apidata = APICommons.GetRESTAPIResponse(objhttp, model, "text/plain");
                                            PMFBYAPIData villageresult = JsonConvert.DeserializeObject<PMFBYAPIData>(villageapidataObj.Result);
                                            if (villageresult != null && villageresult.Data != null && villageresult.Data.Count > 0)
                                            {
                                                foreach (var villageData in villageresult.Data)
                                                {
                                                    villageData.stateCode = obj.stateCode.ToString();
                                                    villageData.year = obj.year.ToString();
                                                    villageData.season = obj.seasonCode.ToString();
                                                    villageData.districtCode = districtData.districtCode.ToString();
                                                    villageData.level4Code = subdistData.level4Code;
                                                    villageData.level5Code = blockData.level5Code;
                                                    villageData.level6Code = grampanchayatData.level6Code;
                                                    villageData.scheme = obj.schemeCode;
                                                    villageArr.Add(villageData);
                                                }
                                            }

                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            if (result1 != null && result1.Data != null && result1.Data.Count > 0)
            {
                foreach(var data in result1.Data)
                {
                    data.season = obj.seasonCode;
                    data.stateName = "Maharastra";
                    data.year = obj.year.ToString();
                    data.stateCode = obj.stateCode.ToString();
                }
                var param = new List<NpgsqlParameter>();
                var resultList1 = new Result<DataTable>();

                var jString = JsonConvert.SerializeObject(obj);
                string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
                try
                {
                    param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                    param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, result1.Data[0].year));
                    param.Add(_baseRepository.PrepareCommand("@p_season", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, result1.Data[0].season));
                    param.Add(_baseRepository.PrepareCommand("@p_scheme", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, result1.Data[0].scheme));
                    param.Add(_baseRepository.PrepareCommand("@p_statecode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, result1.Data[0].stateCode));
                    param.Add(_baseRepository.PrepareCommand("@datajson_pmfbydetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(result1.Data)));

                    resultList1 = _resultListDI.InsertUpdateResult("pmfby.fnpmfbydashboarddetail", param);

                    if(subDistrictArr.Count > 0)
                    {
                        var param1 = new List<NpgsqlParameter>();
                        var resultList2 = new Result<DataTable>();

                        var jString1 = JsonConvert.SerializeObject(obj);
                        string operation1 = System.Reflection.MethodBase.GetCurrentMethod().Name;

                        param1.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                        param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
                        param1.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, subDistrictArr[0].year));
                        param1.Add(_baseRepository.PrepareCommand("@p_season", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, subDistrictArr[0].season));
                        param1.Add(_baseRepository.PrepareCommand("@p_scheme", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, subDistrictArr[0].scheme));
                        param1.Add(_baseRepository.PrepareCommand("@p_statecode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, subDistrictArr[0].stateCode));
                        param1.Add(_baseRepository.PrepareCommand("@datajson_pmfbydetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(subDistrictArr)));

                        resultList2 = _resultListDI.InsertUpdateResult("pmfby.fnpmfbydashboarddetail", param1);
                    }

                    if (blockArr.Count > 0)
                    {
                        var param2 = new List<NpgsqlParameter>();
                        var resultList3 = new Result<DataTable>();

                        var jString1 = JsonConvert.SerializeObject(obj);
                        string operation1 = System.Reflection.MethodBase.GetCurrentMethod().Name;

                        param2.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                        param2.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
                        param2.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, blockArr[0].year));
                        param2.Add(_baseRepository.PrepareCommand("@p_season", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, blockArr[0].season));
                        param2.Add(_baseRepository.PrepareCommand("@p_scheme", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, blockArr[0].scheme));
                        param2.Add(_baseRepository.PrepareCommand("@p_statecode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, blockArr[0].stateCode));
                        param2.Add(_baseRepository.PrepareCommand("@datajson_pmfbydetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(blockArr)));

                        resultList3 = _resultListDI.InsertUpdateResult("pmfby.fnpmfbydashboarddetail", param2);
                    }
                    if (grampanchayatArr.Count > 0)
                    {
                        var param3 = new List<NpgsqlParameter>();
                        var resultList4 = new Result<DataTable>();

                        var jString1 = JsonConvert.SerializeObject(obj);
                        string operation1 = System.Reflection.MethodBase.GetCurrentMethod().Name;

                        param3.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                        param3.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
                        param3.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, grampanchayatArr[0].year));
                        param3.Add(_baseRepository.PrepareCommand("@p_season", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, grampanchayatArr[0].season));
                        param3.Add(_baseRepository.PrepareCommand("@p_scheme", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, grampanchayatArr[0].scheme));
                        param3.Add(_baseRepository.PrepareCommand("@p_statecode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, grampanchayatArr[0].stateCode));
                        param3.Add(_baseRepository.PrepareCommand("@datajson_pmfbydetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(grampanchayatArr)));

                        resultList4 = _resultListDI.InsertUpdateResult("pmfby.fnpmfbydashboarddetail", param3);
                    }
                    if (villageArr.Count > 0)
                    {
                        var param4 = new List<NpgsqlParameter>();
                        var resultList5 = new Result<DataTable>();

                        var jString1 = JsonConvert.SerializeObject(obj);
                        string operation1 = System.Reflection.MethodBase.GetCurrentMethod().Name;

                        param4.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                        param4.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 5));
                        param4.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, villageArr[0].year));
                        param4.Add(_baseRepository.PrepareCommand("@p_season", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, villageArr[0].season));
                        param4.Add(_baseRepository.PrepareCommand("@p_scheme", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, villageArr[0].scheme));
                        param4.Add(_baseRepository.PrepareCommand("@p_statecode", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, villageArr[0].stateCode));
                        param4.Add(_baseRepository.PrepareCommand("@datajson_pmfbydetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(villageArr)));

                        resultList5 = _resultListDI.InsertUpdateResult("pmfby.fnpmfbydashboarddetail", param4);
                    }
                }
                catch (Exception ex)
                {
                    _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                    //resultList.Message = ex.Message;

                }
            }

            return result1.Data;
        }

        public string GetRESTAPIResponse(HTTPRequestModel model, object postData = null, string ContentType = null)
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

        public List<StateData> GePMFBYSubDistrictData(PMFBYAPIModel obj)
        {
            HTTPRequestModel httpobj = new HTTPRequestModel();
            httpobj.URL = _basePMFBYAPIUrl + "get_subdistricts?year=" + obj.year + "&seasonCode=" + obj.seasonCode + "&schemeCode=" + obj.schemeCode + "&stateCode=" + obj.stateCode + "&levelNo=" + obj.levelNo + "&levelCode=" + obj.levelCode;
            httpobj.MethodType = "GET";
            var apidataObj = Task.Run(() => GetRESTAPIResponse(httpobj, null, "text/plain"));
            apidataObj.Wait();
            //var apidata = APICommons.GetRESTAPIResponse(objhttp, model, "text/plain");
             PMFBYAPIData result1 = JsonConvert.DeserializeObject<PMFBYAPIData>(apidataObj.Result);

            if (result1.Data.Count > 0)
            {
                foreach (var data in result1.Data)
                {
                    data.stateCode = obj.stateCode.ToString();
                    data.stateName = "Maharastra";
                    data.year = obj.year.ToString();
                    data.season = obj.seasonCode.ToString();
                    data.districtCode = obj.levelCode.ToString();
                    data.scheme = obj.schemeCode;
                }
                var param = new List<NpgsqlParameter>();
                var resultList1 = new Result<DataTable>();

                var jString = JsonConvert.SerializeObject(obj);
                string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
                try
                {
                    param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
                    param.Add(_baseRepository.PrepareCommand("@datajson_pmfbydetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(result1.Data)));

                    resultList1 = _resultListDI.InsertUpdateResult("pmfby.fnpmfbydashboarddetail", param);
                }
                catch (Exception ex)
                {
                    _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                    //resultList.Message = ex.Message;

                }
            }

            return result1.Data;
        }

        public List<StateData> GePMFBYBlockData(PMFBYAPIModel obj)
        {
            HTTPRequestModel httpobj = new HTTPRequestModel();
            httpobj.URL = _basePMFBYAPIUrl + "get_blocks?year=" + obj.year + "&seasonCode=" + obj.seasonCode + "&schemeCode=" + obj.schemeCode + "&stateCode=" + obj.stateCode + "&levelNo=" + obj.levelNo + "&level_3_code=" + obj.level_3_code + "&levelCode=" + obj.levelCode;
            httpobj.MethodType = "GET";
            var apidataObj = Task.Run(() => GetRESTAPIResponse(httpobj, null, "text/plain"));
            apidataObj.Wait();
            //var apidata = APICommons.GetRESTAPIResponse(objhttp, model, "text/plain");
            PMFBYAPIData result1 = JsonConvert.DeserializeObject<PMFBYAPIData>(apidataObj.Result);

            if (result1.Data.Count > 0)
            {
                foreach (var data in result1.Data)
                {
                    data.stateCode = obj.stateCode.ToString();
                    data.stateName = null;
                    data.year = obj.year.ToString();
                    data.season = obj.seasonCode.ToString();
                    data.scheme = obj.schemeCode;
                    data.level4Code = obj.levelCode;
                    data.districtCode = obj.level_3_code.ToString();

                }
                var param = new List<NpgsqlParameter>();
                var resultList1 = new Result<DataTable>();

                var jString = JsonConvert.SerializeObject(obj);
                string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
                try
                {
                    param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
                    param.Add(_baseRepository.PrepareCommand("@datajson_pmfbydetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(result1.Data)));

                    resultList1 = _resultListDI.InsertUpdateResult("pmfby.fnpmfbydashboarddetail", param);
                }
                catch (Exception ex)
                {
                    _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                    //resultList.Message = ex.Message;

                }
            }

            return result1.Data;
        }

        public List<StateData> GePMFBYGrampanchayatData(PMFBYAPIModel obj)
        {
            HTTPRequestModel httpobj = new HTTPRequestModel();
            httpobj.URL = _basePMFBYAPIUrl + "get_grampanchayats?year=" + obj.year + "&seasonCode=" + obj.seasonCode + "&schemeCode=" + obj.schemeCode + "&stateCode=" + obj.stateCode + "&levelNo=" + obj.levelNo + "&level_3_code=" + obj.level_3_code + "&level_4_code=" + obj.level_4_code + "&levelCode=" + obj.levelCode;
            httpobj.MethodType = "GET";
            var apidataObj = Task.Run(() => GetRESTAPIResponse(httpobj, null, "text/plain"));
            apidataObj.Wait();
            //var apidata = APICommons.GetRESTAPIResponse(objhttp, model, "text/plain");
            PMFBYAPIData result1 = JsonConvert.DeserializeObject<PMFBYAPIData>(apidataObj.Result);

            if (result1.Data.Count > 0)
            {
                foreach (var data in result1.Data)
                {
                    data.stateCode = obj.stateCode.ToString();
                    //data.stateName = "Maharastra";
                    data.year = obj.year.ToString();
                    data.season = obj.seasonCode.ToString();
                }
                var param = new List<NpgsqlParameter>();
                var resultList1 = new Result<DataTable>();

                var jString = JsonConvert.SerializeObject(obj);
                string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
                try
                {
                    param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
                    param.Add(_baseRepository.PrepareCommand("@datajson_pmfbydetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(result1.Data)));

                    resultList1 = _resultListDI.InsertUpdateResult("pmfby.fnpmfbydashboarddetail", param);
                }
                catch (Exception ex)
                {
                    _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                    //resultList.Message = ex.Message;

                }
            }

            return result1.Data;
        }

        public List<StateData> GePMFBYVillageData(PMFBYAPIModel obj)
        {
            HTTPRequestModel httpobj = new HTTPRequestModel();
            httpobj.URL = _basePMFBYAPIUrl + "get_villages?year=" + obj.year + "&seasonCode=" + obj.seasonCode + "&schemeCode=" + obj.schemeCode + "&stateCode=" + obj.stateCode + "&levelNo=" + obj.levelNo + "&level_3_code=" + obj.level_3_code + "&level_4_code=" + obj.level_4_code + "&level_5_code=" + obj.level_5_code + "&levelCode=" + obj.levelCode;
            httpobj.MethodType = "GET";
            var apidataObj = Task.Run(() => GetRESTAPIResponse(httpobj, null, "text/plain"));
            apidataObj.Wait();
            //var apidata = APICommons.GetRESTAPIResponse(objhttp, model, "text/plain");
            PMFBYAPIData result1 = JsonConvert.DeserializeObject<PMFBYAPIData>(apidataObj.Result);

            if (result1.Data.Count > 0)
            {
                foreach (var data in result1.Data)
                {
                    data.stateCode = obj.stateCode.ToString();
                    //data.stateName = "Maharastra";
                    data.year = obj.year.ToString();
                    data.season = obj.seasonCode.ToString();
                }
                var param = new List<NpgsqlParameter>();
                var resultList1 = new Result<DataTable>();

                var jString = JsonConvert.SerializeObject(obj);
                string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
                try
                {
                    param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 5));
                    param.Add(_baseRepository.PrepareCommand("@datajson_pmfbydetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(result1.Data)));

                    resultList1 = _resultListDI.InsertUpdateResult("pmfby.fnpmfbydashboarddetail", param);
                }
                catch (Exception ex)
                {
                    _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                    //resultList.Message = ex.Message;

                }
            }

            return result1.Data;
        }

        public Result<string> GeVanamatiData(VanamatiModel obj)
        {
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();

            string apiUrl = _configuration["VanamatiConfiguration:apiUrl"];

            HTTPRequestModel httpobj = new HTTPRequestModel();
            httpobj.URL = apiUrl + "?from_date=" + obj.from_date.ToString("yyyy-MM-dd") + "&to_date=" + obj.to_date.ToString("yyyy-MM-dd");
            httpobj.MethodType = "GET";

            var apidataObj = Task.Run(() => GetVanamatiAPIResponseAsync(httpobj));
            apidataObj.Wait();

            if (apidataObj.Result != null)
            {
                resultList.Data = apidataObj.Result;
                resultList.IsSuccess = true;
            }
            

            return resultList;
        }

        public async Task<string> GetVanamatiAPIResponseAsync(HTTPRequestModel model, object postData = null, string ContentType = null)
        {
            try
            {
                string apiKey = _configuration["VanamatiConfiguration:apiKey"];

                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add("Authorization", apiKey);

                    var response = await client.GetAsync(model.URL);
                    string responseBody = await response.Content.ReadAsStringAsync();

                    return responseBody;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception calling API: " + ex.Message);
                return null;
            }
        }

        public Result<string> GetPMFBYDashboardDetails(PMFBYModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
            var resultList = _resultListDI.SelectResult("pmfby.fnpmfbydashboarddetail", param);
            return resultList;
        }
    }
}
