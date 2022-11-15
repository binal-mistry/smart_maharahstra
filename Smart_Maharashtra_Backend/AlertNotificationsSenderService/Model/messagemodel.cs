using System;
using System.Collections.Generic;
using System.Text;

namespace AlertNotificationsSenderService
{
    class messagemodel
    {
        public Int64 id { get; set; }
        public string to { get; set; }
        public string content { get; set; }
        public string status { get; set; }
        public DateTime scheduleddatetime { get; set; }
        public int templatemasterid { get; set; }
        public int identificationcode { get; set; }
    }
}
