using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AlertNotificationAPIs.Model
{
    public class NotificationModel
    {
        public int id { get; set; }
        public int identificationcode { get; set; }
        public string notificationtype { get; set; }
        public string status { get; set; }
       // public object configurationobject { get; set; }
        public List<SMSModel> sms { get; set; }
        public List<EmailModel> email { get; set; }
        public List<WhatsAppModel> whatsapp { get; set; }
      //  public List<TemplateModel> templateobject { get; set; }
      //  public string createdby { get; set; }

        public string param1 { get; set; }
        public string param2 { get; set; }
        public string param3 { get; set; }
        public object param4 { get; set; }
        //public string MobileNo { get; set; }
        //public string Message { get; set; }
        //public string Templateobject {get; set; }
        //public DateTime ScheduleDatetime { get; set; }
    }
}
