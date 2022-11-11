using System;
using System.Collections.Generic;
using System.Text;

namespace AlertNotificationsSenderService.Model
{
    class WorkerOptions
    {
        public string ConnectionString { get; set; }
        public string LoggingAPIUrl { get; set; }
        public string ConfigAPIUrl { get; set; }
    }
}
