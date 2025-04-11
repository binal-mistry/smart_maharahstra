using Microsoft.Extensions.Hosting;
using CBOModule.Areas.CBO.Models;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Threading;

using System;
using CBOModule.Areas.CBO.Interface;
using Npgsql;
using System.Data;
using SmartMaharashtra.Business.Services.Repository;
using MasterMS.Areas.Shared.Services;
using DocumentFormat.OpenXml.Wordprocessing;
using SmartMaharashtra.Business.Common;
using ServiceStack;

namespace CBOModule.Areas.CBO.Service
{
    public class EslipEmailSchedulerService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<EslipEmailSchedulerService> _logger;
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;

        public EslipEmailSchedulerService(IServiceScopeFactory scopeFactory, ILogger<EslipEmailSchedulerService> logger, IEnumerable<INpgRepository> baseRepository,
                                       Microsoft.Extensions.Options.IOptions<EmailSettings> emailsettings, IEnumerable<IResultListDI> resultList)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
            Constant.EmailSettings = emailsettings.Value;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                DateTime now = DateTime.Now;
               //DateTime nextRun = now.Date.AddMinutes(1);
               DateTime nextRun = GetNextMondayAt(9, 30, 0);

                TimeSpan delay = nextRun - now;

                if (delay.TotalMilliseconds < 0)
                {
                    delay = TimeSpan.Zero; // Set delay to zero if it's negative
                }

                _logger.LogInformation($"Next email will be sent at {nextRun}");

                await Task.Delay(delay, stoppingToken);
                await SendReminderEmails();
            }
        }

        private DateTime GetNextMondayAt(int hour, int minute, int second)
        {
            DateTime now = DateTime.Now;
            int daysUntilMonday = ((int)DayOfWeek.Monday - (int)now.DayOfWeek + 7) % 7;
            if (daysUntilMonday == 0 && now.TimeOfDay > new TimeSpan(hour, minute, second))
                daysUntilMonday = 7;

            return now.Date.AddDays(daysUntilMonday).AddHours(hour).AddMinutes(minute).AddSeconds(second);
        }

        private async Task SendReminderEmails()
        {
            using (var scope = _scopeFactory.CreateScope())
            {
                var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

                await Task.Delay(500);
                var param = new List<NpgsqlParameter>();
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
                
                var jsonResult = await _resultListDI.SelectResultAsync("CBO.fngetcbodetailsbycbonumberorid", param);

                var result = JsonConvert.DeserializeObject<List<EslipEmailActionModel>>(jsonResult.Data);

                foreach (var user in result)
                {
                    if (!string.IsNullOrEmpty(user.cboemail))
                    {
                        string emailBody = GenerateEmailBody();
                        var subject = "Urgent: E-Slip Not Generated for Over 180 Days – Action Required";
                        await emailService.SendEmailAsync(user.cboemail, subject, emailBody);
                    }
                }

                var groupedUsers = result.GroupBy(x => x.diu);

                foreach (var userGroup in groupedUsers)
                {
                    string finalEmail = userGroup.FirstOrDefault().diuemail;
                    if (!string.IsNullOrEmpty(finalEmail))
                    {
                        string emailBody = GenerateDIUEmailBody(userGroup);
                        var subject = "Urgent: E-Slip Not Generated for Over 180 Days – Action Required";
                        await emailService.SendEmailAsync(finalEmail, subject, emailBody);
                    }
                }

            }
        }

        private string GenerateEmailBody()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("<html><body>");
            sb.AppendLine("<p>Dear Sir/Ma'am,</p>");
            sb.AppendLine("<p>Your e-slip has not been generated for more than 180 days since the tranche was released.</p>");
            sb.AppendLine("<p>Kindly complete the tender work and create the e-slip at the earliest.</p>");
            sb.AppendLine("<span>This is an auto-generated email from the PCMU Department – SMART Website.</span><br>");
            sb.AppendLine("<span>Please do not reply to this email as it is system-generated.</span><br>");
            sb.AppendLine("<p><b>Thank you,</b></p>");
            sb.AppendLine("<p><b>PCMU – SMART Office, Pune</b></p>");
            sb.AppendLine("</body></html>");

            return sb.ToString();
        }

        private string GenerateDIUEmailBody(IGrouping<string, EslipEmailActionModel> userGroup)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("<html><body>");
            sb.AppendLine("<p>Dear Nodal Officer,</p>");
            sb.AppendLine("<p>This is a reminder regarding the e-slip has not been generated for more than 180 days since the tranche was released. Kindly take the necessary action at the earliest.</p>");
            sb.AppendLine("<p><b>Pending List:</b></p>");

            sb.AppendLine("<ul>");
            int srNo = 1;
            foreach (var item in userGroup)
            {
                sb.AppendLine($"<li>{srNo}. <b>{item.cboname}</b> - ({item.tranchedaysdiff}) </li>");
                srNo++;
            }
            sb.AppendLine("</ul>"); // Close unordered list

            sb.AppendLine("<span>This is an auto-generated email from the PCMU Department – SMART Website.</span><br>");
            sb.AppendLine("<span>Please do not reply to this email as it is system-generated.</span><br>");
            sb.AppendLine("<p><b>Thank you,<p><b>");
            sb.AppendLine("<p><b>PCMU – SMART Office, Pune</b></p>");
            sb.AppendLine("</body></html>");

            return sb.ToString();
        }

    }
}
