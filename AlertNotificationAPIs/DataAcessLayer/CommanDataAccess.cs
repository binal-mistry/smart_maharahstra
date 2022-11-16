using Nancy.Json;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Net;

namespace AlertNotificationAPIs.DataAcessLayer
{
    public class CommanDataAccess
    {
        #region Common Properties
        string module = "SSL_AlertNotification";
        string ErrorLoggingAPIUrl = Startup.LoggingAPIUrl + "log/error";
        string TransactionLoggingAPIUrl = Startup.LoggingAPIUrl + "log/transaction";
        #endregion

        // define data methods

        #region DataAccess Methods


        // Comman method  for Error Log 
        // protected internal void Errorlog (string page,string Stacktrace, string message , string operation, string jstring )
        public void Errorlog(string page, string Stacktrace, string message, string operation, string jstring)
        {
            object input = new
            {
                UserId = 0,
                ErrorStacktrace = Convert.ToString(Stacktrace),
                ErrorMessage = Convert.ToString(message),
                Module = module,
                Page = page,
                Operation = operation ,
                DateTime = DateTime.Now,
                Parameter1 = Convert.ToString(jstring),              
            };
            string inputJson = (new JavaScriptSerializer()).Serialize(input);
            WebClient client = new WebClient();
            client.Headers["Content-type"] = "application/json";
            client.Encoding = Encoding.UTF8;

            var response = client.UploadString(ErrorLoggingAPIUrl, inputJson);
        }

        // Comman method  for Transaction Log 
          public void Transactionlog(string page, string operation, string jstring ,string Domainname)
        {
            object input = new
            {
                UserId = 0,
                DomainName = Domainname,
                Module = module,
                Page = page,
                Operation = operation,
                DateTime = DateTime.Now,
                RecordChange = Convert.ToString(jstring),
            };
            string inputJson = (new JavaScriptSerializer()).Serialize(input);
            WebClient client = new WebClient();
            client.Headers["Content-type"] = "application/json";
            client.Encoding = Encoding.UTF8;
            var response = client.UploadString(TransactionLoggingAPIUrl, inputJson);
        }

        #endregion
    }
}
