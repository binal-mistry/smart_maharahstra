using System;
using System.Collections.Generic;

namespace CBOModule.Areas.CBO.Models
{
    public class ReportWizardModels
    {
        public class ReportWizardDataModel
        {
            public string CboCode { get; set; }
            public string CboName { get; set; }
            public string PIU { get; set; }
            public string RIU { get; set; }
            public string DIU { get; set; }
            public CboDetailsDto CboDetails { get; set; }
            public CboBasicDetailsDto CboBasicDetails { get; set; }
            public CboRegistrationDetailsDto CboRegistrationDetails { get; set; }
            public List<FppGeneralInfoDto> FppGeneralInfo { get; set; }
            public List<FppAboutRegOfOrgDto> FppAboutRegOfOrg { get; set; }
            public List<FppDetailsOfShareholdersDto> FppDetailsOfShareholders { get; set; }
            public List<FppDetailsOfLicensesDto> FppDetailsOfLicenses { get; set; }
            public List<FppDetailsOfAggregationPlanDto> FppDetailsOfAggregationPlan { get; set; }
            public List<FppDetailsOfExistingInfrastructureDto> FppDetailsOfExistingInfrastructure { get; set; }
            public List<FppDetailsOfProposedObjectivesDto> FppDetailsOfProposedObjectives { get; set; }
            public List<FppDetailsOfProposedSubProjectDto> FppDetailsOfProposedSubProject { get; set; }
            public List<FppDetailsOfBuyersSelectedDto> FppDetailsOfBuyersSelected { get; set; }
            public List<BudgetDetails> BudgetDetails { get; set; }
            public List<MeansOfFinance> MeansOfFinance { get; set; }
            public List<ProposalSanctionSubProjectDetails> ProposalSanctionSubProjectDetails { get; set; }
            public ProposalSanctionDetails ProposalSanctionDetails { get; set; }
            public List<ProgressReportDetails> ProgressReportDetails { get; set; }
            public List<ProcurementDetails> ProcurementDetails { get; set; }
            public ESlipDetails ESlipDetails { get; set; }
            public Tranche1Details Tranche1Details { get; set; }
            public Tranche2Details Tranche2Details { get; set; }
            public Tranche3Details Tranche3Details { get; set; }
            public Tranche4Details Tranche4Details { get; set; }
            public ProductGalleryDetails ProductGalleryDetails { get; set; }
        }

        public class CboDetailsDto
        {
            public string CboCode { get; set; }
            public string CboName { get; set; }

            public int? PiuId { get; set; }
            public string Piu { get; set; }

            public int? RiuId { get; set; }
            public string Riu { get; set; }

            public int? DiuId { get; set; }
            public string Diu { get; set; }

            public int? Sequence { get; set; }

            public int? TalukaId { get; set; }
            public string TalukaName { get; set; }

            public int? VillageId { get; set; }
            public string VillageName { get; set; }

            public string VillageLatitude { get; set; }
            public string VillageLongitude { get; set; }

            public decimal? ProposalCost { get; set; }
            public decimal? ApprovalCost { get; set; }

            public decimal? Tranche1Amount { get; set; }
            public decimal? Tranche2Amount { get; set; }
            public decimal? Tranche3Amount { get; set; }
            public decimal? Tranche4Amount { get; set; }

            public DateTime? Tranche1Date { get; set; }
            public DateTime? Tranche2Date { get; set; }
            public DateTime? Tranche3Date { get; set; }
            public DateTime? Tranche4Date { get; set; }

            public decimal? TotalTranche { get; set; }

            public int? CaseId { get; set; }
            public string CaseOfLoan { get; set; }

            public int? Male { get; set; }
            public int? Female { get; set; }

            public string UserId { get; set; }
        }

        public class CboBasicDetailsDto
        {
            public string CboCode { get; set; }

            public string CommunicationAddress { get; set; }
            public string ComPinCode { get; set; }

            public string CboType { get; set; }
            public string TypeName { get; set; }

            public string PromotedByName { get; set; }
            public string CommunityName { get; set; }

