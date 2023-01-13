using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Web;

namespace SmartMaharashtra.Business.Common
{
    public class SMSSettings
    {
        public string SMS_URL { get; set; }

        public string authkey { get; set; }
        public string route { get; set; }
        public string Sender { get; set; }
        public string SMS_Port { get; set; }
        public string SMS_User { get; set; }
        public string SMS_Passw { get; set; }
        public string SMS_SenderHeader { get; set; }
        public string SMS_type { get; set; }
        public string WebMailId { get; set; }
        public string WebmailPassword { get; set; }
        public string SmtpServer { get; set; }
        public string SmtpPort { get; set; }
        public int IsSMStobeSent { get; set; }

        public string RegistrationTampKey { get; set; }
        public string ChangePasswordTampKey { get; set; }
        public string ResetPasswordTampKey { get; set; }

        public string SendSMS(string Message, string Phone)
        {
            string smsDelivery = "0";
            string URL = Convert.ToString(Constant.smsSettings.SMS_URL);
            string authkey = Convert.ToString(Constant.smsSettings.authkey);
            string route = Convert.ToString(Constant.smsSettings.route);
            string Sender = Convert.ToString(Constant.smsSettings.Sender);

            string message = HttpUtility.UrlEncode(Message);
            //Prepare you post parameters
            StringBuilder sbPostData = new StringBuilder();
            sbPostData.AppendFormat("authkey={0}", authkey);
            sbPostData.AppendFormat("&mobiles={0}", Phone);
            sbPostData.AppendFormat("&message={0}", message);
            sbPostData.AppendFormat("&sender={0}", Sender);
            sbPostData.AppendFormat("&route={0}", route);
            sbPostData.AppendFormat("&unicode={0}", 1);
            try
            {
                //Create HTTPWebrequest
                HttpWebRequest httpWReq = (HttpWebRequest)WebRequest.Create(URL);
                //Prepare and Add URL Encoded data
                UTF8Encoding encoding = new UTF8Encoding();
                byte[] data = encoding.GetBytes(sbPostData.ToString());
                //Specify post method
                httpWReq.Method = "POST";
                httpWReq.ContentType = "application/x-www-form-urlencoded";
                httpWReq.ContentLength = data.Length;
                using (Stream stream = httpWReq.GetRequestStream())
                {
                    stream.Write(data, 0, data.Length);
                }
                //Get the response
                HttpWebResponse response = (HttpWebResponse)httpWReq.GetResponse();
                StreamReader reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8);
                string responseString = reader.ReadToEnd();

                smsDelivery = responseString.Replace("\"", "");
                if (smsDelivery.Length == 24)
                {
                    smsDelivery = "1";
                }
                else
                {
                    smsDelivery = "1";
                }
                //Close the response
                reader.Close();
                response.Close();
            }
            catch (SystemException ex)
            {
                smsDelivery = "0";
            }
            return smsDelivery;
        }

        public string SendSMSTamplate(string Message, string Phone, string TamplateKey)
        {
            string smsDelivery = "0";
            string URL = Convert.ToString(Constant.smsSettings.SMS_URL);
            string authkey = Convert.ToString(Constant.smsSettings.authkey);
            string route = Convert.ToString(Constant.smsSettings.route);
            string Sender = Convert.ToString(Constant.smsSettings.Sender);

            string message = HttpUtility.UrlEncode(Message);
            //Prepare you post parameters
            StringBuilder sbPostData = new StringBuilder();
            sbPostData.AppendFormat("authkey={0}", authkey);
            sbPostData.AppendFormat("&mobiles={0}", Phone);
            sbPostData.AppendFormat("&message={0}", message);
            sbPostData.AppendFormat("&sender={0}", Sender);
            sbPostData.AppendFormat("&route={0}", route);
            //sbPostData.AppendFormat("&unicode={0}", 1);
            sbPostData.AppendFormat("&Template_ID={0}", TamplateKey);
            try
            {
                //Create HTTPWebrequest
                HttpWebRequest httpWReq = (HttpWebRequest)WebRequest.Create(URL);
                //Prepare and Add URL Encoded data
                UTF8Encoding encoding = new UTF8Encoding();
                byte[] data = encoding.GetBytes(sbPostData.ToString());
                //Specify post method
                httpWReq.Method = "POST";
                httpWReq.ContentType = "application/x-www-form-urlencoded";
                httpWReq.ContentLength = data.Length;
                using (Stream stream = httpWReq.GetRequestStream())
                {
                    stream.Write(data, 0, data.Length);
                }
                //Get the response
                HttpWebResponse response = (HttpWebResponse)httpWReq.GetResponse();
                StreamReader reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8);
                string responseString = reader.ReadToEnd();

                smsDelivery = responseString.Replace("\"", "");
                if (smsDelivery.Length == 24)
                {
                    smsDelivery = "1";
                }
                else
                {
                    smsDelivery = "1";
                }
                //Close the response
                reader.Close();
                response.Close();
            }
            catch (SystemException ex)
            {
                smsDelivery = "0";
            }
            return smsDelivery;
        }
    }
}
