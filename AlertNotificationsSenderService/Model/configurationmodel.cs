using System;
using System.Collections.Generic;
using System.Text;

namespace AlertNotificationsSenderService.Model
{
    class configurationmodel
    {
        public int identificationcode { get; set; }
        public string notificationtype { get; set; }
        public object configurationobject { get; set; }
        public object param1 { get; set; }
    }
}
