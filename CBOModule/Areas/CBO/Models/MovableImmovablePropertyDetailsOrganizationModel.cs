using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO
{
    public class MovableImmovablePropertyDetailsOrganizationModel
    {
        public int id { get; set; }
        public string cbonumber { get; set; }
        public string assettypeid { get; set; }
        public int unit { get; set; }
        public int totalunits { get; set; }
        public int presentmarketvalueperunit { get; set; }
        public int totalmarketvalue { get; set; }
        public bool isactive { get; set; }
        public string userId { get; set; }
        public string createdon { get; set; }
    }
}
