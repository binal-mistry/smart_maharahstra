using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Net;
using BlueBoxAPIs;
using log4net;
using log4net.Config;
using LoggingAPIs.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Npgsql;
using Nest;
using System.Text.Json;
using Newtonsoft.Json.Linq;

namespace LoggingAPIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LogController : ControllerBase
    {
        #region Variables

        private static readonly ILog _log = LogManager.GetLogger(typeof(Program));
        string ElasticConnectionString = Startup.ElasticConnectionString;
        string ELKTransactionAPI = Startup.ELKTransactionAPI;
        string ELKActivityAPI = Startup.ELKActivityAPI;
        string ELKSessionAPI = Startup.ELKSessionAPI;
        string ELKErrorAPI = Startup.ELKErrorAPI;

        private DataTable dt;
        NpgsqlConnection dbConn = null;
        private readonly IConfiguration configuration;

        #endregion


        public LogController(IConfiguration config)
        {
            var logRepository = LogManager.GetRepository(Assembly.GetEntryAssembly());
            XmlConfigurator.Configure(logRepository, new FileInfo("log4net.config"));
            configuration = config;
        }



        #region APIS

        /// <summary>
        /// Add Transaction Trail Log
        /// </summary>
        /// <remarks>
        ///    Method : POST
        /// 
        ///    URL : */api/log/transaction
        ///    
        ///    Sample Request Body : 
        ///    {
        ///       "UserId":1,
        ///       "DomainName" : "AFCS/AVLS",
        ///       "Module" : "Master/Led",
        ///       "Page":"Led",
        ///       "Operation" : "Update",
        ///       "DateTime" : "18-08-2020",
        ///       "RecordChange": "[{'poleid':4,'Ledid':3,'Gatewayid':1,'polename':'abc'}]",
        ///       "ClientName" : "xyz",
        ///       "Parameter1" :  "[{'poleid':1,'Ledid':3,'Gatewayid':1,'polename':'abc'}]",
        ///       "Parameter2" : "",
        ///       "Parameter3" : "",
        ///       "Parameter4" : ""
        ///  }
        ///
        /// </remarks>
        /// <returns>A newly created TodoItem</returns>
        /// <response code="200">OK</response>
        /// <response code="400">Bad Request</response>
        [HttpPost, Route("transaction")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public string transaction([FromBody] Log LogData)
        {
            var StatusMessage = "Fail";
            var response = string.Empty;
            LogData.AddedDatetime = System.DateTime.Now;
            try
            {

                //var httpWebRequest = (HttpWebRequest)WebRequest.Create("" + ElasticConnectionString + ELKTransactionAPI);
                //httpWebRequest.ContentType = "application/json";
                //httpWebRequest.Method = "POST";

                //using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                //{
                //    string data = JsonConvert.SerializeObject(new
                //    {
                //        LogData.UserId,
                //        //LogData.UserName,
                //        LogData.DomainName,
                //        LogData.Module,
                //        LogData.Page,
                //        LogData.Operation,
                //        LogData.DateTime,
                //        LogData.RecordChange,
                //        LogData.ClientName,
                //        LogData.Parameter1,
                //        LogData.Parameter2,
                //        LogData.Parameter3,
                //        LogData.Parameter4,
                //        LogData.AddedDatetime
                //    });
                //    object dataObj = JsonConvert.DeserializeObject(data);

                //    streamWriter.Write(dataObj);
                //    streamWriter.Flush();
                //    streamWriter.Close();
                //}
                //var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                //using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                //{
                //    var result = streamReader.ReadToEnd();
                //    dynamic Resultdd = JsonConvert.DeserializeObject<LogResult>(result);

                //    var SuccessResult = Resultdd._shards.successful;
                //    var FailResult = Resultdd._shards.failed;

                //    if (Convert.ToInt32(SuccessResult) == 1)
                //    {
                //        StatusMessage = "Success";
                //    }
                //    else if (Convert.ToInt32(FailResult) == 1)
                //    {
                //        StatusMessage = "Fail";
                //    }
                //}
            }
            catch (Exception ex)
            {
                Console.WriteLine("In Transaction : " + ex.Message);
                Utility.LogError("Log", ex, "Transaction(HttpPost)");
                StatusMessage = "Fail";

            }
            dt = new DataTable();
            dt.Columns.Add("Status");

            dt.Rows.Add("Success");
            //dt.Rows.Add(StatusMessage);
            response = JsonConvert.SerializeObject(dt);
            return response;
        }

        /// <summary>
        /// Add Activity Trail Log
        /// </summary>
        /// <remarks>
        ///    Method : POST
        /// 
        ///    URL : */api/log/activity
        ///    
        ///    Sample Request Body : 
        ///      {
        ///         "UserId":1,
        ///         "DomainName" : "test3",
        ///         "Module" : "Report",
        ///         "Page":"Report",
        ///         "Operation" : "View",
        ///         "DateTime" : "19-08-2020",
        ///         "ClientName" : "xyz",
        ///         "Parameter1" :  "[{'poleid':1,'Ledid':3,'Gatewayid':1,'polename':'abc'}]",
        ///         "Parameter2" : "",
        ///         "Parameter3" : "",
        ///         "Parameter4" : ""
        ///     }
        ///
        /// </remarks>
        /// <returns>A newly created TodoItem</returns>
        /// <response code="200">OK</response>
        /// <response code="400">Bad Request</response>
        [HttpPost, Route("activity")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public string activity([FromBody] Log LogData)
        {
            var StatusMessage = "Fail";
            var response = string.Empty;
            //LogData.AddedDatetime = System.DateTime.Now;
            //try
            //{
            //    var httpWebRequest = (HttpWebRequest)WebRequest.Create("" + ElasticConnectionString + ELKActivityAPI);
            //    httpWebRequest.ContentType = "application/json";
            //    httpWebRequest.Method = "POST";

            //    using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
            //    {
            //        string data = JsonConvert.SerializeObject(new
            //        {
            //            LogData.UserId,
            //            // LogData.UserName,
            //            LogData.DomainName,
            //            LogData.Module,
            //            LogData.Page,
            //            LogData.Operation,
            //            LogData.DateTime,
            //            LogData.ClientName,
            //            LogData.Parameter1,
            //            LogData.Parameter2,
            //            LogData.Parameter3,
            //            LogData.Parameter4,
            //            LogData.AddedDatetime
            //        });

            //        object dataObj = JsonConvert.DeserializeObject(data);
            //        streamWriter.Write(dataObj);
            //        streamWriter.Flush();
            //        streamWriter.Close();
            //    }
            //    var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
            //    using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
            //    {
            //        var result = streamReader.ReadToEnd();
            //        dynamic Resultdd = JsonConvert.DeserializeObject<LogResult>(result);

            //        var SuccessResult = Resultdd._shards.successful;
            //        var FailResult = Resultdd._shards.failed;

            //        if (Convert.ToInt32(SuccessResult) == 1)
            //        {
            //            StatusMessage = "Success";
            //        }
            //        else if (Convert.ToInt32(FailResult) == 1)
            //        {
            //            StatusMessage = "Fail";
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine("In Transaction : " + ex.Message);
            //    Utility.LogError("Log", ex, "Transaction(HttpPost)");
            //    StatusMessage = "Fail";

            //}
            //dt = new DataTable();
            //dt.Columns.Add("Status");
            //dt.Rows.Add(StatusMessage);
            //response = JsonConvert.SerializeObject(dt);
            return response;
        }


        /// <summary>
        /// Add Session Trail Log
        /// </summary>
        /// <remarks>
        ///    Method : POST
        /// 
        ///    URL : */api/log/session
        ///    
        ///    Sample Request Body : 
        ///     {
        ///    "UserId":1,
        ///    "LoginSessionBoolean": "True",
        ///    "DomainName" : "ITMS",
        ///    "Module" : "Dashboard/Report",
        ///    "Page":"Ledreport",
        ///    "Operation" : "View",
        ///    "DateTime" : "18-08-2020",
        ///    "ClientName" : "Arvind",
        ///    "Parameter1" :  "[{'poleid':1,'Ledid':3,'Gatewayid':1,'polename':'abc'}]",
        ///    "Parameter2" : "",
        ///    "Parameter3" : "",
        ///    "Parameter4" : ""
        ///      }
        ///
        /// </remarks>
        /// <returns>A newly created TodoItem</returns>
        /// <response code="200">OK</response>
        /// <response code="400">Bad Request</response>
        [HttpPost, Route("session")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public string session([FromBody] Log LogData)
        {
            var StatusMessage = "Fail";
            var response = string.Empty;
            LogData.AddedDatetime = System.DateTime.Now;

            try
            {
                var httpWebRequest = (HttpWebRequest)WebRequest.Create("" + ElasticConnectionString + ELKSessionAPI);

                httpWebRequest.ContentType = "application/json";

                httpWebRequest.Method = "POST";

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string data = JsonConvert.SerializeObject(new
                    {
                        LogData.UserId,
                        // LogData.UserName,
                        LogData.LoginSessionBoolean,
                        LogData.DomainName,
                        LogData.Operation,
                        LogData.DateTime,
                        LogData.ClientName,
                        LogData.Parameter1,
                        LogData.Parameter2,
                        LogData.Parameter3,
                        LogData.Parameter4,
                        LogData.AddedDatetime
                    });
                    object dataObj = JsonConvert.DeserializeObject(data);

                    streamWriter.Write(dataObj);
                    streamWriter.Flush();
                    streamWriter.Close();
                }
                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    var result = streamReader.ReadToEnd();
                    dynamic Resultdd = JsonConvert.DeserializeObject<LogResult>(result);

                    var SuccessResult = Resultdd._shards.successful;
                    var FailResult = Resultdd._shards.failed;

                    if (Convert.ToInt32(SuccessResult) == 1)
                    {
                        StatusMessage = "Success";
                    }
                    else if (Convert.ToInt32(FailResult) == 1)
                    {
                        StatusMessage = "Fail";
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("In Transaction : " + ex.Message);
                Utility.LogError("Log", ex, "Transaction(HttpPost)");
                StatusMessage = "Fail";

            }
            dt = new DataTable();
            dt.Columns.Add("Status");
            dt.Rows.Add(StatusMessage);
            response = JsonConvert.SerializeObject(dt);
            return response;
        }


        /// <summary>
        /// Add Error Log
        /// </summary>
        /// <remarks>
        ///    Method : POST
        /// 
        ///    URL : */api/log/error
        ///    
        ///    Sample Request Body : 
        ///       {
        ///    "UserId":1,
        ///    "ErrorStacktrace": "Error in PoleMaster",
        ///    "Module" : "PoleMaster",
        ///    "Page":"Pole",
        ///    "Operation" : "View",
        ///    "DateTime" : "19-08-2020",
        ///    "ClientName" : "xyz",
        ///    "Parameter1" :  "[{'poleid':1,'Ledid':3,'Gatewayid':1,'polename':'abc'}]",
        ///    "Parameter2" : "",
        ///    "Parameter3" : "",
        ///    "Parameter4" : ""
        ///    }
        ///
        /// </remarks>
        /// <returns>A newly created TodoItem</returns>
        /// <response code="200">OK</response>
        /// <response code="400">Bad Request</response>
        [HttpPost, Route("error")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public string error([FromBody] Log LogData)
        {
            var StatusMessage = "Fail";
            var response = string.Empty;
            //LogData.AddedDatetime = System.DateTime.Now;

            //try
            //{
            //    var httpWebRequest = (HttpWebRequest)WebRequest.Create("" + ElasticConnectionString + ELKErrorAPI);
            //    httpWebRequest.ContentType = "application/json";
            //    httpWebRequest.Method = "POST";

            //    using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
            //    {
            //        string data = JsonConvert.SerializeObject(new
            //        {
            //            LogData.UserId,
            //            // LogData.UserName,
            //            LogData.ErrorStacktrace,
            //            LogData.ErrorMessage,
            //            LogData.Module,
            //            LogData.Page,
            //            LogData.Operation,
            //            LogData.DateTime,
            //            LogData.ClientName,
            //            LogData.Parameter1,
            //            LogData.Parameter2,
            //            LogData.Parameter3,
            //            LogData.Parameter4,
            //            LogData.AddedDatetime
            //        });
            //        object dataObj = JsonConvert.DeserializeObject(data);


            //        streamWriter.Write(dataObj);
            //        streamWriter.Flush();
            //        streamWriter.Close();
            //    }
            //    var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
            //    using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
            //    {
            //        var result = streamReader.ReadToEnd();
            //        dynamic Resultdd = JsonConvert.DeserializeObject<LogResult>(result);

            //        var SuccessResult = Resultdd._shards.successful;
            //        var FailResult = Resultdd._shards.failed;

            //        if (Convert.ToInt32(SuccessResult) == 1)
            //        {
            //            StatusMessage = "Success";
            //        }
            //        else if (Convert.ToInt32(FailResult) == 1)
            //        {
            //            StatusMessage = "Fail";
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine("In Transaction : " + ex.Message);
            //    Utility.LogError("Log", ex, "Transaction(HttpPost)");
            //    StatusMessage = "Fail";

            //}
            //dt = new DataTable();
            //dt.Columns.Add("Status");
            //dt.Rows.Add("Success");
            ////dt.Rows.Add(StatusMessage);
            //response = JsonConvert.SerializeObject(dt);
            return response;
        }

        #endregion


        //[HttpPost, Route("test")]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //[ProducesResponseType(StatusCodes.Status400BadRequest)]
        //public string test([FromBody] Log LogData)
        //{
        //    var StatusMessage = "Fail";
        //    var response = string.Empty;
        //    LogData.AddedDatetime = System.DateTime.Now;

        //    try
        //    {
        //        httpWebRequest.ContentType = "application/json";
        //        httpWebRequest.Method = "POST";

        //        using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
        //        {
        //            string data = JsonConvert.SerializeObject(new
        //            {
        //                LogData.UserId,
        //                // LogData.UserName,
        //                LogData.ErrorStacktrace,
        //                LogData.ErrorMessage,
        //                LogData.Module,
        //                LogData.Page,
        //                LogData.Operation,
        //                LogData.DateTime,
        //                LogData.ClientName,
        //                LogData.Parameter1,
        //                LogData.Parameter2,
        //                LogData.Parameter3,
        //                LogData.Parameter4,
        //                LogData.AddedDatetime,
        //            });
        //            object dataObj = JsonConvert.DeserializeObject(data);


        //            streamWriter.Write(dataObj);
        //            streamWriter.Flush();
        //            streamWriter.Close();
        //        }
        //        var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
        //        using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
        //        {
        //            var result = streamReader.ReadToEnd();
        //            dynamic Resultdd = JsonConvert.DeserializeObject<LogResult>(result);

        //            var SuccessResult = Resultdd._shards.successful;
        //            var FailResult = Resultdd._shards.failed;

        //            if (Convert.ToInt32(SuccessResult) == 1)
        //            {
        //                StatusMessage = "Success";
        //            }
        //            else if (Convert.ToInt32(FailResult) == 1)
        //            {
        //                StatusMessage = "Fail";
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine("In Transaction : " + ex.Message);
        //        Utility.LogError("Log", ex, "Transaction(HttpPost)");
        //        StatusMessage = "Fail";

        //    }
        //    dt = new DataTable();
        //    dt.Columns.Add("Status");
        //    dt.Rows.Add(StatusMessage);
        //    response = JsonConvert.SerializeObject(dt);
        //    return response;
        //}

    }
}