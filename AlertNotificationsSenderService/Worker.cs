using AlertNotificationsSenderService.DataAccessLayer;
using AlertNotificationsSenderService.Model;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace AlertNotificationsSenderService
{
    public class Worker : BackgroundService
    {
        GetMailingDataAccess GMA = new GetMailingDataAccess();
        GetWhatsAppDataAccess GWA = new GetWhatsAppDataAccess();
        SMSDataAccess SDA = new SMSDataAccess();

        private readonly ILogger<Worker> _logger;
        private readonly WorkerOptions options;

        System.Timers.Timer timer;

        public Worker(ILogger<Worker> logger)
        {
            _logger = logger;
            InitializeTimer();
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                // _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
                _logger.LogInformation("Worker running at: {time}", DateTime.Now);
                await Task.Delay(1000, stoppingToken);
            }
        }

        public void InitializeTimer()
        {
            timer = new System.Timers.Timer(500);
            timer.Elapsed += (sender, e) => HandleTimer();
            timer.AutoReset = false;
            timer.Start();
            Console.Write("Press any key to exit... ");
            //Console.ReadKey();
        }

        private void HandleTimer()
        {
            NotificationSender();
            Console.WriteLine("\nTimer Call...");

            timer.Start();
        }

        public void NotificationSender()
        {
            GetMailingData();
            GetWhatsAppData();
            SDA.GetSmsData();
        }

        private void GetMailingData()
        {
            try
            {
                GMA.GetMailingData();
            }
            catch (Exception ex)
            {

            }
        }

        private void GetWhatsAppData()
        {
            try
            {
                GWA.GetWhatsAppData();
            }
            catch (Exception ex)
            {

            }
        }
    }
}
