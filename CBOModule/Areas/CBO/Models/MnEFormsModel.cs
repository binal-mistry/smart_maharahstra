using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class DropdownModel
    {
        public int check { get; set; }
        public string userid { get; set; }
        public int? districtid { get; set; }
    }

    public class MnEFormsModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
    }

    public class CapabilityAssessmentModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public int year { get; set; }
        public int HalfYearly { get; set; }
        public string ExternalTechAgnHired { get; set; }
        public string ExternalTechAgnName { get; set; }
        public string CapaAsDoAPrepared { get; set; }
        public string InPlanningEffTrackingSys { get; set; }
        public string StrengthCapFunctionalAreas { get; set; }
        public string StaffCapacityEnhancementPlan { get; set; }
        public string AdminAspectsDoA { get; set; }
        public string RptCapaAssessmentSharedDoA { get; set; }
        public string DateSubmissionOfDoA { get; set; }
        public string Expenditure { get; set; }
        public string Remarks { get; set; }

        public string CapaAsDoMPrepared { get; set; }
        public string CapaAsDoMShared { get; set; }
    }

    public class ActivitiesSchAssessment
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public int year { get; set; }
        public int HalfYearly { get; set; }
        public string Activities { get; set; }
        public string ActivitiesMajorRec { get; set; }
        public string Remarks { get; set; }
    }

    public class FieldHorticultureCropsModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public int year { get; set; }
        public int Quarter { get; set; }
        public int District { get; set; }
        public int Taluka { get; set; }
        public string ActivityDate { get; set; }
        public int CropType { get; set; }
        public int ActivityTypeVCDS { get; set; }
        public string ActivityThemeVCDS { get; set; }
        public int NoFarmers { get; set; }
        public string Remarks { get; set; }
    }

    public class MarketLedCropDemosTrainingsModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public int year { get; set; }
        public int Quarter { get; set; }
        public int District { get; set; }
        public int Taluka { get; set; }
        public string CBOName { get; set; }
        public string MarketLedCropDemos { get; set; }
        public string PlaceMarketLedCropDemo { get; set; }
        public string AreaMarketLedCropDemo { get; set; }
        public int NoFarmers { get; set; }
        public string ConductionTrainingGAP { get; set; }
        public string TriningDate { get; set; }
        public string TriningPlace { get; set; }
        public int NoFarmersCertifiedGAP { get; set; }
        public string Remarks { get; set; }
    }

    public class BeneficiariesReachedPriceModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public int year { get; set; }
        public int Quarter { get; set; }
        public string ModeDis { get; set; }
        public int NoBeneficiaries { get; set; }
        public string Remarks { get; set; }
    }

    public class RiskMitigationAdvisoriesForGovModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public int year { get; set; }
        public int Quarter { get; set; }
        public string ConductedName { get; set; }
        public string ConductedTheme { get; set; }
        public string ConductedDate { get; set; }
        public string ReportPrepared { get; set; }
        public string ReportShared { get; set; }
        public string SharingReportDate { get; set; }
        public string AdvisoryProGov { get; set; }
        public string SharingAdvisoryDate { get; set; }
        public string Expenditure { get; set; }
        public string Remarks { get; set; }
    }
    
    public class StudyRptConstraintsDevelopmentStrategyModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public int year { get; set; }
        public int HalfYearly { get; set; }
        public string ExternalConsultantName { get; set; }
        public string ConsultantName { get; set; }
        public string ConductedStudy { get; set; }
        public string ConductedStudyTheme { get; set; }
        public string ConductedStudyDate { get; set; }
        public string ReportPrepared { get; set; }
        public string ReportShared { get; set; }
        public string ReportSharingDate { get; set; }
        public string Expenditure { get; set; }
        public string Remarks { get; set; }
    }
    public class OperationalIntegratedFacilityTOMSAMB
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public int year { get; set; }
        public int quateryearly { get; set; }
        public string isengagementagencyundertakestudy { get; set; }
        public string studystartdate { get; set; }
        public string studyenddate { get; set; }
        public string completionstatus { get; set; }
        public string isreportsubmitted { get; set; }
        public string remarks { get; set; }
    }
}
