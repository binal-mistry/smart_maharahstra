using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class ImplementingAgencyListModel
    {
        public int id { get; set; }
        public string name { get; set; }
        public int sequence { get; set; }
        public int accountcenterid { get; set; }
    }
    public class DistrictDataListModel
    {
        public int id { get; set; }
        public string name { get; set; }
        public int orgid { get; set; }
        //public int accountcenterid { get; set; }
    }
}
