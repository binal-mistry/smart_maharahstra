using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class CommodityMarketModel
    {
        public int? Id { get; set; }
        public string UserId { get; set; }
        public string commodityname { get; set; }
        public string commoditynamelocal { get; set; }
        public string newsupdate { get; set; }
        public string newsupdatelocal { get; set; }
        public string document { get; set; }
        public string documentlocal { get; set; }
        public bool isactive { get; set; }
        public bool? isenable { get; set; }
    }
}
