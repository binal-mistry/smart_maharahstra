using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class CBOProfileDetailsresponse
    {
        public CBOProfileDetails CBOProfileDetails { get; set; }
    }
    public class CBOProfileDetails
    {
        public string cboname { get; set; }
        public string cbonumber { get; set; }
        public string cbouserid { get; set; }
        public int? agencyid { get; set; }
        public string piuname { get; set; }
        public int? districtid { get; set; }
        public string districtname { get; set; }
        public int? talukaid { get; set; }
        public string talukaname { get; set; }
        public string villagename { get; set; }
        public decimal? villagelatitude { get; set; }
        public decimal? villagelongitude { get; set; }
        public string cboaddress { get; set; }
        public string typeofproject { get; set; }
        public string landstatus { get; set; }
        public string contactpersonnumber { get; set; }
        public decimal? paidupcapital { get; set; }
        public string buyername { get; set; }
        public string buyeraddress { get; set; }
        public string buyercontactnumber { get; set; }
        public decimal? roec { get; set; }
        public decimal? npv { get; set; }
        public decimal? irr { get; set; }
        public string projectequity { get; set; }
        public string bep { get; set; }
        public string dscr { get; set; }
        public string sensitivityanalysis { get; set; }
        public List<FarmerMembers> farmermembers { get; set; }
        public string nameofproject { get; set; }
        public decimal? proposalcost { get; set; }
        public decimal? approvedcost { get; set; }
        public decimal? projetgrant { get; set; }
        public decimal? cboshare { get; set; }
        public string nameofbank { get; set; }
        public string bankloan { get; set; }
        public string loanamount { get; set; }
        public string tranche1amount { get; set; }
        public DateTime? tranche1date { get; set; }
        public string tranche2amount { get; set; }
        public DateTime? tranche2date { get; set; }
        public string tranche3amount { get; set; }
        public DateTime? tranche3date { get; set; }
        public string tranche4amount { get; set; }
        public DateTime? tranche4date { get; set; }

        public int? daysdifference { get; set; }
        public List<ApprovedSubComponentDetails> approvedsubcomponentdetails { get; set; }
        public List<ProductGalleryDetails> productgallerydetails { get; set; }
        public List<TenderDetails> tenderdetails { get; set; }
        public List<ProgressReportDetails> progressreportdetails { get; set; }
        public List<CropNameDetails> cropnamedetails { get; set; }
    }
    public class FarmerMembers
    {
        public int? male { get; set; }
        public int? female { get; set; }
        public int? sc { get; set; }
        public int? st { get; set; }
        public int? small { get; set; }
        public int? marginal { get; set; }
        public int? other { get; set; }
    }
    public class ApprovedSubComponentDetails
    {
        public int? Srno { get; set; }
        public string subcomponent { get; set; }
        public string unit { get; set; }
        public decimal? perunit { get; set; }
        public decimal? proposedcost { get; set; }
        public decimal? approvedcost { get; set; }
        public string scheme { get; set; }
        public string category { get; set; }
    }
    public class ProductGalleryDetails
    {
        public int? srno { get; set; }
        public int? id { get; set; }
        public string cbonumber { get; set; }
        public string cropname { get; set; }
        public string unitname { get; set; }
        public int? availableqty { get; set; }
        public string producttype { get; set; }
        public string referencename { get; set; }
        public string contactdetail { get; set; }
    }
    public class TenderDetails
    {
        public int? srno { get; set; }
        public int? id { get; set; }
        public string cbonumber { get; set; }
        public string tendername { get; set; }
        public string typeofwork { get; set; }
        public decimal? estimatedcost { get; set; }
        public decimal? awardcost { get; set; }
        public string remarks { get; set; }
        public DateTime? stage6_boq { get; set; }
        public DateTime? stage7_advertise { get; set; }
        public DateTime? stage16_technical { get; set; }
        public DateTime? stage24_financial { get; set; }
        public decimal? tendercost { get; set; }
        public decimal? stage28_award { get; set; }
        public string stage23_agency { get; set; }
        public DateTime? stage29_workorder { get; set; }
        public int? timelimit { get; set; }
        public string percentageworkcomplete { get; set; }
        public string mbrecord { get; set; }
        public decimal? totalrabillamount { get; set; }
        public decimal? totalsharebcloan { get; set; }
        public decimal? totalsharegrants { get; set; }
        public decimal? totalcbocontributionextraamount { get; set; }
        public decimal? totalbreakupamount { get; set; }
    }
    public class ProgressReportDetails
    {
        public int? srno { get; set; }
        public int? id { get; set; }
        public string cbonumber { get; set; }
        public string tendername { get; set; }
        public string nameofcontractor { get; set; }
        public decimal? estimatedcost { get; set; }
        public string zerop { get; set; }
        public string fifteenp { get; set; }
        public string twentyfivep { get; set; }
        public string fiftyp { get; set; }
        public string hundredp { get; set; }
        public decimal? totalexpenditure { get; set; }
        public string filenamedetails { get; set; }
        public List<dynamic> filenamedetailslist { get; set; }
    }
    public class CropNameDetails
    {
        public string cbonumber { get; set; }
        public string crop1 { get; set; }
        public string crop2 { get; set; }
        public string crop3 { get; set; }
        public string crop4 { get; set; }
        public string crop5 { get; set; }
    }
}