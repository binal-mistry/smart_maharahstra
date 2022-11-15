using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace LoggingAPIs.DataAccessLayer.Base
{
    public static class MyConnection
    {
        //private static string connection = string.Format("Server={0};Port={1};User Id={2};Password={3};Database={4};SSL Mode=Prefer; Trust Server Certificate=true",
        //                    "172.16.59.131", 2433, "postgres", "D2H2kv^$marT&!", "BHUBANESWAR_AFCS");

        //public static string connectionString = connection;

        public static string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
    }
}
