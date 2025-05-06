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

        public string agencyname { get; set; }
        public string cboname { get; set; }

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
        public decimal? investmentamt { get; set; }
        public decimal? totalfinancemobilized { get; set; }
    }
    public class FarmerReachDataModel
    {
        public string piuname { get; set; }
        public string approvedsubproject { get; set; }
        public string cboname { get; set; }
        public int noofmember { get; set; }
        public string targetcrop { get; set; }
        public string assetname { get; set; }
        public decimal? noofassetmale { get; set; }
        public decimal? noofassetfemale { get; set; }
        public decimal? assetmalefemaletotal { get; set; }
        public decimal? noofassetscst{ get; set; }
        public decimal? noofassetother{ get; set; }
        public decimal? assetscstothertotal{ get; set; }
        public decimal? noofassetmarginal{ get; set; }
        public decimal? noofassetsmall{ get; set; }
        public decimal? noofassetlarge{ get; set; }
        public decimal? assettotal{ get; set; }
        public string servicename { get; set; }
        public decimal? noofservicemale { get; set; }
        public decimal? noofservicefemale { get; set; }
        public decimal? servicemalefemaletotal { get; set; }
        public decimal? noofservicescst { get; set; }
        public decimal? noofserviceother { get; set; }
        public decimal? servicescstothertotal { get; set; }
        public decimal? servicemarginal { get; set; }
        public decimal? servicesmall { get; set; }
        public decimal? servicelarge { get; set; }
        public decimal? servicetotal { get; set; }
    }
    public class MarketLinkageCMADataModel
    {
        public string piuname { get; set; }
        public string approvedsubproject { get; set; }
        public string cboname { get; set; }
        public string cbotype { get; set; }
        public int? noofshareholder { get; set; }
        public string cropname { get; set; }
        public string ismousigned { get; set; }
        public string cmaname { get; set; }
        public decimal? storagecapacity { get; set; }
        public decimal? warehousecapacity { get; set; }
        public decimal? newwarehouseconstructed { get; set; }
        public decimal? nooffarmers { get; set; }
        public decimal? noofwarehousereciept { get; set; }
        public int? noofwarehousefarmer { get; set; }
        public int? malefarmer { get; set; }
        public int? femalefarmer { get; set; }
        public int? socialcategory { get; set; }
        public decimal? availibilityofstorablefarm { get; set; }
        public decimal? agriproduceprice { get; set; }
        public decimal? agriproducecost { get; set; }
        public decimal? noofsoldeproducefarmer { get; set; }
        public string Accreditation { get; set; }
        public int? noofpledgedfarmer { get; set; }
        public decimal? loansactioned { get; set; }
        public decimal? increasedrate { get; set; }
        public decimal? netprofit { get; set; }

    }
    public class EmployementGenerationDataModel
    {
        public string piuname { get; set; }
        public string approvedsubproject { get; set; }
        public string entitytype { get; set; }
        public string cboname { get; set; }
        public int? fulltimemaletotal { get; set; }
        public int? fulltimemalescst { get; set; }
        public int? fulltimemaleothers { get; set; }
        public int? fulltimemaleskill { get; set; }
        public int? fulltimemaleunskill { get; set; }
        public int? fulltimefemaletotal { get; set; }
        public int? fulltimefemalescst { get; set; }
        public int? fulltimefemaleother { get; set; }
        public int? fulltimefemaleskill { get; set; }
        public int? fulltimefemaleunskill { get; set; }
        public int? manpowermaletotal { get; set; }
        public int? manpowermalescst { get; set; }
        public int? manpowermaleother { get; set; }
        public int? manpowermaleskill { get; set; }
        public int? manpowermaleunskill { get; set; }
        public int? manpowerfemaletotal { get; set; }
        public int? manpowerfemalescst { get; set; }
        public int? manpowerfemaleother { get; set; }
        public int? manpowerfemaleskill { get; set; }
        public int? manpowerfemaleunskill { get; set; }
        public int? noofmalepermanenttotal { get; set; }
        public int? noofmalepermanentscst { get; set; }
        public int? noofmalepermanentother { get; set; }
        public int? noofpermanentempworkingdays { get; set; }
        public int? noofpermanentemphours { get; set; }
        public int? nooffemalepermanenttotal { get; set; }
        public int? nooffemalepermanentscst { get; set; }
        public int? nooffemalepermanentother { get; set; }
        public int? nooffemalepermanentempworkingdays { get; set; }
        public int? nooffemalepermanenthours { get; set; }
        public int? noofskillpermanentemp { get; set; }
        public int? noofskillworkingdays { get; set; }
        public int? noofskillhours { get; set; }
        public int? noofunskillpermanentemp { get; set; }
        public int? noofunskillworkingdays{ get; set; }
        public int? noofunskillhours{ get; set; }
        public int? totalpermanentemp{ get; set; }
        public int? noofmalecontractualemptotal{ get; set; }
        public int? noofmalecontractualempscst { get; set; }
        public int? noofmalecontractualempother { get; set; }
        public int? noofmalecontractualworkingdays{ get; set; }
        public int? noofmalecontractualhours { get; set; }
        public int? nooffemalecontractualemptotal { get; set; }
        public int? nooffemalecontractualempscst { get; set; }
        public int? nooffemalecontractualempothers { get; set; }
        public int? nooffemalecontractualworkingdays { get; set; }
        public int? nooffemalecontractualhours { get; set; }
        public int? noofskillcontractualemp { get; set; }
        public int? noofskillcontractualworkingdays { get; set; }
        public int? noofskillcontractualhours { get; set; }
        public int? noofunskillcontractualemp { get; set; }
        public int? noofunskillcontractualworkingdays { get; set; }
        public int? noofunskillcontractualhours { get; set; }
        public int? totalcontractualemp { get; set; }
        public decimal? growthpercentage { get; set; }

    }
   }
