using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class FPPSectionThree
    {
        //public int Id { get; set; }
        public string UserId { get; set; }
        public string CBONumber { get; set; }
        public string ProposedSubProjectName { get; set; }
        public string DecidedPriceofCommodity { get; set; }
        public int? proposedsubjecttypeid { get; set; }
        public InfrastructureDetails InfrastructureDetails { get; set; }
        public BuyersDetails BuyersDetails { get; set; }
        public List<QualityofAgriProduceModel> QualityofAgriProduceModel { get; set; }
        public List<ProposedobjectiveModel> ProposedobjectiveModel { get; set; }
        public List<BusinessActivitiesComponenetsModel> BusinessActivitiesComponenets { get; set; }
        public FPPSectionThreeCommonDetails FPPSectionThreeCommonDetails { get; set; }
        public List<AgriProduceAggregationModel> AgriProduceAggregationModel { get; set; }
        public int? fincancialyearid { get; set; }
        public KeyComponentMasterApprovalDetails KeyComponentMasterApprovalDetails { get; set; }
        public string loginUserId { get; set; }
    }

    public class SubComponentUpdateModel
    {
        public int Check { get; set; }
        public string PIU { get; set; }
        public string RIU { get; set; }
        public string DIU { get; set; }
        public string UserId { get; set; }
        public string CBONumber { get; set; }
        public List<SubComponenetsDetailsModel> SubComponenetsDetails { get; set; }
    }

    public class SubComponenetsDetailsModel
    {
        public int Id { get; set; }
        public string CBONumber { get; set; }
        public int? Subbusinessactivityid { get; set; }
        public string Capacity { get; set; }
        public decimal? Rate { get; set; }
        public decimal? Unit { get; set; }
        public decimal? TotalUnit { get; set; }
        public decimal? TotalAmount { get; set; }
        public string attachmentdetails { get; set; }
        public int? approval { get; set; }
        public string approvalname { get; set; }
        public Double? approvalcost { get; set; }
        public int? worktype { get; set; }
        public string worktypename { get; set; }
        public int? businessactivityid { get; set; }
        public bool? isactive { get; set; }
        public string equipment { get; set; }
        public string capacityname { get; set; }
        public int? capacityid { get; set; }
        public string scheme { get; set; }
        public string loginUserId { get; set; }
        public int? componentcategoryid { get; set; }
        public string componentcategoryname { get; set; }
        public string piudocument { get; set; }
        public string reason { get; set; }
        public Double? expentitureamount { get; set; }

    }
    public class InfrastructureDetails
    {
        public int Id { get; set; }
        public string CBONumber { get; set; }
        public string Village { get; set; }
        public string Grampanchayat { get; set; }
        public string Block { get; set; }
        public string District { get; set; }
        public string State { get; set; }
        public string Villagelatitude { get; set; }
        public string Villagelongitude { get; set; }
        public double? Totalrequiredland { get; set; }
        public bool? Islandownedbyorganization { get; set; }
        public string Surveyno { get; set; }
        public string Landlatitude { get; set; }
        public string Landlongitude { get; set; }
        public bool? Isleaseland { get; set; }
        public string Leaselandsurveyno { get; set; }
        public int? Tenureofagreement { get; set; }
        //public DateTime? Dateofagreement { get; set; }
        public string Dateofagreement { get; set; }
        public string Leaselandlatitude { get; set; }
        public string Leaselandlongitude { get; set; }
        public int? Socialcategoryid { get; set; }
        public bool? Isencroachment { get; set; }
        public string Proposedlanduse { get; set; }
        public bool? Iselectriccitysupply { get; set; }
        public string Electriccityconnectionholdername { get; set; }
        public int? Powerconnectiontypeid { get; set; }
        public string powerconnectiontype { get; set; }
        public string Capacity { get; set; }
        public bool? Iswaterrequired { get; set; }
        public string Waterdetailsoffacilities { get; set; }
        public int? Wateravailablemonth { get; set; }
        public bool? Isroadconnectivity { get; set; }
        public string socialcategoryname { get; set; }
        public bool ismobileupdate { get; set; }
    }

    public class BuyersDetails
    {
        public int Id { get; set; }
        public string CBONumber { get; set; }
        public string Buyername { get; set; }
        public string Address { get; set; }
        public string Contactnumber { get; set; }
        public string Authorizedpersonname { get; set; }
        public string Designation { get; set; }
        public string Authorizedpersoncontactnumber { get; set; }
        public string Authorizedpersonemail { get; set; }
        public int? Buyerorganizationid { get; set; }
        public Double? Buyerannualproduce { get; set; }
        public string Registrationno { get; set; }
        public string buyerorganizationtypename { get; set; }
    }

    public class QualityofAgriProduceModel
    {
        public int? Id { get; set; }
        public int? Srno { get; set; }
        public string CBONumber { get; set; }
        public string Commodity { get; set; }
        public string Qualityparameterofproduce { get; set; }
        public string Tearmsandconditions { get; set; }
        public bool? isactive { get; set; }
    }

    public class ProposedobjectiveModel
    {
        public int? Id { get; set; }
        public int? Srno { get; set; }
        public string CBONumber { get; set; }
        public string ProposedobjectiveName { get; set; }
        public bool? isactive { get; set; }
    }

    public class BusinessActivitiesComponenetsModel
    {
        public int Id { get; set; }
        public string CBONumber { get; set; }
        public int? Subbusinessactivityid { get; set; }
        //public int? Srno { get; set; }
        //public string Srno { get; set; }
        public string Capacity { get; set; }
        public decimal? Rate { get; set; }
        public decimal? Unit { get; set; }
        public decimal? TotalUnit { get; set; }
        public decimal? TotalAmount { get; set; }
        public string attachmentdetails { get; set; }
        public int? approval { get; set; }
        public string approvalname { get; set; }
        public Double? approvalcost { get; set; }
        public int? worktype { get; set; }
        public string worktypename { get; set; }
        public int? businessactivityid { get; set; }
        public bool? isactive { get; set; }
        public string equipment { get; set; }
        public string capacityname { get; set; }
        public int? capacityid { get; set; }
        public string scheme{ get; set; }
        public string loginUserId { get; set; }
        public int? componentcategoryid { get; set; }
        public string componentcategoryname { get; set; }

    }
    public class FPPSectionThreeCommonDetails
    {
        //public int Id { get; set; }
        public string UserId { get; set; }
        public string CBONumber { get; set; }
        public string ProposedSubProjectName { get; set; }
        public string DecidedPriceofCommodity { get; set; }
    }
    public class AgriProduceAggregationModel
    {
        public int Id { get; set; }
        public int? Srno { get; set; }
        public string Commodity { get; set; }
        public double? Quantity1 { get; set; }
        public double? Percentage1 { get; set; }
        public double? Quantity2 { get; set; }
        public double? Percentage2 { get; set; }
        public double? Quantity3 { get; set; }
        public double? Percentage3 { get; set; }
        public double? Quantity4 { get; set; }
        public double? Percentage4 { get; set; }
        public double? Quantity5 { get; set; }
        public double? Percentage5 { get; set; }
        public bool? isactive { get; set; }
        public string CBONumber { get; set; }
    }
    public class FPPSectionThreeKeyComponentView
    {
        //public int Id { get; set; }
        public string UserId { get; set; }
        public string CBONumber { get; set; }
        public List<ProposedSubprojectKeyComponentactivity> ProposedSubprojectKeyComponentactivity { get; set; }
    }
    public class ProposedSubprojectKeyComponentactivity
    {
        public int? Id { get; set; }
        public int? approval { get; set; }
        public Double? approvalcost { get; set; }
        public int? worktype { get; set; }
        public int? subbusinessactivityid { get; set; }
    }
    public class ProcurementStagesModel
    {
        public string UserId { get; set; }
        public string CBONumber { get; set; }
        public int? procurementstageid { get; set; }
        public int? subbusinessactivityid { get; set; }
        public string planneddate { get; set; }
        public Double? approvedcost { get; set; }
        public Double? estimatedcost { get; set; }
        public List<ProcurementStages> ProcurementStages { get; set; }
        public int? businessactivitytableid { get; set; }
        public bool? subsidystatus { get; set; }
        public double? tendercost { get; set; }
        //public int? procurementheaderid { get; set; }
        public int? procurementcommonmasterid { get; set; }
        public int? typeofworkid { get; set; }
        public string approvedsubcomponentsid { get; set; }
        public string tendername { get; set; }
        public List<ProcurementKeyComponentMappingMaster> ProcurementKeyComponentMappingMaster { get; set; }
        public bool isretender { get; set; }

        public int? reTenderReason { get; set; }
        public int? reTenderNo { get; set; }
    }
    public class ProcurementStages
    {
        public int? id { get; set; }
        public int? subbusinessactivityid { get; set; }
        public int? procurementstageid { get; set; }
        public string uptotwentythousands { get; set; }
        public string uptothreelakhs { get; set; }
        public string uptotenlakhs { get; set; }
        public string uptofourtylakhs { get; set; }
        public string uptoseventylakhs { get; set; }
        public string aboveseventylakhs { get; set; }
        public string actualdate { get; set; }
        public int? procurementstagescbomasterid { get; set; }
        public int? businessactivitytableid { get; set; }
        public string attachmentdetails { get; set; }
        public bool? diuapproval { get; set; }
        public string diufileattachmentdetails { get; set; }
        public bool? riuapproval { get; set; }
        public string riufileattachmentdetails { get; set; }
    }
    public class ProcurementSubDropDownList
    {
        public string UserId { get; set; }
        public string CBONumber { get; set; }
        public int? subbusinessactivityid { get; set; }
    }
    public class CommonModelforFPP
    {
        public string UserId { get; set; }
        public string CBONumber { get; set; }
    }
    public class FPPSectionThreePhase1Save
    {
        //public int Id { get; set; }
        public string UserId { get; set; }
        public string CBONumber { get; set; }
        public string ProposedSubProjectName { get; set; }
        public string DecidedPriceofCommodity { get; set; }
        public int? proposedsubjecttypeid { get; set; }
        public int? fincancialyearid { get; set; }
        public List<ProposedobjectiveModel> ProposedobjectiveModel { get; set; }
    }
    public class FPPSectionThreePhase2Save
    {
        //public int Id { get; set; }
        public string UserId { get; set; }
        public string CBONumber { get; set; }
        public InfrastructureDetails InfrastructureDetails { get; set; }
    }
    public class FPPSectionThreePhase3Save
    {
        //public int Id { get; set; }
        public string UserId { get; set; }
        public string CBONumber { get; set; }
        public List<AgriProduceAggregationModel> AgriProduceAggregationModel { get; set; }
        public int? fincancialyearid { get; set; }
    }
    public class FPPSectionThreePhase4Save
    {
        //public int Id { get; set; }
        public string UserId { get; set; }
        public string CBONumber { get; set; }
        public BuyersDetails BuyersDetails { get; set; }
    }
    public class FPPSectionThreePhase5Save
    {
        //public int Id { get; set; }
        public string UserId { get; set; }
        public string CBONumber { get; set; }
        public string DecidedPriceofCommodity { get; set; }
        public int? proposedsubjecttypeid { get; set; }
        public List<QualityofAgriProduceModel> QualityofAgriProduceModel { get; set; }
    }
    public class FPPSectionThreePhase6Save
    {
        //public int Id { get; set; }
        public string UserId { get; set; }
        public string CBONumber { get; set; }
        public List<BusinessActivitiesComponenetsModel> BusinessActivitiesComponenets { get; set; }
    }
    public class KeyComponentMasterApprovalDetails {
        public int? id { get; set; }
        public string cbonumber { get; set; }
        public string cbouserid { get; set; }
        public double? totalapprovedamount { get; set; }
        public double? expentitureamount { get; set; }
        public double? approvedprojectcostamount { get; set; }
    }
    public class CboAndDistrictDetails
    {
        public string userid { get; set; }
        public string cbonumber{ get; set; }
        public int? districtid { get; set; }
        public int? chk { get; set; }
        public string riuid { get; set; }
        public string piuid { get; set; }
        public string tranchedays { get; set; }
        public int? eslipstatus { get; set; }
        public int? worktypeid { get; set; }

        public string usertype { get; set; }
        public string projecttype { get; set; }
    }

    public class CboExitPolicyListModel
    {
        public string userid { get; set; }
        public string cbonumber { get; set; }
        public int? districtid { get; set; }
        public int? chk { get; set; }
        public int? riuid { get; set; }
        public int? piuid { get; set; }
        public string tranchedays { get; set; }
        public int? eslipstatus { get; set; }
        public int? worktypeid { get; set; }
        public string usertype { get; set; }

    }

    public class ProgressMonitoringReportModel
    {
        public string userid { get; set; }
        public string cbonumber { get; set; }
        public int? districtid { get; set; }
        public int? chk { get; set; }
        public string riuid { get; set; }
        public string piuid { get; set; }
        public string tranchedays { get; set; }
        public int? eslipstatus { get; set; }
        public int? worktypeid { get; set; }

        public string usertype { get; set; }
        public string projecttype { get; set; }
    }

    public class ProcurementApprovedSubComponentDropDownModel
    {
        public string UserId { get; set; }
        public string CBONumber { get; set; }
        public int? check { get; set; }
        public int? worktypeid { get; set; }
        public int? procurementid { get; set; }
    }
    public class ProcurementtendorlistModel
    {
        public string UserId { get; set; }
        public int? check { get; set; }
        public string CBONumber { get; set; }
    }
    public class ProcurementListModel
    {
        public List<ProcurementList> procurementlist { get; set; }
    }
    public class ProcurementList
    {
        public int? srno { get; set; }
        public int? id { get; set; }
        public string cbonumber { get; set; }
        public int? typeofworkid { get; set; }
        public string typeofworkname { get; set; }
        public decimal? approvedcost { get; set; }
        public decimal? estimatedcost { get; set; }
        public decimal? tendercost { get; set; }
        public DateTime? planneddate { get; set; }
        public string tendername { get; set; }
        public int? statusid { get; set; }
        public string statusname { get; set; }
        public int? levelid { get; set; }
        public string assigneduserid { get; set; }
    }
    public class ProcurementStagesData
    {
        public int? procurementstagescbomasterid { get; set; }
        public string cbonumber { get; set; }
        public string name { get; set; }
        public string value { get; set; }
        public string actualdate { get; set; }
        public string attachmentdetails { get; set; }
        public decimal? tendercost { get; set; }
        public bool? isdate { get; set; }
        public string diuapprovalname { get; set; }
        //public string diufileattachmentdetails { get; set; }
        public List<dynamic> diufileattachmentdetails { get; set; }
        public string riuapprovalname { get; set; }
        //public string riufileattachmentdetails { get; set; }
        public List<dynamic> riufileattachmentdetails { get; set; }
    }
    public class ProcurementStagesDataList
    {
        public List<ProcurementStagesData> procurementstagesdata { get; set; }
    }

    public class mneModel
    {
        public string userid { get; set; }
        public string districtid { get; set; }
        public int? taluka { get; set; }
        public int? village { get; set; }
        public string riuid { get; set; }
        public string implementingagencyid { get; set; }
        public string projecttype { get; set; }
        public string statusid { get; set; }
    }
}