using SmartMaharashtra.Business.Common;
using SmartMaharashtra.Business.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using Npgsql;
using System.Data;
using KibanaLog;
using KibanaLog.Models;

namespace SmartMaharashtra.Business.Logger.ELK
{
    public class ELKLogger : ICustomLogger
    {
        #region Common Properties
        //string module = "ITMS_Master";
        //string ErrorLoggingAPIUrl = Startup.LoggingAPIUrl + "log/error";
        //string TransactionLoggingAPIUrl = Startup.LoggingAPIUrl + "log/transaction";//
        #endregion
        
        public void Errorlog(string page, string stackTrace, string message, string operation, string jString, string UserId, string ClientId, string domainName)
        {
            try
            {
                object input = new
                {
                    UserId = string.IsNullOrEmpty(UserId) ? 0 : Convert.ToInt32(UserId),
                    ErrorStacktrace = Convert.ToString(stackTrace),
                    ErrorMessage = Convert.ToString(message),
                    //Module = Constant.logConfiguration.module,
                    Page = page,
                    Operation = operation,
                    DateTime = DateTime.Now,
                    Parameter1 = Convert.ToString(jString),
                    ClientId = ClientId,
                    DomainName = domainName
                };
                //string inputJson = (new JavaScriptSerializer()).Serialize(input);
                string inputJson = JsonConvert.SerializeObject(input);
                /*WebClient client = new WebClient();
                client.Headers["Content-type"] = "application/json";
                client.Encoding = Encoding.UTF8;*/

                // var response = client.UploadString(Constant.logConfiguration.ErrorLoggingAPIUrl, inputJson);

                LogModel logModel = JsonConvert.DeserializeObject<LogModel>(inputJson);
                LogClass.error(logModel);

                //try
                //{
                //    object returnValue = null;
                //    using (NpgsqlConnection conn = new NpgsqlConnection("Server=172.27.11.197;Port=2433;User Id=postgres;Password=FG%$@8^64!gfQ);Database=NMDC_Masters"))
                //    {
                //        if (conn.State == ConnectionState.Closed)
                //        {
                //            conn.Open();
                //        }
                //        using (NpgsqlCommand command = new NpgsqlCommand())
                //        {
                //            NpgsqlTransaction tran = conn.BeginTransaction();

                //            command.CommandText = "loggerror";
                //            command.CommandTimeout = 500;
                //            command.Connection = conn;
                //            var param = new List<NpgsqlParameter>();
                //            //command.Parameters.AddWithValue("@ref1", "ref1");
                //            command.Parameters.AddWithValue("@errormessage", inputJson);                            
                //            command.CommandType = CommandType.StoredProcedure;
                //            command.Transaction = tran;

                //            returnValue = command.ExecuteScalar();
                //            tran.Commit();
                //        }
                //    }
                //    //return returnValue;
                //}
                //catch (Exception ex)
                //{
                //    //clsLogger.WriteLog("NpgHelpoer found error while executing method ExecuteScalar", ex, LogLevel.Error, 0);
                //    throw ex;
                //}

            }
            catch(Exception ex)
            {

            }
        }

        public void Transactionlog(string page, string operation, string jString, string domainName)
        {
            try
            {
                object input = new
                {
                    UserId = 0,
                    DomainName = domainName,
                    //Module = Constant.logConfiguration.module,
                    Page = page,
                    Operation = operation,
                    DateTime = DateTime.Now,
                    RecordChange = Convert.ToString(jString),
                };
                //string inputJson = (new JavaScriptSerializer()).Serialize(input);
                string inputJson = JsonConvert.SerializeObject(input);

                /*WebClient client = new WebClient();
                client.Headers["Content-type"] = "application/json";
                client.Encoding = Encoding.UTF8;*/
                //var response = client.UploadString(Constant.logConfiguration.TransactionLoggingAPIUrl, inputJson);
                LogModel logModel = JsonConvert.DeserializeObject<LogModel>(inputJson);
                var response = LogClass.transaction(logModel);
            }
            catch(Exception ex)
            {

            }
        }

        public void Transactionlog(Log objlog)
        {
            try
            {
                
                object input = new
                {
                    UserId = objlog.UserId,
                    DomainName = objlog.DomainName,
                    //Module = Constant.logConfiguration.module,
                    Page = objlog.Page,
                    Operation = objlog.Operation,
                    DateTime = DateTime.Now,
                    RecordChange = Convert.ToString(objlog.RecordChange),
                    ClientId = objlog.ClientId,
                    UserName = objlog.loginUserName,
                    RoleName = objlog.masterrole

                };
                /*//string inputJson = (new JavaScriptSerializer()).Serialize(input);
                string inputJson = JsonConvert.SerializeObject(input);
                WebClient client = new WebClient();
                client.Headers["Content-type"] = "application/json";
                client.Encoding = Encoding.UTF8;
                //var response = client.UploadString(Constant.logConfiguration.TransactionLoggingAPIUrl, inputJson);*/
                LogModel logModel = JsonConvert.DeserializeObject<LogModel>(JsonConvert.SerializeObject(input));
                LogClass.transaction(logModel);
            }
            catch (Exception ex)
            {

            }
        }

        public void AcitivityLog(string page, string operation, string jString, string domainName, string UserId, string ClientId)
        {
            try
            {
                object input = new
                {
                    UserId = string.IsNullOrEmpty(UserId) ? 0 : Convert.ToInt32(UserId),
                    //Module = Constant.logConfiguration.module,
                    Page = page,
                    Operation = operation,
                    DateTime = DateTime.Now,
                    Parameter1 = Convert.ToString(jString),
                    ClientId = ClientId,
                    domainName = domainName
                };
                //string inputJson = (new JavaScriptSerializer()).Serialize(input);
                string inputJson = JsonConvert.SerializeObject(input);
                WebClient client = new WebClient();
                client.Headers["Content-type"] = "application/json";
                client.Encoding = Encoding.UTF8;
                //var response = client.UploadString(Constant.logConfiguration.ActivityLoggingAPIUrl, inputJson);

                LogModel logModel = JsonConvert.DeserializeObject<LogModel>(inputJson);
                LogClass.activity(logModel);
            }
            catch(Exception ex)
            {

            }
        }
    }
}
