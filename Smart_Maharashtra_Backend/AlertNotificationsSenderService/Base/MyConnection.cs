using AlertNotificationsSenderService.Model;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;

namespace AlertNotificationsSenderService.Base
{
    class MyConnection
    {
        private readonly IConfiguration configuration;
        public IConfiguration Configuration { get; }

        public static string connectionString = Program.options.ConnectionString; // = Configuration["ConnectionStrings:DefaultConnectionString"];

        public MyConnection(IConfiguration configuration)
        {
            Configuration = configuration;
            connectionString = configuration.GetConnectionString("DefaultConnectionString");
        }
    }
}
