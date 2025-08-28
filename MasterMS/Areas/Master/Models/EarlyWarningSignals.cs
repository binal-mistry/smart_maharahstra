using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class EarlyWarningSignals
    {
        public int? Id { get; set; }
        public string UserId { get; set; }
        public string commodityname { get; set; }
        //public string commoditynamelocal { get; set; }
        public decimal price { get; set; }        
        public string datetime { get; set; }
        public bool isactive { get; set; }
        public int? commodityid { get; set; }

        public int year { get; set; }

        public int month { get; set; }
        public bool? isenable { get; set; }
    }
}
