using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AlertNotificationAPIs.Model
{
    public class ConfigurationModel
    {
        public int Id { get; set; }
        public int IdentificationCode { get; set; }
        public string NotificationType { get; set; }
        public string status { get; set; }
        public object ConfigurationObject { get; set; }
        public string param1 { get; set; }
        public string param2 { get; set; }
        public string param3 { get; set; }
        public object param4 { get; set; }
      
    }

}
