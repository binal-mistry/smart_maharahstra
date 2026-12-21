using CBOModule.Areas.CBO.Models;
using Microsoft.Extensions.Hosting;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Threading.Tasks;
using static Org.BouncyCastle.Asn1.Cmp.Challenge;

namespace CBOModule.Areas.CBO.Models
{
    public class CBOAPIModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public string piu { get; set; }
        public string riu { get; set; }
        public int? diu { get; set; }
        public string projecttype { get; set; }
        public int? status { get; set; }

        public string CBOUniqueCode { get; set; }
        public int CBOMasterTypeId { get; set; }
        public int? CBOBasicDetailId { get; set; }

        public string CBOName { get; set; }
        public int CBOType { get; set; }
        public int PromotedBy { get; set; }
        public string CommunicationAddress { get; set; }
        public int ComDistrictdId { get; set; }
        public int ComTalukaId { get; set; }
        public int ComVillageId { get; set; }
        public string ComPincode { get; set; }

        public string AddressPerRegistration { get; set; }
        public int RegDistrictdId { get; set; }
        public int RegTalukaId { get; set; }
        public int RegVillageId { get; set; }
        public string RegPincode { get; set; }

        public string RDFirstName { get; set; }
        public string RDMiddleName { get; set; }
        public string RDLastName { get; set; }
        public string RDAddress { get; set; }
        public int RDDistrictId { get; set; }
        public int RDTalukaId { get; set; }
        public int RDVillageId { get; set; }
        public string RDPincode { get; set; }
        public string RDMobileNo { get; set; }
        public string RDEmailId { get; set; }

        public string CEOFirstName { get; set; }
        public string CEOMiddleName { get; set; }
        public string CEOLastName { get; set; }
        public string CEOAddress { get; set; }
        public int CEODistrictId { get; set; }
        public int CEOTalukaId { get; set; }
        public int CEOVillageId { get; set; }
        public string CEOPincode { get; set; }
        public string CEOMobileNo { get; set; }
        public string CEOEmailId { get; set; }
        public int RegisteredCommunityOrg { get; set; }
        public int? GovAgencyId { get; set; }
        public string RegistrationDate { get; set; }
        public string RegistrationNo { get; set; }
        public string RegistrationCertificate { get; set; }
        public decimal ShareCapital { get; set; }
        public string Annexure_A { get; set; }
        public string Project_concept_note { get; set; }
        public string It_return_with_acknowledgement { get; set; }
        public string Declaration_of_sister_concern_if_any { get; set; }
        public string Self_funding_declaration { get; set; }
        public string Ration_sheet_proof_of_family_separation { get; set; }

        public decimal NoofShareholders { get; set; }
        public string Commodity1 { get; set; }
        public string Commodity2 { get; set; }
        public string Commodity3 { get; set; }

        public string Old_Commodity1 { get; set; }
        public string Old_Commodity2 { get; set; }
        public string Old_Commodity3 { get; set; }

        public string ProductionChallengeProblem { get; set; }
        public string PostProductionChallengeProblem { get; set; }
        public string MarketChallengeProblem { get; set; }
        public string FinanceChallengeProblem { get; set; }
        public bool? F1ProvidedInfoStatus { get; set; }

        // All Format 1 Forms
        public List<SharholderModel> ShareholderForm { get; set; }

        public List<SharholderDetailModel> ShareholderDetailsForm { get; set; }
        public List<SharholderDetailModel> NonShareholderDetailsForm { get; set; }

        public List<CBOBoardofDirModel> CBOBODForm { get; set; }
        public List<CBOFinancialDetailModel> CBOFinancialDetailsForm { get; set; }
        public List<AnnualGeneralMeetingModel> AnnualGeneralMeetingForm { get; set; }

        public List<CBOCropProductionShareholdersDetailModel> CropProductionShareholderForm { get; set; }
        public List<CBOCropProductionShareholdersDetailModel> CropProductionNonShareholderForm { get; set; }

        public List<ShareholdersMarketableSurplusAggregationModel> MarketableAggregationShareholdersForm { get; set; }
        public List<ShareholdersMarketableSurplusAggregationModel> MarketableAggregationNonShareholdersForm { get; set; }

        public List<CBOAssetsDetailsModel> MovableImmovableAssetsForm { get; set; }

