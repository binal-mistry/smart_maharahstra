using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO
{
    public class AboutRegistrationOrganizationModel
    {
        public int id { get; set; }
        public string cbonumber { get; set; }
        public int organizationtypeid { get; set; }
        public bool isregistered { get; set; }
        public string actdescription { get; set; }
        public int registrationyear { get; set; }
        public string registrationnumber { get; set; }
        public string pannumber { get; set; }
        public string aadharnumber { get; set; }
        public decimal capitaloforganization { get; set; }
        public decimal paidupcapitalorganization { get; set; }
        public bool isactive { get; set; }
        public string userid { get; set; }
        public string createdon { get; set; }
        public string organizationtype { get; set; }
    }
}
