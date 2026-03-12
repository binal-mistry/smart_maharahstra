using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class ProcurementStatusRequestModel
    {
        public string piuid { get; set; }
        public int? diuid { get; set; }
        public int typeofworkid { get; set; }
        public string riuid { get; set; }
        public int tenderrange { get; set; }
        public string projecttype { get; set; }
    }
}
