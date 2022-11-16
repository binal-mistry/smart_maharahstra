using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore;
using BlueBoxAPIs;

namespace LoggingAPIs.Base
{
    public class DefaultConnection
    {
        // private readonly IConfiguration configuration;
        //  public static string connectionString;

        //public static string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnectionString"].ConnectionString;

        private readonly IConfiguration configuration;
       public IConfiguration Configuration { get; }


        public static string connectionString = Startup.DatabaseConnectionString;


        public DefaultConnection(IConfiguration configuration)
        {
            Configuration = configuration;
            connectionString = configuration.GetConnectionString("DatabaseConnectionString");

        }

        //public string DDefaultConnection()
        //{
        //     connectionString = configuration.GetConnectionString("DefaultConnectionString");
        //    return connectionString;
        //}
        //public static string DDefaultConnection()
        //{
        //   // connectionString = configuration.GetConnectionString("DefaultConnectionString");

        // //  return configuration.GetConnectionString("DefaultConnectionString"); ;
        //    return ConfigurationManager.ConnectionStrings["DefaultConnectionString"].ConnectionString;
        //}
        //    //ConfigurationManager.ConnectionStrings["DefaultConnectionString"].ConnectionString;

    }
}
