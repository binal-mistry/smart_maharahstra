using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class MnEFormsDetails
    {
        public List<MarketLinkageMapDetails> MarketLinkageMapDetail { get; set; }
        public List<FinanceDetails> FinanceDetails { get; set; }
        public List<FarmerReachDetails> FarmerReachDetails { get; set; }
        public List<MarketLinkageCMADetails> MarketLinkageCMADetails { get; set; }
        public List<EmploymentGenerationDetails> EmploymentGenerationDetails { get; set; }
        public List<MnEYearMonthData> MnEYearData { get; set; }
        public List<MnEYearMonthData> MnEMonthData { get; set; }
        public List<CSATechnologyDetails> CSATechnologyDetails { get; set; }
    }
    public class MarketLinkageMapDetails
    {
        public int id { get; set; }
        public int? month { get; set; }
        public string year { get; set; }
        public string date { get; set; }
        public string description { get; set; }
        public int? marketlinkagedetailid { get; set; }
        public bool? isparent { get; set; }
        public string monthremark { get; set; }
        public string descriptionlocal { get; set; }


    }
    public class FinanceDetails
    {
        public int id { get; set; }
        public int? month { get; set; }
        public string year { get; set; }
        public string date { get; set; }
        public string description { get; set; }
        public int? financedetailid { get; set; }
        public bool? isparent { get; set; }
        public string monthremark { get; set; }
        public string descriptionlocal { get; set; }
    }
    public class FarmerReachDetails
    {
        public int id { get; set; }
        public int? month { get; set; }
        public string year { get; set; }
        public string date { get; set; }
        public string description { get; set; }
        public int? farmerreachdetailid { get; set; }
        public bool? isparent { get; set; }
        public string monthremark { get; set; }
        public string descriptionlocal { get; set; }
    }
    public class MarketLinkageCMADetails
    {
        public int id { get; set; }
        public int? month { get; set; }
        public string year { get; set; }
        public string date { get; set; }
        public string description { get; set; }
        public int? marketlinkagecmadetailid { get; set; }
        public bool? isparent { get; set; }
        public int? parentid { get; set; }
        public string monthremark { get; set; }
        public string descriptionlocal { get; set; }
        public string response { get; set; }
    }

    public class EmploymentGenerationDetails
    {
        public int id { get; set; }
        public int? month { get; set; }
        public string year { get; set; }
        public string date { get; set; }
        public string description { get; set; }
        public int? empgenerationdetailid { get; set; }
        public bool? isparent { get; set; }
        public int? parentid { get; set; }
        public string monthremark { get; set; }
        public string descriptionlocal { get; set; }
        public string response { get; set; }
        public int? categoryid { get; set; }
        public int? subcategoryid { get; set; }
    }
    public class MnEYearMonthData
    {
        public int id { get; set; }
        public string name { get; set; }
        public bool? isactive { get; set; }
    }

    public class CSATechnologyMasterDetails
    {
        public List<CSATechnologyDetails> CSATechnologyDetails { get; set; }
    }

    public class CSATechnologyDetails
    {
        public int id { get; set; }
        public string nameofthepiu { get; set; }
        public string approvedsubject { get; set; }
        public string nameofcbo { get; set; }
        public string typeofcbo { get; set; }
        public string totalmemberfarmercbo { get; set; }
        public string cbomembertrainedcsatechnology { get; set; }
        public string adoptedcsatechnology { get; set; }
        public string totalcbomemberadoptcsatech { get; set; }
        public string areacoveredcsatechnologyadopt { get; set; }
        public string response { get; set; }
        public string description { get; set; }
        public string csatechnologyname { get; set; }
        public string approvedsubjectname { get; set; }
        public string piuname { get; set; }
        public string cbotypename { get; set; }
    }

    public class RenewableEnergySourceMasterDetails
    {
        public List<RenewableEnergySourceInfrastDetails> RenewableEnergySourceInfrastDetails { get; set; }
    }

    public class RenewableEnergySourceInfrastDetails
    {
        public int nameofpiu { get; set; }
        public string piuname { get; set; }
        public int approvedsubjectid { get; set; }
        public string approvedname { get; set; }
        public string nameofcbo { get; set; }
        public int typeofcbo { get; set; }
        public string typename { get; set; }
        public string categoryinfrastructurename { get; set; }
        public string typeofconstructionname { get; set; }
        public decimal electricityconsumerbillnocbo { get; set; }
        public decimal monthlyelectricityconsumption { get; set; }
        public decimal capacityofsolarpanel { get; set; }
        public decimal monthlysolarenergyconsumption { get; set; }
        public decimal surpluselectricitygeneratedthroughsolarpanels { get; set; }
        public decimal approxcostsavedthroughsolargeneration { get; set; }
    }
}
