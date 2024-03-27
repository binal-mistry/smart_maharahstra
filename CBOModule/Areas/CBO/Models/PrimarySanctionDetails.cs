using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class PrimarySanctionDetails
    {
        public string cbotypemastername { get; set; }
        public Format1Details Format1Details { get; set; }
        public Format2Details Format2Details { get; set; }
        public Format3Details Format3Details { get; set; }
    }
    public class RootObject
    {
        public List<PrimarySanctionDetails> PrimarySanctionDetails { get; set; }
    }
    public class TransactionStatusforalldata
    {
        public bool ReturnStatus { get; set; }
        public string ReturnMessage { get; set; }
        public int ResponseCode { get; set; }
        public object data { get; set; }
    }
    public class Format1Details
    {
        public int basicdetailid { get; set; }
        public int masterid { get; set; }
        public string cbonumber { get; set; }
        public int cbomastertypeid { get; set; }
        //public int format1status { get; set; }
        public string cboname { get; set; }
        //public int cbotype { get; set; }
        public string cbotypename { get; set; }
        //public int promotedby { get; set; }
        public string promotedbyname { get; set; }
        public string communicationaddress { get; set; }
        //public int comdistrictid { get; set; }
        public string districtname { get; set; }
        //public int comtalukaid { get; set; }
        public string talukaname { get; set; }
        //public int comvillageid { get; set; }
        public string villagename { get; set; }
        public string compincode { get; set; }
        //public object addressperregistration { get; set; }
        //public int regdistrictid { get; set; }
        //public int regtalukaid { get; set; }
        //public int regvillageid { get; set; }
        public string regpincode { get; set; }
        public string rdfirstname { get; set; }
        public string rdmiddlename { get; set; }
        public string rdlastname { get; set; }
        public string rdaddress { get; set; }
        public int rddistrictid { get; set; }
        public int rdvillageid { get; set; }
        public int rdtalukaid { get; set; }
        public string rdpincode { get; set; }
        public string rdmobileno { get; set; }
        public string rdemailid { get; set; }
        //public object ceofirstname { get; set; }
        //public object ceomiddelname { get; set; }
        //public object ceolastname { get; set; }
        //public object ceoaddress { get; set; }
        //public int ceodistrictid { get; set; }
        //public int ceovillageid { get; set; }
        //public int ceotalukaid { get; set; }
        //public object ceopincode { get; set; }
        //public object ceomobileno { get; set; }
        //public object ceoemailid { get; set; }
        public int registeredcommunityorg { get; set; }
        public string communityname { get; set; }
        //public object govagencyid { get; set; }
        public DateTime registrationdate { get; set; }
        public string registrationno { get; set; }
        //public object registrationcertificate { get; set; }
        public double? sharecapital { get; set; }
        //public object productionchallengeproblem { get; set; }
        //public object postproductionchallengeproblem { get; set; }
        //public object marketchallengeproblem { get; set; }
        //public object financechallengeproblem { get; set; }
        public bool f1providedinfostatus { get; set; }
        public bool v_isnewcbo { get; set; }
        //public object shareholderslisttable { get; set; }
        //public object shareholdersdetailtable { get; set; }
        //public object nonshareholdersdetailtable { get; set; }
        //public object cboboardofdirectordetails { get; set; }
        //public object cbofinancialdetails { get; set; }
        public List<Cbofinancialdetails> cbofinancialdetails { get; set; }
        //public dynamic cbofinancialdetails { get; set; }
        //public object annualgeneralmeeting { get; set; }
        //public object cbocropproductionshareholdersdetail { get; set; }
        public int? noofshareholders { get; set; }
        public List<Cbocropproductionshareholdersdetail> cbocropproductionshareholdersdetail { get; set; }
    }
    public class Format2Details
    {
        public int f2detailid { get; set; }
        public string buyername { get; set; }
        public string regunderact { get; set; }
        public string f2registrationno { get; set; }
        public string responsibleperson { get; set; }
        public string mobileno { get; set; }
        //public string website { get; set; }
        //public string emailid { get; set; }
        public string aboutbuyer { get; set; }
        public bool f2providedinfostatus { get; set; }
        public string address { get; set; }
        //public object infrastructuredetails { get; set; }
        public List<Infrastructuredetails> infrastructuredetails { get; set; }
    }
    public class Format3Details
    {
        public string subprojectobjectives { get; set; }
        public string subprojectexpectedbenefits { get; set; }
        public string expectedincreaseincome { get; set; }
        //public bool f4providedinfostatus { get; set; }
        public int f4detailid { get; set; }
        //public object proposedinterventionssubproject { get; set; }
        public List<Proposedinterventionssubproject> proposedinterventionssubproject { get; set; }
        public string proposedfinancedetails { get; set; }
    }

    public class Cbofinancialdetails
    {
        public int cbofinancialdetails { get; set; }
        public int Srno { get; set; }
        public string FinancialYear { get; set; }
        public decimal? TurnoverInLakh { get; set; }
        public string AuditReportBalanceSheet { get; set; }
        public List<dynamic> AuditReportBalanceSheetDetails { get; set; }
        //public string[] AuditReportBalanceSheet { get; set; }
    }
    public class AuditReportBalanceSheetDetails
    {
        //public string name { get; set; }
    }
    public class Cbocropproductionshareholdersdetail
    {
        public int Id { get; set; }
        public int ShareholderType { get; set; }
        public string CropName { get; set; }
        public string Year1 { get; set; }
        public string Area1 { get; set; }
        public string Productivity1 { get; set; }
        public string Production1 { get; set; }
        public bool isActive { get; set; }
    }
    public class Infrastructuredetails
    {
        public int Id { get; set; }
        public int Srno { get; set; }
        public string cropsname { get; set; }
        public decimal? annualpurchase { get; set; }
        public string qualitycriteria { get; set; }
        public string rateanalysis { get; set; }
        public bool isActive { get; set; }
    }
    public class Proposedinterventionssubproject
    {
        public int Id { get; set; }
        public int Srno { get; set; }
        public string ProposedInterventions { get; set; }
        public int? Unit { get; set; }
        public decimal? UnitCost { get; set; }
        public decimal? TotalEstimatedCost { get; set; }
        public bool isActive { get; set; }
    }
    public class FPPSectionDetailsResponse
    {
        public FPPSection1DetailsResponse fppsection1detailsresponse { get; set; }
        public FPPSection2DetailsResponse fppsection2detailsresponse { get; set; }
        public FPPSection3DetailsResponse fppsection3detailsresponse { get; set; }
        //FPPSectionDetailsResponse()
        //{
        //    fppsection1detailsresponse = new FPPSection1DetailsResponse();
        //}
    }
    public class FPPSection1DetailsResponse
    {
        public GeneralinformationModel generalinformation { get; set; }
        public AboutRegistrationOrganizationModel aboutregistrationorganizationmodel { get; set; }
        //public ShareholdersDetailsCBOModelList shareholdersdetailscbomodel { get; set; }
        public List<shareholdersdetailscbomaster> shareholdersdetailscbomodel { get; set; }
        public List<DetailsBoardMemebersdatalist> detailsBoardMemebersdatalists { get; set; }
        public List<LicensesObtainedCBODetailslist> licensesObtainedCBODetailslists { get; set; }
    }
    public class ShareholdersDetailsCBOModelList
    {
        public List<shareholdersdetailscbomaster> shareholdersdetailscbomaster { get; set; }
    }
    public class FPPSection2DetailsResponse
    {
        //public List<MajorCropsDetailsSelectedsubProjectModel> majorcropsdetailsselectedsubprojectmodel { get; set; }
        public List<MajorCropsDetailsSelectedsubProjectModellist> majorcropsdetailsselectedsubprojectmodellist { get; set; }
    }
    public class FPPSection3DetailsResponse
    {
        public string proposedsubprojectname { get; set; }
        public string decidedpriceofcommodity { get; set; }
        public int? proposedsubjecttypeid { get; set; }
        public string proposedsubjecttypename { get; set; }
        public InfrastructureDetails InfrastructureDetails { get; set; }
        public BuyersDetails BuyersDetails { get; set; }
        public List<QualityofAgriProduceModel> QualityofAgriProduceModel { get; set; }
        public List<ProposedobjectiveModel> ProposedobjectiveModel { get; set; }
        public List<BusinessActivitiesComponenetsModel> BusinessActivitiesComponenets { get; set; }
        public FPPSectionThreeCommonDetails FPPSectionThreeCommonDetails { get; set; }
        public List<AgriProduceAggregationModel> AgriProduceAggregationModel { get; set; }
        public int? fincancialyearid { get; set; }
        public string financialyear { get; set; }
        public KeyComponentMasterApprovalDetails KeyComponentMasterApprovalDetails { get; set; }
    }
    public class ProgressReportDefaultDropDownDetails
    {
        public List<ProgressReportWorkTypeList> progressreportworktypelist { get; set; }
        public List<ProgressReportTenderList> progressreporttenderlist { get; set; }
    }
    public class ProgressReportWorkTypeList
    {
        public int worktypeid { get; set; }
        public string worktypename { get; set; }
    }
    public class ProgressReportTenderList
    {
        public int id { get; set; }
        public string tendername { get; set; }
    }
    public class ProgressReportLabelListDetails
    {
        public List<ProgressReportLabelList> progressreportlabellist { get; set; }
    }
    public class ProgressReportLabelList
    {
        public int id { get; set; }
        public string percentageworkcomplete { get; set; }
        public int worktypeid { get; set; }
        public string workdescription { get; set; }
    }
    public class ProgressReportDetailList
    {
        public List<Progressreportdetaillistdetails> progressreportdetaillistdetails { get; set; }
    }
    public class Progressreportdetaillistdetails
    {
        public int? id { get; set; }
        public int? tenderid { get; set; }
        public int? worktypeid { get; set; }
        public DateTime? progressdate { get; set; }
        public int? progressreportworkcompletemasterid { get; set; }
        public string filename { get; set; }
        public List<dynamic> filenames { get; set; }
        public string remark { get; set; }
        public string tendername { get; set; }
        public string percentageworkcomplete { get; set; }
        public string workdescription { get; set; }
        public string worktypename { get; set; }
        public int? statusid { get; set; }
        public string statusname { get; set; }
        public string approvalremark { get; set; }
        public string assigneduserid { get; set; }
        public long? cbouserformid { get; set; }
        public string vilagename { get; set; }
        public List<dynamic> vilagenames { get; set; }
        public string dateandtime { get; set; }
        public List<dynamic> dateandtimes { get; set; }
    }

    public class GHGEmissionsAgriValueChainDetails
    {

        public int id { get; set; }
        public string cbouserid { get; set; }
        public int yearid { get; set; }
        public int monthid { get; set; }
        public int nameofpiu { get; set; }

        public string agencyname { get; set; }
        public int approvedsubjectid { get; set; }
        public string approvedsubjectname { get; set; }
        public string nameofcbo { get; set; }
        public int typeofcbo { get; set; }
        public string cbptypename { get; set; }
        public int targetcropmasterid { get; set; }

        public string targetcropmastername { get; set; }

        public int methodadoptedmasterid { get; set; }

        public string methodadoptedmastername { get; set; }
        public double areaunderproduction { get; set; }
        public int tillagepracticesadoptedmasterid { get; set; }

        public string tillagepracticesadoptedmastername { get; set; }
        public double averagequantityproduced { get; set; }
        public int irrigationtypemasterid { get; set; }

        public string irrigationtypemastername { get; set; }

        public int sourceirrrigationmasterid { get; set; }
        public string sourceirrrigationmastername { get; set; }
        public double averagewaterrequirement { get; set; }
        public int methodplantprotectionmasterid { get; set; }
        public string methodplantprotectionmastername { get; set; }
        public int typeofmeasureadoptedmasterid { get; set; }

        public string typeofmeasureadoptedmasteridname { get; set; }

        public string nameoftheinput { get; set; }
        public string nameofthetargetpest { get; set; }
        public double frequencyofattack { get; set; }
        public int chemicalmethodmasterid { get; set; }

        public string chemicalmethodmastername { get; set; }
        public double quantityapplied { get; set; }
        public double price { get; set; }
        public double mrl { get; set; }
        public int typeoffertilizermasterid { get; set; }

        public string typeoffertilizermastername { get; set; }
        public string nameoffertilizer { get; set; }
        public double quantityapplied1 { get; set; }
        public double price1 { get; set; }
        public int whethersoilhealthcardissued { get; set; }

        public string whethersoilhealthcardissuedname { get; set; }
        public int whetherfertigationdoneaspersoilhealthcard { get; set; }

        public string whetherfertigationdoneaspersoilhealthcardname { get; set; }
        public int agricultureequipmentname { get; set; }

        public string agricultureequipmentnamedata { get; set; }
        public int energyequipmentmasterid { get; set; }
        public string energyequipmentmastername { get; set; }
        public double quantityofenergysourceused { get; set; }
        public int typeofwastegeneratedmasterid { get; set; }
        public string typeofwastegeneratedmastername { get; set; }

        public double quantityproduced { get; set; }
        public int reusedonfield { get; set; }

        public string reusedonfieldname { get; set; }
        public int purposereuse { get; set; }

        public string purposereusename { get; set; }
        public string disposalmethod { get; set; }
        public int postharvestactivity { get; set; }
        public string postHarvestActivityname { get; set; }
        public double dieselpetrolconsumed { get; set; }
        public double electricityconsumed { get; set; }
        public int sourceofelectricity { get; set; }

        public string sourceofElectricityname { get; set; }
        public int purposetransportation { get; set; }
        public string purposetransportationname { get; set; }
        public int modeoftransportation { get; set; }

        public string modeofTransportationname { get; set; }
        public double averagedistancetravelled { get; set; }
        public int typeoffuel { get; set; }
        public string typeofFuelname { get; set; }
        public double quantityoffuelused { get; set; }
        public double averagepriceofthefuel { get; set; }
        public int processingactivity { get; set; }
        public string processingActivityname { get; set; }
        public string storageinformation { get; set; }
        public double dayinstorage { get; set; }
        public double totalvolume { get; set; }
        public double oilconsumed { get; set; }
        public double electricityconsumedin { get; set; }
        public string nameofthemachinery { get; set; }
        public double electricityconsumed1 { get; set; }
        public int waterusedforprocessing { get; set; }
        public string waterUsedforProcessingname { get; set; }
        public int sourceofelectricityprocessactivity { get; set; }
        public string sourceofElectricityprocessactivityname { get; set; }

        public double quantityofwasteproduced { get; set; }
        public double quantityofwastewaterproducedinprocessingactivities { get; set; }
        public bool isactive { get; set; }

    }

    public class GHGgoatRearingdetails
    {
        public int id { get; set; }
        public string description { get; set; }
        public int? ghggoatrearingdetailsid { get; set; }
        public int? month { get; set; }
        public string response { get; set; }
        public string year { get; set; }
        public int? yearid { get; set; }
        public bool isparent { get; set; }
        public int? parentid { get; set; }
        public int? datatype { get; set; }
        public string dropdownvalue { get; set; }
    }

    public class CBOFormDetail
    {
        public int id { get; set; }
        public int cboformid { get; set; }
        public int statusid { get; set; }
        public string userid { get; set; }
        public int levelid { get; set; }
        public string assigneduserid { get; set; }
        public bool isformlocked { get; set; }
        public bool isclosed { get; set; }
        public string cbocode { get; set; }
        public int districtid { get; set; }
    }
}