            public DateTime? RegistrationDate { get; set; }
            public string RegistrationNo { get; set; }

            public string ResponsibleDirector { get; set; }
            public string ResponsibleDirectorMobile { get; set; }
            public string ResponsibleDirectorEmail { get; set; }

            public int? NoOfShareholders { get; set; }
            public decimal? PaidCapital { get; set; }
        }

        public class CboRegistrationDetailsDto
        {
            public string RegistrationId { get; set; }
            public string CboCode { get; set; }
            public string CboName { get; set; }

            public string Piu { get; set; }
            public string Riu { get; set; }
            public string Diu { get; set; }

            public string TalukaName { get; set; }
            public string VillageName { get; set; }

            public string FarmerDetail { get; set; }
            public string CboMobile { get; set; }
            public string ResponsibleManager { get; set; }
            public string Email { get; set; }
        }

        public class FppGeneralInfoDto
        {
            public string CboNumber { get; set; }
            public string CommunityBasedOrganizationName { get; set; }
            public string Address { get; set; }

            public string Name { get; set; }
            public string Designation { get; set; }

            public string MobileNumber { get; set; }
            public string Email { get; set; }
        }

        public class FppAboutRegOfOrgDto
        {
            public int? Id { get; set; }
            public string CboNumber { get; set; }

            public int? OrganizationTypeId { get; set; }
            public string OrganizationTypeName { get; set; }

            public bool? IsRegistered { get; set; }
            public string ActDescription { get; set; }

            public int? RegistrationYear { get; set; }
            public string RegistrationNumber { get; set; }

            public string PanNumber { get; set; }
            public string AadhaarNumber { get; set; }

            public decimal? CapitalOfOrganization { get; set; }
            public decimal? PaidUpCapitalOrganization { get; set; }
        }

        public class FppDetailsOfShareholdersDto
        {
            public string CboNumber { get; set; }
            public int? TotalNoShareholders { get; set; }

            public bool? Male { get; set; }
            public string GenderText { get; set; }

            public string ScheduledCastes { get; set; }
            public string ScheduledTribes { get; set; }
            public string MarginalFarmers { get; set; }
            public string SmallFarmers { get; set; }
            public string MediumFarmer { get; set; }
            public string BigFarmers { get; set; }
            public string Tenants { get; set; }
            public string Landless { get; set; }

            public int? TotalMale { get; set; }
            public int? TotalFemale { get; set; }
        }

        public class FppDetailsOfLicensesDto
        {
            public string CboNumber { get; set; }

            public string LicenseName { get; set; }
            public string IssuingAgencyDepartment { get; set; }
            public string LicenseNo { get; set; }

            public DateTime? DateOfIssuing { get; set; }
            public string Validity { get; set; }

            public string AttachmentDetails { get; set; }
        }

        public class FppDetailsOfAggregationPlanDto
        {
            public int? Id { get; set; }
            public string CboNumber { get; set; }

            public string Commodity { get; set; }

            public decimal? Quantity1 { get; set; }
            public decimal? Percentage1 { get; set; }

            public decimal? Quantity2 { get; set; }
            public decimal? Percentage2 { get; set; }

            public decimal? Quantity3 { get; set; }
            public decimal? Percentage3 { get; set; }

            public decimal? Quantity4 { get; set; }
            public decimal? Percentage4 { get; set; }

            public decimal? Quantity5 { get; set; }
            public decimal? Percentage5 { get; set; }

            public bool IsActive { get; set; }
        }

        public class FppDetailsOfExistingInfrastructureDto
        {
            public int? Id { get; set; }
            public string CboNumber { get; set; }

            public string Village { get; set; }
            public string GramPanchayat { get; set; }
            public string Block { get; set; }
            public string District { get; set; }
            public string State { get; set; }

            public string VillageLatitude { get; set; }
            public string VillageLongitude { get; set; }

            public decimal? TotalRequiredLand { get; set; }
            public bool? IsLandOwnedByOrganization { get; set; }
            public string SurveyNo { get; set; }

            public string LandLatitude { get; set; }
            public string LandLongitude { get; set; }