        public List<MajorCommoditiesDetail_CommodityModel> MajorCommoditiesForm1 { get; set; }
        public List<MajorCommoditiesDetail_CommodityModel> MajorCommoditiesForm2 { get; set; }
        public List<MajorCommoditiesDetail_CommodityModel> MajorCommoditiesForm3 { get; set; }
        // All Format 1 Forms
        public string CBOAutoCode { get; set; }
        public int? cboformId { get; set; }
        public string cboformlevel { get; set; }
    }

    public class SharholderModel
    {
        public int? Id { get; set; }
        public int? Srno { get; set; }
        public string Year { get; set; }
        public double? TotalShareholders { get; set; }
        public double? TotalNonShareholders { get; set; }
    }

    public class SharholderDetailModel
    {
        public int? Id { get; set; }
        public int ShareholderType { get; set; }
        public double? BeneficiariesOfCBO { get; set; }
        public double? LandHoldingMarginal { get; set; }
        public double? LandHoldingSmall { get; set; }
        public double? LandHoldingLarge { get; set; }
        public int? LandHoldingLess { get; set; }
        public int? Male { get; set; }
        public int? Female { get; set; }
        public int? SC { get; set; }
        public int? ST { get; set; }
        public int? NT { get; set; }
        public int? OBC { get; set; }
        public int? Other { get; set; }
        public string? Remarks { get; set; }
    }

    public class CBOFinancialDetailModel
    {
        public int? Id { get; set; }
        public int Srno { get; set; }
        public int? MasterId { get; set; }
        public string CBONumber { get; set; }
        public string FinancialYear { get; set; }
        public decimal? TurnoverInLakh { get; set; }
        public string AuditReportBalanceSheet { get; set; }
        public string cbouserid { get; set; }
    }

    public class CBOBoardofDirModel
    {
        public int? Id { get; set; }
        public int Srno { get; set; }
        public int? MasterId { get; set; }
        public string CBONumber { get; set; }
        public string DirectorName { get; set; }
        public string Gender { get; set; }
        public string Designation { get; set; }
        public int? SocialCategoryId { get; set; }
        public string SocialCategoryName { get; set; }
        public string Address { get; set; }
        public string Education { get; set; }
        public string MobileNo { get; set; }
    }

    public class AnnualGeneralMeetingModel
    {
        public int? Id { get; set; }
        public int? MasterId { get; set; }
        public string FinancialYear { get; set; }
        public string isYesNo { get; set; }
    }

    public class CBOCropProductionShareholdersDetailModel
    {
        public int? Id { get; set; }
        public int? MasterId { get; set; }
        public int ShareholderType { get; set; }
        public int CropId { get; set; }
        public string CropName { get; set; }
        public string Year1 { get; set; }
        public decimal Area1 { get; set; }
        public string Productivity1 { get; set; }
        public string Production1 { get; set; }

        public bool isActive { get; set; }
        public string cbouserid { get; set; }
        //public string Year2 { get; set; }
        //public string Area2 { get; set; }
        //public string Productivity2 { get; set; }
        //public string Production2 { get; set; }

        //public string Year3 { get; set; }
        //public string Area3 { get; set; }
        //public string Productivity3 { get; set; }
        //public string Production3 { get; set; }
    }

    public class ShareholdersMarketableSurplusAggregationModel
    {
        public int? Id { get; set; }
        public int? MasterId { get; set; }
        public int ShareholderType { get; set; }
        public string CropName { get; set; }
        public string Year1 { get; set; }
        public string MarketableSurplusMT1 { get; set; }
        public string AggregatedQuantityMT1 { get; set; }

        public string Year2 { get; set; }
        public string MarketableSurplusMT2 { get; set; }
        public string AggregatedQuantityMT2 { get; set; }

        public string Year3 { get; set; }
        public string MarketableSurplusMT3 { get; set; }
        public string AggregatedQuantityMT3 { get; set; }
    }

    public class CBOAssetsDetailsModel
    {
        public int? Id { get; set; }
        public int? MasterId { get; set; }
        public string AssetType { get; set; }
        public string Capacity { get; set; }
        public string YearPurchaseLeaseConstruction { get; set; }
        public string CurrentValue { get; set; }
    }

    public class MajorCommoditiesDetail_CommodityModel
    {
        public int? Id { get; set; }
        public string MasterId { get; set; }
        public string CommodityTypeName { get; set; }
        public string MarketingChannel { get; set; }
        public string OrganizationName { get; set; }
        public string ProduceSoldMT { get; set; }
        public string SoldProduceValue { get; set; }
    }

    public class UpdateDocModel
    {
        public int? Check { get; set; }
        public string FileName { get; set; }
        public string CboUserId { get; set; }
        public int? CBOBasicDetailId { get; set; }
    }

    public class CBOFormat2Model
    {
        public int check { get; set; }
        public string UserId { get; set; }

        public string CBOUniqueCode { get; set; }
        public int CBOMasterTypeId { get; set; }
        public int? F2DetailId { get; set; }
        public string BuyerName { get; set; }
        public string RegUnderAct { get; set; }
        public string RegistrationNo { get; set; }
        public string Address { get; set; }
        public string ResponsiblePerson { get; set; }
        public string MobileNo { get; set; }
        public string Website { get; set; }
        public string EmailId { get; set; }
        public string AboutBuyer { get; set; }
        public bool F2ProvidedInfoStatus { get; set; }
        public List<BuyerInfrastructureDetails> InfraDetails { get; set; }
    }

    public class BuyerInfrastructureDetails
    {
        public int? Id { get; set; }
        public string MasterId { get; set; }
        public int cropid { get; set; }
        public string cropsname { get; set; }
        public decimal annualpurchase { get; set; }
        public string qualitycriteria { get; set; }
        public string rateanalysis { get; set; }
        public bool isactive { get; set; }
    }

    public class CBOFormat4Model
    {
        public int check { get; set; }
        public string UserId { get; set; }

        public string CBOUniqueCode { get; set; }
        public int CBOMasterTypeId { get; set; }
        public int? F4DetailId { get; set; }
        public string F4SubProjectObjectives { get; set; }
        public string F4SubProjectExpectedbenefits { get; set; }
        public string F4ExpectedIncreaseIncome { get; set; }
        public bool F4ProvidedInfoStatus { get; set; }
        public List<MAPInterventionsSubProjectModel> InterventionsSubProjectForm { get; set; }
        public List<ProposedMeansFinanceModel> ProposedMeansFinanceForm { get; set; }
    }

    public class MAPInterventionsSubProjectModel
    {
        public int? Id { get; set; }
        public string ProposedInterventions { get; set; }
        public double? Unit { get; set; }
        public double? UnitCost { get; set; }
        public double? TotalEstimatedCost { get; set; }
        public bool isActive { get; set; }
    }

    public class ProposedMeansFinanceModel
    {
        public int? Id { get; set; }
        public double? OwnContribution { get; set; }
        public double? BankLoan { get; set; }
        public double? SmartVGFGrant { get; set; }
        public double? Total { get; set; }
    }
    public class RegistrationFilterModel
    {
        public int? check { get; set; }
        public string userid { get; set; }
        public int? districtid { get; set; }
        public int? talukaid { get; set; }
        public int? villageid { get; set; }

    }
    public class UserModel
    {
        public string id { get; set; }
        //public string combotextforstaff { get; set; }
        public string username { get; set; }
        public string clientname { get; set; }
        public bool enabled { get; set; }
        public long? userid { get; set; }
        public string password { get; set; }
        public string Email { get; set; }
        public string employeeid { get; set; }
        public string phoneNo { get; set; }
        public long? clientid { get; set; }
        public string idam_realmid { get; set; }
        //public string roleids { get; set; }
        public bool isactive { get; set; } = true;
        public bool isdeleted { get; set; } = true;

        public string designation { get; set; }
        public string rolenames { get; set; }

        public string mobileNo { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public Dictionary<string, List<string>> clientRoles { get; set; }
        //public ClientRoles clientRoles0 { get; set; }
        public Access access { get; set; }

        public List<string> roles { get; set; }
        public string rolesId { get; set; }
        public List<MenuModel> menuUIModel { get; set; }
        public string realmName { get; set; }
    }
    public class Access
    {
        public bool maproles { get; set; }
        public bool manage { get; set; }
        public bool view { get; set; }
    }
    public class MenuModel
    {
        public int RoleMenuID { get; set; }
        public long? parentMenuID { get; set; }
        public int value { get; set; }
        public long? menuID { get; set; }
        public string menuName { get; set; }
        public bool isParentMenu { get; set; }
        public bool isParent { get; set; }
        //Changes clientId string to int as comming in int
        public int clientID { get; set; }
        public string url { get; set; } = "";
        public string menuUrl { get; set; } = "";
        public string realmID { get; set; }
        public string imgUrl { get; set; } = "";
        public int? displaySeqNo { get; set; }
        public int menusrno { get; set; }
        public string description { get; set; }
        public bool isactive { get; set; }
        public bool isClientMenu { get; set; } = true;
        public int Permissions { get; set; }
        public string userID { get; set; }
        public int? menumappingid { get; set; }
        public string icon { get; set; }
        public List<MenuModel> items { get; set; }
    }

    public class CBORegistrationDataModel
    {
        public string registrationid { get; set; }
        public int district { get; set; }
        public int taluka { get; set; }
        public int village { get; set; }
        public string responsiblemanager { get; set; }
        public string responsiblemanagermobile { get; set; }
        public string cbomobile { get; set; }
        public int farmerdetailid { get; set; }
    }
    public class KeyCloakLoginResponseModel
    {
        public string accessToken { get; set; }
        public string refreshToken { get; set; }
        public int accessTokenExpiryTime { get; set; }
        public int refreshTokenExpiryTime { get; set; }
        public string sessionState { get; set; }
        public int statusCode { get; set; }
        public string message { get; set; }
    }
    public class KeyCloakLoginModel
    {
        public string username { get; set; }
        public string password { get; set; }
        public string realm_id { get; set; }
        public string realm_name { get; set; }
        public string client_id { get; set; }
        public string client_secret { get; set; }
        public string grant_type { get; set; }
    }
    public class UserManagementModel
    {
        public int roleMenuID { get; set; }
        public int permissions { get; set; }
        public int menuID { get; set; }
        public int displaySeqNo { get; set; }
        public string menuName { get; set; }
        public string description { get; set; }
        public string menuUrl { get; set; }
        public string imgUrl { get; set; }
        public string realmID { get; set; }
        public int parentMenuID { get; set; }
        public int menusrno { get; set; }
        public int clientID { get; set; }
        public bool isParentMenu { get; set; }
        public IEnumerable<UserManagementModel> items { get; set; }
    }
    public class ProposalSubmissionChecklistMasterModel
    {
        public int id { get; set; }
        public string checklistSectionName { get; set; }
        public string checklistName { get; set; }
        public int checklistParentId { get; set; }
        public bool isparent { get; set; }
        public string userId { get; set; }
    }

    public class ProposalSubmissionChecklistModel
    {
        public int id { get; set; }
        public bool ischecklistselected { get; set; }
        public int proposalSubmissionChecklistMasterId { get; set; }
        public string userId { get; set; }
        public string createdBy { get; set; }
        public string createdOn { get; set; }
        public string selectedchecklistids { get; set; }

    }

    public class ProposalSubmissionProposalModel
    {
        public int? id { get; set; }
        public string landownerdoc { get; set; }
        public string civilworkdoc1 { get; set; }
        public string civilworkdoc2 { get; set; }
        public string machineryqoutedoc1 { get; set; }
        public string machineryqoutedoc2 { get; set; }
        public string machineryqoutedoc3 { get; set; }
        public string machineryqoutedoc4 { get; set; }
        public string machineryqoutedoc5 { get; set; }
        public string machineryqoutedoc6 { get; set; }
        public string machineryqoutedoc7 { get; set; }
        public string machineryqoutedoc8 { get; set; }
        public string machineryqoutedoc9 { get; set; }
        public string machineryqoutedoc10 { get; set; }
        public string userId { get; set; }
    }

    public class CBOFormat3Model
    {
        public int check { get; set; }
        public string UserId { get; set; }

        public string CBOUniqueCode { get; set; }
        public int CBOMasterTypeId { get; set; }
        public int? F3DetailId { get; set; }
        public string F3ProblemANDChallenges { get; set; }
        public bool F3MarketResearchGrant { get; set; }
        public string F3PercentagePriceRealization { get; set; }
        public bool F3ProvidedInfoStatus { get; set; }
        public List<ProposedNewMarketPlan> F3ProposedNewMarketPlan { get; set; }
    }

    public class ProposedNewMarketPlan
    {
        public int? Id { get; set; }
        public string CommodityName { get; set; }
        public string Marketablesurplus { get; set; }
        public string MarketName { get; set; }
        public string Address { get; set; }
    }
    public class ScrutinyActivityChecklistModel
    {
        public int id { get; set; }
        public bool ischecklistselected { get; set; }
        public int proposalSubmissionChecklistMasterId { get; set; }
        public string userId { get; set; }
        public string createdBy { get; set; }
        public string createdOn { get; set; }
        public string selectedchecklistids { get; set; }
        public List<CheckListModel> CheckListModel { get; set; }

    }
    public class CheckListModel
    {
        public int checklistid { get; set; }
        public bool isactive { get; set; }
        public string detail { get; set; }
    }

    public class RejectChecklistMasterModel
    {
        public int id { get; set; }
        public string checklistSectionName { get; set; }
        public string checklistName { get; set; }
        public int checklistParentId { get; set; }
        public bool isparent { get; set; }
        public string userId { get; set; }
    }

    public class RejectChecklistModel
    {
        public int id { get; set; }
        public bool ischecklistselected { get; set; }
        public int rejectChecklistMasterId { get; set; }
        public string userId { get; set; }
        public string createdBy { get; set; }
        public string createdOn { get; set; }
        public string selectedchecklistids { get; set; }
        public int? formid { get; set; }
        public string role_name { get; set; }
        public string roleid { get; set; }
    }
    public class DeskWiseSectionDetail
    {
        public string userid { get; set; }
        public int formid { get; set; }
        public int deskid { get; set; }
        public string districtid { get; set; }
        public int? taluka { get; set; }
        public int? village { get; set; }
        public int levelid { get; set; }
        public string fromdate { get; set; }
        public string todate { get; set; }
        public string registrationid { get; set; }
        public bool? isprocurementpendency { get; set; } = false;
        public string statusid { get; set; }
        public string implementingagencyid { get; set; }
        public string projecttype { get; set; }
        public string riuid { get; set; }
    }
    public class CBOReportFilterDetail
    {
        public string userid { get; set; }
        public string agencyid { get; set; }
        public string year { get; set; }
        public string districtid { get; set; }
        public string riu { get; set; }
        public string cbouserid { get; set; }
        public string projecttype { get; set; }

        public DateTime? fromdate { get; set; }

        public DateTime? todate { get; set; }
    }
    public class CBOGEOTaggingModel
    {
        public string district { get; set; }
        public string taluka { get; set; }
        public string category { get; set; }
    }
    public class ProjectImplementationReportModel
    {
        public int check { get; set; }
        public string startyear { get; set; }
        public string endyear { get; set; }
        public string userid { get; set; }
        public int? districtid { get; set; }
        public int? piuid { get; set; }
        public int? riuid { get; set; }
        public int? diuid { get; set; }
        public string role { get; set; }
        public string cbonumber { get; set; }
        public int rowid { get; set; }
        public string columnname { get; set; }
        public string projecttype { get; set; }
    }
    public class ProjectImplementationPlanningReportModel
    {
        public int check { get; set; }
        public string cbouserid { get; set; }
    }

    public class ExpenditureAnalysisDashboardModel
    {
        public int? check { get; set; }
        public int? diuid { get; set; }
        public int? riuid { get; set; }
        public int? piuid { get; set; }

    }

    public class ExpenditureAnalysisDashboardData
    {
        public List<ComponentWiseExpenditureChartData> ComponentWiseExpenditureChartData { get; set; }
        public List<ExpenditureSixMonthIntervalData> ExpenditureAnalysisChartData { get; set; }
    }

    public class ComponentWiseExpenditureChartData
    {
        public string ComponentName { get; set; }
        public decimal? FinancialAchievementInLacs { get; set; }
    }

    public class WebFormTallyChartDataModel
    {
        public string PIU { get; set; }
        public string RIU { get; set; }
        public string DIU { get; set; }
        public string Name { get; set; }
        public string GroupName { get; set; }
        public string GroupCode { get; set; }
        public string ParentGroupCode { get; set; }
        public string ObjectCode { get; set; }
        public string CategoryOfExpenditure { get; set; }
        public decimal? FinancialAchievementInLacs { get; set; }
        public DateTime? Date { get; set; }
        public string ComponentName { get; set; }
        public string SubComponentName { get; set; }
        public string ActivityName { get; set; }
        public string FinancialYear { get; set; }
        public string SalaryCategory { get; set; }
        public decimal? Financial_Month { get; set; }
        public string Financial_Month_Names { get; set; }
    }

    public class ExpenditureAnalysisRowModel
    {
        public int ExpenditureTypeId { get; set; }      // 1 Approval, 2 Award, 3 Tranche, 4 E-slip Total, 5 Grant
        public string ExpenditureType { get; set; }
        public string Reference { get; set; }
        public string CboCode { get; set; }
        public string CboName { get; set; }
        public string PIU { get; set; }
        public string RIU { get; set; }
        public string DIU { get; set; }
        public string TransactionDate { get; set; }     // kept as text; the UI parses it
        public decimal? Amount { get; set; }            // Rupees
    }


    public class ExpenditureAnalysisChartDataModel
    {
        public string PIU { get; set; }
        public string RIU { get; set; }
        public string DIU { get; set; }
        public string CBOCode { get; set; }
        public int Tranche1Row { get; set; }
        public decimal? Tranche1Amount { get; set; }
        public DateTime? Tranche1Date { get; set; }
        public int AwardCostRow { get; set; }
        public decimal? AwardCost { get; set; }
        public DateTime? AwardDate { get; set; }
        public int EslipRow { get; set; }
        public decimal? TotalEslipAmount { get; set; }
        public DateTime? EslipWorkStartDate { get; set; }
        public int ApprovedProjectCostRow { get; set; }
        public decimal? ApprovalCost { get; set; }
        public DateTime? SanctionOrderDate { get; set; }
    }

    public class ExpenditureSixMonthIntervalData
    {
        public DateTime IntervalStartDate { get; set; }
        public DateTime IntervalEndDate { get; set; }
        public decimal? Tranche1Total { get; set; }
        public decimal? AwardCostTotal { get; set; }
        public decimal? TotalEslipAmountTotal { get; set; }
        public decimal? ApprovalCostTotal { get; set; }
    }


    public class InspectionReportObjectModel
    {
        public int? check { get; set; }
        public string cbouserid { get; set; }
        public string userid { get; set; }
        public int? districtid { get; set; }
        public string riuid { get; set; }
        public string piuid { get; set; }
        public InspectionReportDetails? inspectionreportobj { get; set; }
        public string role { get; set; }
        public string projecttype { get; set; }
    }
    public class InspectionReportDetails
    {
        public int id { get; set; }
        public string cboid { get; set; }
        public string photoname { get; set; }
        public string photosize { get; set; }
        public string photolatlong { get; set; }
        public string inspectedby { get; set; }
        public string inspectedbyname { get; set; }
        public string filename { get; set; }
        public string filesize { get; set; }
        public string remarks { get; set; }
        public bool isactive { get; set; }
        public string createdby { get; set; }
        public string userid { get; set; }
        public bool isdraft { get; set; }
        public int noofmemberpresent { get; set; }
    }
    public class ProjectSteps
    {
        public string cbouserid { get; set; }
        public DateTime? FPP_Sanction { get; set; }
        public DateTime? Procurement_tender_pre_approval { get; set; }
        public DateTime? Approval_of_case_in_AIF { get; set; }
        public DateTime? Bank_Loan_Sanction_Loan_Free_Equity_Raise { get; set; }
        public DateTime? Grant_Agreement { get; set; }
        public DateTime? First_Installment_Grant_Demand { get; set; }
        public DateTime? Publication_of_tenders { get; set; }
        public DateTime? Tender_Evaluation { get; set; }
        public DateTime? Start_work { get; set; }
        public DateTime? Pay_First_Payment_Start_Cost { get; set; }
        public DateTime? cost_of_available_provision_1 { get; set; }
        public DateTime? Second_Installment_Grant_Demand { get; set; }
        public DateTime? cost_of_available_provision_2 { get; set; }
        public DateTime? Third_Installment_Grant_Demand { get; set; }
        public DateTime? Approved_component_wise_work_completion_report_of_sub_project { get; set; }
        public DateTime? Audit { get; set; }
        public DateTime? Demand_for_Final_Installment_Grant { get; set; }
    }

    public class DIUDropdown
    {
        public int check { get; set; }
        public int? riuid { get; set; }
        public string riuidlist { get; set; } = string.Empty;
        public string role { get; set; }
        public string userid { get; set; }
    }
    public class ProcurementKeyComponentMappingMaster
    {
        public long id { get; set; }
        public string cbonumber { get; set; }
        public long keycomponentmasterid { get; set; }
        public decimal? approvalcost { get; set; }
        public decimal? totalamount { get; set; }
        public decimal? usedtendercost { get; set; }
        public decimal? appliedtendercost { get; set; }
        public string userid { get; set; }
        public decimal? extraamount { get; set; }
        public string equipment { get; set; }
    }
    public class ProcurementTenderComponentDetails
    {
        public int checkid { get; set; }
        public string componentsid { get; set; }
        public int? procurementheaderid { get; set; }
    }

    public class cbodetails
    {
        public int check { get; set; }
        public string districtid { get; set; }
        public string cbonumber { get; set; }

        public string userid { get; set; }
        public int cboformid { get; set; }
    }

    #region Trance 1 to 4 MOBILE API MODELS
    public class TrancheDetailsRequest
    {
        public string userid { get; set; }
    }
    public class TrancheDetailsResponse
    {
        public Tranche1DetailMobileModel tranche1detailsresponse { get; set; }
        public Tranche2DetailMobileModel tranche2detailsresponse { get; set; }
        public Tranche3DetailMobileModel tranche3detailsresponse { get; set; }
        public Tranche4DetailMobileModel tranche4detailsresponse { get; set; }
    }
    public class Tranche1DetailMobileModel
    {
        public string amountdisbursed { get; set; }
        public string date { get; set; }
    }
    public class Tranche2DetailMobileModel
    {
        public string amountdisbursed { get; set; }
        public string date { get; set; }
    }
    public class Tranche3DetailMobileModel
    {
        public string amountdisbursed { get; set; }
        public string date { get; set; }
    }
    public class Tranche4DetailMobileModel
    {
        public string amountdisbursed { get; set; }
        public string date { get; set; }
    }
    #endregion
    public class CBOProcurementAddedComponentDetails
    {
        public int? keycomponentmasterid { get; set; }
        public string equipment { get; set; }
        public decimal? approvalcost { get; set; }
        public decimal? totalamount { get; set; }
        public decimal? usedtendercost { get; set; }
        public decimal? appliedtendercost { get; set; }
        public decimal? extraamount { get; set; }
    }

    public class CBODetailsForStorageCapacityModel
    {
        public int? Id { get; set; }
        public string UserId { get; set; }
        public string CboCode { get; set; }
        public string CboName { get; set; }
        public string DistrictName { get; set; }
    }

    public class CBOProcurementAddedComponentDetailsList
    {
        //public List<CBOProcurementAddedComponentDetails> cboprocurementaddedcomponentdetails { get; set; }
        public List<ProcurementKeyComponentMappingMaster> cboprocurementaddedcomponentdetails { get; set; }
    }

    public class StorageCapacityDashboardData
    {
        public List<StorageCapacityDetailsModel> StorageCapacityDetails { get; set; }
        public List<StorageCapacityLegendData> StorageCapacityLegendData { get; set; }
        public List<StorageTypes> AvailableStorageTypes { get; set; }
    }

    public class StorageTypes
    {
        public string StorageTypeId { get; set; }
        public string StorageTypeName { get; set; }
        public string Icon { get; set; }
        public int? CboCount { get; set; }
    }

    public class StorageCapacityLegendData
    {
        public int? OrgId { get; set; }
        public string OrgName { get; set; }
        public string OrgType { get; set; }
        public List<StorageTypesDetail> StorageTypesDetails { get; set; } = new List<StorageTypesDetail>();
    }
    public class StorageTypesDetail
    {
        public string StorageTypeName { get; set; }
        public string District { get; set; }
        public string Capacity { get; set; }
        public string Used { get; set; }
        public string Available { get; set; }
    }

    public class StorageCapacityDataModel
    {
        public int? UniqueCBO { get; set; }
        public int? UniqueCrop { get; set; }
        public int? TenderId1 { get; set; }
        public int? TenderId2 { get; set; }
        public string CboCode { get; set; }
        public string PIU { get; set; }
        public int? PIUId { get; set; }
        public string RIU { get; set; }
        public int? RIUId { get; set; }
        public string DIU { get; set; }
        public int? DIUId { get; set; }
        public string TalukaName { get; set; }
        public int? TalukaId { get; set; }
        public string Village { get; set; }
        public int? VillageId { get; set; }
        public string ComPincode { get; set; }
        public string VillageLatitude { get; set; }
        public string VillageLongitude { get; set; }
        public string CboName { get; set; }
        public int? ScheduledCastes { get; set; }
        public int? ScheduledTribes { get; set; }
        public int? TypeofWorkId { get; set; }
        public string TypeofWorkName { get; set; }
        public int? CropId { get; set; }
        public string CropCategory { get; set; }
        public string CropName { get; set; }
        public string Quantity { get; set; }
        public string Address { get; set; }
        public string ContactPerson { get; set; }
        public string ContactNumber { get; set; }
        public string TypeOfStorage { get; set; }
        public string ComponentCategoryName { get; set; }
        public string Icon { get; set; }
        public string Capacity { get; set; }
        public string Certification { get; set; }
        public string TotalQuantityAvailable { get; set; }
        public string StorageSpaceAvailable { get; set; }
        public string LastUpdatedDate { get; set; }
    }
    public class CropDetails
    {
        public int? CropId { get; set; }
        public string CropCategory { get; set; }
        public string CropName { get; set; }
        public string Quantity { get; set; }
    }
    public class StorageCapacityDetailsModel
    {
        public int? UniqueCBO { get; set; }
        public int? UniqueCrop { get; set; }
        public string CboCode { get; set; }
        public string PIU { get; set; }
        public int? PIUId { get; set; }
        public string RIU { get; set; }
        public int? RIUId { get; set; }
        public string DIU { get; set; }
        public int? DIUId { get; set; }
        public string TalukaName { get; set; }
        public int? TalukaId { get; set; }
        public string Village { get; set; }
        public int? VillageId { get; set; }
        public string ComPincode { get; set; }
        public string VillageLatitude { get; set; }
        public string VillageLongitude { get; set; }
        public string CboName { get; set; }
        public List<CropDetails> CropDetails { get; set; }
        public string Address { get; set; }
        public string ContactPerson { get; set; }
        public string ContactNumber { get; set; }
        public string TypeOfStorage { get; set; }
        public string ComponentCategoryName { get; set; }
        public string Icon { get; set; }
        public string Capacity { get; set; }
        public string Certification { get; set; }
        public string TotalQuantityAvailable { get; set; }
        public string StorageSpaceAvailable { get; set; }
        public string LastUpdatedDate { get; set; }
    }

    public class StorageCapacityParamsModel
    {
        public int? Check { get; set; }
        public string PIU { get; set; }
        public string RIU { get; set; }
        public string DIU { get; set; }
        public string Category { get; set; }
        public string Capacity { get; set; }
        public string CboUserIds { get; set; }
    }


    public class CBODashboardChartParamsModel
    {
        public int? Check { get; set; }
        public string PIU { get; set; }
        public string RIU { get; set; }
        public string DIU { get; set; }
        public string Taluka { get; set; }
        public string Village { get; set; }
        public string Category { get; set; }
        public string Crop { get; set; }
        public string projecttype { get; set; }
    }
    public class ReportWizardParamsModel
    {
        public int? Check { get; set; }
        public string PIU { get; set; }
        public string RIU { get; set; }
        public string DIU { get; set; }
        public int? PageNumber { get; set; } = 1;
        public int? PageSize { get; set; } = 10;
        public List<string> Views { get; set; }
    }

    public class CBODashboardChartDataModel
    {
        public int? UniqueCBO { get; set; }
        public int? UniqueTender { get; set; }
        public int? SrNo { get; set; }
        public int? TenderId1 { get; set; }
        public int? TenderId2 { get; set; }
        public string CboCode { get; set; }
        public string PIU { get; set; }
        public int? PIUId { get; set; }
        public string RIU { get; set; }
        public int? RIUId { get; set; }
        public string DIU { get; set; }
        public int? DIUId { get; set; }
        public string TalukaName { get; set; }
        public int? TalukaId { get; set; }
        public string Village { get; set; }
        public int? VillageId { get; set; }
        public string VillageLatitude { get; set; }
        public string VillageLongitude { get; set; }
        public string CboName { get; set; }
        public decimal? ProposalCost { get; set; }
        public decimal? ApprovalCost { get; set; }
        public DateTime? Tranche1Date { get; set; }
        public decimal? Tranche1Amount { get; set; }
        public decimal? Tranche2Amount { get; set; }
        public decimal? Tranche3Amount { get; set; }
        public decimal? Tranche4Amount { get; set; }
        public DateTime? Tranche2Date { get; set; }
        public DateTime? Tranche3Date { get; set; }
        public DateTime? Tranche4Date { get; set; }
        public decimal? TotalTranche { get; set; }
        public int? CaseId { get; set; }
        public string CaseOfLoan { get; set; }
        public int? Male { get; set; }
        public int? Female { get; set; }
        public int? ScheduledCastes { get; set; }
        public int? ScheduledTribes { get; set; }
        public int? TypeofWorkId { get; set; }
        public string TypeofWorkName { get; set; }
        public string TenderName { get; set; }
        public int? ProgressReportWorkCompleteMasterId { get; set; }
        public decimal? ProgressWorkTenderCost { get; set; }
        public string PercentageWorkComplete { get; set; }
        public int? worktypeid { get; set; }
        public string ProgressReportFileName { get; set; }
        public int? tendercount { get; set; }
        public int? daysdiff { get; set; }
        public int? tranchediff { get; set; }
        public decimal? proposalsanctioncount { get; set; }
        public string proposalsanctiontarget { get; set; }
        public long tranche1 { get; set; }
        public long tranche2 { get; set; }
        public long tranche3 { get; set; }
        public long tranche4 { get; set; }
        public string intrastructurecommencement { get; set; }
        public string machineryinstalled { get; set; }
        public string comoditytransit { get; set; }
        public string incomeaccural { get; set; }
        public decimal? revenue { get; set; }
        public decimal? buyerAgreementSigned { get; set; }
        public string InfraTenderCost { get; set; }
        public string MachineryTenderCost { get; set; }
        public string IntrastructureAwardCost { get; set; }
        public string MachineryAwardCost { get; set; }
        public string FileName { get; set; }
        public string OperationStarted { get; set; }
        public int? tranche1id { get; set; }
        public int? worktype1 { get; set; }
        public int? Progressreportid { get; set; }
        public int uniquetender1 { get; set; }
        public int? projecttype { get; set; }
    }
    public class CBOTenderCategoryDetailsModel
    {
        public int? Srno { get; set; }
        public int? Cbogroup { get; set; }
        public string Cbonumber { get; set; }
        public string Cboname { get; set; }
        public string PIU { get; set; }
        public int? PIUId { get; set; }
        public string RIU { get; set; }
        public int? RIUId { get; set; }
        public string DIU { get; set; }
        public int? DIUId { get; set; }
        public string TalukaName { get; set; }
        public int? TalukaId { get; set; }
        public string Village { get; set; }
        public int? VillageId { get; set; }
        public int? Statusid { get; set; }
        public int? Tenderid { get; set; }
        public int? Categoryid { get; set; }
        public string ComponentCategoryName { get; set; }
        public string Capacity { get; set; }
        public string Unit { get; set; }
        public string ApprovalCost { get; set; }
        public string Icon { get; set; }
        public string VillageLatitude { get; set; }
        public string VillageLongitude { get; set; }
    }


    public class TendorCBODetails
    {
        public int? Srno { get; set; }
        public int? Cbogroup { get; set; }
        public string Cbonumber { get; set; }
        public string Cboname { get; set; }
        public string PIU { get; set; }
        public int? PIUId { get; set; }
        public string RIU { get; set; }
        public int? RIUId { get; set; }
        public string DIU { get; set; }
        public int? DIUId { get; set; }
        public string TalukaName { get; set; }
        public int? TalukaId { get; set; }
        public string Village { get; set; }
        public int? VillageId { get; set; }
        public string VillageLatitude { get; set; }
        public string VillageLongitude { get; set; }
        public List<TendorCategoryDetails> TendorCategories { get; set; }
    }
    public class TendorCategoryDetails
    {
        //public int? Tenderid { get; set; }
        //public int? Statusid { get; set; }
        public int? Categoryid { get; set; }
        public string ComponentCategoryName { get; set; }
        public int CategoryCount { get; set; }
        public string Icon { get; set; }
    }

    public class CBODashboardChartsModel
    {
        public List<ProgressWorkStatusModel> ProgressWorkStatusOfCivilWork { get; set; }
        public List<ProgressWorkStatusModel> ProgressWorkStatusOfMechanicalElectricalWork { get; set; }
        public List<ProgressWorkStatusModel> WorkCompletionChart { get; set; }
        public List<AmountOfLoanCaseModel> AmountOfLoanCase { get; set; }
        public List<ProposedAndApprovedCostChartModel> ProposedAndApprovedCostChart { get; set; }
        public List<ApprovalOfCBOvsTrancheReleasedModel> ApprovalOfCBOvsTrancheReleased { get; set; }
        public List<CategoryDetailsChartModel> CategoryDetailsChart { get; set; }
        public List<CBOTenderCategoryDetailsModel> CategoryDetailsList { get; set; }
        public List<CBODashboardMapDetailsModel> CBODashboardMapDetails { get; set; }
        public List<TendorCBODetails> CBOTenderCategoryMapDetails { get; set; }
        public List<CategoryCounts> CategoryCountsColorDetails { get; set; }
        public List<CategoryLegendsModel> CategoryLegendsDetails { get; set; }
        public AmountDetailsModel AmountDetails { get; set; }
        public ShareholdersDetailsModel ShareholdersDetails { get; set; }
        public List<TrancheReleaseAfter30DaysModel> TrancheReleaseAfter30Days { get; set; }
        public List<TrancheReleaseAfter30DaysModel> TrancheReleaseAfter60Days { get; set; }
        public List<TrancheReleaseAfter30DaysModel> TrancheReleaseAfter90Days { get; set; }
        public List<TrancheNotReleaseAfter60DaysModel> TrancheNotReleaseAfter60Days { get; set; }
        public List<ExpenditureSixMonthIntervalData> ExpenditureAnalysisChartData { get; set; }
        public List<ExpenditureAnalysisRowModel> ExpenditureAnalysisRowData { get; set; }
        public List<CBOPerformanceData> CBOPerformanceData { get; set; }
    }

    public class ShareholdersDetailsModel
    {
        public int Male { get; set; }
        public int Female { get; set; }
        public int SC { get; set; }
        public int ST { get; set; }
    }

    public class AmountDetailsModel
    {
        public decimal? ProposedCost { get; set; }
        public decimal? ProposedCostCBOCount { get; set; }
        public decimal? ApprovedCost { get; set; }
        public decimal? ApprovedCostCBOCount { get; set; }
        public decimal? GrantSanction { get; set; }
        public decimal? TotalTeanche { get; set; }
        public decimal? Tranche1CBOCount { get; set; }
        public int? TotalGoodsTenderWorkIdCount { get; set; }
        public int? TotalWorksTenderWorkIdCount { get; set; }
        public List<CBOExcelDataModel> ApprovedCostCBOExcelData { get; set; }
        public List<CBOExcelDataModel> ProposedCostCBOExcelData { get; set; }
        public List<CBOExcelDataModel> GrantSanctionCBOExcelData { get; set; }
        public List<CBOExcelDataModel> TotalTeancheCBOExcelData { get; set; }
    }

    public class CBOExcelDataModel
    {
        public string CBOName { get; set; }
        public string PIU { get; set; }
        public string RIU { get; set; }
        public string DIU { get; set; }
        public decimal? ProposalCost { get; set; }
        public decimal? ApprovalCost { get; set; }
        public DateTime? Tranche1Date { get; set; }
        public decimal? Tranche1Amount { get; set; }
        public DateTime? Tranche2Date { get; set; }
        public decimal? Tranche2Amount { get; set; }
        public DateTime? Tranche3Date { get; set; }
        public decimal? Tranche3Amount { get; set; }
        public DateTime? Tranche4Date { get; set; }
        public decimal? Tranche4Amount { get; set; }
        public decimal? TotalTranche { get; set; }
    }

    public class ProgressWorkStatusModel
    {
        public int ProgressReportWorkCompleteMasterId { get; set; }
        public string PercentageWorkComplete { get; set; }
        public int ProgressReportWorkCompleteMasterCount { get; set; }
        public decimal? ProgressWorkTenderCost { get; set; }
        public List<ProgressWorkStatusExcelModel> ProgressWorkStatusExcelModel { get; set; }
    }

    public class ProgressWorkStatusExcelModel
    {
        public string CBOName { get; set; }
        public string PIU { get; set; }
        public string DIU { get; set; }
        public string TenderName { get; set; }
        public string WorkType { get; set; }
        public string Stage { get; set; }
        public string Photo { get; set; }
    }

    public class AmountOfLoanCaseModel
    {
        public int? CaseId { get; set; }
        public string CaseOfLoan { get; set; }
        public decimal? TotalTranche { get; set; }
    }

    public class ProposedAndApprovedCostChartModel
    {
        public int? OrgID { get; set; }
        public string OrgName { get; set; }
        public string OrgType { get; set; }
        public decimal? TotalProposalCost { get; set; }
        public decimal? TotalApprovalCost { get; set; }
    }

    public class ApprovalOfCBOvsTrancheReleasedModel
    {
        public int? OrgID { get; set; }
        public string OrgName { get; set; }
        public string OrgType { get; set; }
        public int CBOUserCount { get; set; }
        public int Tranche1Count { get; set; }
        public int Tranche2Count { get; set; }
        public int Tranche3Count { get; set; }
        public int Tranche4Count { get; set; }
        public decimal? Tranche1Total { get; set; }
        public decimal? Tranche2Total { get; set; }
        public decimal? Tranche3Total { get; set; }
        public decimal? Tranche4Total { get; set; }
    }

    public class CategoryDetailsChartModel
    {
        public int? CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int? CategoryCount { get; set; }
        public string Icon { get; set; }

    }

    public class CategoryCounts
    {
        public int? OrgID { get; set; }
        public string OrgName { get; set; }
        public string OrgType { get; set; }
        public int? CategoryCount { get; set; }
        public int? ColorId { get; set; }
        public string CategoryCountRange { get; set; }
    }

    public class CategoryLegendsModel
    {
        public int? ColorId { get; set; }
        public string CategoryCountRange { get; set; }
    }

    public class CBODashboardMapDetailsModel
    {
        public int? UniqueCBO { get; set; }
        public int? UniqueTender { get; set; }
        public string CboCode { get; set; }
        public string PIU { get; set; }
        public int? PIUId { get; set; }
        public string RIU { get; set; }
        public int? RIUId { get; set; }
        public string DIU { get; set; }
        public int? DIUId { get; set; }
        public string TalukaName { get; set; }
        public int? TalukaId { get; set; }
        public string Village { get; set; }
        public int? VillageId { get; set; }
        public string VillageLatitude { get; set; }
        public string VillageLongitude { get; set; }

        public string CboName { get; set; }
        public decimal? ProposalCost { get; set; }
        public decimal? ApprovalCost { get; set; }
        public decimal? TotalTranche { get; set; }
        public int? tendercount { get; set; }
    }

    public class GeometryModel
    {
        public int Check { get; set; }
        public string RIUList { get; set; }
        public string DIUList { get; set; }
        public string TalukaList { get; set; }
    }

    public class GeometryDataModel
    {
        public int? id { get; set; }
        public string district_name { get; set; }
        public int? orgid { get; set; }
        public int? district_code { get; set; }
        public int? district_id { get; set; }
        public string geometry { get; set; }
    }
    public class ProjectMonitoringReportDetailsList
    {
        public int? UniqueCBO { get; set; }
        public int? UniqueTender { get; set; }
        public int? SrNo { get; set; }
        public int? TenderId1 { get; set; }
        public int? TenderId2 { get; set; }
        public string CboCode { get; set; }
        public string PIU { get; set; }
        public string RIU { get; set; }
        public string DIU { get; set; }
        public string CboName { get; set; }
        public DateTime? SPACDate { get; set; }
        public string Components { get; set; }
        public string CropNames { get; set; }
        public decimal? ProposalCost { get; set; }
        public decimal? ApprovalCost { get; set; }
        public decimal? GrantsReleased { get; set; }
        public decimal? Tranche1Amount { get; set; }
        public DateTime? Tranche1Date { get; set; }
        public decimal? Tranche2Amount { get; set; }
        public DateTime? Tranche2Date { get; set; }
        public decimal? Tranche3Amount { get; set; }
        public DateTime? Tranche3Date { get; set; }
        public decimal? Tranche4Amount { get; set; }
        public DateTime? Tranche4Date { get; set; }
        public decimal? TotalTranche { get; set; }
        public DateTime? SanctionOrderDate { get; set; }
        public string TenderName { get; set; }
        public decimal? CBOCost { get; set; }
        public string BOQSanction { get; set; }
        public DateTime? BOQSanctionDate { get; set; }
        public string AdvertiseStage { get; set; }
        public DateTime? AdvertiseStageDate { get; set; }
        public string TechnicalBidStage { get; set; }
        public DateTime? TechnicalBidStageDate { get; set; }
        public string FianincialBidStage { get; set; }
        public DateTime? FianincialBidStageDate { get; set; }
        public string WorkOrderStage { get; set; }
        public DateTime? WorkOrderStageDate { get; set; }
        public decimal? TenderCost { get; set; }
        public decimal? AwardCost { get; set; }
        public string NameOfAgencyOrContractor { get; set; }
        public DateTime? DateOfWorkOrder { get; set; }
        public int? Timelimit { get; set; }
        public string PercentageWorkComplete { get; set; }
        public string MBRecord { get; set; }
        public decimal? FirstRABillAmount { get; set; }
        public string FirstRABillDate { get; set; }
        public decimal? SecondRABillAmount { get; set; }
        public string SecondRABillDate { get; set; }
        public decimal? ThirdRABillAmount { get; set; }
        public string ThirdRABillDate { get; set; }
        public decimal? FourthRABillAmount { get; set; }
        public string FourthRABillDate { get; set; }
        public decimal? FinalRABillAmount { get; set; }
        public string FinalRABillDate { get; set; }
        public string Remark { get; set; }
        public decimal? ExpenditureAsPerESlip { get; set; }
        public decimal? TrancheDaysDiff { get; set; }
        public string totalsharegrants { get; set; }
        public string totalsharebcloan { get; set; }
        public string totalcbocontributionextraamount { get; set; }
        public string totalbreakupamount { get; set; }
        public decimal? totalrabillamount { get; set; }
    }

    public class ProjectMonitoringDetails
    {
        public int? UniqueCBO { get; set; }
        public int? UniqueTender { get; set; }
        public int? SrNo { get; set; }
        public int? TenderId1 { get; set; }
        public int? TenderId2 { get; set; }
        public string CboCode { get; set; }
        public string PIU { get; set; }
        public string RIU { get; set; }
        public string DIU { get; set; }
        public string CboName { get; set; }
        public DateTime? SPACDate { get; set; }
        public string Components { get; set; }
        public string CropNames { get; set; }
        public decimal? ProposalCost { get; set; }
        public decimal? ApprovalCost { get; set; }
        public decimal? GrantsReleased { get; set; }
        public decimal? Tranche1Amount { get; set; }
        public DateTime? Tranche1Date { get; set; }
        public decimal? Tranche2Amount { get; set; }
        public DateTime? Tranche2Date { get; set; }
        public decimal? Tranche3Amount { get; set; }
        public DateTime? Tranche3Date { get; set; }
        public decimal? Tranche4Amount { get; set; }
        public DateTime? Tranche4Date { get; set; }
        public decimal? TotalTranche { get; set; }
        public DateTime? SanctionOrderDate { get; set; }
        public List<ProjectMonitoringCboTenderAndProgressReportDetails> TenderAndProgressReportDetails { get; set; }
        //public List<ProjectMonitoringCboProgressReportDetails> ProgressReportDetails { get; set;}
        public decimal? ExpenditureAsPerESlip { get; set; }
        public decimal? TrancheDaysDiff { get; set; }

    }

    public class ProjectMonitoringCboTenderAndProgressReportDetails
    {
        /// <summary>
        /// Tender Details
        /// </summary>
        public int? TenderId1 { get; set; }
        public string TenderName { get; set; }
        public decimal? CBOCost { get; set; }
        public string BOQSanction { get; set; }
        public DateTime? BOQSanctionDate { get; set; }
        public string AdvertiseStage { get; set; }
        public DateTime? AdvertiseStageDate { get; set; }
        public string TechnicalBidStage { get; set; }
        public DateTime? TechnicalBidStageDate { get; set; }
        public string FianincialBidStage { get; set; }
        public DateTime? FianincialBidStageDate { get; set; }
        public string WorkOrderStage { get; set; }
        public DateTime? WorkOrderStageDate { get; set; }
        public decimal? TenderCost { get; set; }
        public decimal? AwardCost { get; set; }
        public string NameOfAgencyOrContractor { get; set; }
        public DateTime? DateOfWorkOrder { get; set; }
        public int? Timelimit { get; set; }


        /// <summary>
        /// ProgressReportDetails
        /// </summary>
        public int? TenderId2 { get; set; }
        public string PercentageWorkComplete { get; set; }
        public string MBRecord { get; set; }
        public decimal? FirstRABillAmount { get; set; }
        public string FirstRABillDate { get; set; }
        public decimal? SecondRABillAmount { get; set; }
        public string SecondRABillDate { get; set; }
        public decimal? ThirdRABillAmount { get; set; }
        public string ThirdRABillDate { get; set; }
        public decimal? FourthRABillAmount { get; set; }
        public string FourthRABillDate { get; set; }
        public decimal? FinalRABillAmount { get; set; }
        public string FinalRABillDate { get; set; }
        public string Remark { get; set; }
        public string totalsharegrants { get; set; }
        public string totalsharebcloan { get; set; }
        public string totalcbocontributionextraamount { get; set; }
        public string totalbreakupamount { get; set; }
        public decimal? totalrabillamount { get; set; }
    }

    public class WorldBankTrackingReportParamsModel
    {
        public int chk { get; set; }
        public string RIUList { get; set; }
        public string DIUList { get; set; }
        public string PIUList { get; set; }
        public string typeofwork { get; set; }
        public int? tenderrange { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string CBOUserIds { get; set; }
        public string CBOCodes { get; set; }
        public string projecttype { get; set; }
        public string yearid { get; set; }
        public bool? iscumulative { get; set; } = false;
        public string groupby { get; set; }
    }

    public class ProcurementDashboardParamsModel
    {
        public int chk { get; set; }
        public string RIUList { get; set; }
        public string DIUList { get; set; }
        public string PIUList { get; set; }
        public string typeofwork { get; set; }
        public int? tenderrange { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string CBOUserIds { get; set; }
        public string CBOCodes { get; set; }
        public string projecttype { get; set; }
        public string yearid { get; set; }
    }

    public class ProcurementDashboardDataModel
    {
        public string PIU { get; set; }
        public int? PIUId { get; set; }
        public string RIU { get; set; }
        public int? RIUId { get; set; }
        public string DIU { get; set; }
        public int? DIUId { get; set; }
        public int? TenderId { get; set; }
        public string TenderName { get; set; }
        public bool? IsRetender { get; set; }
        public int? ReTenderReason { get; set; }
        public string ReTenderReasonName { get; set; }
        public string CBOCode { get; set; }
        public string CBOName { get; set; }
        public DateTime? PlannedDate { get; set; }
        public decimal? ApprovedCost { get; set; }
        public string ApproveCostWithGSTR27 { get; set; }
        public string ParticipatedBidderCountR13 { get; set; }
        public string QualifiedBidderCountR16 { get; set; }
        public string ActualAwardDateR28 { get; set; }
        public string PlanBidPublishDateR5 { get; set; }
        public string ActualBidPublishDateR5 { get; set; }
        public string PlanAwardDateR28 { get; set; }
        public int? DelayInDays { get; set; }
        public decimal? CBOCost { get; set; }
        public string BOQSanction { get; set; }
        public string AdvertiseStage { get; set; }
        public string TechnicalBidStage { get; set; }
        public string FianincialBidStage { get; set; }
        public string WorkOrderStage { get; set; }
        public decimal? TenderCost { get; set; }
        public decimal? EstimatedCost { get; set; }
        public DateTime? ActualDate { get; set; }
        public DateTime? PlanDate { get; set; }
        public int? TypeOfWorkId { get; set; }
        public string TypeOfWorkName { get; set; }
        public string NameOfAgencyOrContractor { get; set; }
        public string NameOfBidderR22 { get; set; }
        public DateTime? DateOfWorkOrder { get; set; }
        public int? Timelimit { get; set; }
        public int? UpToTenLakhTenderDays { get; set; }
        public int? TenToSeventyLakhTenderDays { get; set; }
        public int? AboveSeventyLakhTenderDays { get; set; }
        public int? TendersReceived { get; set; }
        public int? QualifiedBidders { get; set; }
        public decimal? CostCompliancePercentage { get; set; }
        public DateTime? WorkCompletionPlannedDate { get; set; }
        public DateTime? WorkCompletionActualDate { get; set; }
        public string Components { get; set; }
        public int? R5R32TenderDays { get; set; }
        public decimal? TotalBreakUpAmount { get; set; }


    }
    public class AgeingBucketDefinition
    {
        public int Id { get; set; }
        public string Label { get; set; }
        public int LowerBoundInclusive { get; set; }
        public int? UpperBoundInclusive { get; set; }   // null = top / catch-all bucket
    }

    public class ProcurementDashboardChartsModel
    {
        public List<TenderPublishedChart> TenderPublishedChartData { get; set; }
        public List<TenderPublishedChart> TenderPublishedGoodsChartData { get; set; }
        public List<TenderPublishedChart> TenderPublishedWorksChartData { get; set; }
        public List<ProcurementCycleChart> ProcurementCycleChartData { get; set; }
        public List<ProcurementCycleTenderWiseChart> ProcurementCycleTenderWiseChartData { get; set; }
        public List<TenderResponseChart> TenderResponseChartData { get; set; }
        public List<TenderResponseTenderWiseChart> TenderResponseTenderWiseChartData { get; set; }
        public List<CostComplianceChart> CostComplianceChartData { get; set; }
        public List<CostComplianceTenderWiseChart> CostComplianceTenderWiseChartData { get; set; }
        public List<TimeComplianceChart> TimeComplianceChartData { get; set; }
        public List<TimeComplianceTenderWiseChart> TimeComplianceTenderWiseChartData { get; set; }
        public List<RetenderDetailsChart> RetenderDetailsChartData { get; set; }
        public List<ProcurementAgeingDetailsChart> ProcurementAgeingUpToTenLakhDetailsChartData { get; set; }
        public List<ProcurementAgeingDetailsChart> ProcurementAgeingTenToSeventyLakhDetailsChartData { get; set; }
        public List<ProcurementAgeingDetailsChart> ProcurementAgeingAboveSeventyLakhDetailsChartData { get; set; }
    }

    public class CBOAuditDashboardParamsModel
    {
        public int chk { get; set; }
        public string RIUList { get; set; }
        public string DIUList { get; set; }
        public string PIUList { get; set; }
        public string CBOUserIds { get; set; }
        public string CBOCodes { get; set; }
        public int? audittype { get; set; }

    }

    public class CBOAuditDataModel
    {
        public int? UniqueCbo { get; set; }
        public string CboCode { get; set; }
        public string CboName { get; set; }
        public string PIU { get; set; }
        public int? PIUId { get; set; }
        public string RIU { get; set; }
        public int? RIUId { get; set; }
        public string DIU { get; set; }
        public int? DIUId { get; set; }
        public int? IsProposalSanctionApproved { get; set; }
        public int? IsTanche2Approved { get; set; }
        public int? StatusId { get; set; }
        public int? CboFormId { get; set; }
        public int? LevelId { get; set; }
        public decimal? ApprovedCost { get; set; }
        public DateTime? Tranche1Date { get; set; }
        public DateTime? Tranche2Date { get; set; }
        public string AssignedToUser { get; set; }
        public DateTime? AuditFormApprovedDate { get; set; }

        public decimal? tranche2amount { get; set; }
    }

    public class CBOAuditDashboardChartsModel
    {
        public CBOCountDetailsModel CBOCountDetails { get; set; }
        public AuditPreparationChartData AuditPreparationChartData { get; set; }
        public AuditOneChartData AuditOneChartData { get; set; }
        public List<CBOAuditChartData> CBOAuditChartData { get; set; }

    }

    public class CBOAuditChartData
    {
        public int? OrgID { get; set; }
        public string OrgName { get; set; }
        public string OrgType { get; set; }
        public int? ApprovedCBO { get; set; }
        public int? Tranche2ReleaseCBO { get; set; }
        public int? AuditPreparationCompletedCBO { get; set; }
        public int? AuditOneCompletedCBO { get; set; }
        public int? AuditPreparationPendingCBO { get; set; }
        public int? AuditOnePendingCBO { get; set; }
        public int? AuditPreparationInitiatedCBO { get; set; }
        public int? AuditOneInitiatedCBO { get; set; }
        public List<ApprovedCBOExcelDataModel> ApprovedCBOExcelData { get; set; }
        public List<ApprovedCBOExcelDataModel> Tranche2ReleaseCBOExcelData { get; set; }
        public List<AuditPreparationCompletedCBOExcelDataModel> AuditPreparationCompletedCBOExcelData { get; set; }
        public List<AuditOneCompletedCBOExcelDataModel> AuditCompletedCBOExcelData { get; set; }
        public List<AuditPreparationPendingCBOExcelDataModel> AuditPreparationPendingCBOExcelData { get; set; }
        public List<AuditOnePendingCBOExcelDataModel> AuditPendingCBOExcelData { get; set; }
        public List<AuditPreparationPendingCBOExcelDataModel> AuditPreparationInitiatedCBOExcelData { get; set; }
        public List<AuditOnePendingCBOExcelDataModel> AuditOneInitiatedCBOExcelData { get; set; }
    }

    public class AuditPreparationChartData
    {
        public int? AuditPreparationCompletedCBO { get; set; }
        public int? AuditPreparationPendingCBO { get; set; }
        public int? AuditPreparationInitiatedCBO { get; set; }
        public List<AuditPreparationCompletedCBOExcelDataModel> AuditPreparationCompletedCBOExcelData { get; set; }
        public List<AuditPreparationPendingCBOExcelDataModel> AuditPreparationPendingCBOExcelData { get; set; }
        public List<AuditPreparationPendingCBOExcelDataModel> AuditPreparationInitiatedCBOExcelData { get; set; }
    }
    public class AuditOneChartData
    {
        public int? AuditOneCompletedCBO { get; set; }
        public int? AuditOnePendingCBO { get; set; }
        public int? AuditOneInitiatedCBO { get; set; }
        public List<AuditOneCompletedCBOExcelDataModel> AuditOneCompletedCBOExcelData { get; set; }
        public List<AuditOnePendingCBOExcelDataModel> AuditOnePendingCBOExcelData { get; set; }
        public List<AuditOnePendingCBOExcelDataModel> AuditOneInitiatedCBOExcelData { get; set; }
    }

    public class CBOCountDetailsModel
    {
        public int? ApprovedCBO { get; set; }
        public int? Tranche2ReleaseCBO { get; set; }
        public int? AuditPreparationCompletedCBO { get; set; }
        public int? AuditCompletedCBO { get; set; }
        public List<ApprovedCBOExcelDataModel> ApprovedCBOExcelData { get; set; }
        public List<ApprovedCBOExcelDataModel> Tranche2ReleaseCBOExcelData { get; set; }
        public List<AuditPreparationCompletedCBOExcelDataModel> AuditPreparationCompletedCBOExcelData { get; set; }
        public List<AuditOneCompletedCBOExcelDataModel> AuditCompletedCBOExcelData { get; set; }
    }

    public class CBOAuditExcelDataModel
    {
        public string CBOName { get; set; }
        public string CBONumber { get; set; }
        public string PIU { get; set; }
        public string RIU { get; set; }
        public string DIU { get; set; }
    }

    public class ApprovedCBOExcelDataModel
    {
        public string CBOName { get; set; }
        public string CBONumber { get; set; }
        public string PIU { get; set; }
        public string RIU { get; set; }
        public string DIU { get; set; }
        public decimal? ApprovedCost { get; set; }
        public DateTime? Tranche1Date { get; set; }
        public DateTime? Tranche2Date { get; set; }
    }

    public class AuditPreparationCompletedCBOExcelDataModel
    {
        public string CBOName { get; set; }
        public string CBONumber { get; set; }
        public string PIU { get; set; }
        public string RIU { get; set; }
        public string DIU { get; set; }
        public decimal? ApprovedCost { get; set; }
        public DateTime? Tranche2Date { get; set; }
        public DateTime? AuditPreparationApprovedDate { get; set; }
    }

    public class AuditOneCompletedCBOExcelDataModel
    {
        public string CBOName { get; set; }
        public string CBONumber { get; set; }
        public string PIU { get; set; }
        public string RIU { get; set; }
        public string DIU { get; set; }
        public decimal? ApprovedCost { get; set; }
        public DateTime? Tranche2Date { get; set; }
        public DateTime? AuditPreparationApprovedDate { get; set; }
        public DateTime? AuditOneApprovedDate { get; set; }
    }
    public class AuditPreparationPendingCBOExcelDataModel
    {
        public string CBOName { get; set; }
        public string CBONumber { get; set; }
        public string PIU { get; set; }
        public string RIU { get; set; }
        public string DIU { get; set; }
        public decimal? ApprovedCost { get; set; }
        public DateTime? Tranche2Date { get; set; }
        public string PendingAt { get; set; }
    }

    public class AuditOnePendingCBOExcelDataModel
    {
        public string CBOName { get; set; }
        public string CBONumber { get; set; }
        public string PIU { get; set; }
        public string RIU { get; set; }
        public string DIU { get; set; }
        public decimal? ApprovedCost { get; set; }
        public DateTime? Tranche2Date { get; set; }
        public DateTime? AuditPreparationApprovedDate { get; set; }
        public string PendingAt { get; set; }
    }

    public class TimeComplianceExcelModel
    {
        public string CBOName { get; set; }
        public string PIU { get; set; }
        public string RIU { get; set; }
        public string DIU { get; set; }
        public string TenderName { get; set; }
        public decimal? ProposedCost { get; set; }
        public decimal? ApprovedCost { get; set; }
        public decimal? TenderCost { get; set; }
        public DateTime? WorkCompletionPlannedDate { get; set; }
        public DateTime? WorkCompletionActualDate { get; set; }
    }

    public class TimeCompliancePlannedActualData
    {
        public List<TimeComplianceExcelModel> TimeCompliancePlannedExcelData { get; set; }
        public List<TimeComplianceExcelModel> TimeComplianceActualExcelData { get; set; }
    }

    public class CostComplianceExcelModel
    {
        public string CBOName { get; set; }
        public string PIU { get; set; }
        public string RIU { get; set; }
        public string DIU { get; set; }
        public string TenderName { get; set; }
        public decimal? ProposedCost { get; set; }
        public decimal? ApprovedCost { get; set; }
        public decimal? TenderCost { get; set; }
        public string ApproveCostWithGSTR27 { get; set; }
        public decimal? CostCompliancePercentage { get; set; }
        public string TypeOfWorkName { get; set; }
        public string ActualAwardDateR28 { get; set; }
        public string NameOfBidderR22 { get; set; }
        public string Components { get; set; }
    }

    public class TenderResponseWiseData
    {
        public List<TenderResponseExcelModel> TendersReceivedExcelData { get; set; }
        public List<TenderResponseExcelModel> QualifiedBiddersExcelData { get; set; }
    }
    public class ReTenderExcelModel
    {
        public string CBOCode { get; set; }
        public string CBOName { get; set; }
        public string PIU { get; set; }
        public string RIU { get; set; }
        public string DIU { get; set; }
        public string TenderName { get; set; }
        public decimal? ApprovedCost { get; set; }
        public decimal? ProposedCost { get; set; }
        public decimal? TenderCost { get; set; }
        public bool? IsRetender { get; set; }
        public int? ReTenderReason { get; set; }
        public string ReTenderReasonName { get; set; }
    }
    public class ProcurementAgeingExcelModel
    {
        public string CBOCode { get; set; }
        public string CBOName { get; set; }
        public string PIU { get; set; }
        public string RIU { get; set; }
        public string DIU { get; set; }
        public string TenderName { get; set; }
        public decimal? TenderCost { get; set; }
        public string ApproveCostWithGSTR27 { get; set; }
        public string PlanBidPublishDateR5 { get; set; }
        public string ActualBidPublishDateR5 { get; set; }
        public DateTime? WorkCompletionPlannedDate { get; set; } // R32
        public DateTime? WorkCompletionActualDate { get; set; }
        public decimal? TotalBreakUpAmount { get; set; }
        public int? R5R32TenderDays { get; set; }

    }
    public class TenderResponseExcelModel
    {
        public string CBOName { get; set; }
        public string PIU { get; set; }
        public string RIU { get; set; }
        public string DIU { get; set; }
        public string TenderName { get; set; }
        public DateTime? PlannedDate { get; set; }
        public decimal? ApprovedCost { get; set; }
        public decimal? TenderCost { get; set; }
        public string ApproveCostWithGSTR27 { get; set; }
        public string ParticipatedBidderCountR13 { get; set; }
        public string QualifiedBidderCountR16 { get; set; }
        public string ActualAwardDateR28 { get; set; }
    }

    public class ProcurementCycleTenderRangeWiseData
    {
        public List<ProcurementCycleExcelModel> UpToTenLakhTenderExcelData { get; set; }
        public List<ProcurementCycleExcelModel> TenToSeventyLakhTenderExcelData { get; set; }
        public List<ProcurementCycleExcelModel> AboveSeventyLakhTenderExcelData { get; set; }
    }

    public class ProcurementCycleExcelModel
    {
        public string CBOName { get; set; }
        public string PIU { get; set; }
        public string RIU { get; set; }
        public string DIU { get; set; }
        public string TenderName { get; set; }
        public DateTime? PlannedDate { get; set; }
        public decimal? ApprovedCost { get; set; }
        public decimal? TenderCost { get; set; }
        public string ApproveCostWithGSTR27 { get; set; }
        public string PlanBidPublishDateR5 { get; set; }
        public string ActualBidPublishDateR5 { get; set; }
        public string PlanAwardDateR28 { get; set; }
        public string ActualAwardDateR28 { get; set; }
        public int? DelayInDays { get; set; }
    }
    public class CostComplianceChart
    {
        public int? OrgID { get; set; }
        public string OrgName { get; set; }
        public string OrgType { get; set; }
        public decimal? CostCompliancePercentage { get; set; }
        public List<CostComplianceExcelModel> CostComplianceExcelData { get; set; }
    }

    public class CostComplianceTenderWiseChart
    {
        public int? OrgID { get; set; }
        public string OrgName { get; set; }
        public string OrgType { get; set; }
        public int? TenderId { get; set; }
        public string TenderName { get; set; }
        public decimal? CostCompliancePercentage { get; set; }
        public List<CostComplianceExcelModel> CostComplianceExcelData { get; set; }

    }
    public class TimeComplianceChart
    {
        public int? OrgID { get; set; }
        public string OrgName { get; set; }
        public string OrgType { get; set; }
        public int? WorkCompletionPlannedDateCount { get; set; }
        public int? WorkCompletionActualDateCount { get; set; }
        public TimeCompliancePlannedActualData TimeCompliancePlannedActualData { get; set; }
    }
    public class TimeComplianceTenderWiseChart
    {
        public int? OrgID { get; set; }
        public string OrgName { get; set; }
        public string OrgType { get; set; }
        public int? TenderId { get; set; }
        public string TenderName { get; set; }
        public DateTime? WorkCompletionPlannedDate { get; set; }
        public DateTime? WorkCompletionActualDate { get; set; }
        public TimeCompliancePlannedActualData TimeCompliancePlannedActualData { get; set; }
    }

    public class TenderResponseTenderWiseChart
    {
        public int? OrgID { get; set; }
        public string OrgName { get; set; }
        public string OrgType { get; set; }
        public int? TenderId { get; set; }
        public string TenderName { get; set; }
        public int? TendersReceived { get; set; }
        public int? TendersReceivedTenderCounts { get; set; }
        public int? QualifiedBidders { get; set; }
        public int? QualifiedBiddersTenderCounts { get; set; }
        public TenderResponseWiseData TenderResponseWiseData { get; set; }

    }

    public class TenderResponseChart
    {
        public int? OrgID { get; set; }
        public string OrgName { get; set; }
        public string OrgType { get; set; }
        public int? TendersReceived { get; set; }
        public int? TendersReceivedTenderCounts { get; set; }
        public int? QualifiedBidders { get; set; }
        public int? QualifiedBiddersTenderCounts { get; set; }
        public TenderResponseWiseData TenderResponseWiseData { get; set; }

    }

    public class ProcurementCycleTenderWiseChart
    {
        public int? OrgID { get; set; }
        public string OrgName { get; set; }
        public string OrgType { get; set; }
        public int? TenderId { get; set; }
        public string TenderName { get; set; }
        public int? UpToTenLakhTenderDays { get; set; }
        public int? UpToTenLakhTendersCount { get; set; }
        public int? TenToSeventyLakhTenderDays { get; set; }
        public int? TenToSeventyLakhTendersCount { get; set; }
        public int? AboveSeventyLakhTenderDays { get; set; }
        public int? AboveSeventyLakhTendersCount { get; set; }
        public ProcurementCycleTenderRangeWiseData ProcurementCycleTenderRangeWiseData { get; set; }
    }

    public class ProcurementCycleChart
    {
        public int? OrgID { get; set; }
        public string OrgName { get; set; }
        public string OrgType { get; set; }
        public int? UpToTenLakhTenderDays { get; set; }
        public int? UpToTenLakhTendersCount { get; set; }
        public int? TenToSeventyLakhTenderDays { get; set; }
        public int? TenToSeventyLakhTendersCount { get; set; }
        public int? AboveSeventyLakhTenderDays { get; set; }
        public int? AboveSeventyLakhTendersCount { get; set; }
        public ProcurementCycleTenderRangeWiseData ProcurementCycleTenderRangeWiseData { get; set; }
    }

    public class TenderPublishedChart
    {
        public int? OrgID { get; set; }
        public string OrgName { get; set; }
        public string OrgType { get; set; }
        public int? TypeOfWorkId { get; set; }
        public string TypeOfWorkName { get; set; }
        public int PlannedTenderCount { get; set; }
        public int ActualTenderCount { get; set; }
    }

    public class RetenderDetailsChart
    {
        public int? OrgID { get; set; }
        public string OrgName { get; set; }
        public string OrgType { get; set; }
        public string CBOCode { get; set; }
        public string CBOName { get; set; }
        public int? TenderId { get; set; }
        public bool? IsRetender { get; set; }
        public int? ReTenderReason { get; set; }
        public string ReTenderReasonName { get; set; }
        public List<ReTenderExcelModel> ReTenderExcelData { get; set; }
    }
    public class ProcurementAgeingDetailsChart
    {
        public int? AgeingBucketId { get; set; }
        public string AgeingBucketName { get; set; }
        public int? TotalTender { get; set; }
        public string CBOCode { get; set; }
        public string CBOName { get; set; }
        public int? TenderId { get; set; }
        public int? CompletedTender { get; set; }
        public int? IncompletedTender { get; set; }
        public int? TenderNotPublished { get; set; }
        public List<ProcurementAgeingExcelModel> ProcurementAgeingExcelData { get; set; }
    }

    public class eslipdata
    {
        public long? eslipid { get; set; }
        public string cbonumber { get; set; }
        public string cbouserid { get; set; }
        public string cboname { get; set; }
        public string districtname { get; set; }
        public DateTime? workstartdate { get; set; }
        public int? statusid { get; set; }
        public bool? isloancase { get; set; }
        public string loancase { get; set; }
        public decimal? sharegrants { get; set; }
        public decimal? sharebcloan { get; set; }
        public decimal? totalbreakupamount { get; set; }
    }
    public class eslipdatalist
    {
        public List<eslipdata> eslipdata { get; set; }
    }
    public class UserDetails
    {
        public int? check { get; set; }
        public string userid { get; set; }
        public string usertype { get; set; }
    }
    public class EslipReportModel
    {
        public int check { get; set; }
        public string riu { get; set; }
        public string diu { get; set; }
        public string piu { get; set; }
        public string userid { get; set; }
        public string worktype { get; set; }
        public int tenderrange { get; set; }
        public string projecttype { get; set; }
        public string year { get; set; }
    }

    public class DashboardURLModel
    {
        public string dashboardName { get; set; }
        public string dashboardURL { get; set; }
    }
    public class ProposalSanctionsResponse
    {
        public ProposalSanctionModel proposalsanctionmodels { get; set; }
    }
    public class CropwiseCBOListModel
    {
        public string cropname { get; set; }
        public string piu { get; set; }
        public string riu { get; set; }
        public int? diu { get; set; }
        public string projecttype { get; set; }
    }
    public class ComponentwiseCBOListModel
    {
        public string componentcategoryname { get; set; }
        public string piu { get; set; }
        public string riu { get; set; }
        public int? diu { get; set; }
        public string projecttype { get; set; }

        public int? status { get; set; }
    }
    public class TrancheDataModel
    {
        public string DIU { get; set; }
        public string RIU { get; set; }
        public string PIU { get; set; }
        public int? tendercount { get; set; }
    }
    public class TrancheReleaseAfter30DaysModel
    {
        public int? OrgID { get; set; }
        public string OrgName { get; set; }
        public string OrgType { get; set; }
        public int? tendercount { get; set; }
        public string cboname { get; set; }
        public decimal? Tranche1Amount { get; set; }
        public DateTime? Tranche1Date { get; set; }
        public int? daysdiff { get; set; }
        public List<TrancheReleaseExcelModel> TrancheReleaseExcelData { get; set; }
    }

    public class TrancheReleaseStatusChartData
    {
        public int? OrgID { get; set; }
        public string OrgName { get; set; }
        public string OrgType { get; set; }          // PIU / RIU / DIU
        public int? TotalCBOs { get; set; }          // 1035 / 606 / 257 ...

        // ---- LEFT chart : Tranche Release Overview (bar chart) ----
        public int? FirstTrancheCBOCount { get; set; }  // 1002
        public int? SecondTrancheCBOCount { get; set; }  // 324
        public int? ThirdTrancheCBOCount { get; set; }  // 88
        public int? FourthTrancheCBOCount { get; set; }  // 5

        public decimal? FirstTrancheAmount { get; set; }
        public decimal? SecondTrancheAmount { get; set; }
        public decimal? ThirdTrancheAmount { get; set; }
        public decimal? FourthTrancheAmount { get; set; }

        // ---- RIGHT chart : E-Slip Aging (T1 disbursed, no e-slip) ----
        // Pulled directly from t1eslippending* flags in the SP.
        public int? ESlipPending90To180Count { get; set; } // 139
        public int? ESlipPending181To365Count { get; set; } // 109
        public int? ESlipPending365AndAboveCount { get; set; } // 71

        public decimal? ESlipPending90To180Amount { get; set; } // 49.10 Cr
        public decimal? ESlipPending181To365Amount { get; set; } // 53.08 Cr
        public decimal? ESlipPending365AndAboveAmount { get; set; } // 25.70 Cr

        // ---- E-Slip generated / not-generated split (PIU pages) ----
        public int? T1ReleasedCBOCount { get; set; }
        public decimal? T1ReleasedAmount { get; set; }
        public int? ESlipGeneratedCBOCount { get; set; }
        public decimal? ESlipGeneratedAmount { get; set; }
        public int? ESlipNotGeneratedCBOCount { get; set; }
        public decimal? ESlipNotGeneratedAmount { get; set; }

        // ---- Drill-down excel for every clickable count ----
        public List<TrancheReleaseExcelModel> TrancheReleaseExcelData { get; set; }
        public List<ESlipAgingExcelModel> ESlipAgingExcelData { get; set; }
    }


    //public class TrancheReleaseExcelModel
    //{
    //    public string CboCode { get; set; }
    //    public string CboName { get; set; }
    //    public string PIU { get; set; }
    //    public string RIU { get; set; }
    //    public string DIU { get; set; }
    //    public decimal? T1MTotal { get; set; }
    //    public decimal? T2MTotal { get; set; }
    //    public decimal? T3MTotal { get; set; }
    //    public decimal? T4MTotal { get; set; }
    //    public decimal? TotalTranche { get; set; }
    //    // Helps the front-end filter the same list for each clicked bar
    //    public string HighestTrancheReached { get; set; }   // "T1" / "T2" / "T3" / "T4"
    //}

    public class ESlipAgingExcelModel
    {
        public string CboCode { get; set; }
        public string CboName { get; set; }
        public string PIU { get; set; }
        public string RIU { get; set; }
        public string DIU { get; set; }
        public decimal? T1MTotal { get; set; }
        public decimal? T2MTotal { get; set; }
        public string AgingBucket { get; set; }     // "90-180" / "181-365" / ">365"
        public decimal? PendingAmount { get; set; }
        public bool IsESlipGenerated { get; set; }
    }

    public class TrancheReleaseExcelModel
    {
        public string DIU { get; set; }
        public string PIU { get; set; }
        public string RIU { get; set; }

        public string CBOCode { get; set; }
        public string CBOName { get; set; }

        // ---- Tranche 1 ----
        public decimal? Tranche1Amount { get; set; }
        public DateTime? Tranche1Date { get; set; }
        public int? T1DaysDiff { get; set; }   // days since T1 release (today - T1Date)

        // ---- Tranche 2 ----
        public decimal? Tranche2Amount { get; set; }
        public DateTime? Tranche2Date { get; set; }
        public int? T2DaysDiff { get; set; }

        // ---- Tranche 3 ----
        public decimal? Tranche3Amount { get; set; }
        public DateTime? Tranche3Date { get; set; }
        public int? T3DaysDiff { get; set; }

        // ---- Tranche 4 ----
        public decimal? Tranche4Amount { get; set; }
        public DateTime? Tranche4Date { get; set; }
        public int? T4DaysDiff { get; set; }

        public decimal? TotalTranche { get; set; }

        // Helps front-end filter the same list for each clicked bar
        public string HighestTrancheReached { get; set; }   // "T1" / "T2" / "T3" / "T4"

        // Roll-up helpers (kept nullable - set them in grouped/summary rows only)
        public int? CBOCount { get; set; }
        public int? TenderCount { get; set; }
    }

    public class TrancheNotReleaseAfter60DaysModel
    {
        public int? nooftrache2notreleasecbo { get; set; }
        public int? OrgID { get; set; }
        public string OrgName { get; set; }
        public string OrgType { get; set; }
        public List<TrancheReleaseExcelModel> TrancheReleaseExcelData { get; set; }
        public int? tranchediff { get; set; }
    }

    public class SocialInclusionReportObjectModel
    {
        public int? check { get; set; }
        public string cbouserid { get; set; }
        public string userid { get; set; }
        public int? districtid { get; set; }
        public string riuid { get; set; }
        public string piuid { get; set; }
        public string projecttype { get; set; }
    }

    public class PendingActionModel
    {
        public int? UniqueForm { get; set; }
        public string AssignedUserId { get; set; }
        public int? CboFormId { get; set; }
        public string FormName { get; set; }
        public int? PendingCounts { get; set; }
        public string UserId { get; set; }
        public string Username { get; set; }
        public string OriginalEmail { get; set; }
        public string FinalEmail { get; set; }
    }

    public class EslipTenderVSRABillDetailsList
    {
        public int? UniqueCBO { get; set; }
        public int? UniqueTender { get; set; }
        public string CboCode { get; set; }
        public string PIU { get; set; }
        public string RIU { get; set; }
        public string DIU { get; set; }
        public string CboName { get; set; }
        public decimal? ProposalCost { get; set; }
        public decimal? ApprovedCost { get; set; }
        public string AwardDate { get; set; }
        public decimal? AwardCost { get; set; }
        public string TenderName { get; set; }
        public string PercentageWorkComplete { get; set; }
        public decimal? RABillAmount { get; set; }
        public decimal? EslipTotalAmount { get; set; }
        public DateTime? RABillDate { get; set; }
        public DateTime? WorkStartDate { get; set; }
        public decimal? EslipPerRABill { get; set; }
        public decimal? EslipPerAwardCost { get; set; }
        public decimal? FirstRABillAmount { get; set; }
        public DateTime? FirstRABillDate { get; set; }
        public decimal? SecondRABillAmount { get; set; }
        public DateTime? SecondRABillDate { get; set; }
        public decimal? ThirdRABillAmount { get; set; }
        public DateTime? ThirdRABillDate { get; set; }
        public decimal? FourthRABillAmount { get; set; }
        public DateTime? FourthRABillDate { get; set; }
        public decimal? FinalRABillAmount { get; set; }
        public DateTime? FinalRABillDate { get; set; }
        public string eslipnumber { get; set; }
        public string worktypename { get; set; }
        public DateTime? modifiedon { get; set; }
        public int? noofdays { get; set; }
    }

    public class EslipTenderVSRABillCBODetails
    {
        public int? UniqueCBO { get; set; }
        public int? UniqueTender { get; set; }
        public int? SrNo { get; set; }
        public string CboCode { get; set; }
        public string PIU { get; set; }
        public string RIU { get; set; }
        public string DIU { get; set; }
        public string CboName { get; set; }
        public decimal? ProposalCost { get; set; }
        public decimal? ApprovedCost { get; set; }
        public DateTime? SanctionOrderDate { get; set; }
        public List<CBOWiseTenderProgressReportANDEslipDetails> CBOWiseTenderProgressReportANDEslipDetails { get; set; }
    }

    public class CBOWiseTenderProgressReportANDEslipDetails
    {
        /// <summary>
        /// Tender Details
        /// </summary>
        public string PIU { get; set; }
        public string RIU { get; set; }
        public string DIU { get; set; }
        public string CboName { get; set; }
        public string TenderName { get; set; }
        public decimal? AwardCost { get; set; }
        public string AwardDate { get; set; }
        public string PercentageWorkComplete { get; set; }
        public decimal? RABillAmount { get; set; }
        public decimal? EslipTotalAmount { get; set; }
        public DateTime? RABillDate { get; set; }
        public DateTime? WorkStartDate { get; set; }
        public decimal? EslipPerRABill { get; set; }

        public decimal? EslipPerAwardCost { get; set; }
        public decimal? FirstRABillAmount { get; set; }
        public DateTime? FirstRABillDate { get; set; }
        public decimal? SecondRABillAmount { get; set; }
        public DateTime? SecondRABillDate { get; set; }
        public decimal? ThirdRABillAmount { get; set; }
        public DateTime? ThirdRABillDate { get; set; }
        public decimal? FourthRABillAmount { get; set; }
        public DateTime? FourthRABillDate { get; set; }
        public decimal? FinalRABillAmount { get; set; }
        public DateTime? FinalRABillDate { get; set; }
        public string eslipnumber { get; set; }
        public string worktypename { get; set; }
        public DateTime? modifiedon { get; set; }
        public decimal? ProposalCost { get; set; }
        public decimal? ApprovedCost { get; set; }
        public string CboCode { get; set; }
        public int? noofdays { get; set; }
    }

    public class EslipEmailActionModel
    {
        public string cboname { get; set; }
        public string tranchedaysdiff { get; set; }
        public string cboemail { get; set; }

        public string diu { get; set; }
        public string diuemail { get; set; }
    }

    public class cboDetailsModel
    {
        public string cboname { get; set; }

        public string district { get; set; }

        public string cbocode { get; set; }
    }

    public class cboLatLongModel
    {
        public string cbonumber { get; set; }
        public string villagelatitude { get; set; }
        public string villagelongitude { get; set; }
    }

    public class storageComponentCategoryModel
    {
        public int id { get; set; }

        public string componentcategoryname { get; set; }
    }

    public class cropProductionModel
    {
        public int id { get; set; }
        public string cropcategory { get; set; }
        public string crop { get; set; }
    }

    public class cboFinanceDetailsReportModel
    {
        public string userid { get; set; }
        public int diuid { get; set; }
        public int piuid { get; set; }
        public int riuid { get; set; }
        public int loancasetypeid { get; set; }
    }

    public class TrancheRecoveryModel
    {
        public int? Check { get; set; }
        public int? Id { get; set; }
        public string CBOUserId { get; set; }
        public int? TrancheId { get; set; }
        public bool? IsTrancheReturn { get; set; }
        public int? RecoveryAmount { get; set; }
        public DateTime? RecoveryDate { get; set; }
        public string CreatedBy { get; set; }
        public string ModifiedBy { get; set; }
    }

    public class LoanStatusModel
    {
        public int? Check { get; set; }
        public string CBOUserId { get; set; }
        public int? districtid { get; set; }
        public int? riuid { get; set; }
        public int? piuid { get; set; }
        public LoanStatusDetails LoanStatusDetail { get; set; }
    }

    public class LoanStatusDetails
    {
        public int? CaseId { get; set; }
        public int? LoanStatusId { get; set; }
        public string OldTriPartyGrantAgreementCancel { get; set; }
        public string NewAgreementSmartFormat { get; set; }
        public string BankCommunicationMLetter { get; set; }
        public string BankNoc { get; set; }
        public bool? IsLoanDisbursed { get; set; }
        public string MortgageSettlementCertificate { get; set; }
        public string CboBodsResolution { get; set; }
        public string Fd40Certificate { get; set; }
        public string RecommendationLetterDiuSmart { get; set; }
        public string InPrincipleSanctionLetter { get; set; }
        public string CboUserId { get; set; }
        public bool? IsActive { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
    }
    public class MrketSurPlusMajoCropData
    {
        public string piu { get; set; }
        public string riu { get; set; }
        public int? diu { get; set; }
        public string crop { get; set; }
        public string projecttype { get; set; }
    }

    public class LoanProcessTrackingData
    {
        public string piu { get; set; }
        public string riu { get; set; }
        public int? diu { get; set; }
        public int? id { get; set; }
        public string cbonumber { get; set; }
        public string cboname { get; set; }
        public string proposedcost { get; set; }
        public string approvedcost { get; set; }
        public string isloanapprove { get; set; }
        public string bankname { get; set; }
        public string branchname { get; set; }
        public string applicationdate { get; set; }
        public string emailid { get; set; }
        public string mobileno { get; set; }
        public string loanamount { get; set; }
        public string sanctionletter { get; set; }
        public string nonsanctionletter { get; set; }
        //public string submitteddpr { get; set; }
        //public string businesscalculater { get; set; }
        //public string estimatequatation { get; set; }
        //public string companynetworth { get; set; }
        //public string companycmr { get; set; }
        //public string directorbill { get; set; }
        //public string loandocument { get; set; }
        //public string populationcintrol { get; set; }
        //public string grampanchayatnoc { get; set; }
        //public string defaulternoc { get; set; }
        public string userid { get; set; }
        public string landlineno { get; set; }
        public string loansanctiondate { get; set; }
        public string sanctionamount { get; set; }
        public string nonsanctiondate { get; set; }
        public string reasonfordelay { get; set; }
        public string contactnumber { get; set; }
        public string loancase { get; set; }
        public string projecttype { get; set; }
        public string remark { get; set; }
        public int? cbostatusid { get; set; }
    }

    public class BidderReportModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? piu { get; set; }
        public int? riu { get; set; }
        public int? diu { get; set; }
        public int? state { get; set; }
    }

    public class BidderReportDetailsList
    {
        public int uniqueregistration { get; set; }
        public int UniqueNumber { get; set; }
        public int UniquemachinedetailsNumber { get; set; }
        public int Uniquemachinedetails { get; set; }
        public string diu { get; set; }
        public string riu { get; set; }
        public string compnaystate { get; set; }
        public string organizationtype { get; set; }
        public string companyname { get; set; }
        public string registrationno { get; set; }
        public string firmregistrationdate { get; set; }
        public string contractpersonname { get; set; }
        public string mobileno { get; set; }
        public string alternatemobileno { get; set; }
        public string emailid { get; set; }
        public string companyaddress { get; set; }
        public string compnaypincode { get; set; }
        public string businessnature { get; set; }

        public string ismachinemanufactureservice { get; set; }
        public string manufacturedistrict { get; set; }
        public string machineryname { get; set; }
        public string machinetype { get; set; }
        public string capacityname { get; set; }

    }

    public class BidderReportData
    {
        public int uniqueregistration { get; set; }
        public int UniqueNumber { get; set; }
        public int UniquemachinedetailsNumber { get; set; }
        public int Uniquemachinedetails { get; set; }
        public string diu { get; set; }
        public string riu { get; set; }
        public string compnaystate { get; set; }
        public string organizationtype { get; set; }
        public string companyname { get; set; }
        public string registrationno { get; set; }
        public string firmregistrationdate { get; set; }
        public string contractpersonname { get; set; }
        public string mobileno { get; set; }
        public string alternatemobileno { get; set; }
        public string emailid { get; set; }
        public string companyaddress { get; set; }
        public string compnaypincode { get; set; }
        public string businessnature { get; set; }

        public string ismachinemanufactureservice { get; set; }
        public string manufacturedistrict { get; set; }

        public List<BidderMachineDetails> BidderMachineDetails { get; set; }
    }

    public class BidderMachineDetails
    {
        public string machineryname { get; set; }
        public string machinetype { get; set; }
        public string capacityname { get; set; }

        public List<BidderMachineDetails> bidderMachineDetails { get; set; }
    }
    public class CBOPerformanceData
    {
        public int? DIUId { get; set; }
        public decimal? proposalsanctioncount { get; set; }
        public string proposalsanctiontarget { get; set; }
        public long tranche1 { get; set; }
        public long tranche2 { get; set; }
        public long tranche3 { get; set; }
        public long tranche4 { get; set; }
        public string intrastructurecommencement { get; set; }
        public string machineryinstalled { get; set; }
        public string comoditytransit { get; set; }
        public string incomeaccural { get; set; }
        public string CboName { get; set; }
        public string CboCode { get; set; }
        public string DIU { get; set; }
        public string PIU { get; set; }
        public string RIU { get; set; }
        public decimal? Tranche1Amount { get; set; }
        public decimal? Tranche2Amount { get; set; }
        public decimal? Tranche3Amount { get; set; }
        public decimal? Tranche4Amount { get; set; }
        public decimal? ProposalCost { get; set; }
        public decimal? ApprovedCost { get; set; }
        public decimal? revenue { get; set; }
        public decimal? buyerAgreementSigned { get; set; }
        public string TenderName { get; set; }
        public string InfraTenderCost { get; set; }
        public string MachineryTenderCost { get; set; }
        public string IntrastructureAwardCost { get; set; }
        public string MachineryAwardCost { get; set; }
        public string FileName { get; set; }
        public string OperationStarted { get; set; }
    }

    public class RefCursorWrapper
    {
        public string result { get; set; }
    }

    public class CboExitPolicyRequest
    {
        public int Chk { get; set; }
        public string CboUserId { get; set; }
        public string UserId { get; set; }
        public CboExitPolicyDetailsModel CboExitPolicyDetails { get; set; }
        public CboExitPolicyDocumentModel CboExitPolicyDocuments { get; set; }
        public AnnexureOneProcurementRecords AnnexureOneProcurementRecords { get; set; }
        public CboAnnexureTwoDeclaration CboAnnexureTwoDeclaration { get; set; }
        public CboAnnexureIIIDeclarationByPiu CboAnnexureIIIDeclarationByPiu { get; set; }
    }

    public class TrancheDIUReasonModel
    {
        public int Chk { get; set; }
        public string CboUserId { get; set; }
        public string UserId { get; set; }
        public int? DIUReasonId { get; set; }
        public string DIUOtherReason { get; set; }
        public int? TrancheId { get; set; }
    }


    public class CboExitPolicyDetailsModel
    {
        public int Id { get; set; }

        public string CboUserId { get; set; }
        public string JustificationComponents { get; set; }
        public string JustificationComponentId { get; set; }

        public string CivilWorkDetails { get; set; }
        public DateTime? CivilWorkHandoverDate { get; set; }
        public DateTime? CivilDefectLiabilityEndDate { get; set; }

        public string MachineryWorkDetails { get; set; }
        public DateTime? MachineryInstallationDate { get; set; }
        public DateTime? MachineryPerformanceSecurityEndDate { get; set; }

        public bool? WomenShareholderCompliance { get; set; }
        public int? WomenShareholderPercentage { get; set; }

        public bool? WomenBodCompliance { get; set; }
        public int? WomenBodPercentage { get; set; }

        public bool? SmShareholderCompliance { get; set; }
        public int? SmShareholderPercentage { get; set; }

        public bool? StShareholderCompliance { get; set; }
        public int? StShareholderPercentage { get; set; }
        public string StNonComplianceReasonId { get; set; }
        public string StNonComplianceOtherReason { get; set; }

        public bool? ScShareholderCompliance { get; set; }
        public int? ScShareholderPercentage { get; set; }
        public string ScNonComplianceReasonId { get; set; }
        public string ScNonComplianceOtherReason { get; set; }

        public string LabourHealthSafetyId { get; set; }
        public string CsaTechnologiesAdoptedId { get; set; }

        //public int? infrastructureShareholder { get; set; }
        //public int? machineryShareholder { get; set; }

        public int? capacityBuildingTrainings { get; set; }

        public int? malebods { get; set; }

        public int? femalebods { get; set; }

        public int? totalbods { get; set; }
        public int? maleShareholder { get; set; }
        public int? femaleShareholder { get; set; }
        public int? totalShareholder { get; set; }

        public bool IsActive { get; set; } = true;
        public bool IsDraft { get; set; } = true;

        public string CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }

        public string ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }

        //public List<CboInfrastructureDetails> CboInfrastructureDetails { get; set; }
        //public List<CboEquipmentDetails> CboEquipmentDetails { get; set; }
    }

    public class CboInfrastructureDetails
    {
        public long Id { get; set; }
        public string CboUserId { get; set; }

        public string NameOfInfrastructure { get; set; }
        public string Capacity { get; set; }
        public decimal? Unit { get; set; }
        public DateTime? DateOfHandover { get; set; }
        public DateTime? DateOfDefectLiabilityPeriod { get; set; }
        public DateTime? PerformanceSecurityPeriod { get; set; }
        public bool? IsInfrastructureDocAvailable { get; set; }
        public string InfrastructureDocument { get; set; }

        public bool? IsActive { get; set; }
        public bool? IsDraft { get; set; }

        public string CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
    }

    public class CboEquipmentDetails
    {
        public long Id { get; set; }
        public string CboUserId { get; set; }

        public string NameOfEquipment { get; set; }
        public string Capacity { get; set; }
        public decimal? Unit { get; set; }
        public DateTime? DateOfCommissioning { get; set; }
        public DateTime? PerformanceSecurityPeriod { get; set; }
        public DateTime? WarrantyPeriod { get; set; }
        public bool? IsEquipmentDocAvailable { get; set; }
        public string EquipmentDoc { get; set; }

        public bool? IsActive { get; set; }
        public bool? IsDraft { get; set; }

        public string CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
    }

    public class CboExitPolicyDocumentModel
    {
        public long Id { get; set; }

        public string CboUserId { get; set; }
        public string CivilMeasurementBook { get; set; }
        //public string CivilRecordPlan { get; set; }
        //public string CivilRaBillWithAllAnnexture { get; set; }
        //public string CivilStabilityCertificate { get; set; }
        //public string CivilCompletionCertificate { get; set; }
        //public string CivilWorkingDrawings { get; set; }
        //public string CivilMaintenanceBook { get; set; }
        public string MachineryTestingReport { get; set; }
        //public string MachineryOperationManual { get; set; }
        //public string MachineryLogBook { get; set; }
        public string CiiMouDocument { get; set; }
        public string CiiApprovalDocumentFromPcmu { get; set; }
        public string CaCertifiedShareholdersBodsList { get; set; }
        public string EshsImplementationReportOfContractor { get; set; }
        public string MsebSolarInstallationReport { get; set; }
        public string VendorCompletionReport { get; set; }
        public bool? LegalRocWebsiteDocuments { get; set; }
        public string LegalRegisterMaintenance { get; set; }
        public string LegalAnnualGeneralMeetingProceedings { get; set; }
        public string LegalAnnualComplianceRecords { get; set; }
        public string ProjectClosureReportWithUc { get; set; }
        public string FinalTrancheAuditReport { get; set; }
        //public string SignedVendorContracts { get; set; }
        //public string PerformanceGuaranteesWarranties { get; set; }
        //public string ContractAmendments { get; set; }
        //public string DeliveryCertificates { get; set; }
        //public string VendorPaymentRecords { get; set; }
        //public string DisputeResolutionRecords { get; set; }
        //public string AuditReportsAndComplianceResponses { get; set; }
        //public string DocumentsRelatedToContractManagement { get; set; }
        //public string BankStatements { get; set; }
        //public string TripartiteAgreement { get; set; }
        //public string BooksOfAccounts { get; set; }
        //public string Vouchers { get; set; }
        //public string BankReconciliationStatement { get; set; }
        //public string BillRegister { get; set; }
        //public string ChequeIssueRegister { get; set; }
        public string FixedAssetsRegister { get; set; }
        public string SecurityDepositRegister { get; set; }
        //public string AdvanceRegister { get; set; }
        //public string ConsumableStockRegister { get; set; }
        //public string AssetRegister { get; set; }
        //public string ProcuredGoods { get; set; }
        //public string InventoryUtilizationRecords { get; set; }
        public string AssetTransferRecord { get; set; }
        public string ProcurementPlanningRelatedDocuments { get; set; }
        public string GeoPhotoOne { get; set; }
        public string GeoPhotoTwo { get; set; }

        public string Video { get; set; }
        public string LearningInnovations { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsDraft { get; set; } = true;

        public string CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }

        public string ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }

        public bool? CivilMeasurementBookAvailable { get; set; }
        public string CivilMeasurementBookRemark { get; set; }
        //public bool? CivilRecordPlanAvailable { get; set; }
        //public string CivilRecordPlanRemark { get; set; }
        //public bool? CivilRABillWithAllAnnextureAvailable { get; set; }
        //public string CivilRABillWithAllAnnextureRemark { get; set; }
        //public bool? CivilStabilityCertificateAvailable { get; set; }
        //public string CivilStabilityCertificateRemark { get; set; }
        //public bool? CivilCompletionCertificateAvailable { get; set; }
        //public string CivilCompletionCertificateRemark { get; set; }
        //public bool? CivilWorkingDrawingsAvailable { get; set; }
        //public string CivilWorkingDrawingsRemark { get; set; }
        //public bool? CivilMaintenanceBookAvailable { get; set; }
        //public string CivilMaintenanceBookRemark { get; set; }

        public bool? MachineryTestingReportAvailable { get; set; }
        public string MachineryTestingReportRemark { get; set; }
        //public bool? MachineryOperationManualAvailable { get; set; }
        //public string MachineryOperationManualRemark { get; set; }
        //public bool? MachineryLogBookAvailable { get; set; }
        //public string MachineryLogBookRemark { get; set; }
    }

    public class ProcurementPlanningDocumentStatus
    {
        public string CboUserId { get; set; }
        public bool? ApprovedProcurementPlanAvailable { get; set; }
        public bool? ApprovedProcurementPlanUpdated { get; set; }
        public bool? ProcurementActivityAvailable { get; set; }
        public bool? ProcurementActivityUpdated { get; set; }
        public bool? ProcurementMethodAvailable { get; set; }
        public bool? ProcurementMethodUpdated { get; set; }
        public bool? IsDraft { get; set; } = true;
    }

    public class CboBiddingSelectionDocuments
    {
        public string CboUserId { get; set; }
        public bool? RequestForQuotationStatus { get; set; }
        public bool? RequestForQuotationRemarks { get; set; }
        public bool? AdvertisementPublicationStatus { get; set; }
        public bool? AdvertisementPublicationRemarks { get; set; }
        public bool? PreBidMeetingMomStatus { get; set; }
        public bool? PreBidMeetingMomRemarks { get; set; }
        public bool? BidProposalSubmissionStatus { get; set; }
        public bool? BidProposalSubmissionRemarks { get; set; }
        public bool? AllBidsReceivedStatus { get; set; }
        public bool? AllBidsReceivedRemarks { get; set; }
        public bool? BidOpeningMinutesStatus { get; set; }
        public bool? BidOpeningMinutesRemarks { get; set; }
        public bool? BidEvaluationReportStatus { get; set; }
        public bool? BidEvaluationReportRemarks { get; set; }
        public bool? ClarificationIssuedStatus { get; set; }
        public bool? ClarificationIssuedRemarks { get; set; }
        public bool? OtherBiddingDocumentsStatus { get; set; }
        public bool? OtherBiddingDocumentsRemarks { get; set; }
        public bool? IsDraft { get; set; } = true;
    }

    public class CboContractManagementRecords
    {
        public string CboUserId { get; set; }
        public string SignedContractsStatus { get; set; }
        public string SignedContractsRemarks { get; set; }
        public string PerformanceGuaranteeStatus { get; set; }
        public string PerformanceGuaranteeRemarks { get; set; }
        public string ContractAmendmentStatus { get; set; }
        public string ContractAmendmentRemarks { get; set; }
        public string CompletionCertificateStatus { get; set; }
        public string CompletionCertificateRemarks { get; set; }
        public string VendorPaymentStatus { get; set; }
        public string VendorPaymentRemarks { get; set; }
        public string DisputeRecordStatus { get; set; }
        public string DisputeRecordRemarks { get; set; }
        public string OtherContractDocumentsStatus { get; set; }
        public string OtherContractDocumentsRemarks { get; set; }
        public bool? IsDraft { get; set; } = true;
    }

    public class CboFinancialFundDocuments
    {
        public string CboUserId { get; set; }
        public string StatementOfExpenditureStatus { get; set; }
        public string StatementOfExpenditureRemarks { get; set; }
        public string UnutilizedFundStatus { get; set; }
        public string UnutilizedFundRemarks { get; set; }
        public string SupportingVoucherStatus { get; set; }
        public string SupportingVoucherRemarks { get; set; }
        public string BankReconciliationStatus { get; set; }
        public string BankReconciliationRemarks { get; set; }
        public string EPayslipStatus { get; set; }
        public string EPayslipRemarks { get; set; }
        public bool? IsDraft { get; set; } = true;
    }

    public class CboAssetInventoryManagement
    {
        public string CboUserId { get; set; }
        public string AssetRegisterStatus { get; set; }
        public string AssetRegisterRemarks { get; set; }
        public string InventoryUtilizationStatus { get; set; }
        public string InventoryUtilizationRemarks { get; set; }
        public string AssetTransferStatus { get; set; }
        public string AssetTransferRemarks { get; set; }
        public string OtherAssetInventoryStatus { get; set; }
        public string OtherAssetInventoryRemarks { get; set; }
        public bool? IsDraft { get; set; } = true;
    }

    public class CboComplianceOversight
    {
        public string CboUserId { get; set; }
        public string ProcurementReviewStatus { get; set; }
        public string ProcurementReviewRemarks { get; set; }
        public string AuditReportStatus { get; set; }
        public string AuditReportRemarks { get; set; }
        public string ProcurementFlaggedStatus { get; set; }
        public string ProcurementFlaggedRemarks { get; set; }
        public string OtherComplianceDocStatus { get; set; }
        public string OtherComplianceDocRemarks { get; set; }
        public bool? IsProcurementReviewDocAvailable { get; set; }
        public bool? IsAuditReportDocAvailable { get; set; }
        public bool? IsProcurementFlaggedDocAvailable { get; set; }
        public bool? IsOtherComplianceDocAvailable { get; set; }

        public bool? IsDraft { get; set; } = true;
    }

    public class CboPerformanceSecurity
    {
        public string CboUserId { get; set; }
        public string NameOfActivity { get; set; }
        public string NameOfVendor { get; set; }
        public decimal? AmountOfPerformanceSecurity { get; set; }
        public string FormOfPerformanceSecurity { get; set; }
        public DateTime? ReleaseDateOfPerformanceSecurity { get; set; }
        public string Remark { get; set; }
        public bool? IsDraft { get; set; } = true;
    }

    public class AnnexureOneProcurementRecords
    {
        public ProcurementPlanningDocumentStatus ProcurementPlanningDocumentStatus { get; set; }
        public CboBiddingSelectionDocuments CboBiddingSelectionDocuments { get; set; }
        public CboContractManagementRecords CboContractManagementRecords { get; set; }
        public CboFinancialFundDocuments CboFinancialFundDocuments { get; set; }
        public CboAssetInventoryManagement CboAssetInventoryManagement { get; set; }
        public CboComplianceOversight CboComplianceOversight { get; set; }
        public List<CboPerformanceSecurity> CboPerformanceSecurityList { get; set; }
        public bool? IsDraft { get; set; } = true;
    }

    public class CboAnnexureTwoDeclaration
    {
        public int Id { get; set; }

        public string CboUserId { get; set; } = string.Empty;

        public string DirectorName { get; set; } = string.Empty;
        public string CboName { get; set; } = string.Empty;

        public DateTime? IncorporationDate { get; set; }

        public string OfficeAddress { get; set; } = string.Empty;
        public string CinNumber { get; set; } = string.Empty;

        public bool IsDeclarationChecked { get; set; }

        public string CboDirectorName { get; set; } = string.Empty;
        public string CboDirectorDesignation { get; set; } = string.Empty;
        public string CboDirectorSignature { get; set; } = string.Empty;

        public string PanOrDinNumber { get; set; } = string.Empty;

        public string SelfConfirmationVideoPath { get; set; } = string.Empty;
        public string DirectorNameVideo { get; set; } = string.Empty;
        public string CboNameVideo { get; set; } = string.Empty;

        public string WitnessOneName { get; set; } = string.Empty;
        public string WitnessOneSignature { get; set; } = string.Empty;
        public string WitnessOnePhoto { get; set; } = string.Empty;

        public string WitnessTwoName { get; set; } = string.Empty;
        public string WitnessTwoSignature { get; set; } = string.Empty;
        public string WitnessTwoPhoto { get; set; } = string.Empty;

        public string WitnessThreeName { get; set; } = string.Empty;
        public string WitnessThreeSignature { get; set; } = string.Empty;
        public string WitnessThreePhoto { get; set; } = string.Empty;

        public string WitnessFourName { get; set; } = string.Empty;
        public string WitnessFourSignature { get; set; } = string.Empty;
        public string WitnessFourPhoto { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
        public bool IsDraft { get; set; } = true;

        public string CreatedBy { get; set; } = string.Empty;
        public DateTime? CreatedOn { get; set; }

        public string ModifiedBy { get; set; } = string.Empty;
        public DateTime? ModifiedOn { get; set; }
    }

    public class CboAnnexureIIIDeclarationByPiu
    {
        public int Id { get; set; }

        public string CboUserId { get; set; } = string.Empty;

        public string CboName { get; set; } = string.Empty;
        public string CboCode { get; set; } = string.Empty;

        public int? SpacNumber { get; set; }
        public DateTime? SpacDate { get; set; }

        public DateTime? DeclarationDate { get; set; }

        public string ComponentsCompleted { get; set; } = string.Empty;
        public string RecommendedForClosure { get; set; } = string.Empty;

        public string Place { get; set; } = string.Empty;

        public string DiuName { get; set; } = string.Empty;
        public string DiuSignature { get; set; } = string.Empty;
        public string DiuIcard { get; set; } = string.Empty;

        public string RiuName { get; set; } = string.Empty;
        public string RiuSignature { get; set; } = string.Empty;
        public string RiuIcard { get; set; } = string.Empty;

        public string PiuName { get; set; } = string.Empty;
        public string PiuSignature { get; set; } = string.Empty;
        public string PiuIcard { get; set; } = string.Empty;

        public bool? IsDiuConfirmation { get; set; }
        public bool? IsRiuConfirmation { get; set; }
        public bool? IsPiuConfirmation { get; set; }

        public bool IsActive { get; set; } = true;
        public bool IsDraft { get; set; } = true;

        public string CreatedBy { get; set; } = string.Empty;
        public DateTime? CreatedOn { get; set; }

        public string ModifiedBy { get; set; } = string.Empty;
        public DateTime? ModifiedOn { get; set; }
        public string CboExitPolicyPDF { get; set; }
    }


    public class CboExitPolicyDetailDTO
    {
        public CboExitPolicyDetailsModel CboExitPolicyDetails { get; set; }
        public CboExitPolicyDocumentModel CboExitPolicyDocuments { get; set; }
        public AnnexureOneProcurementRecords AnnexureOneProcurementRecords { get; set; }
        public CboAnnexureTwoDeclaration CboAnnexureTwoDeclaration { get; set; }
        public CboAnnexureIIIDeclarationByPiu CboAnnexureIIIDeclarationByPiu { get; set; }
    }

    public class CBOExitPolicyReport
    {
        public string userid { get; set; }
        public string districtid { get; set; }
        public string riuid { get; set; }
        public string piuid { get; set; }
        public string projecttype { get; set; }

        public int? chk { get; set; }
    }

    public class CBODetails
    {
        public int srno { get; set; }
        public string UniqueCBO { get; set; }
        public int UniqueTender { get; set; }
        public string cboname { get; set; }
        public string diu { get; set; }
        public string riu { get; set; }
        public string piu { get; set; }
        public string cbocode { get; set; }
        public string address { get; set; }
        public string nameofdirector { get; set; }
        public string cbodirectormobileno { get; set; }
        public string Proposedsubproject { get; set; }
        public string spacnumber { get; set; }
        public string spacdate { get; set; }
        public string approvedcomponent { get; set; }
        public string crops { get; set; }
        public string proposalcost { get; set; }
        public string approvalcost { get; set; }
        public string proposalsectiongrant { get; set; }
        public string tranche1loanamount { get; set; }
        public string dateofloansaction { get; set; }
        public string revisedspac { get; set; }
        public string revisedspacamount { get; set; }
        public string tranche1amount { get; set; }
        public string tranche1date { get; set; }
        public string tranche2amount { get; set; }
        public string tranche2date { get; set; }
        public string tranche3amount { get; set; }
        public string tranche3date { get; set; }
        public string tranche4amount { get; set; }
        public string tranche4date { get; set; }
        public string totaltranche { get; set; }
        public string totaleslipamount { get; set; }
        public string pcmugrant { get; set; }
        public string bcloan { get; set; }
        public string cboextraamount { get; set; }
        public string awardcost { get; set; }
        public string nameofcontractor { get; set; }
        public string workorderdate { get; set; }
        public string percentageworkcomplete { get; set; }
        public string mbrecord_status { get; set; }
        public string total_ra_bill_amount { get; set; }
        public string audit1status { get; set; }
        public string audit2status { get; set; }
        public string tendername { get; set; }
        public string approvedsubprojectname { get; set; }
        public string approvedcost { get; set; }
        public string totalsharegrants { get; set; }
        public string totalsharebcloan { get; set; }
        public string totalcbocontributionextraamount { get; set; }
        public string totalbreakupamount { get; set; }
        public string remarks { get; set; }
        public List<CboTenderAndProgressReportDetails> tenderdetails { get; set; }
    }

    public class CboTenderAndProgressReportDetails
    {
        public string tendername { get; set; }
        public string approvedsubprojectname { get; set; }
        public string approvedcost { get; set; }
        public string totalsharegrants { get; set; }
        public string totalsharebcloan { get; set; }
        public string totalcbocontributionextraamount { get; set; }
        public string totalbreakupamount { get; set; }
        public string remarks { get; set; }
    }

    public class CBOExitPolicyReportModel
    {
        public string userid { get; set; }
        public int? diuid { get; set; }
        public int pcheck { get; set; }
        public string cbouserid { get; set; }
        public int? cboformid { get; set; }
        public string piu { get; set; }
        public int? riu { get; set; }
        public string columntype { get; set; }
        public string projecttype { get; set; }
        public string DIUReason { get; set; }
    }

    public class CBOMNEFormTrackingModel
    {
        public string formname { get; set; }
        public string diu { get; set; }
        public string piu { get; set; }
        public string riu { get; set; }
        public string columntype { get; set; }
        public string projecttype { get; set; }

        public string cbouserid { get; set; }
    }

    public class ApprovedCBOReportModel
    {
        public int? chk { get; set; }
        public string piu { get; set; }
        public string riu { get; set; }
        public int? diu { get; set; }
        public int? eslipamount { get; set; }

    }
    public class PIUWiseTrancheReportModel
    {
        public int? chk { get; set; }
        public string piu { get; set; }
        public string riu { get; set; }
        public int? diu { get; set; }
        public string projecttype { get; set; }
        public int? formid { get; set; }
        public string eligibletranche { get; set; }
    }

    public class BuyerWiseCBOReportModel
    {
        public int? chk { get; set; }
        public string piu { get; set; }
        public string riu { get; set; }
        public int? diu { get; set; }
        public string crop { get; set; }
        public string projecttype { get; set; }
        public string userid { get; set; }
        public string buyername { get; set; }
        public string type { get; set; }
    }

    public class CBOSuccessStryModel
    {
        public string cbouserid { get; set; }
        public string userid { get; set; }

        public bool isenable { get; set; }

        public CBOSuccessStoryDetailsModel successStoryDetails { get; set; }

        public List<TurnOverDetailsModel> turnoverDetails { get; set; }

    }

    public class CBOSuccessStoryDetailsModel
    {
        public string infrastructureoutsidephoto { get; set; }
        public string infrastructureinsidephoto { get; set; }
        public List<int> warehouse { get; set; }
        public string storagecapacity { get; set; }
        public string machinename { get; set; }
        public string machinecapacity { get; set; }
        public string buyername { get; set; }
        public List<string> targetcrop { get; set; }
        public string finishedproductname { get; set; }
        public string packingsize { get; set; }
        public int? specility { get; set; }
        public int? certification { get; set; }
        public string minorderquantity { get; set; }
        public string paymentterms { get; set; }
        public string farmerbenifite { get; set; }
        public string farmerincome { get; set; }
        public string productivity { get; set; }
        public string employment { get; set; }
        public string envoirnmentalimpact { get; set; }
        public string videolink { get; set; }
    }

    public class TurnOverDetailsModel
    {
        public string fy { get; set; }
        public string commoditysold { get; set; }
        public string revenuegenerated { get; set; }   
    }

    #region World Bank Tracking Dashboard Models

    public class WorldBankTrackingDashboardParamsModel
    {
        public int chk { get; set; }
        public string RIUList { get; set; }
        public string DIUList { get; set; }
        public string PIUList { get; set; }
        public string CBOUserIds { get; set; }
        public string projecttype { get; set; }
    }

    public class WorldBankTrackingDashboardDataModel
    {
        public string? CboCode { get; set; }
        public string? CboUserId { get; set; }
        public string? CboName { get; set; }
        public string? Piu { get; set; }
        public int? PiuId { get; set; }
        public string? Riu { get; set; }
        public int? RiuId { get; set; }
        public string? Diu { get; set; }
        public int? DiuId { get; set; }
        public decimal ProposalSanction { get; set; }
        public decimal T1MTotal { get; set; }
        public decimal T2MTotal { get; set; }
        public decimal T3MTotal { get; set; }
        public decimal T4MTotal { get; set; }
        public DateTime? T1Date { get; set; }
        public DateTime? T2Date { get; set; }
        public DateTime? T3Date { get; set; }
        public DateTime? T4Date { get; set; }
        public int? T2DIUReasonId { get; set; }
        public int? T3DIUReasonId { get; set; }
        public int? T4DIUReasonId { get; set; }
        public string? T2DIUOtherReason { get; set; }
        public string? T3DIUOtherReason { get; set; }
        public string? T4DIUOtherReason { get; set; }
        public decimal TotalTranche { get; set; }
        public int IsTranche2Eligible { get; set; }
        public int IsTranche3Eligible { get; set; }
        public int IsTranche4Eligible { get; set; }
        public decimal T1EslipPending90To180 { get; set; }
        public decimal T1EslipPending181To365 { get; set; }
        public decimal T1EslipPending365AndAbove { get; set; }
        public decimal T2EslipPending90To180 { get; set; }
        public decimal T2EslipPending181To365 { get; set; }
        public decimal T2EslipPending365AndAbove { get; set; }
        public decimal ApprovalCost { get; set; }
        public decimal SmartGrant { get; set; }
        public decimal BothShareGrants { get; set; }
        public decimal BothShareBcLoan { get; set; }
        public decimal ExtraContribution { get; set; }
        public decimal TotalBreakupAmount { get; set; }
        public int? Sequence { get; set; }
        public int? IsExitPolicyApproved { get; set; }
        public int IsAuditPrepNotCompleted { get; set; }
        public int IsAuditNotCompleted { get; set; }
        public int IsAp1ForwardedToAuditor { get; set; }
        public int IsA1AuditorComplete { get; set; }
        public int IsA1AuditPending { get; set; }
        public int IsA1ComplianceComplete { get; set; }
        public int IsA1CompliancePending { get; set; }
        public int IsA1AuditFinalComplete { get; set; }
        public int IsA1AuditFinalPending { get; set; }
        public int IsAp2ForwardedToAuditor { get; set; }
        public int IsAudit2PrepNotCompleted { get; set; }
        public int IsA2AuditorComplete { get; set; }
        public int IsA2AuditPending { get; set; }
        public int IsA2ComplianceComplete { get; set; }
        public int IsA2CompliancePending { get; set; }
        public int IsA2AuditFinalComplete { get; set; }
        public int IsA2AuditFinalPending { get; set; }
        public string? PendingAtLevel { get; set; }   // "DIU" / "RIU" / "PIU" / null
        public int? AuditPendingDays { get; set; }
        public string? Audit2PendingAtLevel { get; set; }
        public int? Audit2PendingDays { get; set; }
    }
    public class WorldBankTrackingDashboardChartsModel
    {
        public List<TrancheDisbursementChartData> TrancheDisbursementChartData { get; set; }
        public List<TrancheEligibilityChartData> TrancheEligibilityChartData { get; set; }
        public List<ESlipPendingChartData> ESlipPendingChartData { get; set; }
        public List<FinancialProgressChartData> FinancialProgressChartData { get; set; }
        public List<TrancheReleaseStatusChartData> TrancheReleaseStatusChartData { get; set; }
        public List<ProceduralFrictionChartData> ProceduralFrictionChartData { get; set; }
        public List<Tranche2ESlipBlockadeChartData> Tranche2ESlipBlockadeChartData { get; set; }
        public List<FundUtilisationChartData> FundUtilisationChartData { get; set; }
        public List<Audit1PipelineChartData> Audit1PipelineChartData { get; set; }
        public List<Audit2PipelineChartData> Audit2PipelineChartData { get; set; }
    }

    public class TrancheDisbursementChartData
    {
        public int? OrgID { get; set; }
        public string OrgName { get; set; }
        public string OrgType { get; set; }
        public decimal? Tranche1Total { get; set; }
        public decimal? Tranche2Total { get; set; }
        public decimal? Tranche3Total { get; set; }
        public decimal? Tranche4Total { get; set; }
        public decimal? TotalTrancheAmount { get; set; }
        public int? CBOCount { get; set; }
        public List<TrancheDisbursementExcelModel> TrancheDisbursementExcelData { get; set; }
    }

    public class TrancheDisbursementExcelModel
    {
        public string CboCode { get; set; }
        public string CboName { get; set; }
        public string PIU { get; set; }
        public string RIU { get; set; }
        public string DIU { get; set; }
        public decimal? T1MTotal { get; set; }
        public decimal? T2MTotal { get; set; }
        public decimal? T3MTotal { get; set; }
        public decimal? T4MTotal { get; set; }
        public decimal? TotalTranche { get; set; }
    }

    public class TrancheEligibilityChartData
    {
        public int? OrgID { get; set; }
        public string OrgName { get; set; }
        public string OrgType { get; set; }
        public int? SanctionedCBOCount { get; set; }
        public decimal? TotalProposalSanction { get; set; }
        public int? Tranche1CBOCount { get; set; }
        public int? Tranche2CBOCount { get; set; }
        public int? Tranche3CBOCount { get; set; }
        public int? Tranche4CBOCount { get; set; }
        public decimal? Tranche1Amount { get; set; }
        public decimal? Tranche2Amount { get; set; }
        public decimal? Tranche3Amount { get; set; }
        public decimal? Tranche4Amount { get; set; }
        public DateTime? Tranche1Date { get; set; }
        public DateTime? Tranche2Date { get; set; }
        public DateTime? Tranche3Date { get; set; }
        public DateTime? Tranche4Date { get; set; }
        public int? Tranche2EligibleCBOCount { get; set; }
        public int? Tranche3EligibleCBOCount { get; set; }
        public int? Tranche4EligibleCBOCount { get; set; }
        public int? Tranche2ExitedCBOCount { get; set; }
        public int? Tranche3ExitedCBOCount { get; set; }
        public int? Tranche4ExitedCBOCount { get; set; }
        public decimal? Tranche2EligibleAmount { get; set; }
        public decimal? Tranche3EligibleAmount { get; set; }
        public decimal? Tranche4EligibleAmount { get; set; }
        public int? Tranche2CountWithAmount { get; set; }
        public int? Tranche3CountWithAmount { get; set; }
        public int? Tranche4CountWithAmount { get; set; }
        public int? IsExitPolicyApproved { get; set; }
        public int? IsAuditPrepNotCompleted { get; set; }
        public int? IsAuditNotCompleted { get; set; }
        public List<TrancheEligibilityExcelModel> TrancheEligibilityExcelData { get; set; }
    }

    public class TrancheEligibilityExcelModel
    {
        public string? CboUserId { get; set; }
        public string CboCode { get; set; }
        public string CboName { get; set; }
        public string PIU { get; set; }
        public string RIU { get; set; }
        public string DIU { get; set; }
        public decimal? Tranche1Amount { get; set; }
        public decimal? Tranche2Amount { get; set; }
        public decimal? Tranche3Amount { get; set; }
        public decimal? Tranche4Amount { get; set; }
        public int? T2DIUReasonId { get; set; }
        public int? T3DIUReasonId { get; set; }
        public int? T4DIUReasonId { get; set; }
        public string? T2DIUOtherReason { get; set; }
        public string? T3DIUOtherReason { get; set; }
        public string? T4DIUOtherReason { get; set; }
        public DateTime? Tranche1Date { get; set; }
        public DateTime? Tranche2Date { get; set; }
        public DateTime? Tranche3Date { get; set; }
        public DateTime? Tranche4Date { get; set; }
        public int? IsTranche2Eligible { get; set; }
        public int? IsTranche3Eligible { get; set; }
        public int? IsTranche4Eligible { get; set; }
        public int? Tranche2ExitedCBOCount { get; set; }
        public int? Tranche3ExitedCBOCount { get; set; }
        public int? Tranche4ExitedCBOCount { get; set; }
        public int? IsExitPolicyApproved { get; set; }
        public int? IsAuditPrepNotCompleted { get; set; }
        public int? IsAuditNotCompleted { get; set; }
        public string? PendingAtLevel { get; set; }
        public int? AuditPendingDays { get; set; }
        public string? Audit2PendingAtLevel { get; set; }
        public int? Audit2PendingDays { get; set; }
        public decimal? TotalBreakupAmount { get; set; }
        public decimal? BothShareGrantsTotal { get; set; }
        public decimal? TotalTranche { get; set; }

    }

    public class ESlipPendingChartData
    {
        public int? OrgID { get; set; }
        public string OrgName { get; set; }
        public string OrgType { get; set; }
        public decimal? T1Pending90To180 { get; set; }
        public decimal? T1Pending181To365 { get; set; }
        public decimal? T1Pending365AndAbove { get; set; }
        public decimal? T2Pending90To180 { get; set; }
        public decimal? T2Pending181To365 { get; set; }
        public decimal? T2Pending365AndAbove { get; set; }
        public List<ESlipPendingExcelModel> ESlipPendingExcelData { get; set; }
    }

    public class ESlipPendingExcelModel
    {
        public string CboCode { get; set; }
        public string CboName { get; set; }
        public string PIU { get; set; }
        public string RIU { get; set; }
        public string DIU { get; set; }
        public decimal? T1EslipPending90To180 { get; set; }
        public decimal? T1EslipPending181To365 { get; set; }
        public decimal? T1EslipPending365AndAbove { get; set; }
        public decimal? T2EslipPending90To180 { get; set; }
        public decimal? T2EslipPending181To365 { get; set; }
        public decimal? T2EslipPending365AndAbove { get; set; }
    }

    public class FinancialProgressChartData
    {
        public int? OrgID { get; set; }
        public string OrgName { get; set; }
        public string OrgType { get; set; }
        public decimal? ApprovalCostTotal { get; set; }
        public decimal? SmartGrantTotal { get; set; }
        public decimal? BothShareGrantsTotal { get; set; }
        public decimal? BothShareBCLoanTotal { get; set; }
        public decimal? ExtraContributionTotal { get; set; }
        public decimal? TotalBreakupAmountTotal { get; set; }
        public int? CBOCount { get; set; }
        public List<FinancialProgressExcelModel> FinancialProgressExcelData { get; set; }
    }

    public class FinancialProgressExcelModel
    {
        public string CboCode { get; set; }
        public string CboName { get; set; }
        public string PIU { get; set; }
        public string RIU { get; set; }
        public string DIU { get; set; }
        public decimal? ApprovalCost { get; set; }
        public decimal? SmartGrant { get; set; }
        public decimal? BothShareGrants { get; set; }
        public decimal? BothShareBCLoan { get; set; }
        public decimal? ExtraContribution { get; set; }
        public decimal? TotalBreakupAmount { get; set; }
    }
    #endregion

// Two donuts: by DIU (district) and by PIU (agency).
public class ProceduralFrictionChartData
    {
        public int? TotalCBOCount { get; set; }                  // 71
        public decimal? TotalPendingAmount { get; set; }         // 25.70 Cr

        public List<ProceduralFrictionGroup> RIUWise { get; set; } // Left donut
        public List<ProceduralFrictionGroup> AgencyWise { get; set; } // Right donut

        public List<ProceduralFrictionExcelModel> ProceduralFrictionExcelData { get; set; }
    }

    public class ProceduralFrictionGroup
    {
        public int? OrgID { get; set; }
        public string OrgName { get; set; }        // "Pune" / "MSRLM"
        public string OrgType { get; set; }        // "DIU" or "PIU"
        public int? CBOCount { get; set; }       // 13 / 27 / ...
        public decimal? PendingAmount { get; set; }
    }

    public class ProceduralFrictionExcelModel
    {
        public string CboCode { get; set; }
        public string CboName { get; set; }
        public string PIU { get; set; }
        public string RIU { get; set; }
        public string DIU { get; set; }
        public decimal? T1MTotal { get; set; }
        public decimal? PendingDays { get; set; }     // computed from t1date
        public decimal? PendingAmount { get; set; }
    }



    public class Tranche2ESlipBlockadeChartData
    {
        public string AgingBucket { get; set; }       // "90-180" / "181-365" / ">365"
        public int? TotalCBOCount { get; set; }
        public decimal? TotalPendingAmount { get; set; }

        // Two donuts share these collections - same rows, different grouping.
        public List<Tranche2ESlipBlockadeGroup> AgencyWise { get; set; }   // PIU donut
        public List<Tranche2ESlipBlockadeGroup> RIUWise { get; set; }   // RIU donut
        public List<Tranche2ESlipBlockadeExcelModel> Tranche2ESlipBlockadeExcelData { get; set; }
        public List<Audit1PipelineChartData> Audit1PipelineChartData { get; set; }
    }

    public class Tranche2ESlipBlockadeGroup
    {
        public int? OrgID { get; set; }
        public string OrgName { get; set; }       // "Agri" / "MAVIM" / "Pune" / "Latur" ...
        public string OrgType { get; set; }       // "PIU" or "RIU"
        public int? CBOCount { get; set; }
        public decimal? PendingAmount { get; set; }
    }

    public class Tranche2ESlipBlockadeExcelModel
    {
        public string CBOCode { get; set; }
        public string CBOName { get; set; }
        public string PIU { get; set; }
        public string RIU { get; set; }
        public string DIU { get; set; }
        public decimal? Tranche2Amount { get; set; }
        public DateTime? Tranche2Date { get; set; }
        public int? DaysPending { get; set; }
        public string AgingBucket { get; set; }
    }

    public class FundUtilisationChartData
    {
        public int? OrgID { get; set; }
        public string OrgName { get; set; }
        public string OrgType { get; set; }              // PIU / RIU / DIU

        public decimal? TotalTrancheDisbursed { get; set; } // right-most number
        public decimal? ExpensesThroughESlip { get; set; } // teal segment
        public decimal? RemainingAmount { get; set; } // dark-blue segment

        public decimal? UtilisationPercent { get; set; } // for the "low utilisation" alert
        public int? CBOCount { get; set; }

        public List<FundUtilisationExcelModel> FundUtilisationExcelData { get; set; }
    }

    public class FundUtilisationExcelModel
    {
        public string CBOCode { get; set; }
        public string CBOName { get; set; }
        public string PIU { get; set; }
        public string RIU { get; set; }
        public string DIU { get; set; }

        public decimal? T1MTotal { get; set; }
        public decimal? T2MTotal { get; set; }
        public decimal? T3MTotal { get; set; }
        public decimal? T4MTotal { get; set; }

        public decimal? TotalTranche { get; set; }   // Tranche amount
        public decimal? TotalBreakupAmount { get; set; }   // e-slip amount
        public decimal? BothShareGrants { get; set; }
        public decimal? RemainingAmount { get; set; }
        public decimal? UtilisationPercent { get; set; }
    }

    public class Audit1PipelineChartData
    {
        public int? OrgID { get; set; }
        public string OrgName { get; set; }
        public string OrgType { get; set; }                // PIU / RIU / DIU

        // ---- 5 funnel stages ----
        public int? EligibleCBOCount { get; set; }  // 324
        public int? ForwardedToAuditorCount { get; set; }  // 283
        public int? AuditCompletedCount { get; set; }  // 229
        public int? ComplianceCompletedCount { get; set; }  // 164
        public int? AuditorReportSubmittedCount { get; set; }  // 157

        // ---- pending badges between stages ----
        public int? ForwardedToAuditorPending { get; set; }  // 41
        public int? AuditPending { get; set; }  // 54
        public int? CompliancePending { get; set; }  // 65   <-- largest drop-off
        public int? AuditorReportPending { get; set; }  // 7

        public List<Audit1PipelineExcelModel> Audit1PipelineExcelData { get; set; }
    }

    public class Audit1PipelineExcelModel
    {
        public string CBOCode { get; set; }
        public string CBOName { get; set; }
        public string PIU { get; set; }
        public string RIU { get; set; }
        public string DIU { get; set; }

        // Stage-level flags - 1 if the CBO is at/past that stage, else 0
        public int? IsAp1ForwardedToAuditor { get; set; }
        public int? IsAuditPrepNotCompleted { get; set; }
        public int? IsA1AuditorComplete { get; set; }
        public int? IsA1AuditPending { get; set; }
        public int? IsA1ComplianceComplete { get; set; }
        public int? IsA1CompliancePending { get; set; }
        public int? IsA1AuditFinalComplete { get; set; }
        public int? IsA1AuditFinalPending { get; set; }

        public string CurrentStage { get; set; }   // for quick filtering in the UI
    }
    public class Audit2PipelineChartData
    {
        public int? OrgID { get; set; }
        public string OrgName { get; set; }
        public string OrgType { get; set; }

        // ---- 5 funnel stages ----
        public int? EligibleCBOCount { get; set; }   // 95
        public int? ForwardedToAuditorCount { get; set; }   // 21
        public int? AuditCompletedCount { get; set; }   // 9
        public int? ComplianceCompletedCount { get; set; }   // 5
        public int? AuditorReportSubmittedCount { get; set; }   // 2

        // ---- 4 pending badges ----
        public int? ForwardedToAuditorPending { get; set; }   // 71
        public int? AuditPending { get; set; }   // 12
        public int? CompliancePending { get; set; }   // 1
        public int? AuditorReportPending { get; set; }   // 1

        public List<Audit2PipelineExcelModel> Audit2PipelineExcelData { get; set; }
    }

    public class Audit2PipelineExcelModel
    {
        public string CBOCode { get; set; }
        public string CBOName { get; set; }
        public string PIU { get; set; }
        public string RIU { get; set; }
        public string DIU { get; set; }

        public int? IsAp2ForwardedToAuditor { get; set; }
        public int? IsAudit2PrepNotCompleted { get; set; }
        public int? IsA2AuditorComplete { get; set; }
        public int? IsA2AuditPending { get; set; }
        public int? IsA2ComplianceComplete { get; set; }
        public int? IsA2CompliancePending { get; set; }
        public int? IsA2AuditFinalComplete { get; set; }
        public int? IsA2AuditFinalPending { get; set; }
        public string? Audit2PendingAtLevel { get; set; }
        public int? Audit2PendingDays { get; set; }
        public string CurrentStage { get; set; }
    }

    public class Audit2DocumentDetails
    {
        public string userid { get; set; }
        public string cbouserid { get; set; }
        public string ucfilename { get; set; }
        public string pcrfilename { get; set; }
    }


}

