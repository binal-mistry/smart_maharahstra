using System;
using System.Collections.Generic;
using System.Text;

namespace KibanaLog
{
    public static class Constants
    {
        public static string KibanaApiURL { get; set; }        
        public static string DatabaseConnectionString { get; set; }
        public static string ModuleName { get; set; }

        public static string ELKTransactionAPI = "/transaction/transaction";
        public static string ELKActivityAPI = "/activity/activity";
        public static string ELKErrorAPI = "/error/error";        
        //public static string ELKSessionAPI { get; set; } // = "session/session";            
    }
}
