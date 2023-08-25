using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class LegalComplianceModel
    {
        public int id { get; set; }
        public string userid { get; set; }
        public int sourceid { get; set; }
        public List<LegalComplianceDetail> LegalComplianceDetail { get; set; }
    }
    public class LegalComplianceDetail
    {
        public int legalcompliaceid { get; set; }
        public string compliancedate { get; set; }
        //public DateTime? compliancedate { get; set; }
        public string reason { get; set; }
        public string notapplicableremark { get; set; }
        public bool authority { get; set; }
        public string formupload { get; set; }
        public int legalcompliancedetailid { get; set; }
        
    }
}
