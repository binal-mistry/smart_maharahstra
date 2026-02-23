using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule
{
    public class ProposalSanctionModel
    {
        public int id { get; set; }
        public int spacnumber { get; set; }
        public string spacdate { get; set; }
        public long ordernumber { get; set; }
        public string orderdate { get; set; }
        public string detailscomponentwisedetails { get; set; }
        public bool isactive { get; set; }
        public string userid { get; set; }
        public string createdon { get; set; }
        public string cbonumber { get; set; }
        public string cbouserid { get; set; }

        public string spacapprovalfile { get; set; }
        public string revisedspac { get; set; }
        public string remark { get; set; }

        public string revisedspacapprovalfile { get; set; }

        public string ciiapproved { get; set; }
        public string ciiapprovedtotal { get; set; }
        public string pcmugrant { get; set; }
        public string cbocontribution { get; set; }
        public int sanctiondatdetails { get; set; }
        public string ciiapprovalfile { get; set; }
        public string spacapprovalamount { get; set; }
        public string revisedspacamount { get; set; }
        public string approvedsubproject { get; set; }

        public string moufilename { get; set; }
        public string totalapprovedamount { get; set; }
        public string expentitureamount { get; set; }
        public string approvedprojectcostamount { get; set; }       

    }
}
