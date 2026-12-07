using CBOModule.Areas.CBO.Models;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Interface
{
    public interface IMnEForms
    {
        Result<string> GetAllDropdownData_MnE(DropdownModel obj);

        #region DoA Forms
        Result<string> GetCapabilityAssessmentDetails(MnEFormsModel obj);
        Result<DataTable> AddUpdateCapabilityAssessmentDetails(CapabilityAssessmentModel obj);
        Result<DataTable> DeleteCapabilityAssessmentDetails(CapabilityAssessmentModel obj);

        Result<string> GetCapabilityAssessmentVanaRametiDetails(MnEFormsModel obj);
        Result<DataTable> AddUpdateCapabilityAssessmentVanRameDetails(CapabilityAssessmentModel obj);
        Result<DataTable> DeleteCapabilityAssessmentVanRameDetails(CapabilityAssessmentModel obj);

        Result<string> GetActivitySchAssessmentDetails(MnEFormsModel obj);
        Result<DataTable> AddUpdateActivitySchAssessmentDetails(ActivitiesSchAssessment obj);
        Result<DataTable> DeleteActivitySchAssessmentDetails(ActivitiesSchAssessment obj);

        Result<string> GetFieldHorticultureCropsDetails(MnEFormsModel obj);
        Result<DataTable> AddUpdateFieldHorticultureCropsDetails(FieldHorticultureCropsModel obj);
        Result<DataTable> DeleteFieldHorticultureCropsDetails(FieldHorticultureCropsModel obj);

        Result<string> GetMarketLedCropDemosTrainingsDetails(MnEFormsModel obj);
        Result<DataTable> AddUpdateMarketLedCropDemosTrainingsDetails(MarketLedCropDemosTrainingsModel obj);
        Result<DataTable> DeleteMarketLedCropDemosTrainingsDetails(MarketLedCropDemosTrainingsModel obj);

        Result<string> GetBeneficiariesReachedPriceDetails(MnEFormsModel obj);

        Result<string> GetSurveyYearList(MnEFormsModel obj);
        Result<DataTable> AddUpdateBeneficiariesReachedPriceDetails(BeneficiariesReachedPriceModel obj);
        Result<DataTable> DeleteBeneficiariesReachedPriceDetails(BeneficiariesReachedPriceModel obj);

        Result<string> GetRiskMitigationAdvisoriesForGovDetails(MnEFormsModel obj);
        Result<DataTable> AddUpdateRiskMitigationAdvisoriesForGovDetails(RiskMitigationAdvisoriesForGovModel obj);
        Result<DataTable> DeleteRiskMitigationAdvisoriesForGovDetails(RiskMitigationAdvisoriesForGovModel obj);

        Result<string> GetStudyRptConstraintsDevelopmentStrategyDetails(MnEFormsModel obj);
        Result<DataTable> AddUpdateStudyRptConstraintsDevelopmentStrategyDetails(StudyRptConstraintsDevelopmentStrategyModel obj);
        Result<DataTable> DeleteStudyRptConstraintsDevelopmentStrategyDetails(StudyRptConstraintsDevelopmentStrategyModel obj);
        #endregion

        #region DoM Forms
        Result<string> GetCapabilityAssessmentDetails_DoM(MnEFormsModel obj);
        Result<DataTable> AddUpdateCapabilityAssessmentDetails_DoM(CapabilityAssessmentModel obj);
        Result<DataTable> DeleteCapabilityAssessmentDetails_DoM(CapabilityAssessmentModel obj);

        Result<string> GetActivitySchAssessmentDetails_DoM(MnEFormsModel obj);
        Result<DataTable> AddUpdateActivitySchAssessmentDetails_DoM(ActivitiesSchAssessment obj);
        Result<DataTable> DeleteActivitySchAssessmentDetails_DoM(ActivitiesSchAssessment obj);

        Result<string> GetWorkshopsMarketRegulationsDoM(MnEFormsModel obj);
        Result<DataTable> AddUpdateWorkshopsMarketRegulationsDoM(WorkshopsMarketRegulationsModel obj);
        Result<DataTable> DeleteWorkshopsMarketRegulationsDoM(WorkshopsMarketRegulationsModel obj);

        Result<string> GetDisseminationMarketInformationDoM(MnEFormsModel obj);
        Result<DataTable> AddUpdateDisseminationMarketInformationDoM(DisseminationMarketInformationModel obj);
        Result<DataTable> DeleteDisseminationMarketInformationDoM(DisseminationMarketInformationModel obj);

        Result<string> GetTrainingsConductedAPMCDoM(MnEFormsModel obj);
        Result<DataTable> AddUpdateTrainingsConductedAPMCDoM(TrainingsConductedAPMCModel obj);
        Result<DataTable> DeleteTrainingsConductedAPMCDoM(TrainingsConductedAPMCModel obj);

        Result<string> GetDisputeResolutionsToFieldOfficersDOM(MnEFormsModel obj);
        Result<DataTable> AddUpdateDisputeResolutionsToFieldOfficersDOM(DisputeResolutionsToFieldOfficersModel obj);
        Result<DataTable> DeleteDisputeResolutionsToFieldOfficersDOM(DisputeResolutionsToFieldOfficersModel obj);

        Result<string> GetResearchStudiesInitiatedDoM(MnEFormsModel obj);
        Result<DataTable> AddUpdateResearchStudiesInitiatedDoM(ResearchStudiesInitiatedModel obj);
        Result<DataTable> DeleteResearchStudiesInitiatedDoM(ResearchStudiesInitiatedModel obj);
        #endregion

        #region Creation of Livestock Masterpan
        Result<string> GetLivestockMasterPlanDetails(MnEFormsModel obj);
        Result<DataTable> AddUpdateLivestockMasterPlanDetails(LivestockMasterPlanModel obj);
        Result<DataTable> DeleteLivestockMasterPlanDetails(LivestockMasterPlanModel obj);
        #endregion


        #region MAHACOT PMF B.1.4(i) 1
        Result<string> Getmahacotpmfb14Details(Mahacotpmfb14Model obj);
        Result<DataTable> AddUpdatemahacotpmfb14Details(Mahacotpmfb14Model obj);
        Result<DataTable> Deletemahacotpmfb14Details(Mahacotpmfb14Model obj);
        #endregion

        #region MAHACOT PMF B.1.4(i) 2
        Result<string> Getmahacotpmfb142Details(Mahacotpmfb142Model obj);
        Result<DataTable> AddUpdatemahacotpmfb142Details(Mahacotpmfb142Model obj);
        Result<DataTable> Deletemahacotpmfb142Details(Mahacotpmfb142Model obj);
        #endregion
        #region Operational Integrated facility to MSAMB
        Result<string> GetOperationalIntegratedFacilityToMSAMBDetails(OperationalIntegratedFacilityTOMSAMB obj);

        Result<DataTable> AddUpdateOperationalIntegratedFacilityDetails(OperationalIntegratedFacilityTOMSAMB obj);
        Result<DataTable> DeleteOperationalIntegratedFacilityDetails(OperationalIntegratedFacilityTOMSAMB obj);

        #endregion

        #region Knowledge Partner on Interventions of AHD
        Result<string> GetKnowledgePartnerInterventionDetails(MnEFormsModel obj);
        Result<DataTable> AddUpdateKnowledgePartnerInterventionDetails(KnowledgePartnerInterventionModel obj);
        Result<DataTable> DeleteKnowledgePartnerInterventionDetails(KnowledgePartnerInterventionModel obj);
        #endregion

        #region Service Training for AHD Staff on GAHP
        Result<string> GetServiceTrainingStaffGAHPDetails(MnEFormsModel obj);
        Result<DataTable> AddUpdateServiceTrainingStaffGAHPDetails(ServiceTrainingAHDStaffGAHPModel obj);
        Result<DataTable> DeleteServiceTrainingStaffGAHPDetails(ServiceTrainingAHDStaffGAHPModel obj);
        #endregion

        #region Bridge Technical Support Training and Exposure Visits
        Result<string> GetBridgeTechnicalSupportDetails(MnEFormsModel obj);
        Result<DataTable> AddBridgeTechnicalSupportUpdateDetails(CLFCMRCBridgeTechnicalSupportModel obj);
        Result<DataTable> DeleteBridgeTechnicalSupportDetails(CLFCMRCBridgeTechnicalSupportModel obj);
        #endregion

        #region Mentoring, Hand held support and Training of entrepreneurs on issues of quality, food certification and traceability
        Result<string> GetEntrepreneursTrainingIssuesDetails(MnEFormsModel obj);
        Result<DataTable> AddUpdateEntrepreneursTrainingIssuesDetails(EntrepreneursTrainingIssuesModel obj);
        Result<DataTable> DeleteEntrepreneursTrainingIssuesDetails(EntrepreneursTrainingIssuesModel obj);
        #endregion

        #region Weekly markets upgraded under the urban food pilot intervention
        Result<string> GetWeeklyMarketFoodPilotDetails(MnEFormsModel obj);
        Result<DataTable> AddUpdateWeeklyMarketFoodPilotDetails(WeeklyMarketFoodInterventionModel obj);
        Result<DataTable> DeleteWeeklyMarketFoodPilotDetails(WeeklyMarketFoodInterventionModel obj);
        #endregion

        #region Establishment of functioning Agriculture Stewardship Councils, CBOs members and non-CBO members of the ASCs
        Result<string> GetAgricultureStewardshipCouncilDetails(MnEFormsModel obj);
        Result<DataTable> AddUpdateAgricultureStewardshipCouncilDetails(AgricultureStewardshipCouncilModel obj);
        Result<DataTable> DeleteAgricultureStewardshipCouncilDetails(AgricultureStewardshipCouncilModel obj);
        #endregion

        #region Institutional re-alignment and stregthening of Department of Agriculture and allied departments towards outcomes
        Result<string> GetInstitutionalRealignmentStregtheningDetails(MnEFormsModel obj);
        Result<DataTable> AddUpdateInstitutionalRealignmentStregtheningDetails(InstitutionalRealignmentStregtheningModel obj);
        Result<DataTable> DeleteInstitutionalRealignmentStregtheningDetails(InstitutionalRealignmentStregtheningModel obj);
        #endregion

        #region Staff training management plan developed
        Result<string> GetStaffTrainingManagementDetails(MnEFormsModel obj);
        Result<DataTable> AddUpdateStaffTrainingManagementDetails(StaffTrainingManagementPlanModel obj);
        Result<DataTable> DeleteStaffTrainingManagementDetails(StaffTrainingManagementPlanModel obj);
        #endregion

        #region Scheme implementation and financing converged on basis of cluster/commodity plans developed
        Result<string> GetSchemeImplementationFinancingDetails(MnEFormsModel obj);
        Result<DataTable> AddUpdateSchemeImplementationFinancingDetails(SchemeImplementationFinancingModel obj);
        Result<DataTable> DeleteSchemeImplementationFinancingDetails(SchemeImplementationFinancingModel obj);
        #endregion

        #region Progress against outcome goals tracked and reported annually
        Result<string> GetOutcomeGoalsTrackedReporedDetails(MnEFormsModel obj);
        Result<DataTable> AddUpdateOutcomeGoalsTrackedReporedDetails(ProcessOutcomeGoalsTrackedReportedModel obj);
        Result<DataTable> DeleteOutcomeGoalsTrackedReporedDetails(ProcessOutcomeGoalsTrackedReportedModel obj);
        #endregion

        #region State Warehousing Grid Integration
        Result<string> GetStateWarehousingGridIntegrationDetails(MnEFormsModel obj);
        Result<string> GetStateWarehousingGridIntegrationDetailsNew(MnEFormsModel obj);
        Result<DataTable> AddUpdateStateWarehousingGridIntegrationDetails(StateWarehousingIntegrationModel obj);
        Result<DataTable> AddUpdateStateWarehousingGridIntegrationDetailsNew(StateWarehousingIntegrationModelNew obj);
        Result<DataTable> DeleteStateWarehousingGridIntegrationDetails(StateWarehousingIntegrationModel obj);
        Result<DataTable> DeleteStateWarehousingGridIntegrationDetailsNew(StateWarehousingIntegrationModelNew obj);
        #endregion

        #region Compiling and disseminating information on market regulations measured through number of publications released
        Result<string> GetMarketRegulationsPublicationsDetails(MnEFormsModel obj);
        Result<DataTable> AddUpdateMarketRegulationsPublicationsDetails(MarketRegulationsPublicationReleasedModel obj);
        Result<DataTable> DeleteMarketRegulationsPublicationsDetails(MarketRegulationsPublicationReleasedModel obj);
        #endregion

        #region Annual ranking of markets in Maharashtra and publication of the same
        Result<string> GetAnnualRankingMarketsMaharastraDetails(MnEFormsModel obj);
        Result<DataTable> AddUpdateAnnualRankingMarketsMaharastraDetails(AnnualRankingMarketMaharastraPublicationModel obj);
        Result<DataTable> DeleteAnnualRankingMarketsMaharastraDetails(AnnualRankingMarketMaharastraPublicationModel obj);
        #endregion

        #region Staff Management Plan developed and instituted
        Result<string> GetStaffManagementDevelopedInstitutedDetails(MnEFormsModel obj);
        Result<DataTable> AddUpdateStaffManagementDevelopedInstitutedDetails(StaffManagementDevelopedInstitutedModel obj);
        Result<DataTable> DeleteStaffManagementDevelopedInstitutedDetails(StaffManagementDevelopedInstitutedModel obj);
        #endregion

        #region IT based MIS System implemented
        Result<string> GetITbasedMisSystemDetails(MnEFormsModel obj);
        Result<DataTable> AddUpdateITbasedMisSystemDetails(ITBasedMISSystemModel obj);
        Result<DataTable> DeleteITbasedMisSystemDetails(ITBasedMISSystemModel obj);
        #endregion

        #region Staff performance appraisals against outcome goals of department being conducted annually
        Result<string> GetStaffPerformanceAppraisalDetails(MnEFormsModel obj);
        Result<DataTable> AddUpdateStaffPerformanceAppraisalDetails(StaffPerformanceAppraisalModel obj);
        Result<DataTable> DeleteStaffPerformanceAppraisalDetails(StaffPerformanceAppraisalModel obj);
        #endregion

        #region Staff trained using upgraded modules
        Result<string> GetStaffTrainedUpgradedDetails(MnEFormsModel obj);
        Result<DataTable> AddUpdateStaffTrainedUpgradedDetails(StaffTrainedUpgradedModulesModel obj);
        Result<DataTable> DeleteStaffTrainedUpgradedDetails(StaffTrainedUpgradedModulesModel obj);
        #endregion

        #region  Increase in area under Ind GAP Standards
        Result<string> GetIncreaseAreaGapStandardDetails(MnEFormsModel obj);
        Result<DataTable> AddUpdatetIncreaseAreaGapStandardDetails(IncreaseAreaGapStandardModel obj);
        Result<DataTable> DeletetIncreaseAreaGapStandardDetails(IncreaseAreaGapStandardModel obj);
        #endregion

        #region Enhanced dispute resolution capacity through setting up of online reporting and tracking system for disputes
        Result<string> GetDisputsReportingTrackingSystemDetails(MnEFormsModel obj);
        Result<DataTable> AddUpdateDisputsReportingTrackingSystemDetails(DisputsReportingTrackingSystemModel obj);
        Result<DataTable> DeleteDisputsReportingTrackingSystemDetails(DisputsReportingTrackingSystemModel obj);
        #endregion

        #region Initiation of Research Studies for Reform Units
        Result<string> GetResearchStudiesReformUnitDetails(MnEFormsModel obj);
        Result<DataTable> AddUpdatetResearchStudiesReformUnitDetails(InitiationResearchStudiesReformUnitModel obj);
        Result<DataTable> DeletetResearchStudiesReformUnitDetails(InitiationResearchStudiesReformUnitModel obj);
        #endregion

        #region Grievance Monitoring
        Result<string> GetGrievanceMonitoringDetails(MnEFormsModel obj);
        Result<DataTable> AddUpdateGrievanceMonitoringDetails(GrievanceMonitoringModel obj);
        Result<DataTable> DeleteGrievanceMonitoringDetails(GrievanceMonitoringModel obj);
        #endregion

        #region Partner Financial Institution
        Result<string> GetPartnerFinancialInstitutionDetails(MnEFormsModel obj);
        Result<DataTable> AddUpdatePartnerFinancialInstitutionDetails(PartnerFinancialInstitutionModel obj);
        Result<DataTable> DeletePartnerFinancialInstitutionDetails(PartnerFinancialInstitutionModel obj);
        #endregion

        #region CBO Rated Agency
        Result<string> GetCboRatedAgencyDetails(MnEFormsModel obj);
        Result<DataTable> AddUpdateCboRatedAgencyDetails(CboRatedAgencyModel obj);
        Result<DataTable> DeleteCboRatedAgencyDetails(CboRatedAgencyModel obj);
        #endregion

        #region Feasibility Study Evaluating
        Result<string> GetFeasibilityStudyEvaluatingDetails(MnEFormsModel obj);
        Result<DataTable> AddUpdateFeasibilityStudyEvaluatingDetails(FeasibilityStudyEvaluatingPcgfModel obj);
        Result<DataTable> DeleteFeasibilityStudyEvaluatingDetails(FeasibilityStudyEvaluatingPcgfModel obj);
        #endregion

        #region Cloud Tools Digitization Cbo
        Result<string> GetCloudToolsDigitizationCboDetails(MnEFormsModel obj);
        Result<DataTable> AddUpdateCloudToolsDigitizationCboDetails(CloudToolsDigitizationCboModel obj);
        Result<DataTable> DeleteCloudToolsDigitizationCboDetails(CloudToolsDigitizationCboModel obj);
        #endregion

        #region Small Ruminants Backyard Poultry
        Result<string> GetSmallRuminantsBackyardPoultryDetails(MnEFormsModel obj);
        Result<DataTable> AddUpdateSmallRuminantsBackyardPoultryDetails(SmallRuminantsBackyardPoultryModel obj);
        Result<DataTable> DeleteSmallRuminantsBackyardPoultryDetails(SmallRuminantsBackyardPoultryModel obj);
        #endregion

        #region Independent Institutional Mechanism
        Result<string> GetIndependentInstitutionalMechanismDetails(MnEFormsModel obj);
        Result<DataTable> AddUpdateIndependentInstitutionalMechanismDetails(IndependentInstitutionalMechanismModel obj);
        Result<DataTable> DeleteIndependentInstitutionalMechanismDetails(IndependentInstitutionalMechanismModel obj);
        #endregion

        #region Transactions Emarket Platform
        Result<string> GetTransactionsEmarketPlatformDetails(MnEFormsModel obj);
        Result<DataTable> AddUpdateTransactionsEmarketPlatformDetails(TransactionsEmarketPlatformModel obj);
        Result<DataTable> DeleteTransactionsEmarketPlatformDetails(TransactionsEmarketPlatformModel obj);
        #endregion

        #region Price Differential Farmers
        Result<string> GetPriceDifferentialFarmersDetails(MnEFormsModel obj);
        Result<DataTable> AddUpdatePriceDifferentialFarmersDetails(PriceDifferentialFarmersModel obj);
        Result<DataTable> DeletePriceDifferentialFarmersDetails(PriceDifferentialFarmersModel obj);
        #endregion

        #region Volume Credit Cbo Enterprises
        Result<string> GetVolumeCreditCboEnterprisesDetails(MnEFormsModel obj);
        Result<DataTable> AddUpdateVolumeCreditCboEnterprisesDetails(VolumeCreditCboEnterprisesModel obj);
        Result<DataTable> DeleteVolumeCreditCboEnterprisesDetails(VolumeCreditCboEnterprisesModel obj);
        #endregion

        #region Awareness Campaign Monitoring
        Result<string> GetAwarenessCampaignMonitoringDetails(MnEFormsModel obj);
        Result<DataTable> AddUpdateAwarenessCampaignMonitoringDetails(AwarenessCampaignBeneficiariesMonitoringModel obj);
        Result<DataTable> DeleteAwarenessCampaignMonitoringDetails(AwarenessCampaignBeneficiariesMonitoringModel obj);
        #endregion

        #region E-Parwana License Type District Level Dashboard Data
        Result<string> GetLicenseTypeStateReportData(DropdownModel obj);
        #endregion

        #region E-Parwana License Type Taluka Level Dashboard Data
        Result<string> GetLicenseTypeTalukaReportData(DropdownModel obj);
        #endregion

        #region Project Enterprises & Incremental Investments Details
        Result<string> GetProjectEnterpriseIncrementalInvestmentDetails(MnEFormsModel obj);
        Result<DataTable> AddUpdateProjectEnterpriseIncrementalInvestmentDetails(ProjectEnterpriseIncrementalInvestmentModel obj);
        Result<DataTable> DeleteProjectEnterpriseIncrementalInvestmentDetails(ProjectEnterpriseIncrementalInvestmentModel obj);
        #endregion

        #region Partner Financial Institution
        Result<string> GetAccessToFinanceDetails(MnEFormsModel obj);
        Result<DataTable> AddUpdateAccessToFinanceDetails(AccessToFinanceModel obj);
        Result<DataTable> DeleteAccessToFinanceDetails(AccessToFinanceModel obj);
        #endregion 

        #region E-Parwana Fertilizer Grade Dropdown Data
        Result<string> GetFertilizerGradeListData(DropdownModel obj);
        Result<string> GetFertilizerGradeLicenseData(DropdownModel obj);
        Result<string> GetCompanyNameListData(DropdownModel obj);
        Result<string> GetMarketerCompanyData(DropdownModel obj);
        Result<string> GetLicenseCountByTalukaData(DropdownModel obj);
        #endregion



        #region MCDC/PMF/C2/1
        Result<string> GetMCDCpmfc21Details(MCDCpmfc21Model obj);
        Result<DataTable> AddUpdateMCDCpmfc21Details(MCDCpmfc21Model obj);
        Result<DataTable> DeleteMCDCpmfc21Details(MCDCpmfc21Model obj);
        #endregion

        #region MCDC/PMF/C2/2
        Result<string> GetMCDCpmfc22Details(MCDCpmfc22Model obj);
        Result<DataTable> AddUpdateMCDCpmfc22Details(MCDCpmfc22Model obj);
        Result<DataTable> DeleteMCDCpmfc22Details(MCDCpmfc22Model obj);
        #endregion

        #region MCDC/PMF/C2/3
        Result<string> GetMCDCpmfc23Details(MCDCpmfc23Model obj);
        Result<DataTable> AddUpdateMCDCpmfc23Details(MCDCpmfc23Model obj);
        Result<DataTable> DeleteMCDCpmfc23Details(MCDCpmfc23Model obj);
        #endregion

        #region Functional Agriculture Stewardship Councils established (number)
        Result<string> GetEstablishmentAgricultureStewardshipDetails(MnEFormsModel obj);
        Result<DataTable> AddUpdateEstablishmentAgricultureStewardshipDetails(AgricultureStewardshipCouncilModel obj);
        Result<DataTable> DeleteEstablishmentAgricultureStewardshipDetails(AgricultureStewardshipCouncilModel obj);

        Result<string> GetMneDashboardData(MneDashboardModel obj);

        Result<string> GetFrdDashboardData(frddashboardModel obj);
        Result<string> GetPrivateSectorFDashboardData(frddashboardModel obj);

        Result<string> GetWrsDashboardData(frddashboardModel obj);

        Result<string> GetMneDashboardComponentbData(MneDashboardModelCompb obj);

        Result<string> GetMneDashboardComponentcData(MneDashboardModelCompc obj);

        Result<string> GetMneDashboardComponentdData(MneDashboardModelCompd obj);

        Result<string> GetMneDashboardComponentaData(MneDashboardModelCompa obj);
        #endregion

        Result<DataTable> saveFarmersReachedCottonVCDS(FarmersReachedCottonVCDSModel obj);

        Result<string> GetFarmersReachedCottonVCDSDetails(FarmersReachedCottonVCDSModel obj);

        Result<DataTable> DeleteFarmersReachedCottonVCDSDetails(FarmersReachedCottonVCDSModel obj);


        #region GHG Emission
        Result<string> GetGHGEmissionDetails(MnEFormsModel obj);
        Result<DataTable> AddUpdateGHGEmissionDetails(GHGEmissionModel obj);
        Result<DataTable> DeleteGHGEmissionDetails(GHGEmissionModel obj);
        #endregion 


        Result<string> GetMarketLedCropDemosTrainingsNewDetails(MnEFormsModel obj);
        Result<DataTable> AddUpdateMarketLedCropDemosTrainingsNewDetails(MarketLedCropDemosTrainingsNewModel obj);
        Result<DataTable> DeleteMarketLedCropDemosTrainingsNewDetails(MarketLedCropDemosTrainingsNewModel obj);

        #region Mavim Bridge Technical Support
        Result<string> GetMavimBridgeTechnicalSupportDetails(MnEFormsModel obj);
        Result<DataTable> AddMavimBridgeTechnicalSupportUpdateDetails(MavimCLFCMRCBridgeTechnicalSupportModel obj);
        Result<DataTable> DeleteMavimBridgeTechnicalSupportDetails(MavimCLFCMRCBridgeTechnicalSupportModel obj);
        #endregion

        #region outreach activity PP MAP
        Result<string> GetOutreachActivitiesPPMapDetails(MnEFormsModel obj);
        Result<DataTable> AddOutReachActivityPPMAPDetails(OUTreachActivityPPMAPDetail obj);
        Result<DataTable> DeleteOutReachActivityPPMapDetails(OUTreachActivityPPMAPDetail obj);
        #endregion

        #region Commodity Stewardship Council 
        Result<string> GetCommodityStewardshipCouncilDropdownData(MnEFormsModel obj);
        Result<string> GetCommodityStewardshipCouncilDetails(MnEFormsModel obj);
        Result<DataTable> AddUpdateCommodityStewardshipCouncilDetails(CommodityStewardshipCouncilDetail obj);

        Result<DataTable> SaveCSCMemberData(cscmemberdetails obj);
        Result<DataTable> SaveCSCContributionData(owncontributiondetails obj);
        Result<DataTable> SaveImmediateIDPData(immediateidpdetails obj);
        Result<DataTable> SaveCSCPublicationData(cscpublicationdetails obj);
        Result<DataTable> SaveOutreachActivitiesData(outreachactivitydetails obj);
        Result<DataTable> DeleteCommodityStewardshipCouncilDetails(CommodityStewardshipCouncilDetail obj);

        Result<DataTable> DeleteCSCMemberDetails(CommodityStewardshipCouncilDetail obj);

        Result<DataTable> DeleteCSCContributionDetails(CommodityStewardshipCouncilDetail obj);

        Result<DataTable> DeleteImmediateIDPDetails(CommodityStewardshipCouncilDetail obj);

        Result<DataTable> DeleteOutreachActivityDetails(CommodityStewardshipCouncilDetail obj);

        Result<DataTable> DeleteCSCPublicationDetails(CommodityStewardshipCouncilDetail obj);
        #endregion

        Result<string> GetFinanceCboDashboardData(frddashboardModel obj);
    }
}
