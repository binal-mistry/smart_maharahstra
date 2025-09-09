using System;
using System.Collections.Generic;

namespace CBOModule.Areas.CBO.Models
{
    public class ReportWizardModels
    {
        public class ReportWizardDataModel
        {
            public string CboCode { get; set; }

            // Single record (1:1)
            public CboDetailsDto CboDetails { get; set; }
            public CboBasicDetailsDto CboBasicDetails { get; set; }
            public CboRegistrationDetailsDto CboRegistrationDetails { get; set; }

            // Multi-record (1:N)
            public List<FppGeneralInfoDto> FppGeneralInfo { get; set; }
            public List<FppAboutRegOfOrgDto> FppAboutRegOfOrg { get; set; }
            public List<FppDetailsOfShareholdersDto> FppDetailsOfShareholders { get; set; }
            public List<FppDetailsOfLicensesDto> FppDetailsOfLicenses { get; set; }
            public List<FppDetailsOfAggregationPlanDto> FppDetailsOfAggregationPlan { get; set; }
            public List<FppDetailsOfExistingInfrastructureDto> FppDetailsOfExistingInfrastructure { get; set; }
            public List<FppDetailsOfProposedObjectivesDto> FppDetailsOfProposedObjectives { get; set; }
            public List<FppDetailsOfProposedSubProjectDto> FppDetailsOfProposedSubProject { get; set; }
            public List<FppDetailsOfBuyersSelectedDto> FppDetailsOfBuyersSelected { get; set; }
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
            public int Id { get; set; }
            public string CboNumber { get; set; }

            public int OrganizationTypeId { get; set; }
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
            public int Id { get; set; }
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
            public int Id { get; set; }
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
            public int Id { get; set; }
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
            public int Id { get; set; }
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

    }
}