/// <summary>
/// Extension methods for WorldBankTrackingDashboardDataModel to support dynamic grouping
/// </summary>
public static class WorldBankTrackingDashboardExtensions
{
    public static int? GetOrgIDByFilter(this WorldBankTrackingDashboardDataModel model, WorldBankTrackingDashboardParamsModel filterObj)
    {
        if (!string.IsNullOrEmpty(filterObj.DIUList))
            return model.DiuId;
        else if (!string.IsNullOrEmpty(filterObj.RIUList))
            return model.RiuId;
        else if (!string.IsNullOrEmpty(filterObj.PIUList))
            return model.PiuId;
        else
            return model.PiuId;
    }

    public static string GetOrgNameByFilter(this WorldBankTrackingDashboardDataModel model, WorldBankTrackingDashboardParamsModel filterObj)
    {
        if (!string.IsNullOrEmpty(filterObj.DIUList))
            return model.Diu;
        else if (!string.IsNullOrEmpty(filterObj.RIUList))
            return model.Riu;
        else if (!string.IsNullOrEmpty(filterObj.PIUList))
            return model.Piu;
        else
            return model.Piu;
    }

    public static string GetOrgTypeByFilter(this WorldBankTrackingDashboardDataModel model, WorldBankTrackingDashboardParamsModel filterObj)
    {
        if (!string.IsNullOrEmpty(filterObj.DIUList))
            return "DIU";
        else if (!string.IsNullOrEmpty(filterObj.RIUList))
            return "RIU";
        else if (!string.IsNullOrEmpty(filterObj.PIUList))
            return "PIU";
        else
            return "PIU";
    }
}