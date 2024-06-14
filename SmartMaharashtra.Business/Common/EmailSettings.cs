using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Mail;

namespace SmartMaharashtra.Business.Common
{
    public class EmailSettings
    {
        public string SmtpServer { get; set; }
        public string SmtpPort { get; set; }
        public string EmailId { get; set; }
        public string Password { get; set; }
        public string EnableSsl { get; set; }
        public string SmtpUseDefaultCredentials { get; set; }
        public string ImapServer { get; set; }
        public string ImapPort { get; set; }
        public string CBOSmartMisEmailId { get; set; }
        public string CBOSmartMisPassword { get; set; }

        public int SendEmail(string to, string cc, string bcc, string body, string subject, List<string> attachmentpath=null)
        {
            int result;
            try
            {
                var email = new MailMessage(Constant.EmailSettings.EmailId, to);
                if (!string.IsNullOrEmpty(cc))
                {
                    email.CC.Add(cc);
                }
                if (!string.IsNullOrEmpty(bcc))
                {
                    email.Bcc.Add(bcc);
                }
                email.Subject = subject;
                email.SubjectEncoding = System.Text.Encoding.UTF8;
                email.Body = body;
                email.BodyEncoding = System.Text.Encoding.UTF8;
                email.IsBodyHtml = true;
                email.Priority = System.Net.Mail.MailPriority.High;
                if (attachmentpath != null)
                {
                    foreach (string attachmentObj in attachmentpath)
                    {
                        Attachment attachment = new Attachment(attachmentObj);
                        email.Attachments.Add(attachment);
                    }
                }
                var client = new SmtpClient();

                client.Port = Convert.ToInt32(Constant.EmailSettings.SmtpPort);
                client.EnableSsl = Convert.ToBoolean(Constant.EmailSettings.EnableSsl);
                client.DeliveryMethod = SmtpDeliveryMethod.Network;
                //client.UseDefaultCredentials = Convert.ToBoolean(Constant.EmailSettings.SmtpUseDefaultCredentials);
                client.UseDefaultCredentials = false;
                client.Credentials = new System.Net.NetworkCredential(Constant.EmailSettings.EmailId, Constant.EmailSettings.Password);
                client.Host = Constant.EmailSettings.SmtpServer;
                client.Send(email);

                result = 1;
            }
            catch (Exception ex)
            {
                result = 0;
            }
            return result;
        }
    }
}
