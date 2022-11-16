using Nancy.Json;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Configuration;
using Newtonsoft.Json;

namespace AlertNotificationsSenderService.DataAccessLayer
{
    public class CommanDataAccess
    {
        #region Common Properties
        string module = "SSL_AlertNotificationScheduler";
        string ErrorLoggingAPIUrl = Program.options.LoggingAPIUrl + "log/error";
        string urlconfig = Program.options.ConfigAPIUrl + "Configuration/Get";
        #endregion

        // define data methods

        #region DataAccess Methods


        // Comman method  for Error Log 
        public void Errorlog(string page, string Stacktrace, string message, string operation, string jstring)
        {
            object input = new
            {
                UserId = 0,
                ErrorStacktrace = Convert.ToString(Stacktrace),
                ErrorMessage = Convert.ToString(message),
                Module = module,
                Page = page,
                Operation = operation,
                DateTime = DateTime.Now,
                Parameter1 = Convert.ToString(jstring),
            };
            string inputJson = (new JavaScriptSerializer()).Serialize(input);
            WebClient client = new WebClient();
            client.Headers["Content-type"] = "application/json";
            client.Encoding = Encoding.UTF8;
            
            var response = client.UploadString(ErrorLoggingAPIUrl, inputJson);

        }

        // Comman method  for to get Configuration API
        public string Getconfig(int identificationcode, int param1)
        {
            object input = new
            {
                IdentificationCode = identificationcode,
                param1 = param1
            };
            string inputconfig = (new JavaScriptSerializer()).Serialize(input);

            WebClient client = new WebClient();
            client.Headers["Content-type"] = "application/json";
            client.Encoding = Encoding.UTF8;
            var responseconfig = client.UploadString(urlconfig, inputconfig);
            var re = responseconfig.Replace('[', ' ').Replace(']', ' ');
            return re;
        }

        #endregion
    }
}