            public bool? IsLeaseLand { get; set; }
            public string LeaseLandSurveyNo { get; set; }
            public string TenureOfAgreement { get; set; }
            public DateTime? DateOfAgreement { get; set; }

            public string LeaseLandLatitude { get; set; }
            public string LeaseLandLongitude { get; set; }

            public int? SocialCategoryId { get; set; }
            public string SocialCategoryName { get; set; }

            public bool? IsEncroachment { get; set; }
            public string ProposedLandUse { get; set; }

            public bool? IsElectricitySupply { get; set; }
            public string ElectricityConnectionHolderName { get; set; }
            public int? PowerConnectionTypeId { get; set; }
            public string PowerConnectionType { get; set; }
            public string Capacity { get; set; }

            public bool? IsWaterRequired { get; set; }
            public string WaterDetailsOfFacilities { get; set; }
            public string WaterAvailableMonth { get; set; }

            public bool? IsRoadConnectivity { get; set; }

            public bool? IsMobileUpdate { get; set; }
        }

        public class FppDetailsOfProposedObjectivesDto
        {
            public int? Id { get; set; }
            public string CboNumber { get; set; }
            public string ProposedObjectiveName { get; set; }
            public bool? IsActive { get; set; }
        }

        public class FppDetailsOfProposedSubProjectDto
        {
            public string CboNumber { get; set; }
            public string ProposedSubjectName { get; set; }
            public int? ProposedSubjectTypeId { get; set; }
            public string ProposedSubjectTypeName { get; set; }
            public string DecidedPriceOfCommodity { get; set; }
            public bool? IsActive { get; set; }
            public int? FincancialYearId { get; set; }
            public string FinancialYear { get; set; }
        }

        public class FppDetailsOfBuyersSelectedDto
        {
            public int? Id { get; set; }
            public string CboNumber { get; set; }
            public string BuyerName { get; set; }
            public string RegistrationNo { get; set; }
            public string ContactNumber { get; set; }
            public string Address { get; set; }
            public string AuthorizedPersonName { get; set; }
            public string Designation { get; set; }
            public string AuthorizedPersonContactNumber { get; set; }
            public string AuthorizedPersonEmail { get; set; }
            public int? BuyerOrganizationId { get; set; }
            public string BuyerOrganizationTypeName { get; set; }
            public decimal? BuyerAnnualProduce { get; set; }
        }

        public class BudgetDetails
        {
            public int? Id { get; set; }
            public string CboNumber { get; set; }
            public string BudgetProposedComponent { get; set; }
            public string BudgetUnit { get; set; }
            public decimal? BudgetUnitRate { get; set; }
            public int? BudgetTotalUnit { get; set; }
            public decimal? BudgetTotalAmount { get; set; }
        }

        public class MeansOfFinance
        {
            public int? Id { get; set; }
            public string CboNumber { get; set; }
            public string MofComponent { get; set; }
            public int? MofComponentId { get; set; }
            public decimal? MofAmount { get; set; }
            public decimal? MofContribution { get; set; }
        }

        public class ProposalSanctionSubProjectDetails
        {
            public int? Id { get; set; }
            public string CboNumber { get; set; }
            public int? SubBusinessActivityId { get; set; }
            public string Capacity { get; set; }
            public decimal? Rate { get; set; }
            public decimal? TotalUnit { get; set; }
            public decimal? TotalAmount { get; set; }
            public decimal? Unit { get; set; }
            public string AttachmentDetails { get; set; }
            public int? Approval { get; set; }
            public decimal? ApprovalCost { get; set; }
            public string ApprovalName { get; set; }
            public int? WorkType { get; set; }
            public string WorkTypeName { get; set; }
            public int? BusinessActivityId { get; set; }
            public string Equipment { get; set; }
            public string Scheme { get; set; }
            public string CapacityName { get; set; }
            public int? CapacityId { get; set; }
            public string ComponentCategoryName { get; set; }
            public int? ComponentCategoryId { get; set; }
        }

