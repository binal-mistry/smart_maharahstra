using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class BuyerSellerEventModel
    {
        public string eventdate { get; set; }
        public string eventtime { get; set; }
        public string communityname { get; set; }
        public string address { get; set; }
        public string areaofwork { get; set; }
        public string responsiblepersonname { get; set; }
        public int? responsiblepersonnumber { get; set; }
        public int? numberofmember { get; set; }
        public int? cropid { get; set; }
        public string grade { get; set; }
        public string quantity { get; set; }
        public string facilitationbycbo { get; set; }
        public string userid { get; set; }
    }
}
