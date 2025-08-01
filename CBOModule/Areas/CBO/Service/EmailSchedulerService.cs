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
using Microsoft.Extensions.Hosting;
using Npgsql;
using System.Data;
using SmartMaharashtra.Business.Services.Repository;
using MasterMS.Areas.Shared.Services;
using DocumentFormat.OpenXml.Wordprocessing;
using SmartMaharashtra.Business.Common;

namespace CBOModule.Areas.CBO.Service
{
    public class EmailSchedulerService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<EmailSchedulerService> _logger;
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;


        public EmailSchedulerService(IServiceScopeFactory scopeFactory, ILogger<EmailSchedulerService> logger, IEnumerable<INpgRepository> baseRepository,
                                        Microsoft.Extensions.Options.IOptions<EmailSettings> emailsettings,IEnumerable<IResultListDI> resultList)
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
                DateTime nextRun = GetNextMondayAt(10, 30, 0);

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

                //var param = new List<NpgsqlParameter>();
                //param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                //param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                ////if (!string.IsNullOrEmpty(userid))
                ////    param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, userid));
                //var jsonResult = await _resultListDI.SelectResultAsync("CBO.fngetpendingactiondetails", param);

                //var result = JsonConvert.DeserializeObject<List<PendingActionModel>>(jsonResult.Data);

                var result = await GetPendingActionsAsync();

                // Group by UserId
                var groupedUsers = result.GroupBy(x => x.AssignedUserId);

                foreach (var userGroup in groupedUsers)
                {
                    string finalEmail = userGroup.FirstOrDefault().FinalEmail;
                    if (!string.IsNullOrEmpty(finalEmail))
                    {
                        string emailBody = GenerateEmailBody(userGroup);
                        var subject = "Reminder: Pending Actions on CBO's Application – SMART Website";
                            await emailService.SendEmailAsync(finalEmail, subject, emailBody);
                    }
                }
            }
        }

        private async Task<List<PendingActionModel>> GetPendingActionsAsync()
        {
            try
            {
                var result = new List<PendingActionModel>();

                await using var conn = new NpgsqlConnection(Constant.siteConfiguration.ConnectionMaster);
                await conn.OpenAsync();

                const string sql = @"SELECT * FROM CBO.fngetpendingactiondetails(@p_chk, @p_userid)";

                await using var cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@p_chk", 0);
                cmd.Parameters.AddWithValue("@p_userid", DBNull.Value);

                await using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    result.Add(new PendingActionModel
                    {
                        UniqueForm = reader.IsDBNull(0) ? (int?)null : reader.GetInt32(0),
                        AssignedUserId = reader.IsDBNull(1) ? null : reader.GetString(1),
                        CboFormId = reader.IsDBNull(2) ? (int?)null : reader.GetInt32(2),
                        FormName = reader.IsDBNull(3) ? null : reader.GetString(3),
                        PendingCounts = reader.IsDBNull(4) ? (int?)null : reader.GetInt32(4),
                        UserId = reader.IsDBNull(5) ? null : reader.GetString(5),
                        Username = reader.IsDBNull(6) ? null : reader.GetString(6),
                        OriginalEmail = reader.IsDBNull(7) ? null : reader.GetString(7),
                        FinalEmail = reader.IsDBNull(8) ? null : reader.GetString(8)
                    });
                }
                return result;

            }
            catch (Exception ex) { 
                Console.WriteLine(ex.Message);
                return null;
            }
            
        }

        private string GenerateEmailBody(IGrouping<string, PendingActionModel> userGroup)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("<html><body>");
            sb.AppendLine("<p>Dear Nodal Officer,</p>");
            sb.AppendLine("<p>This is a reminder regarding the pending actions on CBO's application on the SMART website. Kindly take the necessary action at the earliest.</p>");
            sb.AppendLine("<p><b>Pending List:</b></p>");

            sb.AppendLine("<ul>");
            int srNo = 1;
            foreach (var item in userGroup)
            {
                sb.AppendLine($"<li>{srNo}. <b>{item.FormName}</b> - ({item.PendingCounts}) CBOs</li>");
                srNo++;
            }
            sb.AppendLine("</ul>"); // Close unordered list

            sb.AppendLine("<span>This is an auto-generated email from the PCMU Department – SMART Website.</span><br>");
            sb.AppendLine("<span>Please do not reply to this email as it is system-generated.</span><br>");
            sb.AppendLine("<span>Thank you,</span>");
            sb.AppendLine("<p><b>PCMU – SMART Office, Pune</b></p>");
            sb.AppendLine("</body></html>");

            return sb.ToString();
        }

    }
}
