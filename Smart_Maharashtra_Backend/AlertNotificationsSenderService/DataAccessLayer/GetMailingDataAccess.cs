using AlertNotificationsSenderService.Base;
using AlertNotificationsSenderService.DataAccessLayer;
using AlertNotificationsSenderService.Model;
//using Nancy.Json;
//using Nancy.Json.Simple;
using Newtonsoft.Json;
using NpgsqlTypes;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;



namespace AlertNotificationsSenderService.DataAccessLayer
{
    class GetMailingDataAccess
    {
        private DataSet ds;
        private BaseDataAccess dbConnection;
        CommanDataAccess CDA = new CommanDataAccess();
        int param1 = 2;
        string page = "Email Notification";
        string urlconfig = ConfigurationManager.AppSettings["ConfigurationUrl"] + "Configuration/Get";
       // string ErrorLoggingAPIUrl = ConfigurationManager.AppSettings["BaseUrl"] + "log/error";

        #region Get Mailing Data

        public DataTable GetMailingData()
        {
            DataTable dt = new DataTable();

            ds = new DataSet();
            dbConnection = new BaseDataAccess();
            string spName = "public.\"spgetemailtransactionschedules\"";
         
            //    string spName = "public.\"spgetemailtransactionschedules_forerror\""; // for error testing

            try
            {
                string emailNotificationID = string.Empty;
                string mailToArray = string.Empty;
                string mailCcArray = string.Empty;
                string mailBccArray = string.Empty;
                string mailSubject = string.Empty;
                string mailBody = string.Empty;
                string mailAttachmentPath = string.Empty;
                int mailNoOfAttachments = 0;
                int mailIdentificationcode = 0;
                using (DbCommand dbCommand = dbConnection.GetStoredProcCommand("SELECT * FROM " + spName + "('ref1'); FETCH ALL IN \"ref1\";"))
                {
                    ds = dbConnection.ExecuteDataSet(dbCommand, CommandType.Text);

                    if (ds != null && ds.Tables.Count > 0)
                    {
                        dt = ds.Tables[1];
                        for (var i = 0; i < dt.Rows.Count; i++)
                        {
                            emailNotificationID = emailNotificationID + "," + dt.Rows[i]["emailnotificationid"].ToString();
                            mailToArray = dt.Rows[i]["emailtoarray"].ToString();
                            mailCcArray = dt.Rows[i]["emailccarray"].ToString();
                            mailBccArray = dt.Rows[i]["emailbccarray"].ToString();
                            mailSubject = dt.Rows[i]["emailsubject"].ToString();
                            mailBody = dt.Rows[i]["message"].ToString();
                            mailAttachmentPath = dt.Rows[i]["attachmentpath"].ToString();
                            mailNoOfAttachments = Convert.ToInt32(dt.Rows[i]["noofattachments"]);
                            mailIdentificationcode = Convert.ToInt32(dt.Rows[i]["IdentificationCode"]);
                            try
                            {
                                SendMailFunction(mailToArray, mailCcArray, mailBccArray, mailSubject, mailBody, mailNoOfAttachments, mailAttachmentPath, mailIdentificationcode);
                            }
                            catch (Exception ex)
                            { }
                        }
                        if (emailNotificationID != string.Empty)
                        {
                            emailNotificationID = emailNotificationID.Substring(1);
                            UpdateMailSentStatus(emailNotificationID);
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

        #region Mail Sending Functionality
        private void SendMailFunction(string mailTo, string mailCc, string mailBcc, string mailSubject, string mailBody, int noOfAttachments, string mailAttachmentPath , int mailIdentificationcode)
        {
            object inputJSON = new
            {
                MailTo = mailTo,
                MailCC = mailCc,
                MailBcc = mailBcc,
                MailSubject = mailSubject,
                MailBody = mailBody,
                NoOfAttachments = noOfAttachments,
                MailAttachmentPath = mailAttachmentPath,
            };
            // string jstring = (new JavaScriptSerializer()).Serialize(inputJSON);
            string jstring = Newtonsoft.Json.JsonConvert.SerializeObject(inputJSON);
            try
            {
                using (MailMessage mail = new MailMessage())
                {
                 
                    // get data from configuration api
                    var response = CDA.Getconfig(mailIdentificationcode, param1);
                    
                    var contentData = Newtonsoft.Json.JsonConvert.DeserializeObject<AlertNotificationsSenderService.Model.configurationmodel>(response);
                    string strnotificationtype = contentData.notificationtype;
                    var strconfigurationobject = contentData.configurationobject;
                    dynamic data = Newtonsoft.Json.Linq.JObject.Parse(response);
                    dynamic dataconfig = Newtonsoft.Json.Linq.JObject.Parse((string)strconfigurationobject);
                    var edataconfig = Newtonsoft.Json.JsonConvert.DeserializeObject<EmailModel>((string)contentData.configurationobject);
                    mail.From = new MailAddress(edataconfig.username);
                    //mail.From = new MailAddress("amnex.Helpdesk@gmail.com");
                    mailTo= mailTo.ToString().Replace("\"", "").Replace("]", "").Replace("[", "");
                    mail.To.Add(mailTo);
                    if (mailCc != string.Empty)
                    {
                        ///  mail.CC.Add(mailCc);
                        ///  
                        mailCc = mailCc.ToString().Replace("\"", "").Replace("]", "").Replace("[", "");
                        mail.CC.Add(mailCc);
                    }
                    if (mailBcc != string.Empty)
                    {
                        mailBcc = mailBcc.ToString().Replace("\"", "").Replace("]", "").Replace("[", "");
                        mail.Bcc.Add(mailBcc);
                    }
                    mail.Subject = mailSubject;
                    mail.Body = mailBody;
                    mail.IsBodyHtml = true;

                    char[] delimiterChars = { ',' };
                    string[] mailAttachmentPathList = mailAttachmentPath.Split(delimiterChars);

                    if (noOfAttachments > 0)
                    {
                        foreach (var attachmentPath in mailAttachmentPathList)
                        {
                            mail.Attachments.Add(new Attachment(attachmentPath));
                        }
                    }

                    //for (int i = 0; i < noOfAttachments; i++)
                    //{
                    //    mail.Attachments.Add(new Attachment(mailAttachmentPath));
                    //}

                    //if (mailAttachmentPath != string.Empty)
                    //{
                    //    mail.Attachments.Add(new Attachment(mailAttachmentPath));
                    //}

                    //using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                    using (SmtpClient smtp = new SmtpClient(edataconfig.provider, edataconfig.port))
                    {
                        //smtp.Credentials = new NetworkCredential("amnex.Helpdesk@gmail.com", "AIPL@123");
                        smtp.Credentials = new NetworkCredential(edataconfig.username, edataconfig.password);
                        smtp.EnableSsl = true;
                       smtp.Send(mail);      
                    }
                }

                //MessageBox.Show("Email Sent");
            }
            catch (Exception ex)
            {
                string Operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
                CDA.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), Operation, jstring);
            }
        }
        #endregion

        #region Update Mail Sent Status

        private void UpdateMailSentStatus(string emailNotificationIDs)
        {
            ds = new DataSet();
            dbConnection = new BaseDataAccess();
            string spName = "public.\"spupdatemailsentstatus\"";
            try
            {
                using (DbCommand dbCommand = dbConnection.GetStoredProcCommand("SELECT * FROM " + spName + "(:p_emailnotificationids);"))
                {
                    dbConnection.AddInParameter(dbCommand, "p_emailnotificationids", NpgsqlDbType.Text, emailNotificationIDs);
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
