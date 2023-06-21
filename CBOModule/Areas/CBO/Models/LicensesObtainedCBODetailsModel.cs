using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO
{
    public class LicensesObtainedCBODetailsModel
    {

        public int id { get; set; }
        public string cbonumber { get; set; }
        public List<LicensesObtainedCBODetailslist> licensesObtainedCBODetailslists { get; set; }
        public bool isactive { get; set; }
        public string userid { get; set; }
        public string createdon { get; set; }
    }

    public class LicensesObtainedCBODetailslist
    {
        //public int licensesobtainedcbodetailslid { get; set; }
        public int licensesobtainedcbodetailsmasterid { get; set; }
        public string licensename { get; set; }
        public string issuingagencydepartment { get; set; }
        public string licenseno { get; set; }
        public string dateofissuing { get; set; }
        public string validity { get; set; }
        public bool isactive { get; set; }
        public string attachmentdetails { get; set; }
        public string cbonumber { get; set; }
    }
}
