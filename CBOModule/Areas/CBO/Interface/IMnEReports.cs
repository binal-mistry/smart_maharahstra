using CBOModule.Areas.CBO.Models;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Interface
{
    public interface IMnEReports
    {
        Result<string> GetMAHACOTPMFReportData(MnEMahacotReportModel obj);
        Result<string> GetMAHACOTPMF2ReportData(MnEMahacotReportModel obj);

        Result<string> GetOperationalIntegratedFacilityReport(MnEReportSearchDataModel obj);
        Result<string> GetOutputIndicatorData(MnEReportModel obj, string authToken);
        Result<string> GetLivestockMasterPlanDetails(MnEReportSearchDataModel obj);
        Result<string> GetKnowledgePartnerInterventionDetails(MnEReportSearchDataModel obj);
        Result<string> GetServiceTrainingStaffGAHPReportData(MnEReportSearchDataModel obj);
        Result<string> GetCapabilityAssessmentdoaSubmittedReportData(MnEReportSearchDataModel obj);
        Result<string> GetCapabilityAssessmentVanRameReportSearchData(MnEReportSearchDataModel obj);
        Result<string> GetActivityScheduledAssessmentReportSearchData(MnEReportSearchDataModel obj);
        Result<string> GetFieldHorticultureCropsReportSearchData(MnEReportSearchDataModel obj);
        Result<string> GetMarketLedCropDemosTrainingsReportSearchData(MnEReportSearchDataModel obj);
        Result<string> GetBeneficiariesReachedPriceReportSearchData(MnEReportSearchDataModel obj);
        Result<string> GetRiskMitigationAdvisoriesForGovReportSearchData(MnEReportSearchDataModel obj);
        Result<string> GetStudyRptConstraintsDevelopmentStrategyReportSearchData(MnEReportSearchDataModel obj);

        Result<string> GetCapabilityAssessment_DoMReportSearchData(MnEReportSearchDataModel obj);

        Result<string> GetActivityScheduledAssessment_DoMReportSearchData(MnEReportSearchDataModel obj);
        Result<string> GetWorkshopsMarketRegulationsDoMReportSearchData(MnEReportSearchDataModel obj);
        Result<string> GetDisseminationMarketInformationReportDoMSearchData(MnEReportSearchDataModel obj);
        Result<string> GetTrainingsConductedAPMCDoMReportSearchData(MnEReportSearchDataModel obj);
        Result<string> GetDisputeResolutionsToFieldOfficersDOMReportSearchData(MnEReportSearchDataModel obj);
        Result<string> GetResearchStudiesInitiatedReportSearchData(MnEReportSearchDataModel obj);
        Result<string> GetBridgeTechnicalSupportReportSearchData(MnEReportSearchDataModel obj);
        Result<string> GetEntrepreneursTrainingIssuesReportSearchData(MnEReportSearchDataModel obj);
        Result<string> GetWeeklyMarketFoodPilotDetails(MnEReportSearchDataModel obj);
        Result<string> GetAgricultureStewardshipCouncilReportSearchData(MnEReportSearchDataModel obj);
        Result<string> GetInstitutionalRealignmentStregtheningReportSearchData(MnEReportSearchDataModel obj);
        Result<string> GetStaffTrainingManagementReportSearchData(MnEReportSearchDataModel obj);
        Result<string> GetSchemeImplementationFinancingReportSearchData(MnEReportSearchDataModel obj);
        Result<string> GetOutcomeGoalsTrackedReportSearchData(MnEReportSearchDataModel obj);
        Result<string> GetStateWarehousingGridIntegrationReportSearchData(MnEReportSearchDataModel obj);
        Result<string> GetStateWarehousingGridIntegrationReportSearchDataNew(MnEReportSearchDataModel obj);
        Result<string> GetMarketRegulationsPublicationsReportSearchData(MnEReportSearchDataModel obj);
        Result<string> GetStaffManagementDevelopedInstitutedReportSearchData(MnEReportSearchDataModel obj);
        Result<string> GetITbasedMisSystemReportSearchData(MnEReportSearchDataModel obj);
        Result<string> GetStaffPerformanceAppraisalReportSearchData(MnEReportSearchDataModel obj);
        Result<string> GetStaffTrainedUpgradedModulesReportSearchData(MnEReportSearchDataModel obj);
        Result<string> GetIncreaseAreaGapStandardReportSearchData(MnEReportSearchDataModel obj);
        Result<string> GetAnnualRankingMarketsMaharastraReportSearchData(MnEReportSearchDataModel obj);
        Result<string> GetDisputsReportingTrackingSystemReportSearchData(MnEReportSearchDataModel obj);
        Result<string> GetResearchStudiesReformUnitReportSearchData(MnEReportSearchDataModel obj);
        Result<string> GetGrievanceMonitoringDetails(MnEReportSearchDataModel obj);
        Result<string> GetPartnerFinancialInstitutionDetails(MnEReportSearchDataModel obj);
        Result<string> GetCboRatedAgencyDetails(MnEReportSearchDataModel obj);
        Result<string> GetFeasibilityStudyEvaluatingDetails(MnEReportSearchDataModel obj);
        Result<string> GetCloudToolsDigitizationCboDetails(MnEReportSearchDataModel obj);
        Result<string> GetSmallRuminantsBackyardPoultryDetails(MnEReportSearchDataModel obj);
        Result<string> GetIndependentInstitutionalMechanismDetails(MnEReportSearchDataModel obj);
        Result<string> GetTransactionsEmarketPlatformDetails(MnEReportSearchDataModel obj);
        Result<string> GetPriceDifferentialFarmersDetails(MnEReportSearchDataModel obj);
        Result<string> GetProjectIncrementalInvestmentDetails(MnEReportSearchDataModel obj);
        Result<string> GetAccessToFinanceDataDetails(MnEReportSearchDataModel obj);
        Result<string> GetAwarenessCampaignMonitoringDataDetails(MnEReportSearchDataModel obj);
        Result<string> GetOutcomeIndicatorData(MnEReportModel obj, string authToken);
        #region MCDC/PMF,RMF/C2/1
        public Result<string> GetMCDCpmfcReportDataDetails(MCDCpmfc21Model obj);
        #endregion
        Result<string> GetEstablishmentAgricultureStewardshipDetails(MnEReportSearchDataModel obj);

        Result<string> GetFarmerTrainedReportData(MnEReportSearchDataModel obj);

        Result<string> GetGHGEmissionReportData(MnEReportSearchDataModel obj);        
        Result<string> GetMarketLedCropDemosTrainingsNewReportData(MnEReportSearchDataModel obj);
        Result<string> GetMavimBridgeTechnicalSupportReportSearchData(MnEReportSearchDataModel obj);

        Result<string> GetOutReachActivitiesForPPMapReportSearchData(MnEReportSearchDataModel obj);

        Result<string> GetCommodityStewardshipCouncilReportDetails(MnEReportSearchDataModel obj);
    }
}
