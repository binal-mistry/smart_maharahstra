using System;
using System.Collections.Generic;
using System.Text;
using AlertNotificationsSenderService.Base;
using AlertNotificationsSenderService.Model;
using System.Text.RegularExpressions;
using Npgsql;
using System.Data;
using System.Data.Common;
using NpgsqlTypes;
using System.Net;
using System.Collections.Specialized;
using System.IO;
//using RestSharp;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Configuration;
using Nancy.Json;
using AlertNotificationsSenderService.DataAccessLayer;


namespace AlertNotificationsSenderService.DataAccessLayer
{
    class SMSDataAccess
    {
        BaseDataAccess dbConnection; // for database connection
        DataSet ds;
        NpgsqlCommand dbCmd = new NpgsqlCommand();  // for postresg command 
        int param1 = 1;
        string page = "SMS Notification";
        CommanDataAccess CDA = new CommanDataAccess();
        string urlconfig = ConfigurationManager.AppSettings["ConfigurationUrl"] + "Configuration/Get";
       // string ErrorLoggingAPIUrl = ConfigurationManager.AppSettings["BaseUrl"] + "log/error";

        // function to get data(to:mobile number, message) to send messages
        public void GetSmsData()
        //  public List<messagemodel> GetData()
        {
            
            List<messagemodel> ListSmsModel = new List<messagemodel>();
            DataSet ds = new DataSet();
            dbConnection = new BaseDataAccess();
            string spName = "public.\"spgetsmstransactionschedules\"";
            try
            {
                using (DbCommand dbCommand = dbConnection.GetStoredProcCommand("SELECT * FROM " + spName + "('ref1'); FETCH ALL IN \"ref1\";"))
                {
                    ds = dbConnection.ExecuteDataSet(dbCommand, CommandType.Text);
                    Console.WriteLine("\nGetSmsData database Called...");
                    if (ds != null && ds.Tables[1].Rows.Count > 0)
                    {
                        foreach (DataRow drReports in ds.Tables[1].Rows)
                        {
                            messagemodel SMSmodelList = new messagemodel()
                            {
                                #region Get data and set properties
                                id = (drReports["id"] is DBNull) ? Convert.ToInt64(null) : Convert.ToInt64(drReports["id"]),
                                to = (drReports["mobilenumberarray"] is DBNull) ? Convert.ToString(null) : Convert.ToString(drReports["mobilenumberarray"]),
                                content = (drReports["message"] is DBNull) ? Convert.ToString(null) : Convert.ToString(drReports["message"]),
                                scheduleddatetime = (drReports["scheduleddatetime"] is DBNull) ? Convert.ToDateTime(null) : Convert.ToDateTime(drReports["scheduleddatetime"]),
                                templatemasterid = (drReports["templatemasterid"] is DBNull) ? Convert.ToInt16(null) : Convert.ToInt16(drReports["templatemasterid"]),
                                identificationcode = (drReports["identificationcode"] is DBNull) ? Convert.ToInt32(null) : Convert.ToInt32(drReports["identificationcode"]),
                                #endregion
                            };
                            try{
                            SMSmodelList.status = Sendsms(SMSmodelList.to, SMSmodelList.content, SMSmodelList.identificationcode);
                        }
                            catch(Exception ex) { }
                            ListSmsModel.Add(SMSmodelList);
                        }
                       
                        UpdateSMSStatus(ListSmsModel);
                    }
                }
            }
            catch (Exception ex)
            {
                // ex.Message.ToString();
                string Operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
                CDA.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), Operation, null);
            }
        }

      


        //  function to send sms fast2sms
        public string Sendsms(string to, string content, int identificationcode)
        {
            string response;
           // string sendstatus = "fail";
            string surl = "";
            string sendstatus = "Fail";
            object inputJSON = new
            {
                smsTo = to,
                smsContent = content,
                smsIdentificationCode = identificationcode,
            };
            string jstring = (new JavaScriptSerializer()).Serialize(inputJSON);

            try
            {
                // get data from configuration api
                response = CDA.Getconfig(identificationcode, param1);               
             
                var contentData = JsonConvert.DeserializeObject<configurationmodel>(response);
                string strnotificationtype = contentData.notificationtype;
                var strconfigurationobject = contentData.configurationobject;
                var strparam = contentData.notificationtype;
                string sstrconfigurationobject = strconfigurationobject.ToString();
                sstrconfigurationobject = sstrconfigurationobject.ToString().Replace("\",\"", "&").Replace("{", "").Replace("\":\"", "=").Replace(",", "&").Replace("\"}", "");
                sstrconfigurationobject = sstrconfigurationobject.Replace("\"", "").Replace("URL=", "");
                Regex rgx = new Regex("&");
                sstrconfigurationobject = rgx.Replace(sstrconfigurationobject, "?", 1);
                surl = sstrconfigurationobject.Replace("@to", to).Replace("@message", content);

                    using (var web = new System.Net.WebClient())
                    {
                        try
                        {
                            string result = "";
                            
                            result = web.DownloadString(surl);
                            var myClass = Newtonsoft.Json.JsonConvert.DeserializeObject(result);
                            var details = JObject.Parse(result);
                            dynamic data = JObject.Parse(result);

                            // for getting status from stored procedure 
                            try
                            {
                                ds = new DataSet();
                                dbConnection = new BaseDataAccess();
                                string spName = "public.\"spgetresultdata\"";
                                try
                                {
                                    using (DbCommand dbCommand = dbConnection.GetStoredProcCommand("SELECT * FROM " + spName + "(:p_json,'ref1'); FETCH ALL IN \"ref1\";"))
                                    {
                                        dbConnection.AddInParameter(dbCommand, "p_json", NpgsqlDbType.Json, result);
                                        ds = dbConnection.ExecuteDataSet(dbCommand, CommandType.Text);
                                        if (ds != null && ds.Tables[1].Rows.Count > 0)
                                        {
                                            sendstatus = ds.Tables[1].Rows[0][0].ToString();
                                        }
                                    }
                                }
                                catch (Exception ex)
                                {
                                    //sendstatus = "OK";
                                }
                            }
                            catch (Exception ex)
                            {
                                // sendstatus = "OK";
                            }
                            if (sendstatus == "Sent")
                            { }
                            else
                            if ((sendstatus == "Fail" && (result.Contains("OK") || result.Contains("true") || (result.Contains("Status") && data.Status == 0))))
                            {
                                sendstatus = "Sent";
                            }
                            else
                            {
                                sendstatus = "Fail";
                            }

                           
                        }
                        catch (Exception ex)
                        {
                        string Operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
                        CDA.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), Operation, jstring);
                    }
                    }

               
            }
            catch (Exception ex)
            {
                string Operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
                CDA.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), Operation, jstring);
            }
            return sendstatus;
        }

      
       //  function to update status of  sms  sending
        private void UpdateSMSStatus(List<messagemodel> sendstatus)
        {
            ds = new DataSet();
            dbConnection = new BaseDataAccess();
            string spName = "public.\"spupdatesmsstatus\"";
            var jstring = JsonConvert.SerializeObject(sendstatus);
            try
            {
                using (DbCommand dbCommand = dbConnection.GetStoredProcCommand("SELECT * FROM " + spName + "(:p_json);"))
                {
                    dbConnection.AddInParameter(dbCommand, "p_json", NpgsqlDbType.Json, sendstatus);
                    ds = dbConnection.ExecuteDataSet(dbCommand, CommandType.Text);
                }
            }
            catch (Exception ex)
            {
                //ex.Message;
                string Operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
                CDA.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), Operation, jstring.ToString());
            }
        }

    }
}
