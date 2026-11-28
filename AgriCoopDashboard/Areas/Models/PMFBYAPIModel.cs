using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AgriCoopDashboard.Areas.Models
{
    public class PMFBYAPIModel
    {
        public int year { get; set; }
        public string seasonCode { get; set; }
        public string schemeCode { get; set; }
        public int stateCode { get; set; }
        public int levelNo { get; set; }
        public string levelCode { get; set; }
        public int level_3_code { get; set; }
        public string level_4_code { get; set; }
        public string level_5_code { get; set; }

    }
    public class PMFBYAPIData
    {
        public List<StateData> Data { get; set; }
        
    }
    public class PMFBYDistrictData
    {
        public List<DistrictData> Data { get; set; }
    }
    public class StateData
    {
        public int PreventedSowing { get; set; }
        public string areaInsured { get; set; }
        public string claimFarmerBenefitedDist { get; set; }
        public int districtCount { get; set; }
        public int farmerCount { get; set; }
        public string farmerShare { get; set; }
        public string female { get; set; }
        public string gen { get; set; }
        public string goiShare { get; set; }
        public string grossPremium { get; set; }
        public int iuCount { get; set; }
        public int loanee { get; set; }
        public int localised { get; set; }
        public string male { get; set; }
        public string marginal { get; set; }
        public int midTerm { get; set; }
        public int nonLoanee { get; set; }
        public string obc { get; set; }
        public string other { get; set; }
        public int postHarvest { get; set; }
        public int rwbcis { get; set; }
        public string sc { get; set; }
        public string scheme { get; set; }
        public string season { get; set; }
        public string small { get; set; }
        public string st { get; set; }
        public string stateCode { get; set; }
        public string stateName { get; set; }
        public string stateShare { get; set; }
        public string sumInsured { get; set; }
        public int totalClaimPaid { get; set; }
        public string transgender { get; set; }
        public string updatedAt { get; set; }
        public string year { get; set; }
        public int yield { get; set; }
        public string districtCode { get; set; }
        public string districtName { get; set; }
        public string nextLevelParams { get; set; }
        public string createdAt { get; set; }
        public string level4Code { get; set; }
        public string level4Name { get; set; }
        public string levelCode { get; set; }
        public string levelName { get; set; }
        public string topLevelName { get; set; }
        public string level5Code { get; set; }
        public string level5Name { get; set; }
        public string level6Code { get; set; }
        public string level6Name { get; set; }
        public string villageCode { get; set; }
        public string villageName { get; set; }
    }
    public class DistrictData{

    }

    public class VanamatiModel
    {
        public DateTime from_date { get; set; }
        public DateTime to_date { get; set; }
    }

    public class PMFBYModel
    {
        public int? check { get; set; }
    }
}
