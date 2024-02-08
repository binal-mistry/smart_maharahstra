using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class MarketIntelligenceRegistrationModel
    {
        public int id { get; set; }
        public string name { get; set; }
        public string occupation { get; set; }
        public int state { get; set; }
        public int district { get; set; }
        public int taluka { get; set; }
        public int village { get; set; }
        public string mobilenumber { get; set; }
        public string email { get; set; }
        public int gender{ get; set; }
        public int socialcategory { get; set; }
    }

    public class MarketIntelligenceOTPModel
    {
        public string email { get; set; }
        public string mobileno { get; set; }
        public string userid { get; set; }
        public int otpcode { get; set; }
        public bool isvarified { get; set; }
        public string createdon { get; set; }
        public string modifiedon { get; set; }
        public string newpassword { get; set; }
        public string confirmpassword { get; set; }
    }

    public class MarketlistModel
    {
        public string market_name { get; set; }
    }

    public class CommodityListModel
    {
        public string commodity { get; set; }
    }

    public class MarketPriceListModel
    {
        public string commodity { get; set; }
        public string arrivals { get; set; }
        public double modal_price { get; set; }

        public string  reported_date { get; set; }
    }
    public class MarketPriceInput
    {
        public string state { get; set; }
        public string district { get; set; }
        public string market { get; set; }
        public string commodity { get; set; }
    }
}
