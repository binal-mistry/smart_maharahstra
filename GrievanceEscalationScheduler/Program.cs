using GrievanceEscalationScheduler.Models;
using Microsoft.Extensions.Hosting;
using System;

namespace GrievanceEscalationScheduler
{
    public class Program
    {
        public static ConfigOptions options;

        public static void Main(string[] args)
        {
            //CreateHostBuilder(args).Build().Run();
            Console.WriteLine("Hello World!");
        }

        //public static IHostBuilder CreateHostBuilder(string[] args) =>
        //     Host.CreateDefaultBuilder(args)
        //         .ConfigureServices((hostContext, services) =>
        //         {
        //             IConfiguration configuration = hostContext.Configuration;
        //             options = configuration.GetSection("AppSettings").Get<ConfigOptions>();

        //             services.AddHostedService<EscalationWorker>();
        //             services.AddHostedService<IncidentWorker>();
        //             //services.AddHostedService<LicenceExpireWorker>();

        //             //services.AddHostedService<ConsumerWorker>();
        //             //services.AddHostedService<VehicleStaffTransferWorker>();
        //         });
    }
}
