using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class MnEFormsDetails
    {
        public Dictionary<string, string> MarketLinkageMapDetail { get; set; }
        public Dictionary<string, string> FinanceDetails { get; set; }
        public Dictionary<string, string> FarmerReachDetails { get; set; }
        public Dictionary<string, string> MarketLinkageCMADetails { get; set; }
        public Dictionary<string, string> EmploymentGenerationDetails { get; set; }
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
        public string description { get; set; }
        public string response { get; set; }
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
    public class marketLinkageMapData
    {
        public string piuname { get; set; }
        public string approvedsubproject { get; set; }
        public string cboname { get; set; }
        public string cbotype { get; set; }
        public int? noofshareholder { get; set; }
        public string targetcropname { get; set; }
        public string marketlinkagetype { get; set; }
        public string marketlinkagetypename { get; set; }
        public int? totalvolume { get; set; }
        public decimal? totalvolumeofcbo { get; set; }
        public decimal? totalvolumeofsubproject { get; set; }
        public decimal? memberpercentage { get; set; }
        public decimal? availibilityofagrimarket { get; set; }
        public decimal? nooffarmeragriproduct { get; set; }
        public decimal? nooffarmer { get; set; }
        public decimal? collectedagriproduct { get; set; }
        public decimal? nonmemberfarmer { get; set; }
        public decimal? nonmembergriproduce { get; set; }
        public decimal? totalcbomembersold { get; set; }
        public decimal totalnonmembersold { get; set; }
        public decimal? purchageprice { get; set; }
        public decimal? buyerpurchagerate { get; set; }
        public decimal? cbosaving { get; set; }
        public decimal? cboincreasedrate { get; set; }
        public decimal? cbonetprofit { get; set; }
    }
    public class CBODetail
    {
        public int cbotypeid { get; set; }
        public string typename { get; set; }
        public int cbodetailsid { get; set; }
        public string detailstypename { get; set; }
    }

    public class FinanceDataModel
    {
        public string piuname { get; set; }
        public string approvedsubproject { get; set; }
        public string cboname { get; set; }
        public string buyerexportername { get; set; }
        public decimal? totalinvestment { get; set; }
        public string bankname { get; set; }
        public string isloanapproved { get; set; }
        public string isloanproposalapproved { get; set; }
        public string notapprovedreason { get; set; }
        public decimal? approvedloanamt { get; set; }
        public string isloanamtsactioned { get; set; }
        public decimal? amtsactioned { get; set; }
        public string isfinancemobilized { get; set; }
        public string csrentityname { get; set; }
        public int? investmentamt { get; set; }
        public decimal? totalfinancemobilized { get; set; }
    }
}
