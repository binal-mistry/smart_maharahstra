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
        public string cropid { get; set; }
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

    public class BuyerSellerRegistrationModel
    {
        public int id { get; set; }
        public string userid { get; set; }
        public int chk { get; set; }
        public BuyerRegistrationModel BuyerRegistrationModel { get; set; }
        public List<monthwisequantitydetail> monthwisequantitydetail { get; set; }
        public ProcurementPolicyModel ProcurementPolicyModel { get; set; }
    }

    public class BuyerRegistrationModel
    {

        public int? id { get; set; }
        public string buyername { get; set; }
        public string companyaddress { get; set; }
        public int talukaid { get; set; }
        public int districtid { get; set; }
        public string emailid { get; set; }
        public string dmllicense { get; set; }
        public string contactpersonname { get; set; }
        public string contactno { get; set; }
        public string contactpersonemail { get; set; }
        public string retailer { get; set; }
        public string wholesaler { get; set; }
        public string processor { get; set; }
        public string institutionbuyer { get; set; }
        public string exporter { get; set; }
        public string othercategorydetail { get; set; }
        public string procurementarea { get; set; }
        public int keycommodities { get; set; }
        public string othercommodity { get; set; }
        public int iscbosignedwithcbo { get; set; }
        public string mousignedcboname { get; set; }
        public int istradingcarriedout { get; set; }
        //public int quatitytradingyear { get; set; }
        public string commoditynameq1 { get; set; }
        public string quantityq1 { get; set; }
        public string priceq1 { get; set; }
        public string commoditynameq2 { get; set; }
        public string quantityq2 { get; set; }
        public string priceq2 { get; set; }
        public string reasonofnontrading { get; set; }
    }

    public class monthwisequantitydetail
    {
        public int? id { get; set; }
        public int? buyersellerregid { get; set; }
        public string grade { get; set; }
        public int? commodity { get; set; }
        public string jan { get; set; }
        public string feb { get; set; }
        public string march { get; set; }
        public string april { get; set; }
        public string may { get; set; }
        public string june { get; set; }
        public string july { get; set; }
        public string aug { get; set; }
        public string sep { get; set; }
        public string oct { get; set; }
        public string nov { get; set; }
        public string dec { get; set; }
        public bool isactive { get; set; }
        public string total { get; set; }
    }
    public class ProcurementPolicyModel
    {
        public int? id { get; set; }
        public string compliancerequirement { get; set; }
        public string procurementpolicy { get; set; }
        public string commoditycollection { get; set; }
        public string payment { get; set; }
    }
}
