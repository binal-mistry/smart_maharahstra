using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class ProcurementStatusRequestModel
    {
        public int piuid { get; set; }
        public int? diuid { get; set; }
        public int typeofworkid { get; set; }
        public int? riuid { get; set; }
        public int tenderrange { get; set; }
    }
}
