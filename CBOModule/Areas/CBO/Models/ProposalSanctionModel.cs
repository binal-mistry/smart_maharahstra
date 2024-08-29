using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule
{
    public class ProposalSanctionModel
    {
        public int id { get; set; }
        public long spacnumber { get; set; }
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

    }
}
