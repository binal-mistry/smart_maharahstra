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
    public class SellerRegistrationModel
    {
        public int id { get; set; }
        public string userid { get; set; }
        public int chk { get; set; }
        public SellerRegistrationDetail sellerRegistrationDetail { get; set; }
        public List<sellermonthwisequantitydetail> sellermonthwisequantitydetails { get; set; }
    }

    public class SellerRegistrationDetail
    {
        public int? id { get; set; }
        public string fpcname { get; set; }
        public string cbo_address { get; set; }
        public string cbo_district { get; set; }
        public string cbo_taluka { get; set; }
        public string cbo_email { get; set; }
        public string cp_name { get; set; }
        public string cp_contactno { get; set; }
        public string cp_email { get; set; }
        public string nameofbuyer { get; set; }
        public string buyeraddress { get; set; }
        public string buyerdistrict { get; set; }
        public string buyertaluka { get; set; }
        public string buyeremail { get; set; }
        public string buyercontactperson { get; set; }
        public string buyercontactpersonno { get; set; }
        public string buyercontactemail { get; set; }
        public int mousignedbuyer { get; set; }
        public int tradingbuyeragreement { get; set; }
        public string existingbuyercrop1 { get; set; }
        public string existingbuyerquantity1 { get; set; }
        public string existingbuyerprice1 { get; set; }
        public string existingbuyercrop2 { get; set; }
        public string existingbuyerquantity2 { get; set; }
        public string existingbuyerprice2 { get; set; }
        public string reasonofnontrading { get; set; }
        public string ta_nameofbuyer { get; set; }
        public string ta_buyeraddress { get; set; }
        public string ta_buyerdistrict { get; set; }
        public string ta_buyertaluka { get; set; }
        public string ta_buyeremail { get; set; }
        public string ta_contactpersonname { get; set; }
        public string ta_contactpersonno { get; set; }
        public string ta_contactpersonemail { get; set; }
        public string newbuyercrop1 { get; set; }
        public string newbuyerquantity1 { get; set; }
        public string newbuyerprice1 { get; set; }
        public string newbuyercrop2 { get; set; }
        public string newbuyerquantity2 { get; set; }
        public string newbuyerprice2 { get; set; }
    }

    public class sellermonthwisequantitydetail
    {
        public int? id { get; set; }
        public int? buyersellerregid { get; set; }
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
        public string grade { get; set; }
        public string commodity { get; set; }
    }

}
