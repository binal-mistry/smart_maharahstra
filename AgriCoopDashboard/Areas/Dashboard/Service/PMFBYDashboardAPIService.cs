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
using System.Threading.Tasks;

namespace AgriCoopDashboard.Areas.Dashboard.Service
{
    public class PMFBYDashboardAPIService : IPMFBYDashboardAPI
    {
        private readonly string _basePMFBYAPIUrl = Constant.siteConfiguration.PMFBYAPIUrl;
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;
        ICustomLogger _customLogger;
        string page = "IPMFBYDashboardServices";

        public PMFBYDashboardAPIService(ICustomLogger customLogger, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList)
        {
            _customLogger = customLogger;
            _baseRepository = baseRepository.ElementAt(0);
            _resultListDI = resultList.ElementAt(0);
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
            HTTPRequestModel httpobj = new HTTPRequestModel();
            httpobj.URL = _basePMFBYAPIUrl + "get_districts?year=" + obj.year + "&seasonCode=" + obj.seasonCode + "&schemeCode=" + obj.schemeCode + "&stateCode=" + obj.stateCode;
            httpobj.MethodType = "GET";
            var apidataObj = Task.Run(() => GetRESTAPIResponse(httpobj, null, "text/plain"));
            apidataObj.Wait();
            //var apidata = APICommons.GetRESTAPIResponse(objhttp, model, "text/plain");
            PMFBYAPIData result1 = JsonConvert.DeserializeObject<PMFBYAPIData>(apidataObj.Result);

            if (result1.Data.Count > 0)
            {
                foreach(var data in result1.Data)
                {
                    data.season = obj.seasonCode;
                    data.stateName = "Maharastra";
                    data.year = obj.year.ToString();
                }
                var param = new List<NpgsqlParameter>();
                var resultList1 = new Result<DataTable>();

                var jString = JsonConvert.SerializeObject(obj);
                string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
                try
                {
                    param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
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
    }
}
