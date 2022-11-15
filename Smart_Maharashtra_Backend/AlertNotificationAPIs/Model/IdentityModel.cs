using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AlertNotificationAPIs.Model
{
    public class IdentityModel
    {
        public int identificationcode { get; set; }
        public string modulename { get; set;}
        public string notificationtype { get; set; }
        public string status { get; set; }
      //  public int createdby { get; set; }
        public string param1 { get; set; }
        public string param2 { get; set; }
        public string param3 { get; set; }
        public object param4 { get; set; }
    }
}
