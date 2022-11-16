using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AlertNotificationAPIs.Model
{
    public class WhatsAppModel
    {

        public int identificationcode { get; set; }
        public string notificationtype { get; set; }

        public string mobileno { get; set; }
        public string message { get; set; }
        public List<string> attachments { get; set; }
       // // public string TemplateObject { get; set; }
        //public object templateobject { get; set; }

        public DateTime scheduleddatetime { get; set; }
        public string status { get; set; }
        public string param1 { get; set; }
        public string param2 { get; set; }
        public string param3 { get; set; }
        public object param4 { get; set; }
    }
}
