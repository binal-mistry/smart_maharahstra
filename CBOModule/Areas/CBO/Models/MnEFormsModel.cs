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
        public string cbonumber { get; set; }
        public string district { get; set; }
        public string taluka { get; set; }
        public string fertilizergradename { get; set; }
        public string companyName { get; set; }
        public string marketerFertilizerName { get; set; }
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
        public string year { get; set; }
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
        public string year { get; set; }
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
        public string year { get; set; }
        public int District { get; set; }
        public int nofarmers { get; set; }
        public int noofffs { get; set; }
        public int noofattendinginstate { get; set; }
        public int noofattendingoutstate { get; set; }
    }

    public class MarketLedCropDemosTrainingsModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string year { get; set; }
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
        public string year { get; set; }
        public int Quarter { get; set; }
        public string ModeDis { get; set; }
        public int NoBeneficiaries { get; set; }
        public int surveyname { get; set; }

        public decimal femalebeneficiariesprice { get;set; }    
        public decimal scstbeneficiariesprice { get; set; }
        public string Remarks { get; set; }
    }

    public class RiskMitigationAdvisoriesForGovModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string year { get; set; }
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
        public string year { get; set; }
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

    public class WorkshopsMarketRegulationsModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string year { get; set; }
        public int Month { get; set; }
        public int WorkshopType { get; set; }
        public string WorkshopTheme { get; set; }
        public string WorkshopDate { get; set; }
        public string WorkshopPlace { get; set; }
        public int DistrictId { get; set; }
        public int StaffAttWorkshopNo { get; set; }
        public string Expenditure { get; set; }
        public string Remarks { get; set; }
        public string ActivityType { get; set; }
    }

    public class DisseminationMarketInformationModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string year { get; set; }
        public int HalfYearly { get; set; }
        public int WorkshopType { get; set; }
        public string CallCentreEstablished { get; set; }
        public string DisbursementInfoMode { get; set; }
        public string CallCentreTimings { get; set; }
        public string ToTiming { get; set; }
        public string AvailableLang { get; set; }
        public string ServicStartDate { get; set; }
        public string Expenditure { get; set; }
        public string Remarks { get; set; }
    }

    public class TrainingsConductedAPMCModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string year { get; set; }
        public int Month { get; set; }
        public string TrainingTheme { get; set; }
        public string TrainingDate { get; set; }
        public string TraningPlace { get; set; }
        public int DistrictId { get; set; }
        public int TrainingAtteNo { get; set; }
        public string Remarks { get; set; }
    }

    public class DisputeResolutionsToFieldOfficersModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string year { get; set; }
        public int HalfYearly { get; set; }
        public string TrainingTheme { get; set; }
        public string TrainingDate { get; set; }
        public string TraningPlace { get; set; }
        public int DistrictId { get; set; }
        public int TrainingAtteNo { get; set; }
        public string DisputeRes { get; set; }
        public string Expenditure { get; set; }
        public string Remarks { get; set; }
    }

    public class ResearchStudiesInitiatedModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string year { get; set; }
        public int HalfYearly { get; set; }
        public string TechnicalCellEst { get; set; }
        public string ServiceProApp { get; set; }
        public string InitiationRes { get; set; }
        public string ResearchTheme { get; set; }
        public string Status { get; set; }
        public string ResearchStudyPub { get; set; }
        public string Remarks { get; set; }
    }
    public class LivestockMasterPlanModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string year { get; set; }
        public int HalfYearly { get; set; }
        public string DevlopmentLivestockMasterplan { get; set; }
        public string EffectiveStartDateofImplementation { get; set; }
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

    public class KnowledgePartnerInterventionModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string year { get; set; }
        public int HalfYearly { get; set; }
        public string EngagementKnowledgePartner { get; set; }
        public string ReportStartDate { get; set; }
        public string ReportEndDate { get; set; }
        public string ReportStatus { get; set; }
        public string SubmissionTo { get; set; }
        public string Expenditure { get; set; }
        public string Remarks { get; set; }
    }

    public class Mahacotpmfb14Model
    {
        public int? id { get; set; }
        public int yearid { get; set; }
        public int monthid { get; set; }
        public int districtid { get; set; }
        public int talukaid { get; set; }
        public string ginnername { get; set; }
        public int empanelmentplatformid { get; set; }
        public decimal totalnobalesprocessed { get; set; }
        public decimal noofsmartcottonbalesprocessed { get; set; }
        public decimal noofsmartcottonbalessold { get; set; }
        public int ginnergetregistered { get; set; }
        public decimal noofbalessoldbyregisteredginners { get; set; }
        public decimal quantityofbalessoldbyginner { get; set; }
        public string remarks { get; set; }
        public bool isactive { get; set; }
        public string userid { get; set; }
    }

    public class Mahacotpmfb142Model
    {
        public int? id { get; set; }
        public int yearid { get; set; }
        public int monthid { get; set; }
        public int districtid { get; set; }
        public int talukaid { get; set; }
        public decimal numberoffarmerssellingcotton { get; set; }
        public decimal numberofginnersempanelled { get; set; }
        public decimal numberofempanelledginnersselling { get; set; }
        public decimal noofginnersregisteredtosellself { get; set; }
        public decimal noofregisteredginnerssellingself { get; set; }
        public decimal numberofbuyers { get; set; }
        public decimal averagemonthlypriceonine { get; set; }
        public decimal averagemonthlypricenearbygov { get; set; }
        public string remarks { get; set; }
        public bool isactive { get; set; }
        public string userid { get; set; }
    }

    public class ServiceTrainingAHDStaffGAHPModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string year { get; set; }
        public int Quaterly { get; set; }
        public string AppointmentofTSA { get; set; }
        public string NameofTSA { get; set; }
        public string ThemeofTraining { get; set; }
        public string TrainingStartDate { get; set; }
        public string TrainingEndDate { get; set; }
        public int District { get; set; }
        public string PlaceofTraining { get; set; }
        public decimal StaffAttendedTraining { get; set; }
        public string Expenditure { get; set; }
        public string Remarks { get; set; }
        public int? NoOfCboAttendTraining { get; set; }
    }

    public class CLFCMRCBridgeTechnicalSupportModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string year { get; set; }
        public int Quaterly { get; set; }
        public string ThemeofTraining { get; set; }
        public string TrainingDate { get; set; }
        public int District { get; set; }
        public string PlaceofTraining { get; set; }
        public decimal CLFCMRCAttendedTraining { get; set; }
        public decimal MemberAttendedTraining { get; set; }
        public string Expenditure { get; set; }
        public string Remarks { get; set; }
        public string TrainedEntityType { get; set; }
        public int? NoOfBODsTrained { get; set; }
        public int? NoOfShareHoldersTrained { get; set; }
    }

    public class EntrepreneursTrainingIssuesModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string year { get; set; }
        public int Quaterly { get; set; }
        public string ThemeofTraining { get; set; }
        public string TrainingDate { get; set; }
        public int District { get; set; }
        public string PlaceofTraining { get; set; }
        public decimal EntrepreneursAttendedTraining { get; set; }
        public decimal NoofMale { get; set; }
        public decimal NoofFemale { get; set; }
        public decimal NoofScst { get; set; }
        public decimal NoofOthers { get; set; }
        public string Expenditure { get; set; }
        public string Remarks { get; set; }
    }
    public class WeeklyMarketFoodInterventionModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string year { get; set; }
        public int Quaterly { get; set; }
        public string FarmerMarketName { get; set; }
        public string FacilitiesDeveloped { get; set; }
        public string EstablishmentDate { get; set; }
        public string PlaceofEstablishment { get; set; }
        public string FarmerMarketOrganizerName { get; set; }
        public decimal NoOfCBOParticipants { get; set; }

        public decimal nooffarmerparticipants { get; set; }
        public decimal volumeoffpo { get; set; }
        public decimal volumeofmrl { get; set; }
        public decimal valueoftraded { get; set; }
        public string Expenditure { get; set; }
        public string Remarks { get; set; }
    }

    public class AgricultureStewardshipCouncilModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string year { get; set; }
        public int Quaterly { get; set; }
        public string NameOfCSC { get; set; }
        public string FocusCrop { get; set; }
        public string RegistrationStatus { get; set; }
        public string ContributedPolicy { get; set; }
        public decimal TotalCBOAssociated { get; set; }
        public decimal NoOfPrivateSector { get; set; }
        public decimal NoOfCivilSociety { get; set; }
        public decimal NoOfResearchInstitute { get; set; }
        public decimal NoOfServiceProvider { get; set; }
        public decimal NoOfCBOMember { get; set; }
        public decimal NoOfNonCBOMember { get; set; }
        public decimal TotalMembersASC { get; set; }
        public string Remarks { get; set; }
        public decimal TotalFinanceByCSC { get; set; }
    }

    public class InstitutionalRealignmentStregtheningModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string year { get; set; }
        public int Quaterly { get; set; }
        public string ReportSuggestiontoHR { get; set; }
        public string NameofHR { get; set; }
        public string StatusofAdoption { get; set; }
        public string Expenditure { get; set; }
        public string Remarks { get; set; }
    }

    public class StaffTrainingManagementPlanModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string year { get; set; }
        public int Quaterly { get; set; }
        public string PlanDeveloped { get; set; }
        public string DevelopmentProcessAppraisal { get; set; }
        public string DevelopmentSystemTracking { get; set; }
        public string PlanSharedWorldBank { get; set; }
        public string Expenditure { get; set; }
        public string Remarks { get; set; }
    }

    public class SchemeImplementationFinancingModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string year { get; set; }
        public int Quaterly { get; set; }
        public string DevelopmentClusterPlan { get; set; }
        public string ConvergenceOfSchemes { get; set; }
        public string ClusterSharedWorldBank { get; set; }
        public string SchemeConvergencePlanObjectives { get; set; }
        public string ReportsOfActivities { get; set; }
        public string Expenditure { get; set; }
        public string Remarks { get; set; }
    }

    public class ProcessOutcomeGoalsTrackedReportedModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string year { get; set; }
        public int Quaterly { get; set; }
        public string OutcomeGoals { get; set; }
        public string Status { get; set; }
        public string WorldBankReported { get; set; }
        public string ReportingDate { get; set; }
        public string Remarks { get; set; }
    }

    public class StateWarehousingIntegrationModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string year { get; set; }
        public int Quaterly { get; set; }
        public string ITInfrastructureEstablish { get; set; }
        public string StateWarehousingGrid { get; set; }
        public string IntegrationDate { get; set; }
        public string Remarks { get; set; }
        public string enwrsoperational { get; set; }
        public string male { get; set; }
        public string female { get; set; }
        public string scst { get; set; }
        public string nooffarmerpladgeloan { get; set; }
        public string amountofpledgeloan { get; set; }
        public string nooffarmerwarehousetaken { get; set; }
        public string nooffarmerwarehousereceipts { get; set; }
        public string nooffarmerloanagainstreceipts { get; set; }
        public string farmeramountofpledgeloan { get; set; }
        public string nooffirmwarehousetaken { get; set; }
        public string nooffirmwarehousereceipts { get; set; }
        public string nooffirmloanagainstreceipts { get; set; }
        public string firmamountofpledgeloan { get; set; }
    }

    public class StateWarehousingIntegrationModelNew
    {
        public int check { get; set; }
        public string UserId { get; set; }

        public int? Id { get; set; }
        public StateWarehousingIntegrationDetails stateWarehousingIntegrationDetails { get; set; }
        
    }

    public class StateWarehousingIntegrationDetails
    {
        public int? id { get; set; }
        public string year { get; set; }
        public string infrastructureeestablish { get; set; }
        public string statewarehousegrid {  get; set; }
        public string dateofintegration { get; set; }
        public string enwrsoperational { get; set; }
        public string a_totalfarmerwarehouse { get; set; }
        public string b_totalfarmerreceipts { get; set; }
        public string c_totalfarmerquantity { get; set; }
        public string d_totalfarmercommodity { get; set; }
        public string e_totalfarmerloan { get; set; }
        public string f_totalfarmerreceiptsloan { get; set; }
        public string g_totalfarmerquantityloan { get; set; }
        public string h_totalfarmercommodity { get; set; }
        public string i_totalfarmerpledgeloan { get; set; }
        public string j_totalfemalewarehouse { get; set; }
        public string k_totalfemalereceipts { get; set; }
        public string l_totalfemalequantity { get; set; }
        public string m_totalfemalecommodity { get; set; }
        public string n_totalfemalewarehouselone {  get; set; }
        public string o_femalewarehouseloan { get; set; }
        public string p_totalfemalequantityloan { get; set; }
        public string q_totalfemalecommodity { get; set; }
        public string r_totalfemalepledgeloan { get; set; }
        public string s_totalcbowarehouse { get; set; }
        public string t_totalcboreceipts { get; set; }
        public string u_totalquantitybycbo { get; set; }
        public string v_totalcommoditybycbo { get; set; }
        public string w_totalcbowarehouseloan { get; set; }
        public string x_cboreceiptsloan { get; set; }
        public string y_cboquantityloan { get; set; }
        public string z_cbototalcommodity { get; set; }
        public string aa_cbototalpledgeloan { get; set; }
        public string remarks { get; set; }
        public decimal totalwarehouse { get; set; }
        public decimal totalreceipts { get; set; }
        public decimal totalquantity { get; set; }
        public decimal totalcommodity { get; set; }
        public decimal totalwarehouseloan { get; set; }
        public decimal totalreceiptsloan { get; set; }
        public decimal totalquantityloan { get; set; }
        public decimal totalcommodityloan { get; set; }
        public decimal totalpledgeloan { get; set; }
        public decimal femalewarehouse { get; set; }
        public decimal femalereceipts { get; set; }
        public decimal femalequantity { get; set; }
        public decimal femalecommodity { get; set; }
        public decimal femalewarehouseloan { get; set; }
        public decimal femalereceiptsloan { get; set; }
        public decimal femalequantityloan { get; set; }
        public decimal femalecommodityloan { get; set; }
        public decimal femalepledgeloan { get; set; }

    }

    public class MarketRegulationsPublicationReleasedModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string year { get; set; }
        public int Quaterly { get; set; }
        public string PublicationName { get; set; }
        public string PublicationTheme { get; set; }
        public string PublicationDate { get; set; }
        public string Expenditure { get; set; }
        public string Remarks { get; set; }
    }

    public class AnnualRankingMarketMaharastraPublicationModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string year { get; set; }
        public int Quaterly { get; set; }
        public string MarketHealthIndicator { get; set; }
        public string DisseminationAnnualRankings { get; set; }
        public string FromMonth { get; set; }
        public string ToMonth { get; set; }
        public string MarketPublishedAnnualRankings { get; set; }
        public string Expenditure { get; set; }
        public string Remarks { get; set; }
    }

    public class StaffManagementDevelopedInstitutedModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string year { get; set; }
        public int Quaterly { get; set; }
        public string StaffManagementPlanDeveloped { get; set; }
        public string PerformanceManagementSystem { get; set; }
        public string SharedWithWorldBank { get; set; }
        public string Expenditure { get; set; }
        public string Remarks { get; set; }
    }

    public class ITBasedMISSystemModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string year { get; set; }
        public int Quaterly { get; set; }
        public string TrackingOutcomeGoal { get; set; }
        public string IsSystemImplmented { get; set; }
        public string IsSystemFunctional { get; set; }
        public string MonthlyReviewReportByMIS { get; set; }
        public string Expenditure { get; set; }
        public string Remarks { get; set; }
    }

    public class StaffPerformanceAppraisalModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string year { get; set; }
        public int Quaterly { get; set; }
        public string DevelopmentAnnualAppraisal { get; set; }
        public string DevelopmentProgressAppraisal { get; set; }
        public string ConductionAnnualAppraisal { get; set; }
        public string AnnualReviewStaffAppraisal { get; set; }
        public string Expenditure { get; set; }
        public string Remarks { get; set; }
    }

    public class StaffTrainedUpgradedModulesModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string year { get; set; }
        public int Quaterly { get; set; }
        public string StaffTrainingConducted { get; set; }
        public string TrainingTheme { get; set; }
        public string TrainingPlace { get; set; }
        public decimal NoOfStaffAttended { get; set; }
        public string TrainingCompletionReport { get; set; }
        public string IsDetailsSentToWorldBank { get; set; }
        public string Expenditure { get; set; }
        public string Remarks { get; set; }
    }

    public class IncreaseAreaGapStandardModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string year { get; set; }
        public int Quaterly { get; set; }
        public decimal BaselineAreaGAPFinancing { get; set; }
        public string CBOName { get; set; }
        public string MarketLedCropDemo { get; set; }
        public decimal NoOfFarmerTrained { get; set; }
        public decimal AreaCovered { get; set; }
        public string Expenditure { get; set; }
        public string Remarks { get; set; }
    }

    public class DisputsReportingTrackingSystemModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string year { get; set; }
        public int Quaterly { get; set; }
        public string DisputeResolutionCentreEstablish { get; set; }
        public string DisputeCentreOperational { get; set; }
        public string CallCentreTiming { get; set; }
        public string LanguageAvailable { get; set; }
        public string ServiceStartDate { get; set; }
        public decimal NoOfDisputeReported { get; set; }
        public decimal NoOfDisputeResolved { get; set; }
        public string Expenditure { get; set; }
        public string Remarks { get; set; }
        public string ToTiming { get; set; }
    }

    public class InitiationResearchStudiesReformUnitModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string year { get; set; }
        public int Quaterly { get; set; }
        public string TechnicalCellEstablish { get; set; }
        public string ServiceProviderAppoint { get; set; }
        public string ResearchStudiesInitiation { get; set; }
        public string ResearchStudyTheme { get; set; }
        public string StudyStatus { get; set; }
        public string ResearchStudyPublish { get; set; }
        public string Expenditure { get; set; }
        public string Remarks { get; set; }
    }

    public class GrievanceMonitoringModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string year { get; set; }
        public int Quaterly { get; set; }
        public string PIU { get; set; }
        public int District { get; set; }
        public string ComplaintReceivedDate { get; set; }
        public string RedressalExpectedDate { get; set; }
        public string ComplaintMode { get; set; }
        public string ComplaintType { get; set; }
        public string ComplaintSubject { get; set; }
        public string AcknowledgeThreeDay { get; set; }
        public string ActualRedressalGivenDate { get; set; }
        public string AcknowledgeSevenDay { get; set; }
        public string AssignTo { get; set; }
        public string CurrentStatus { get; set; }
        public int CloseComplaintRequireDay { get; set; }
        public string Remarks { get; set; }
    }

    public class PartnerFinancialInstitutionModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string year { get; set; }
        public int Quaterly { get; set; }
        public string FinancialInstitutionName { get; set; }
        public string FinancialInstitutionType { get; set; }
        public string MOUSignedAsPFI { get; set; }
        public int NoOfCBORecievedCredit { get; set; }
        public string Remarks { get; set; }
    }

    public class CboRatedAgencyModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string year { get; set; }
        public int Quaterly { get; set; }
        public string CboName { get; set; }
        public string PiuType { get; set; }
        public string CboRating { get; set; }
        public string Remarks { get; set; }
    }

    public class FeasibilityStudyEvaluatingPcgfModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string year { get; set; }
        public int Quaterly { get; set; }
        public string AppointmentServiceProvider { get; set; }
        public string ServiceProviderName { get; set; }
        public string FeasibilityStudyConducted { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string FeasibilityReportPCMU { get; set; }
        public string Expenditure { get; set; }
        public string Remarks { get; set; }
    }

    public class CloudToolsDigitizationCboModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string year { get; set; }
        public int Quaterly { get; set; }
        public string CloudToolsCboEstablish { get; set; }
        public string OperationalisedDepartment { get; set; }
        public string StartDate { get; set; }
        public string Expenditure { get; set; }
        public string Remarks { get; set; }
    }

    public class SmallRuminantsBackyardPoultryModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string year { get; set; }
        public int Quaterly { get; set; }
        public int District { get; set; }
        public int Taluka { get; set; }
        public string ActivityDate { get; set; }
        public string ActivityType { get; set; }
        public decimal FarmerAttendTrained { get; set; }
        public string Remarks { get; set; }
    }

    public class IndependentInstitutionalMechanismModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string year { get; set; }
        public int Quaterly { get; set; }
        public string IndependentInstitutionalMechanism { get; set; }
        public string Remarks { get; set; }
    }

    public class TransactionsEmarketPlatformModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string year { get; set; }
        public int Quaterly { get; set; }
        public int District { get; set; }
        public int Taluka { get; set; }
        public decimal NoOfFarmer { get; set; }
        public decimal NoOfGinners { get; set; }
        public decimal NoOfEmpanelledGinners { get; set; }
        public decimal NoOfGinnerRegistered { get; set; }
        public decimal NoOfRegisteredGinners { get; set; }
        public decimal NoOfBuyers { get; set; }
    }

    public class PriceDifferentialFarmersModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string year { get; set; }
        public int Quaterly { get; set; }
        public int District { get; set; }
        public int Taluka { get; set; }
        public string CboName { get; set; }
        public string CboSmartCottonInterventions { get; set; }
        public decimal CottonPriceYearOne { get; set; }
        public decimal CottonPriceYearThree { get; set; }
        public decimal MidTermPriceDifference { get; set; }
        public decimal CottonPriceYearFour { get; set; }
        public decimal CottonPriceYearSeven { get; set; }
        public decimal EndTermPriceDifference { get; set; }
    }

    public class VolumeCreditCboEnterprisesModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string year { get; set; }
        public int Quaterly { get; set; }
        public int District { get; set; }
        public int Taluka { get; set; }
        public string CboEnterpriseName { get; set; }
        public string CboType { get; set; }
        public string Gender { get; set; }
        public string SocialStatus { get; set; }
        public string RegistrationNo { get; set; }
        public string RegistrationDate { get; set; }
        public string ContactPersonName { get; set; }
        public string DesignatedOfficer { get; set; }
        public decimal ShareholdersTotal { get; set; }
        public string BeneficiaryOpenedReceived { get; set; }
        public string ProjectGrantRelease { get; set; }
        public string CreditRatingCbo { get; set; }
        public string PfiUnderProject { get; set; }
        public string PartnerFinancialInstituteName { get; set; }
        public decimal VolumeOfCreditAccess { get; set; }
        public string CboEnterpriseAccessCredit { get; set; }
        public string NameFiBankCreditAccess { get; set; }
    }

    public class AwarenessCampaignBeneficiariesMonitoringModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string year { get; set; }
        public int Quaterly { get; set; }
        public string AwarenessProgramName { get; set; }
        public string Date { get; set; }
        public string Location { get; set; }
        public decimal NoOfCitizenMale { get; set; }
        public decimal NoOfCitizenFemale { get; set; }
        public decimal NoOfVendorMale { get; set; }
        public decimal NoOfVendorFemale { get; set; }
        public decimal NoOfParticipantMale { get; set; }
        public decimal NoOfParticipantFemale { get; set; }
        public decimal TotalBeneficiaries { get; set; }
        public decimal TotalFemalesBeneficiaries { get; set; }
        public string Expenditure { get; set; }
        public string Remarks { get; set; }
    }

    public class ProjectEnterpriseIncrementalInvestmentModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string year { get; set; }
        public int Quaterly { get; set; }
        public int District { get; set; }
        public int Taluka { get; set; }
        public string EntreprenuerName { get; set; }
        public string Gender { get; set; }
        public string SocialStatus { get; set; }
        public string BusinessServiceProvider { get; set; }
        public string BusinesDevelopmentsService { get; set; }
        public string MentoringSupport { get; set; }
        public string Remarks { get; set; }
    }

    public class AccessToFinanceModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string year { get; set; }
        public int Quaterly { get; set; }
        public string FinancialInstitutionName { get; set; }
        public string FinancialInstitutionType { get; set; }
        public string MOUSignedAsPFI { get; set; }
        public int NoOfCBORecievedCredit { get; set; }
        public string Remarks { get; set; }
    }

    public class MCDCpmfc21Model
    {
        public int check { get; set; }
        public int id { get; set; }
        public string year { get; set; }
        public int quertlyid { get; set; }
        public int districtid { get; set; }
        public string pacsname { get; set; }
        public double totalnumberofshareholder { get; set; }
        public string nameofcrop { get; set; }
        public string hasmoubeensigned { get; set; }
        public string cmaname { get; set; }
        public string remarks { get; set; }
        public string userid { get; set; }
        //search parameter
        public int fromyear { get; set; }
        public int frommonth { get; set; }
        public int toyear { get; set; }
        public int tomonth { get; set; }
    }


    public class MCDCpmfc22Model
    {
        public int check { get; set; }
        public int id { get; set; }
        public string year { get; set; }
        public int quertlyid { get; set; }
        public int districtid { get; set; }
        public string pacsname { get; set; }
        public double existingstoragecapacity { get; set; }
        public double warehousingcapacity { get; set; }
        public double newlyconstructed { get; set; }      
        public string remarks { get; set; }
        public string userid { get; set; }
    }

    public class MCDCpmfc23Model
    {
        public int check { get; set; }
        public int id { get; set; }
        public string year { get; set; }
        public int quertlyid { get; set; }
        public int districtid { get; set; }
        public string pacsname { get; set; }
        public double nooffarmer { get; set; }
        public double nooffemalebeneficiries { get; set; }
        public double noofbeneficiariesbelongingtoscstsocialcategory { get; set; }
        public double totalnoofbeneficiaries { get; set; }
        public double numberoffarmersgettingpledgefinanceusingnwr { get; set; }
        public double numberoffarmerswhosold { get; set; }
        public string remarks { get; set; }
        public string userid { get; set; }
        public bool ispmf { get; set; }
    }

    public class MneDashboardModel
    {
        public int month { get; set; }
        public int year { get; set; }
        public string userid { get; set; }
    }


    public class MneDashboardModelCompb
    {
        public int month { get; set; }
        public int year { get; set; }
        public string userid { get; set; }
    }

    public class MneDashboardModelCompc
    {
        public int month { get; set; }
        public int year { get; set; }
        public string userid { get; set; }
    }

    public class MneDashboardModelCompd
    {
        public int month { get; set; }
        public int year { get; set; }
        public string userid { get; set; }
    }

    public class MneDashboardModelCompa
    {
        public int month { get; set; }
        public int year { get; set; }
        public string userid { get; set; }
    }

    public class FarmersReachedCottonVCDSModel
    {
        public int check { get; set; }
        public string userid { get; set; }
        public int ID { get; set; }
        public string year { get; set; }
        public int quaterly { get; set; }
        public int district { get; set; }
        public int talukaname { get; set; }
        public int typeofactivity { get; set; }
        public string themeofactivity { get; set; }
        public int male { get; set; }
        public int female { get; set; }
        public int scst { get; set; }
        public int totalfarmertrained { get; set; }
        public string expenditure { get; set; }
        public string remarks { get; set; }

    }

    public class frddashboardModel
    {
        public string userid { get; set; }
        public int check { get; set; }
        public int year { get; set; }
        public string district { get; set; }
        public string implementingagencyid { get; set; }
    }

    public class cboTypeDetailsModel
    {
        public int typeid { get; set; }
        public string typename { get; set; }
    }

    public class GHGEmissionModel
    {
        public int check { get; set; }
        public string userid { get; set; }
        public int? id { get; set; }
        public string year { get; set; }
        public int quater { get; set; }
        public string ghgemissionreduceper { get; set; }
        public decimal? cotton { get; set; }
        public decimal? turmeric { get; set; }
        public decimal? soybean { get; set; }
        public decimal? okra { get; set; }
        public decimal? banana { get; set; }
        public decimal? goat { get; set; }
    }

    public class MarketLedCropDemosTrainingsNewModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string year { get; set; }
        public int Quarter { get; set; }
        public int District { get; set; }
        public int? crop { get; set; }
        public string samplecollectiondate { get; set; }
        public string samplecollectionplace { get; set; }
        public int? noofsmaplecollected { get; set; }
        public int? noofsampletested { get; set; }
        public string expenditure { get; set; }
        public string remark { get; set; }        
    }

    public class MavimCLFCMRCBridgeTechnicalSupportModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string year { get; set; }
        public int Quaterly { get; set; }
        public string ThemeofTraining { get; set; }
        public string TrainingDate { get; set; }
        public int District { get; set; }
        public string PlaceofTraining { get; set; }
        public decimal CLFCMRCAttendedTraining { get; set; }
        public decimal MemberAttendedTraining { get; set; }
        public string Expenditure { get; set; }
        public string Remarks { get; set; }
        public string TrainedEntityType { get; set; }
        public int? NoOfBODsTrained { get; set; }
        public int? NoOfShareHoldersTrained { get; set; }
    }

    public class OUTreachActivityPPMAPDetail
    {
        public int? check { get; set; }
        public string userid { get; set; }
        public int? id { get; set; }
        public string year { get; set; }
        public int activityid { get; set; }
        public string date { get; set; }
        public int totaldays { get; set; }
        public string place { get; set; }
        public string subject { get; set; }
        public string participants { get; set; }
        public int cboparticipant { get; set; }
        public int noncboparticipant { get; set; }
        public int totalparticipant { get; set; }
        public int costallocation { get; set; }
        public int actualexpenditure { get; set; }
        public string remarks { get; set; }
        public string uploadfile { get; set; }
        public string uploadphoto { get; set; }
    }

    public class CommodityStewardshipCouncilDetail
    {
        public cscformdetails cscformdetails { get; set; }

        public List<cscmemberdetails> cscmemberdetails { get; set; }

        public List<owncontributiondetails> owncontributiondetails { get; set; }
        public List<immediateidpdetails> immediateidpdetails { get; set; }
        public List<outreachactivitydetails> outreachactivitydetails { get; set; }
        public List<cscpublicationdetails> cscpublicationdetails { get; set; }

        public string userid { get; set; }
        public int check {  get; set; }

        public int? id { get; set; }
    }

    public class cscformdetails
    {
        public int? id { get; set; }
        public string year { get; set; }
        public int? quaterly { get; set; }
        public string focuscrop { get; set; }
        public int? nameofthecsc { get; set; }
        public string rocattachment { get; set; }
        public int? roadmapcommodity { get; set; }
        public string roadmapattachment { get; set; }
        public string institutionalamount { get; set; }
        public string institutionalattachment { get; set; }
        public string projectgrant { get; set; }
        public string tranche1amount { get; set; }
        public string tranche2amount { get; set; }
        public string tranche3amount { get; set; }
        public string tranche4amount { get; set; }
        public string tranche1date { get; set; }
        public string tranche2date { get; set; }
        public string tranche3date { get; set; }
        public string tranche4date { get; set; }
        public string pdgattachment { get; set; }
        public string registrationattachment { get; set; }
        public string cvpattachment { get; set; }
        public string idpattachment { get; set; }
        public string submissionapprovalreport1 { get; set; }
        public string submissionapprovalreport2 { get; set; }
        public string submissionapprovalreport3 { get; set; }
        public string submissionapprovalreport4 { get; set; }
        public string submissionapprovalreportother { get; set; }
        public string exposurevisitname { get; set; }
        public string studytoursname { get; set; }
        public string exposurevisitperiodfromdate { get; set; }
        public string exposurevisitperiodtodate { get; set; }
        public string studytoursperiodfromdate { get; set; }
        public string studytoursperiodtodate { get; set; }
        public string exposurevisitinstitutes { get; set; }
        public string studytoursinstitutes { get; set; }
        public string exposurevisitparticipants { get; set; }
        public string studytoursparticipants { get; set; }
        public string exposurevisitreport { get; set; }
        public string studytoursreport { get; set; }
        public string exposurevisitphoto { get; set; }
        public string studytoursphoto { get; set; }
        public string internationalvisitname { get; set; }
        public string internationaltoursname { get; set; }
        public string internationalvisitperiodfromdate { get; set; }
        public string internationalvisitperiodtodate { get; set; }
        public string internationaltoursperiodfromdate { get; set; }
        public string internationaltoursperiodtodate { get; set; }
        public string internationalvisitinstitutes { get; set; }
        public string internationaltoursinstitutes { get; set; }
        public string internationalvisitparticipants { get; set; }
        public string internationaltoursparticipants { get; set; }
        public string internationalvisitreport { get; set; }
        public string internationaltoursreport { get; set; }
        public string internationalvisitphoto { get; set; }
        public string internationaltoursphoto { get; set; }
        public string titleoftor { get; set; }
        public string approvedbywb { get; set; }
        public string consultancyname { get; set; }
        public string consultancyappointed { get; set; }
        public string studyperiodfromdate { get; set; }
        public string studyperiodtodate { get; set; }
        public string studyamount { get; set; }
        public string paymentagainstdeliverables { get; set; }

    }

    public class cscmemberdetails
    {
        public string nameofmember { get; set; }
        public int? typeofmember { get; set; }
        public int? typeofmembership { get; set; }
        public string companyname { get; set; }
        public string companyaddress { get; set; }
        public string companyno { get; set; }
        public string companyamount { get; set; }
        public string userid { get; set; }

        public int? masterid { get; set; }
        public int? check { get; set; }
    }

    public class owncontributiondetails
    {
        public string amount { get; set; }
        public string date { get; set; }
        public string userid { get; set; }

        public int? masterid { get; set; }
        public int? check { get; set; }
    }

    public class immediateidpdetails
    {
        public string activityname { get; set; }
        public string totalamount { get; set; }
        public string projectgrant { get; set; }
        public string owncontribution { get; set; }
        public string attachment { get; set; }

        public string userid { get; set; }

        public int? masterid { get; set; }
        public int? check { get; set; }
    }

    public class outreachactivitydetails
    {
        public string activityname { get; set; }
        public string eventname { get; set; }
        public string fromdate { get; set; }
        public string todate { get; set; }
        public string reportname { get; set; }
        public string userid { get; set; }

        public int? masterid { get; set; }
        public int? check { get; set; }
    }

    public class cscpublicationdetails
    {
        public string reportname { get; set; }
        public string nameofreport { get; set; }
        public string fromdate { get; set; }
        public string todate { get; set; }
        public string filename { get; set; }

        public string userid { get; set; }

        public int? masterid { get; set; }
        public int? check { get; set; }
    }
}
