using CBOModule.Areas.CBO.Interface;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net.Mail;
using System.Net;
using System.Threading.Tasks;
using System;
using DocumentFormat.OpenXml.Wordprocessing;
using SmartMaharashtra.Business.Logger.ELK;
using System.Collections.Generic;
using SmartMaharashtra.Business.Common;

namespace CBOModule.Areas.CBO.Service
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;
        public string bccemail = "cbosmartmis@gmail.com";
        public EmailService(IConfiguration configuration, ILogger<EmailService> logger, Microsoft.Extensions.Options.IOptions<EmailSettings> emailsettings)
        {
            _configuration = configuration;
            Constant.EmailSettings = emailsettings.Value;
            _logger = logger;
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            try
            {
                //to = "";
                var smtpClient = new SmtpClient(Constant.EmailSettings.SmtpServer)
                {
                    Port = int.Parse(Constant.EmailSettings.SmtpPort),
                    Credentials = new NetworkCredential(Constant.EmailSettings.EmailId, Constant.EmailSettings.Password),
                    EnableSsl = true,
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(Constant.EmailSettings.EmailId),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true,
                };

                mailMessage.To.Add(to);
                mailMessage.Bcc.Add(bccemail);

                await smtpClient.SendMailAsync(mailMessage);
                _logger.LogInformation($"Email sent successfully to {to}");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to send email to {to}: {ex.Message}");
            }
        }
    }
}
