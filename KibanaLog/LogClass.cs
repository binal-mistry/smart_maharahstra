using KibanaLog.Models;
using Newtonsoft.Json;
using System;
using System.Data;
using System.IO;
using System.Net;
using System.Text;

namespace KibanaLog
{
    public static class LogClass
    {
        private static DataTable dataTable;

        public static string transaction(/*[FromBody]*/ LogModel LogData)
        {
            var StatusMessage = "Failed";
            var response = string.Empty;
            try
            {
                LogData.AddedDatetime = System.DateTime.Now;
                LogData.Module = Constants.ModuleName;
                try
                {
                    var httpWebRequest = (HttpWebRequest)WebRequest.Create("" + Constants.KibanaApiURL + Constants.ELKTransactionAPI);
                    httpWebRequest.ContentType = "application/json";
                    httpWebRequest.Method = "POST";

                    using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                    {
                        string data = JsonConvert.SerializeObject(new
                        {
                            LogData.UserId,
                            //LogData.UserName,
                            LogData.DomainName,
                            LogData.Module,
                            LogData.Page,
                            LogData.Operation,
                            LogData.DateTime,
                            LogData.RecordChange,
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
                        dynamic Resultdd = JsonConvert.DeserializeObject<KibanaLogResult>(result);

                        var SuccessResult = Resultdd._shards.successful;
                        var FailResult = Resultdd._shards.failed;

                        if (Convert.ToInt32(SuccessResult) == 1)
                        {
                            StatusMessage = "Logs successfully added to Kibana system";
                        }
                        else if (Convert.ToInt32(FailResult) == 1)
                        {
                            StatusMessage = "Error while adding logs into Kibana system";
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("In Transaction method: " + ex.Message);
                    //Utility.LogError("Log", ex, "Transaction(HttpPost)");
                    StatusMessage = ex.Message;
                }
                dataTable = new DataTable();
                dataTable.Columns.Add("Status");
                dataTable.Rows.Add(StatusMessage);
                response = JsonConvert.SerializeObject(dataTable);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return response;
        }
        public static string activity(/*[FromBody]*/ LogModel LogData)
        {
            var StatusMessage = "Failed";
            var response = string.Empty;
            try
            {
                LogData.AddedDatetime = System.DateTime.Now;
                LogData.Module = Constants.ModuleName;
                try
                {
                    var httpWebRequest = (HttpWebRequest)WebRequest.Create("" + Constants.KibanaApiURL + Constants.ELKActivityAPI);
                    httpWebRequest.ContentType = "application/json";
                    httpWebRequest.Method = "POST";

                    using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                    {
                        string data = JsonConvert.SerializeObject(new
                        {
                            LogData.UserId,
                            // LogData.UserName,
                            LogData.DomainName,
                            LogData.Module,
                            LogData.Page,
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
                        dynamic Resultdd = JsonConvert.DeserializeObject<KibanaLogResult>(result);

                        var SuccessResult = Resultdd._shards.successful;
                        var FailResult = Resultdd._shards.failed;

                        if (Convert.ToInt32(SuccessResult) == 1)
                        {
                            StatusMessage = "Logs successfully added to Kibana system";
                        }
                        else if (Convert.ToInt32(FailResult) == 1)
                        {
                            StatusMessage = "Error while adding logs into Kibana system";
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("In Activity method : " + ex.Message);
                    //Utility.LogError("Log", ex, "Transaction(HttpPost)");
                    StatusMessage = ex.Message;
                }
                dataTable = new DataTable();
                dataTable.Columns.Add("Status");
                dataTable.Rows.Add(StatusMessage);
                response = JsonConvert.SerializeObject(dataTable);
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return response;
        }
        public static string error(/*[FromBody]*/ LogModel LogData)
        {
            var StatusMessage = "Fail";
            var response = string.Empty;
            try
            {
                LogData.AddedDatetime = System.DateTime.Now;
                LogData.Module = Constants.ModuleName;

                try
                {
                    var httpWebRequest = (HttpWebRequest)WebRequest.Create("" + Constants.KibanaApiURL + Constants.ELKErrorAPI);
                    httpWebRequest.ContentType = "application/json";
                    httpWebRequest.Method = "POST";

                    using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                    {
                        string data = JsonConvert.SerializeObject(new
                        {
                            LogData.UserId,
                            // LogData.UserName,
                            LogData.ErrorStacktrace,
                            LogData.ErrorMessage,
                            LogData.Module,
                            LogData.Page,
                            LogData.Operation,
                            LogData.DateTime,
                            LogData.ClientName,
                            LogData.Parameter1,
                            LogData.Parameter2,
                            LogData.Parameter3,
                            LogData.Parameter4,
                            LogData.AddedDatetime,
                            LogData.DomainName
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
                        dynamic Resultdd = JsonConvert.DeserializeObject<KibanaLogResult>(result);

                        var SuccessResult = Resultdd._shards.successful;
                        var FailResult = Resultdd._shards.failed;

                        if (Convert.ToInt32(SuccessResult) == 1)
                        {
                            StatusMessage = "Logs successfully added to Kibana system";
                        }
                        else if (Convert.ToInt32(FailResult) == 1)
                        {
                            StatusMessage = "Error while adding logs into Kibana system";
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("In Error method : " + ex.Message);
                    //Utility.LogError("Log", ex, "Transaction(HttpPost)");
                    StatusMessage = ex.Message;
                }
                dataTable = new DataTable();
                dataTable.Columns.Add("Status");
                dataTable.Rows.Add(StatusMessage);
                response = JsonConvert.SerializeObject(dataTable);
                
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return response;
        }
        public static string indexPattern(dynamic LogData, string indexPatternURL)
        {
            var StatusMessage = "Failed";
            var response = string.Empty;

            bool checkResult = checkForJsonObject(LogData); //Checking if the received object is of type JsonObject or not because Kibana only accepts Json Object
            if(checkResult)
            {
                LogData.AddedDatetime = System.DateTime.Now;               
                try
                {
                    var httpWebRequest = (HttpWebRequest)WebRequest.Create("" + Constants.KibanaApiURL + indexPatternURL);
                    httpWebRequest.ContentType = "application/json";
                    httpWebRequest.Method = "POST";

                    using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                    {
                        object dO = LogData; //setting key value fields

                        streamWriter.Write(dO);
                        streamWriter.Flush();
                        streamWriter.Close();
                    }
                    var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse(); //Receiving Kibana's response
                    using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                    {
                        var result = streamReader.ReadToEnd();
                        dynamic Resultdd = JsonConvert.DeserializeObject<KibanaLogResult>(result);

                        var SuccessResult = Resultdd._shards.successful;
                        var FailResult = Resultdd._shards.failed;

                        if (Convert.ToInt32(SuccessResult) == 1)
                        {
                            StatusMessage = "Logs successfully added to Kibana system";
                        }
                        else if (Convert.ToInt32(FailResult) == 1)
                        {
                            StatusMessage = "Error while adding logs into Kibana system";
                        }
                    }
                }
                catch (Exception ex)
                {
                    StatusMessage = "ERROR - " + ex.Message;
                }
                dataTable = new DataTable();
                dataTable.Columns.Add("Status");
                dataTable.Rows.Add(StatusMessage);
                response = JsonConvert.SerializeObject(dataTable);                
            }
            else
            {
                StatusMessage = "Received input parameter is not of type JObject (JSONOBJECT)";
                dataTable = new DataTable();
                dataTable.Columns.Add("Status");
                dataTable.Rows.Add(StatusMessage);
                response = JsonConvert.SerializeObject(dataTable);
            }
            return response;
        }

        public static bool checkForJsonObject(dynamic dynamicModel)
        {
            try
            {
                if (dynamicModel.GetType() == typeof(Newtonsoft.Json.Linq.JObject))
                    return true;
            }
            catch(Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return false;
        }
    }
}
