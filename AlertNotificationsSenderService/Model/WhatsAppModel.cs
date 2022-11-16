using System;
using System.Collections.Generic;
using System.Text;

namespace AlertNotificationsSenderService.Model
{
    class WhatsAppModel
    {
        public string accountSid { get; set; }
        public string authToken { get; set; }
        public string whatsappFromNumber { get; set; }
        public string notificationType { get; set; }
        public object configurationObject { get; set; }
    }
}