        public class ProposalSanctionDetails
        {
            public int? Id { get; set; }
            public string SpacNumber { get; set; }
            public DateTime? SpacDate { get; set; }
            public string OrderNumber { get; set; }
            public DateTime? OrderDate { get; set; }
            public string DetailsComponentWiseDetails { get; set; }
            public string CboNumber { get; set; }
            public string SpacApprovalFile { get; set; }
            public string RevisedSpac { get; set; }
            public string Remark { get; set; }
            public string RevisedSpacApprovalFile { get; set; }
            public string CiiApproved { get; set; }
            public string CiiApprovedTotal { get; set; }
            public string PcmuGrant { get; set; }
            public string CboContribution { get; set; }
            public int? SanctionDatDetails { get; set; }
            public string CiiApprovalFile { get; set; }
            public decimal? SpacApprovalAmount { get; set; }
            public string RevisedSpacAmount { get; set; }
        }
        

        public class ProcurementDetails
        {
            public string CboCode { get; set; }
            public string TypeOfWorkName { get; set; }
            public int? TypeOfWorkId { get; set; }
            public string Components { get; set; }
            public decimal? ProposedCost { get; set; }
            public decimal? ApprovedCost { get; set; }
            public int? TenderId { get; set; }
            public string TenderName { get; set; }
            public decimal? TenderCost { get; set; }
            public DateTime? PlannedDate { get; set; }
            public DateTime? PreBidMeetingPublishedDateR9 { get; set; }
            public DateTime? TechnicalEvaluationReportR18 { get; set; }
            public string CostQuotedByBidderR21 { get; set; }
            public string NameOfBidderR22 { get; set; }
            public DateTime? ApprovalToFinancialEvaluationDateR25 { get; set; }
            public string AmountOfContractWithGSTR27 { get; set; }
            public DateTime? WorkOrderIssuedDateR28 { get; set; }
            public DateTime? WorkOrderCompletionDateR31 { get; set; }
            public DateTime? WorkCompletionDateR32 { get; set; }
        }

        public class ESlipDetails
        {
            public string CboNumber { get; set; }
            public string TenderName { get; set; }
            public string EslipNumber { get; set; }
            public DateTime? ModifiedOn { get; set; }  
            public DateTime? WorkStartDate { get; set; }
            public int? StatusId { get; set; }
            public string LoanCase { get; set; }  
            public decimal? ShareGrants { get; set; }
            public decimal? ShareBcLoan { get; set; }
            public decimal BothShareGrants { get; set; }
            public decimal BothShareBcLoan { get; set; }
            public decimal TotalBreakupAmount { get; set; }
            public decimal ExtraContribution { get; set; }
            public DateTime? BankRealisationDate { get; set; }
        }

        public class ProgressReportDetails
        {
            public int? Id { get; set; }
            public int? TenderId { get; set; }
            public string TenderName { get; set; }
            public string WorkTypeName { get; set; }
            public DateTime ProgressDate { get; set; }
            public string StatusName { get; set; }
            public decimal TotalRabillAmount { get; set; }
            public string MbRecord { get; set; }
            public string FileName { get; set; }
            public string PercentageWorkComplete { get; set; }
            public string WorkDescription { get; set; }
        }

        public class ProductGalleryDetails
        {
            public string CboCode { get; set; }
            public string CropName { get; set; }
            public string ProductType { get; set; }
            public string ProductName { get; set; }
            public string SpecialCharacteristics { get; set; }
            public decimal RetailPrice { get; set; }
            public string UnitName { get; set; }
            public int? AvailableQty { get; set; }
            public string ContactPerson { get; set; }
            public string MobileNo { get; set; }
            public DateTime? ExpiryDate { get; set; }
            public string Size { get; set; }
            public string CertificateName { get; set; }
            public decimal? Latitude { get; set; }
            public decimal? Longitude { get; set; }
            public string ProductDescription { get; set; }
            public string HealthRelatedBenefit { get; set; }
            public string ReasonToPurchaseProduct { get; set; }
            public string DescriptionAndTestingNote { get; set; }
        }

