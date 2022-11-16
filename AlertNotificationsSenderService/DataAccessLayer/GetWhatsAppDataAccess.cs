using AlertNotificationsSenderService.Base;
using AlertNotificationsSenderService.Model;
using Nancy.Json;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Net;
using System.Text;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;
using AlertNotificationsSenderService.DataAccessLayer;

namespace AlertNotificationsSenderService.DataAccessLayer
{
    class GetWhatsAppDataAccess
    {
        private DataSet ds;
        private BaseDataAccess dbConnection;
        string page = "WhatsApp Notification";
        int param1 = 3;
        CommanDataAccess CDA = new CommanDataAccess();
        string urlconfig = ConfigurationManager.AppSettings["ConfigurationUrl"] + "Configuration/Get";
       // string ErrorLoggingAPIUrl = ConfigurationManager.AppSettings["BaseUrl"] + "log/error";

        #region Get WhatsApp Data

        public DataTable GetWhatsAppData()
        {
            DataTable dt = new DataTable();

            ds = new DataSet();
            dbConnection = new BaseDataAccess();
            string spName = "public.\"spgetwhatsapptransactionschedules\"";
            try
            {
                string whatsappNotificationID = string.Empty;
                string whatsappNumberArray = string.Empty;
                string whatsappMessage = string.Empty;
                string whatsappAttachmentPath = string.Empty;
                int whatsappNoOfAttachments = 0;
                int identificationCode = 0;
                using (DbCommand dbCommand = dbConnection.GetStoredProcCommand("SELECT * FROM " + spName + "('ref1'); FETCH ALL IN \"ref1\";"))
                {
                    ds = dbConnection.ExecuteDataSet(dbCommand, CommandType.Text);

                    if (ds != null && ds.Tables.Count > 0)
                    {
                        dt = ds.Tables[1];
                        for (var i = 0; i < dt.Rows.Count; i++)
                        {
                            whatsappNotificationID = whatsappNotificationID + "," + dt.Rows[i]["whatsappnotificationid"].ToString();
                            whatsappNumberArray = dt.Rows[i]["mobilenumberarray"].ToString();
                            whatsappMessage = dt.Rows[i]["message"].ToString();
                            whatsappAttachmentPath = dt.Rows[i]["attachmentpath"].ToString();
                            whatsappNoOfAttachments = Convert.ToInt32(dt.Rows[i]["noofattachments"]);
                            identificationCode = Convert.ToInt32(dt.Rows[i]["identificationcode"]);
                            SendWhatsAppMessageFunction(whatsappNumberArray, whatsappMessage, whatsappAttachmentPath, whatsappNoOfAttachments, identificationCode);
                        }
                        if (whatsappNotificationID != string.Empty)
                        {
                            whatsappNotificationID = whatsappNotificationID.Substring(1);
                            UpdateWhatsAppMessageSentStatus(whatsappNotificationID);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                dt = null;
                string Operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
                CDA.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), Operation, null);
            }
            return dt;
        }

        #endregion

        #region WhatsApp Message Sending Functionality
        private void SendWhatsAppMessageFunction(string whatsappTo, string whatsappMessage, string whatsappAttachmentPath, int whatsappNoOfAttachments, int identificationcode)
        {
            object inputJSON = new
            {
                WhatsAppTo = whatsappTo,
                WhatsAppMessage = whatsappMessage,
                WhatsAppAttachmentPath = whatsappAttachmentPath,
                NoOfAttachments = whatsappNoOfAttachments,
            };
            string jstring = (new JavaScriptSerializer()).Serialize(inputJSON);
            try
            {
               
                var response = CDA.Getconfig(identificationcode, param1);                
                var contentData = Newtonsoft.Json.JsonConvert.DeserializeObject<AlertNotificationsSenderService.Model.WhatsAppModel>(response);
                string strnotificationtype = contentData.notificationType;
                var strconfigurationobject = contentData.configurationObject;

                var edataconfig = Newtonsoft.Json.JsonConvert.DeserializeObject<WhatsAppModel>((string)contentData.configurationObject);

                var accountSid = edataconfig.accountSid;
                var authToken = edataconfig.authToken;
                TwilioClient.Init(accountSid, authToken);

                char[] delimiterChars = { ',' };
                string[] whatsappNumberList = whatsappTo.Split(delimiterChars);

                foreach (var whatsappNumber in whatsappNumberList)
                {
                    var messageOptions = new CreateMessageOptions(
                    new PhoneNumber("whatsapp:" + whatsappNumber + ""));
                    messageOptions.From = new PhoneNumber("whatsapp:" + edataconfig.whatsappFromNumber + "");
                    messageOptions.Body = whatsappMessage;

                    if (whatsappNoOfAttachments > 0)
                    {
                        string[] whatsappAttachmentPathList = whatsappAttachmentPath.Split(delimiterChars);

                        foreach (var attachmentPath in whatsappAttachmentPathList)
                        {
                            var mediaUrl = new[] {
                            new Uri(attachmentPath)
                            }.ToList();
                            messageOptions.MediaUrl = mediaUrl;
                        }
                    }
                    var message = MessageResource.Create(messageOptions);
                }

            }
            catch (Exception ex)
            {
                
                    string Operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
                CDA.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), Operation, jstring.ToString());
            }
        }
        #endregion

        #region Update WhatsApp Message Sent Status

        private void UpdateWhatsAppMessageSentStatus(string whatsappNotificationIDs)
        {
            ds = new DataSet();
            dbConnection = new BaseDataAccess();
            string spName = "public.\"spupdatwhatsappmessagesentstatus\"";
            try
            {
                using (DbCommand dbCommand = dbConnection.GetStoredProcCommand("SELECT * FROM " + spName + "(:p_whatsappnotificationids);"))
                {
                    dbConnection.AddInParameter(dbCommand, "p_whatsappnotificationids", NpgsqlDbType.Text, whatsappNotificationIDs);
                    ds = dbConnection.ExecuteDataSet(dbCommand, CommandType.Text);
                }
            }
            catch (Exception ex)
            {
                //ex.Message;
            }
        }

        #endregion
    }
}
