using System;
using System.Collections.Generic;
using System.Text;

namespace AlertNotificationsSenderService.Model
{
    class EmailModel
    {
        public string provider { get; set; }
        public string username { get; set; }
        public string password { get; set; }
        public int port { get; set; }
    }
}