        public class Tranche1Details
        {
            public string CboCode { get; set; }
            public string CaseName { get; set; }
            public string OpeningOfDedicatedBankAccount { get; set; }
            public string BankName { get; set; }
            public string BankBranchAddress { get; set; }
            public string BankAccountNumber { get; set; }
            public string IFSCCode { get; set; }
            public string SpecialAccountOpenedForSmart { get; set; }
            public string MarginMoneyDeposited { get; set; }
            public string SubProjectIncludesCivilTechnicalApproval { get; set; }
            public string HiringOfTallyLiteratePerson { get; set; }
            public string PurchaseOfTallyAccountingByCBO { get; set; }
            public string AmountDisbursedPartA { get; set; }
            public DateTime? PartADate { get; set; }
            public string AmountDisbursedPartB { get; set; }
            public DateTime? PartBDate { get; set; }
            public decimal? RecoveryAmount { get; set; }
            public string TotalAmountDisbursed { get; set; }
            public string CIIAmount { get; set; }
            public DateTime? CiiDate { get; set; }
            public string LandingBankName { get; set; }
            public string BranchName { get; set; }
            public DateTime? GrantAgreementDate { get; set; }
            public DateTime? FirstInstallmentGrantDemandDate { get; set; }
        }

        public class Tranche2Details
        {
            public string CboCode { get; set; }
            public string CaseName { get; set; }
            public string TotalAmountRisedForFirstTrancheIsExpended { get; set; }
            public string SubsidyUCUtilizedAmount { get; set; }
            public string SubsidyUCBalanceAmount { get; set; }
            public string DepositionOfEquivalentBeneficiaryContributionByCBO { get; set; }
            public string InspectionByTheConcernedDIUAccountant { get; set; }
            public string FieldVisitByTheTechnicalTeamOfTheProject { get; set; }
            public string AmountDisbursedPartA { get; set; }
            public DateTime? PartADate { get; set; }
            public string AmountDisbursedPartB { get; set; }
            public DateTime? PartBDate { get; set; }
            public decimal? RecoveryAmount { get; set; }
            public string TotalAmountDisbursed { get; set; }
            public string CIIAmount { get; set; }
            public DateTime? CiiDate { get; set; }
            public DateTime? SecondInstallmentGrantDemandDate { get; set; }
        }

        public class Tranche3Details
        {
            public string CboCode { get; set; }
            public string CaseName { get; set; }
            public string AuditByTheCAAppointedByTheProject { get; set; }
            public DateTime? AuditDate { get; set; }
            public string TotalAmountRisedForFirstTrancheIsExpended { get; set; }
            public string SubsidyUCUtilizedAmount { get; set; }
            public string SubsidyUCBalanceAmount { get; set; }
            public string DepositionOfEquivalentBeneficiaryContributionByCBO { get; set; }
            public string InspectionByTheConcernedDIUAccountant { get; set; }
            public string FieldVisitByTheTechnicalTeamOfTheProject { get; set; }
            public string AmountDisbursedPartA { get; set; }
            public DateTime? PartADate { get; set; }
            public string AmountDisbursedPartB { get; set; }
            public DateTime? PartBDate { get; set; }
            public decimal? RecoveryAmount { get; set; }
            public string TotalAmountDisbursed { get; set; }
            public DateTime? ThirdInstallmentGrantDemandDate { get; set; }
        }

        public class Tranche4Details
        {
            public string CboCode { get; set; }
            public string AuditByTheCAAppointedByTheProject { get; set; }
            public string FieldVisitByTheTechnicalTeamOfTheProject { get; set; }
            public DateTime? AuditDate { get; set; }
            public string SubsidyUCUtilizedAmount { get; set; }
            public string SubsidyUCBalanceAmount { get; set; }
            public DateTime? ProjectCompletedDate { get; set; }
            public string AmountDisbursedPartA { get; set; }
            public DateTime? PartADate { get; set; }
            public string AmountDisbursedPartB { get; set; }
            public DateTime? PartBDate { get; set; }
            public decimal? RecoveryAmount { get; set; }
            public string TotalAmountDisbursed { get; set; }
            public DateTime? FinalInstallmentGrantDemandDate { get; set; }
            public DateTime? ComputationGrantDate { get; set; }
        }

    }
}
