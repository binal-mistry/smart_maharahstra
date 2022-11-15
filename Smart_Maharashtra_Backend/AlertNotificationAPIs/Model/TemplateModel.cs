using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AlertNotificationAPIs.Model
{
    public class TemplateModel
    {
        public int IdentificationCode { get; set; }
        public string TemplateName { get; set; }
        public object TemplateBody { get; set; }
        public int TemplateIdentification { get; set; }
        public string param1 { get; set; }
        public string param2 { get; set; }
        public string param3 { get; set; }
        public object param4 { get; set; }
    }
}
