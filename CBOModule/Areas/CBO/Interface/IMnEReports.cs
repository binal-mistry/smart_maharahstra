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
        Result<string> GetCapabilityAssessmentReport(MnEReportModel obj);
        Result<string> GetCapabilityAssessmentVanRameReport(MnEReportModel obj);
        Result<string> GetActivityScheduledAssessmentReport(MnEReportModel obj);
        Result<string> GetFieldHorticultureCropsReportData(MnEReportModel obj);
        Result<string> GetMarketLedCropDemosTrainingsReportData(MnEReportModel obj);
        Result<string> GetBeneficiariesReachedPriceReportData(MnEReportModel obj);
        Result<string> GetRiskMitigationAdvisoriesForGovReportData(MnEReportModel obj);
        Result<string> GetStudyRptConstraintsDevelopmentStrategyReportData(MnEReportModel obj);

        Result<string> GetCapabilityAssessmentReport_DoM(MnEReportModel obj);
        Result<string> GetActivityScheduledAssessmentReport_DoM(MnEReportModel obj);
        Result<string> WorkshopsMarketRegulationsDoM(MnEReportModel obj);
        Result<string> GetDisseminationMarketInformationReportDoM(MnEReportModel obj);
        Result<string> GetTrainingsConductedAPMCDoM(MnEReportModel obj);
        Result<string> GetDisputeResolutionsToFieldOfficersReportDOM(MnEReportModel obj);
        Result<string> GetResearchStudiesInitiatedReportDOM(MnEReportModel obj);
        Result<string> GetMAHACOTPMFReportData(MnEMahacotReportModel obj);
        Result<string> GetMAHACOTPMF2ReportData(MnEMahacotReportModel obj);

        Result<string> GetOperationalIntegratedFacilityReport(MnEReportModel obj);
        Result<string> GetLivestockMasterPlanDetails(MnEReportModel obj);
        Result<string> GetKnowledgePartnerInterventionDetails(MnEReportModel obj);
        Result<string> GetServiceTrainingStaffGAHPReportData(MnEReportModel obj);
        Result<string> GetOutputIndicatorData(MnEReportModel obj);
    }
}
