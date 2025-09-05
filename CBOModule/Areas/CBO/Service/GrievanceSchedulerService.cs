using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Npgsql;
using SmartMaharashtra.Business.Common;
using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Database.Domain.Common;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System;
using Microsoft.Extensions.Hosting;
using MasterMS.Areas.Shared.Services;
using CBOModule.Areas.CBO.Models;
using CBOModule.Areas.CBO.Interface;

namespace CBOModule.Areas.CBO.Service
{
    public class GrievanceSchedulerService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<GrievanceSchedulerService> _logger;
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;


        public GrievanceSchedulerService(IServiceScopeFactory scopeFactory, ILogger<GrievanceSchedulerService> logger, IEnumerable<INpgRepository> baseRepository,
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
                //DateTime nextRun = now.Date.AddMinutes(2);
                 DateTime nextRun = GetNextDailyTime(10, 30, 0);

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

        private DateTime GetNextDailyTime(int hour, int minute, int second)
        {
            DateTime now = DateTime.Now;
            DateTime nextRun = now.Date.AddHours(hour).AddMinutes(minute).AddSeconds(second);

            if (now > nextRun)
            {
                // If time today has passed, schedule for tomorrow
                nextRun = nextRun.AddDays(1);
            }

            return nextRun;
        }

        private async Task SendReminderEmails()
        {
            using (var scope = _scopeFactory.CreateScope())
            {
                var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

                await Task.Delay(500);

                var result = await GetPendingActionsAsync();

                // Group by UserId
                var groupedUsers = result.GroupBy(x => x.grievanceassigneduser);

                foreach (var userGroup in groupedUsers)
                {
                    string finalEmail = userGroup.FirstOrDefault().finalemail;
                    if (!string.IsNullOrEmpty(finalEmail))
                    {
                        string emailBody = GenerateEmailBody(userGroup);

                        string subject = "Reminder: Pending Actions on Grievance – SMART Website";

                        await emailService.SendEmailAsync(finalEmail, subject, emailBody);

                    }
                }
            }
        }

        private async Task<List<EmailSchedulerModel>> GetPendingActionsAsync()
        {
            try
            {
                var result = new List<EmailSchedulerModel>();
                var param = new List<NpgsqlParameter>();
                var resultList = new Result<string>();

                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));

                resultList = _resultListDI.SelectResult("Grievance.fngetpendinggrievanceactiondetails", param);

                result = JsonConvert.DeserializeObject<List<EmailSchedulerModel>>(resultList.Data);

                return result;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }

        }

        private string GenerateEmailBody(IGrouping<string, EmailSchedulerModel> userGroup)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("<html><body>");
            sb.AppendLine("<p>Dear Sir/Medem,</p>");
            sb.AppendLine("<p>This is a reminder regarding the pending actions on Grievance on the SMART website. Kindly take the necessary action at the earliest.</p>");
            sb.AppendLine("<p><b>Pending Grievance Id:</b></p>");

            sb.AppendLine("<ul>");
            int srNo = 1;
            foreach (var item in userGroup)
            {
                sb.AppendLine($"<li>{srNo}. <b>{item.grievancecode}</b> </li>");
                srNo++;
            }
            sb.AppendLine("</ul>"); // Close unordered list

            sb.AppendLine("<span>This is an auto-generated email from the PCMU Department – SMART Website.</span><br>");
            sb.AppendLine("<span>Please do not reply to this email as it is system-generated.</span><br><br>");
            sb.AppendLine("<span>Thank you,</span>");
            sb.AppendLine("<p><b>PCMU – SMART Office, Pune</b></p>");
            sb.AppendLine("</body></html>");

            return sb.ToString();
        }
    }
}
