using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class BuyerSellerEventModel
    {
        public int? id { get; set; }
        public int? chk { get; set; }
        public string eventdate { get; set; }
        public string eventtime { get; set; }
        public string communityname { get; set; }
        public string address { get; set; }
        public string areaofwork { get; set; }
        public string responsiblepersonname { get; set; }
        public string responsiblepersonnumber { get; set; }
        public int? numberofmember { get; set; }
        public int? cropid { get; set; }
        public string grade { get; set; }
        public string quantity { get; set; }
        public string facilitationbycbo { get; set; }
        public string userid { get; set; }
        public int completeeventid { get; set; }
        public List<CompleteEvenetModel> completeEventDetails { get; set; }
    }
    public class CompleteEvenetModel
    {
        public int? id { get; set; }
        public int eventmasterid { get; set; }
        public string projectimplementationroom { get; set; }
        public string communityname { get; set; }
        public string purchaseraddress { get; set; }
        public string isbuyerregwithapprovedsubcomponent { get; set; }
        public string agrigoodspurchase { get; set; }
        public string purchasevolume { get; set; }
        public string estimatedcost { get; set; }
        
    }
}
