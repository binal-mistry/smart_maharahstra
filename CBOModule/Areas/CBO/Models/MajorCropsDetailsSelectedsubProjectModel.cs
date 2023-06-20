using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO
{
    public class MajorCropsDetailsSelectedsubProjectModel
    {
        public int id { get; set; }
        public string cbonumber { get; set; }
        public List<MajorCropsDetailsSelectedsubProjectModellist> majorCropsDetailsSelectedsubProjectModellists { get; set; }
        public bool isactive { get; set; }
        public string userid { get; set; }
        public string createdon { get; set; }
    }

    public class MajorCropsDetailsSelectedsubProjectModellist
    {
        public int majorcropsdetailsselectedsubprojectmasterid { get; set; }
        public string crop { get; set; }
        public string cbomembersareaunderparticularcrop { get; set; }
        public string averageproductivity { get; set; }
        public string totalproduction { get; set; }
        public string marketablesurplus { get; set; }
        public string quantityproduceaggregatedsoldbycbo { get; set; }
        public string quantityproducesoldmemberindividuallevel { get; set; }
        public bool isactive { get; set; }
        public string cbonumber { get; set; }
    }
}
