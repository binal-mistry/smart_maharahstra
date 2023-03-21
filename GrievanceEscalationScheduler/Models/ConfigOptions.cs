using System;
using System.Collections.Generic;
using System.Text;

namespace GrievanceEscalationScheduler.Models
{
    public class ConfigOptions
    {
        public string IDMAPIUrl { get; set; }
        public string ConnectionString { get; set; }
        public EmailConfigurations EmailConfigurations { get; set; }
        public SMSConfigurations SMSConfigurations { get; set; }
    }

    public class EmailConfigurations
    {
        public string SmtpServer { get; set; }
        public string SmtpPort { get; set; }
        public string EmailId { get; set; }
        public string Password { get; set; }
        public string EnableSsl { get; set; }
        public string SmtpUseDefaultCredentials { get; set; }
    }

    public class SMSConfigurations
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
    }
}
