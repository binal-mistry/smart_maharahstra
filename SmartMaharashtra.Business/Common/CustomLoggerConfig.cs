using System;
using System.Collections.Generic;
using System.Text;

namespace SmartMaharashtra.Business.Common
{
    public class CustomLoggerConfig
    {
        public string module { get; set; }
        public string TransactionLoggingAPIUrl { get; set; }
        public string ErrorLoggingAPIUrl { get; set; }
        public string ActivityLoggingAPIUrl { get; set; }
    }
}
