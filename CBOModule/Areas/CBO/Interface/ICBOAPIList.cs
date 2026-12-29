using CBOModule.Areas.CBO.Models;
using MasterMS.Areas.Master.Models;
using Microsoft.AspNetCore.Http;
using SmartMaharashtra.Database.Domain.Common;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using static CBOModule.Areas.CBO.Models.ReportWizardModels;

namespace CBOModule.Areas.CBO.Interface
{
    public interface ICBOAPIList
    {
        Result<string> GenerateUniqueCBOCOde(CBOAPIModel obj);
        Result<DataTable> InsertCBOFormatOneDetails(CBOAPIModel obj);
        Result<DataTable> InsertCBOFormatTwoDetails(CBOFormat2Model obj);
        Result<DataTable> UpdatePrimarySactionDocumentsDetails(UpdateDocModel obj);
        Result<DataTable> InsertCBOFormat4Details(CBOFormat4Model obj);
        Result<DataTable> DeletecbofinancialDetails(CBOFinancialDetailModel obj);
        #region CBO Registration      
        Result<string> GetFarmerDetail();
        #endregion
        Result<string> GetProposalSubmissionChecklistMasterData(ProposalSubmissionChecklistMasterModel obj);
        Result<string> GetProposalSubmissionChecklist(ProposalSubmissionChecklistModel obj);
        Result<DataTable> InsertProposalSubmissionChecklist(ProposalSubmissionChecklistModel obj);

        #region Proposal Sanction Details
        Result<string> fatchProposalSanctionDetails(ProposalSanctionModel obj);
        Result<DataTable> AddProposalSanctionDetails(ProposalSanctionModel obj);
        Result<DataTable> UpdateProposalSanctionDetails(ProposalSanctionModel obj);
        #endregion

        #region Tranche1 Details        
        Result<string> fatchStageMasterDetails(Tranche1Model obj);
        Result<string> fatchCategoryMasterDetails(Tranche1Model obj);
        Result<string> fatchTranche1Details(Tranche1Model obj);
        Result<DataTable> AddTranche1Details(Tranche1Model obj);
        Result<DataTable> UpdateTranche1Details(Tranche1Model obj);
        #endregion

        #region Tranche2 Details
        Result<string> fatchCaseMaster();
        Result<string> fatchTranche2Details(Tranche2Model obj);
        Result<DataTable> AddTranche2Details(Tranche2Model obj);
        Result<DataTable> UpdateTranche2Details(Tranche2Model obj);
        #endregion

        #region Tranche3 Details        
        Result<string> fatchTranche3Details(Tranche3Model obj);
        Result<DataTable> AddTranche3Details(Tranche3Model obj);
        Result<DataTable> UpdateTranche3Details(Tranche3Model obj);
        #endregion

        #region Tranche4 Details        
        Result<string> fatchTranche4Details(Tranche4Model obj);
        Result<DataTable> AddTranche4Details(Tranche4Model obj);
        Result<DataTable> UpdateTranche4Details(Tranche4Model obj);
        #endregion

        #region Tranche Recovery
        Result<string> FetchTrancheRecoveryDetails(TrancheRecoveryModel obj);
        #endregion
        #region Loan Status
        Result<string> LoanStatusCrud(LoanStatusModel obj);
        #endregion

        Result<string> GetProposalSubmissionProposalData(ProposalSubmissionProposalModel obj);
        Result<DataTable> InsertProposalSubmissionProposal(ProposalSubmissionProposalModel obj);
        Result<string> GetCBOFormatOneData(CBOAPIModel obj);
        Result<string> GetCBOFormatTwoData(CBOAPIModel obj);
        Result<string> GetCBOFormatFourData(CBOAPIModel obj);

        Result<DataTable> InsertCBOFormat3Details(CBOFormat3Model obj);
        Result<string> GetCBOFormatThreeData(CBOAPIModel obj);
        Result<string> GetCBOUserFormMasterData(CBOAPIModel obj);
        Result<string> GetCBORegistrationPrimarySactionData(CBOAPIModel obj);

        #region Scrutiny view activity checklist
        Result<string> GetScrutinyActivityChecklistMasterData(ScrutinyActivityChecklistModel obj);
        Result<string> GetScrutinyActivityScreeningData();
        Result<DataTable> InsertScrutinyActivityChecklist(ScrutinyActivityChecklistModel obj);

        #endregion
        Result<string> GetCBOStatusData(CBOAPIModel obj);

        #region CBO Forward, Revert and Reject

        Result<string> GetCBOFormDetail(CBOFormActionModel obj);

        Result<string> GetCBOAllFormDetail(CBOFormActionModel obj);
        Result<string> GetCBOFormForwardDetail(CBOFormActionModel obj);
        Result<string> GetAutoFetchCBODetails(CboExitPolicyRequest obj);
        Result<string> GetAnnexureIIIStatusDetails(CboExitPolicyRequest obj);
        Result<string> GetUserWiseRevertMessage(CboExitPolicyRequest obj);
        Result<CboExitPolicyDetailDTO> GetCboExitPolicyAllData(CboExitPolicyRequest obj);
        Result<string> GetTenderAndEslipDetailsOfCBO(CboExitPolicyRequest obj);
        Result<string> GetTranchesDIUReasonCRUD(TrancheDIUReasonModel obj);
        Result<string> GetCBOExitPolicyFormForwardDetail(CBOFormActionModel obj);
        Result<string> GetCBOFIRFormForwardDetail(CBOFormActionModel obj);
        Result<DataTable> SaveCBOExitPolicyDetails(CboExitPolicyRequest obj);
        Result<DataTable> SaveCboExitPolicyDocuments(CboExitPolicyRequest obj);
        Result<DataTable> SaveAnnexureOneProcurementRecords(CboExitPolicyRequest obj);
        Result<DataTable> SaveAnnexureTwoDeclaration(CboExitPolicyRequest obj);
        Result<DataTable> SaveAnnexureIIIDeclarationByPiu(CboExitPolicyRequest obj);
        Result<DataTable> FormwardCBOExitPolicyFormDetail(CBOFormActionModel obj, string authToken, bool IsUpdateFromMobile = false);
        Result<DataTable> FormwardCBOFIRFormDetail(CBOFormActionModel obj, string authToken, bool IsUpdateFromMobile = false);

        Result<DataTable> RevertedCBOExitPolicyFormDetail(CBOFormActionModel obj, string authToken, bool IsUpdateFromMobile = false);
        Result<DataTable> RevertedCBOFIRFormDetail(CBOFormActionModel obj, string authToken, bool IsUpdateFromMobile = false);
        Result<string> GetCBOAuditFormForwardDetail(CBOFormActionModel obj);
        Result<string> GetCBOAuditFormRevertDetail(CBOFormActionModel obj);
        Result<string> GetCBOExitPolicyFormRevertDetail(CBOFormActionModel obj);
        Result<string> GetCBOFIRFormRevertDetail(CBOFormActionModel obj);
        Result<string> GetNotifications(CBOFormActionModel obj);
        Result<DataTable> FormwardCBOFormDetail(CBOFormActionModel obj, string authToken, bool IsUpdateFromMobile = false);
        Result<DataTable> FormwardCBOAuditFormDetail(CBOFormActionModel obj, string authToken, bool IsUpdateFromMobile = false);
        Result<DataTable> RevertedCBOFormDetail(CBOFormActionModel obj, string authToken, bool IsUpdateFromMobile = false);
        Result<DataTable> RevertedCBOAuditFormDetail(CBOFormActionModel obj, string authToken, bool IsUpdateFromMobile = false);

        Result<DataTable> CancelCBOFormDetail(CBOFormActionModel obj, string authToken, bool IsUpdateFromMobile = false);

        #endregion

        #region CBO logs Detail
        Result<string> GetScrutinyFormList();
        Result<string> GetSectionWiseScrutinyActivity(CBOFormActionModel obj, string authToken);
        Result<string> GetSectionWiseScrutinyActivity_new(CBOFormActionModel obj, string authToken);
        Result<string> GetCBOFormLog(CBOFormActionModel obj, string authToken);
        Result<string> GetCBODashboard(string authToken);
        #endregion

        #region FPP Section 3
        Result<DataTable> GetProposedSubjectTypeList();
        Result<DataTable> GetProposedSubjectSocialCategoryList();
        Result<DataTable> GetElectricCityPowerConnectionList();
        Result<DataTable> GetBusinessActivityLabelList();
        Result<DataTable> InsertFPPSectionThreeDetails(FPPSectionThree obj);
        Result<string> getFPPSectionThreeDetails(FPPSectionThree obj);
        Result<string> getFPPSectionThreeInfraStrtuctureDetails(FPPSectionThree obj);
        Result<string> getFPPSectionThreeBuyerDetails(FPPSectionThree obj);
        Result<string> getFPPSectionThreeKeyComponenetsDetails(FPPSectionThree obj);
        Result<string> SubComponentDetailsCRUD(SubComponentUpdateModel obj);
        Result<DataTable> GetBuyerOrganizationTypeList();
        Result<string> getFPPSectionThreeAgriProduceAggregationsDetails(FPPSectionThree obj);
        #endregion

        #region FPP Section 5
        Result<DataTable> InsertFPPSectionFiveBudgetDetails(CommonBudgetModel obj);
        Result<string> getFPPSectionFiveBudgetDetails(CommonBudgetModel obj);
        Result<DataTable> InsertFPPSectionFiveFinanceDetails(CommonFinanceModel obj);
        Result<string> getFPPSectionFiveFinanceDetails(CommonFinanceModel obj);
        Result<DataTable> InsertFPPSectionFiveFinanceIndicatorDetails(SubProjectFinanceIndocatorModel obj);
        Result<string> getFPPSectionFiveFinanceInicatorDetails(SubProjectFinanceIndocatorModel obj);
        #endregion
        Result<string> getFPPSectionThreeProposedObjectivesDetails(FPPSectionThree obj);
        Result<string> getFPPSectionThreeQualityofAgriProduceDetails(FPPSectionThree obj);
        Result<DataTable> InsertProposedSubprojectKeycomponentactivityDetails(FPPSectionThreeKeyComponentView obj);
        Result<string> getProposedSubprojectKeycomponentactivityDetails(FPPSectionThreeKeyComponentView obj);
        Result<string> getProcurementSubProjectListCBOWise(FPPSectionThreeKeyComponentView obj);
        Result<DataTable> GetProcurementStageList(ProcurementStagesModel obj);
        Result<DataTable> InsertProcurementStagesDetails(ProcurementStagesModel obj);

        #region Primary Saction Reject List
        Result<string> GetRejectChecklistMasterData(RejectChecklistMasterModel obj);
        Result<string> GetRejectChecklist(RejectChecklistModel obj);
        Result<DataTable> InsertRejectChecklist(RejectChecklistModel obj, string authToken);


        #endregion

        Result<DataTable> UpdateCBOCodeCBORegistrationUserDetails(CBOAPIModel obj);

        Result<DataTable> GetProcurementCommonDetails(ProcurementStagesModel obj);
        Result<DataTable> InsertBusinessCalculatorCBOFile(BusinessCalculatorFile obj);
        Result<DataTable> GetCBOBusinessCalculatorFile(string cbonumber, string filetype);

        #region Desk wise section detail
        Result<string> GetSectionWiseDeskList(DeskWiseSectionDetail obj, string authToken);
        Result<string> GetDeskWiseSectionDetail(DeskWiseSectionDetail obj, string authToken);
        Result<string> GetLevelByDesk(DeskWiseSectionDetail obj, string authToken);
        Result<string> GetWarehouseGodownApprovedList(ProjectImplementationReportModel obj);

        Result<string> GetSolarApprovedList(ProjectImplementationReportModel obj);

        #endregion

        #region Post Implementation Api
        Result<string> GetMarketLinkageMapDetail(PostImplementationModel obj);
        Result<string> GetMarketLinkageMapDetailNew(PostImplementationModel obj);
        Result<string> GetMarketLinkageMapMasterDataNew(PostImplementationModel obj);
        Result<string> GetMarketLinkageMapList(PostImplementationModel obj);
        Result<string> GetMarketLinkageMapListNew(PostImplementationModel obj);
        Result<DataTable> DeleteMarketLinkageMapDetail(PostImplementationModel obj);
        Result<DataTable> DeleteMarketLinkageMapDetailNew(PostImplementationModel obj);
        Result<DataTable> SaveMarketLinkageMapDetail(PostImplementationModel obj);
        Result<DataTable> SaveMarketLinkageMapDetailNew(PostImplementationModel obj);
        Result<string> GetFinanceDetail(PostImplementationModel obj);
        Result<DataTable> SaveFinanceDetail(PostImplementationModel obj);
        Result<string> GetFinanceList(PostImplementationModel obj);
        Result<DataTable> DeleteFinanceDetail(PostImplementationModel obj);
        Result<string> GetFarmerReachDetail(PostImplementationModel obj);
        Result<string> GetComponentDetail();
        Result<DataTable> SaveFarmerReachDetail(PostImplementationModel obj);
        Result<string> GetFarmerReachList(PostImplementationModel obj);
        Result<DataTable> DeleteFarmerReachDetail(PostImplementationModel obj);

        Result<string> GetFarmerReachDetailNew(PostImplementationModel obj);
        Result<string> GetCBOWiseMNEFormDetails(PostImplementationModel obj);
        Result<DataTable> SaveFarmerReachDetailNew(PostImplementationModel obj);
        Result<string> GetFarmerReachListNew(PostImplementationModel obj);
        Result<DataTable> DeleteFarmerReachDetailNew(PostImplementationModel obj);

        Result<string> GetMarketLinkageCMADetail(PostImplementationModel obj);
        Result<DataTable> SaveMarketLinkageCMADetail(PostImplementationModel obj);
        Result<string> GetMarketLinkageCMAList(PostImplementationModel obj);
        Result<DataTable> DeleteMarketLinkageCMADetail(PostImplementationModel obj);
        Result<string> GetMarketLinkageCMADetailNew(PostImplementationModel obj);
        Result<DataTable> SaveMarketLinkageCMADetailNew(PostImplementationModel obj);
        Result<string> GetMarketLinkageCMAListNew(PostImplementationModel obj);
        Result<DataTable> DeleteMarketLinkageCMADetailNew(PostImplementationModel obj);
        Result<string> GetEmploymentcategoryList();
        Result<string> GetEmploymentGenerationDetail(PostImplementationModel obj);
        Result<string> GetEmploymentGenerationDetailNew(EmploymentGenerationObjectModel obj);
        Result<string> GetEmploymentGenerationList(PostImplementationModel obj);
        Result<string> GetEmploymentGenerationListNew(EmploymentGenerationObjectModel obj);
        Result<string> GetEmploymentGenerationYearWiseListNew(EmploymentGenerationObjectModel obj);
        Result<DataTable> DeleteEmploymentGenerationDetail(PostImplementationModel obj);
        Result<DataTable> DeleteEmploymentGenerationDetailNew(PostImplementationModel obj);

        Result<DataTable> SaveEmploymentGenerationDetail(PostImplementationModel obj);
        Result<DataTable> SaveEmploymentGenerationDetailNew(EmploymentGenerationObjectModel obj);
        Result<string> GetGhgEmissionGoatList(PostImplementationModel obj);
        Result<DataTable> DeleteGhgEmissionGoatDetail(PostImplementationModel obj);


        #endregion

        Result<string> GetCBOCode(CBOAPIModel obj);
        #region report
        Result<string> GetCBORegisteredUserFormDetail(CBOReportFilterDetail obj, string authToken);

        Result<string> GetCancelComponentDetail(CBOReportFilterDetail obj, string authToken);
        Result<string> GetCBOPendingDocumentReportDetail(CBOReportFilterDetail obj, string authToken);
        Result<string> GetOverallShareHolderCBODetail(CBOReportFilterDetail obj, string authToken);
        #endregion
        Result<DataTable> GetFinancialYearList();
        Result<DataTable> InsertFPPSectionThreeKeyComponentsDetails(FPPSectionThree obj);
        Result<DataTable> GetBusinessActivityLabelListDropDown();
        Result<DataTable> GetRetenderReasonList();
        Result<DataTable> ProcurementSubDropDownList(ProcurementSubDropDownList obj);
        Result<string> GetFppsectionthreeviewverification(CommonModelforFPP obj);
        Result<string> GetProcurementSubmitVerification(CommonModelforFPP obj);

        #region
        Result<DataTable> GetCbodashboarddata(CbodashboarddataModel obj, string authToken);
        #endregion

        Result<DataTable> GetTotalCBO();
        Result<string> GetPropsalCBORegisteredUserDetail(PostImplementationModel obj, string authToken);

        #region CBO Report
        Result<string> GetCBODeskDesignationPendingReportDetail(CBOReportFilterDetail obj, string authToken);
        #endregion
        Result<DataTable> GetEquipmentList();
        Result<DataTable> GetUnitList();
        Result<DataTable> ApproveCBOFormBySuperUser(ForwardCBOForm obj, string authToken);

        Result<string> GetCSATechnologyDetail(CSATechnologyDetail obj);
        Result<string> GetCSATechnologyadoptedDetail(CSATechnologyDetail obj);
        Result<string> DeleteCSATechnologyadoptedDetail(CSATechnologyDetail obj);
        Result<DataTable> SaveCSATechnologyDetail(PostImplementationModel obj);
        Result<string> GetCSATechnologyName(PostImplementationModel obj);
        Result<string> GetCSATechnologyList(PostImplementationModel obj);
        Result<DataTable> DeleteCSATechnologyDetail(PostImplementationModel obj);

        Result<string> GetMonthData();
        Result<string> GetYearData();

        Result<string> GetcboRegistrationDetails(string userid);
        string GetMarketLinkageType();
        Result<DataTable> InsertFPPSectionThreePhase1Details(FPPSectionThreePhase1Save obj);
        Result<DataTable> InsertFPPSectionThreePhase2Details(FPPSectionThreePhase2Save obj);
        Result<DataTable> InsertFPPSectionThreePhase3Details(FPPSectionThreePhase3Save obj);
        Result<DataTable> InsertFPPSectionThreePhase4Details(FPPSectionThreePhase4Save obj);
        Result<DataTable> InsertFPPSectionThreePhase5Details(FPPSectionThreePhase5Save obj);
        Result<DataTable> InsertFPPSectionThreePhase6Details(FPPSectionThreePhase6Save obj);
        Result<string> GetGHGgoatRearingdetails(PostImplementationModel obj);
        Result<string> GetGHGgoatRearingdetailsDropdown();
        Result<DataTable> saveGHGgoatRearingdetails(PostImplementationModel obj);
        Result<string> GetMarketLinkageCMAReport(PostImplementationReport obj, string authToken);
        Result<string> GetCSATechnologyReport(CSATechnologyDetail obj, string authToken);
        Result<string> GetRenewableEnergySourceInfrastReport(PostImplementationReport obj, string authToken);
        Result<string> GetRenewableEnergyList(PostImplementationModel obj);
        Result<string> GetRenewableEnergyListNew(PostImplementationModel obj);
        Result<DataTable> DeleteRenewableEnergyDetail(PostImplementationModel obj);
        Result<DataTable> DeleteRenewableEnergyDetailNew(PostImplementationModel obj);

        Result<string> GetFinanceReport(PostImplementationReport obj, string authToken);
        Result<string> GetFarmerReachReport(PostImplementationReport obj, string authToken);
        Result<string> GetEmploymentGenerationReport(PostImplementationReport obj, string authToken);
        Result<string> GetMarketLinkagePPMapReport(PostImplementationReport obj, string authToken);
        Result<string> GetNewMarketLinkagePPMapReport(PostImplementationReport obj, string authToken);
        Result<string> GetPPWarehouseReport(PostImplementationReport obj, string authToken);
        Result<string> GetDecentralizedWarehousingReport(PostImplementationReport obj, string authToken);
        Result<string> GetCIIReport(PostImplementationReport obj, string authToken);
        Result<string> GetGHGvaluechainReport(GHGvaluechainReport obj);
        Result<DataTable> getRIUListDetails();
        Result<DataTable> GetProcurementReport(EslipReportModel obj, string authToken);
        #region district wise report
        Result<string> GetDistrictWiseCBOUserFormReportData(CbodashboarddataModel obj, string authToken);
        #endregion
        Result<string> GetKPIReport(CbodashboarddataModel obj, string authToken);
        Result<string> GetCBOUserWiseFormStatusData(CBOGEOTaggingModel obj);
        Result<string> GetMNEIndicatorCount(mneModel obj, string authToken);
        Result<DataTable> GetDistrictAndCBODetails(CboAndDistrictDetails obj);
        Result<string> GetKPICBOLevelReport(CbodashboarddataModel obj, string authToken);
        Result<DataTable> DeleteProposedobjective(ProposedobjectiveModel obj);
        Result<DataTable> DeleteAgriProduceAggregation(AgriProduceAggregationModel obj);
        Result<DataTable> DeleteQualityParametersofAgriProduce(QualityofAgriProduceModel obj);
        Result<DataTable> DeleteFppSectionFiveBudgetDetails(SubProjectBudgetModel obj);
        Result<string> GetRIUKPIReport(CbodashboarddataModel obj, string authToken);
        Result<string> getFPPSectionThreeBusinessActivityApprovalDetails(FPPSectionThree obj);
        Result<string> GetGrantWiseReport(CbodashboarddataModel obj, string authToken);
        Result<string> getGrantwiseReportCBOwise(CbodashboarddataModel obj, string authToken);
        Result<DataTable> ProcurementApprovedSubComponentDropDownList(ProcurementApprovedSubComponentDropDownModel obj);
        Result<DataTable> GetProcurementTenderList(ProcurementtendorlistModel obj);
        Result<DataTable> DeleteProcurementTender(ProcurementStagesModel obj);
        Result<DataTable> FormwardCBOProcurementFormDetail(CBOFormActionModel obj, string authToken);
        Result<DataTable> RevertedCBOProcurementFormDetail(CBOFormActionModel obj, string authToken);
        Result<DataTable> DeleteBusinessActivityComponent(BusinessActivitiesComponenetsModel obj);
        Result<string> GetProgressReportLabelList(ProgressReportModel obj);
        Result<string> GetProgressReportBillDetailList(ProgressReportModel obj);
        Result<string> GetProgressReportBillDataList(CBOAPIModel obj);
        Result<string> GetProgressReportWorkType(DropdownModel obj);
        Result<string> GetProgressReportTenderListData(DropdownModel obj);
        Result<DataTable> InsertProgressReportDetail(ProgressReportModel obj);
        Result<DataTable> UpdateProgressReportDetail(ProgressReportModel obj);
        Result<DataTable> DeleteProgressReport(ProgressReportModel obj);
        Result<string> GetProgressReportDetailList(ProgressReportModel obj);
        Result<string> GetProgressReportDataByID(ProgressReportModel obj);
        Result<DataTable> FormwardCBOProgressReportFormDetail(CBOFormActionModel obj, string authToken);
        Result<DataTable> RevertedProgressReportFormDetail(CBOFormActionModel obj, string authToken);
        Result<string> GetProjectImplementationReportDetails(ProjectImplementationReportModel obj, string authToken);
        Result<string> GetProjectImplementationReportCBODetails(ProjectImplementationReportModel obj, string authToken);
        Result<string> GetProjectImplementationPlanningReportDetails(ProjectImplementationPlanningReportModel obj, string authToken);
        Result<string> GetCboWiseActualDatesForProjectImplementation(ProjectImplementationPlanningReportModel obj);
        Result<string> InsertUpdateStagesOfActionForProjectConstruction(ProjectSteps obj);
        Result<string> GetProgressMonitoringReport(ProgressMonitoringReportModel obj);
        Result<string> GetDiuWiseCBOCurrentProgressReport(SocialInclusionReportObjectModel obj);
        Result<ProcurementDashboardChartsModel> GetProcurementDashboardDetails(ProcurementDashboardParamsModel obj);
        Result<WorldBankTrackingDashboardChartsModel> GetWorldBankTrackingDashboardData(WorldBankTrackingDashboardParamsModel obj);
        Result<CBOAuditDashboardChartsModel> GetCBOAuditDashboardDetails(CBOAuditDashboardParamsModel obj);
        Result<DataTable> GetProcurementDashboardReportAndCounts(ProcurementDashboardParamsModel obj);
        Result<DataTable> GetWorldBankTrackingReport(WorldBankTrackingReportParamsModel obj);
        Result<DataTable> GetCBODetailsForProcurementDashboard(ProcurementDashboardParamsModel obj);
        Result<DataTable> GetCBODetailsForStorageCapacityDashboard(ProcurementDashboardParamsModel obj);
        Result<string> GetCBODetailsForStorageCapacityDashboardMobile(ProcurementDashboardParamsModel obj);
        Result<string> GetInspectionReportDetails(InspectionReportObjectModel obj);
        Result<string> GetDIUWiseInspectionReport(InspectionReportObjectModel obj);
        Result<ExpenditureAnalysisDashboardData> GetExpenditureAnalysisDashboardDetails(ExpenditureAnalysisDashboardModel obj);
        Task<Result<CBODashboardChartsModel>> GetPublicCBODashboardChartData(CBODashboardChartParamsModel obj);
        Task<Result<List<ReportWizardDataModel>>> GetReportWizardData(ReportWizardParamsModel obj);
        Task<Result<StorageCapacityDashboardData>> GeStorageCapacityDashboardData(StorageCapacityParamsModel obj);
        Result<string> GetGeometry(GeometryModel obj);
        Result<DataTable> UploadExcelData(IFormCollection form);
        Result<string> GetShareholderDetails(UserDetail obj);
        Result<string> GetBoardOfDirectorsDetails(UserDetail obj);
        Result<DataTable> DeleteShareholder(ShareholderOrBoDModel obj);
        Result<DataTable> DeleteBoardOfDirector(ShareholderOrBoDModel obj);
        Result<string> GetCboProposalsanctionDetails(string id);
        Task<Result<string>> ReadBankAccountStatementFiles();
        Task<Result<string>> GetCBOBankAccountSatementDetails(CBOBankStatementModel cboBankStatementModel);
        Task<Result<DataTable>> UpdateMailMetaData(MailMetadata mailMetadata);
        Result<string> GetCBODetailsByCBONumberOrId(cbodetails obj);
        Result<DataTable> getDIUListDetails(DIUDropdown obj);
        Result<string> GetCBOLevelProjectImplementationReportDetails(ProjectImplementationReportModel obj, string authToken);
        Result<string> GetProcurementTednerComponentDetails(ProcurementTenderComponentDetails obj);
        Result<string> GetProcurementCBOFormForwardDetaildata(CBOFormActionModel obj);
        Result<DataTable> GetProcurementDistrictWiseCBOReport(ProcurementDistrictWiseCBOReport obj, string authToken);

        public Result<string> GetCboDetailsforTraining(cbodetails obj, string authToken);
        public Result<string> GetCboformlistDetails(cbodetails obj, string authToken);

        public Result<string> GetCBOApplicationCheckList(CBOApplicationCheckListModel obj);
        public Result<string> GetTurnoverfrombusinessList(CBOApplicationCheckListModel obj);
        public Result<string> DeleteTurnoverfrombusinessList(CBOApplicationCheckListModel obj);
        public Result<string> GetCBOAgriculturalproducedetailsList(CBOApplicationCheckListModel obj);
        public Result<string> DeleteCBOAgriculturalproducedetailsList(CBOApplicationCheckListModel obj);
        public Result<DataTable> AddUpdateCBOApplicationCheckList(CBOApplicationCheckListModel obj);


        Result<string> GetESlipDefaultCBODetails(CBOCommonDetails obj);
        Result<string> getESlipPaymentofNature();
        Result<string> GetESlipTenderListData(DropdownModel obj);
        Result<DataTable> saveESlipDetails(EslipModel obj);
        Result<DataTable> saveBankRealisationDate(EslipBankRealisationDateModel obj);
        Result<string> GetESlipDataList(DropdownModel obj);
        Result<string> GetEslipforView(EslipModel obj);
        //string GetDownloadEslipforView(EslipModel obj);
        Task<string> GetDownloadEslipforView(EslipModel obj);
        Result<DataTable> InsertProcurementStagesDetailsScrutityActivityLevel(ProcurementStagesModel obj);
        Result<string> GetCropWiseReport(CBOAPIModel obj);
        Result<string> GetCropWiseCBOList(CropwiseCBOListModel obj);
        Result<string> GetComponentCategoryList();
        Result<string> GetComplianceReasonList();
        Result<string> GetLabourHealthSafetyPracticeList();
        Result<string> GetCSATechnologiesAdoptedList();
        Result<string> GetJustificationComponentsList();
        Result<string> GetComponentcategoryWiseReport(CBOAPIModel obj);
        Result<string> GetComponentcategoryWiseReportCBOList(ComponentwiseCBOListModel obj);
        Result<string> GetCBOProfileDetails(cbodetails obj);
        Result<string> GetCBOStatusList(cbodetails obj);
        Result<DataTable> GetCBODetailsForCBOProfile(CbodashboarddataModel obj, string authToken);
        Result<DataTable> UpdateLatLongFPPSectionThreePhase2Details(FPPSectionThreePhase2Save obj);
        Result<string> GetProcurementStatusReport(ProcurementStatusRequestModel obj);
        Result<string> GetOrgStructureList();
        Result<DataTable> InsertProgressReportDetailApp(ProgressReportModel obj);
        Result<string> GetProcurementReportData(ProcurementReportModel obj);
        Result<string> GetCBOListForSuperUser(CBOListFilter obj, string authToken);
        Result<string> GetLoginUserDetails(UserDetails obj);
        Result<string> GetCBOExitDetails(UserDetails obj);
        Result<string> GetEslipReportData(EslipReportModel obj);
        Result<string> GetDashboardURL(string dashboardName);
        Result<DataTable> GetCBODetails(CbodashboarddataMobileModel obj,string authToken);
        Result<string> GetProcurementTenderDetail(ProcurementReportModel obj);
        Result<DataTable> InsertInspectionReportDetail(InspectionReportModel obj);
        Result<DataTable> AddCommentsOnInspectionReport(InspectionReportModel obj);
        Result<DataTable> OtherInsertInspectionReportDetail(OtherInspectionReportModel obj);
        Result<string> GetInspectionReportDetailList(InspectionReportModel obj);
        Result<string> GetOtherInspectionReportDetailList(OtherInspectionReportModel obj);
        Result<string> GetInspectedByList(string ImplementationUnit);
        Result<string> GetInspectionReportTenderList(InspectionReportModel obj);
        List<InspectionUserRole> GetInspectionReportUserRole();
        Result<DataTable> DeleteEslipDetails(long id);
        Result<string> CheckEslipExists(long id);
        pendingListModel ApplicationsPendingListCount(string userId);
        List<SectionWiseScrutinyActivityModel> GetSectionWiseScrutinyActivityApp(CBOFormActionModel obj, string authToken);
        Result<string> LastUpdatedReport(LastUpdatedRequestModel lastUpdatedObj);
        Result<string> GetDocumentPendencyFormRoles(DocumentPendencyRequestModel documentPendencyObj);
        Result<string> GetDocumentPendencyData(DocumentPendencyRequestModel obj, string authToken);
        Result<DataTable> DeletecboCropproductionDetails(CBOCropProductionShareholdersDetailModel obj);
        Result<string> GetCBOWiseMnEIndicators(CbodashboarddataModel obj, string authToken);
        Result<string> GetDatsList();

        Result<string> GetCIIAmonutDetails(Tranche1Model obj);

        Result<string> GetSocialInclusionReportDetails(SocialInclusionReportObjectModel obj);
        Result<string> GetMnEFinanceMasterDetailNew(PostImplementationModel obj);
        Result<DataTable> SaveFinanceDetailNew(PostImplementationModel obj);
        Result<string> GetFinanceListNew(PostImplementationModel obj);
        Result<DataTable> DeleteFinanceDetailNew(PostImplementationModel obj);
        Result<string> GetFinanceBankMasterDetail();


        Result<string> GetCSATechnologyDetailNew(CSATechnologyDetail obj);
        Result<string> GetCSATechnologyadoptedDetailNew(CSATechnologyDetail obj);
        Result<string> DeleteCSATechnologyadoptedDetailNew(CSATechnologyDetail obj);
        Result<DataTable> SaveCSATechnologyDetailNew(PostImplementationModel obj);
        Result<string> GetCSATechnologyListNew(PostImplementationModel obj);
        Result<DataTable> DeleteCSATechnologyDetailNew(PostImplementationModel obj);
        Result<string> GetPPWarehouseDetail(PostImplementationModel obj);
        Result<string> GetDecentralizedWarehousingDetail(PostImplementationModel obj);
        Result<DataTable> SavePPWarehouseDetail(PostImplementationModel obj);
        Result<DataTable> SaveDecentralizedWarehousingDetail(PostImplementationModel obj);
        Result<string> GetPPWarehouseList(PostImplementationModel obj);
        Result<string> GetDecentralizedWarehousingList(PostImplementationModel obj);
        Result<DataTable> DeletePPWarehouseDetail(PostImplementationModel obj);
        Result<DataTable> DeleteDecentralizedWarehousingDetail(PostImplementationModel obj);
        
        
        Result<string> GetCIIFormDetail(CIIFormDetail obj);
        Result<DataTable> SaveCIIFormDetail(PostImplementationModel obj);        
        Result<string> GetCIIFormList(PostImplementationModel obj);
        Result<DataTable> DeleteCIIFormDetail(PostImplementationModel obj);

        Result<string> GetApprovedCBOList(CBOWiseProgressModel obj);
        Result<DataTable> SaveCBoWiseCurrentProgressDetail(CBOWiseProgressModel obj);
        Result<string> GetCBoWiseCurrentProgressDetail(CBOWiseProgressModel obj);
        Result<DataTable> DeleteCBOCurrentProgressData(CBOWiseProgressDetail obj);

        Result<DataTable> SaveAvailabilityOfStorageDetails(CBOStorageAvailability obj);

        Result<string> GetStorageAvailabilityDetails(CBOStorageAvailability obj);

        Result<string> GetStorageAvailabilityCropDetails(CBOStorageAvailability obj);
        Result<DataTable> DeleteStorageAvailabilityCrop(CBOStorageAvailability obj);

        Result<DataTable> DeleteStorageAvailabilityDetails(CBOStorageAvailability obj);
        Result<string> GetTenderEslipVSRABillReportData(CboAndDistrictDetails obj);
        Result<string> GetCertificateList();

        Result<DataTable> SaveTechnicalServiceAgencyDetails(TechnicalServiceAgency obj);
        Result<string> GetTechnicalServiceAgencyDetailsList(TechnicalServiceAgency obj);
        Result<string> GetContractDetails(TechnicalServiceAgency obj);
        Result<DataTable> DeleteContractDetails(TechnicalServiceAgency obj);
        Result<DataTable> DeleteTechnicalServiceDetails(TechnicalServiceAgency obj);

        Result<string> GetTechnicalServiceAgencyReportData(TechnicalServiceAgency obj);
        Result<string> GetAssessmentList(TechnicalServiceAgency obj);

        Result<string> GetCboFinanceDetailsReportData(cboFinanceDetailsReportModel obj);

        Result<string> GetCBODetailType(DropdownModel obj);
        Result<string> GetMarketSurplusMajoCropDetail(MrketSurPlusMajoCropData obj);
        Result<DataTable> SaveLoanProcessTrackingDetail(LoanProcessTrackingData obj);
        Result<string> GetCBOWiseLoanProcessTrackingDetail(LoanProcessTrackingData obj);
        Result<string> GetLoanProcessTrackingReportData(LoanProcessTrackingData obj);

        Result<string> GetCBOReviewDashboardData(CBOReviewDashboardModel obj, string authToken);

        Result<string> GetInfrastructureList();
        Result<string> GetFinancialMonthdetails();

        Result<DataTable> SavePPMapMonthlyDetails(PPMapMonthlyDetails obj);

        Result<string> GetPPMapMonthlyDetailsList(PPMapMonthlyDetails obj);

        Result<DataTable> DeletePPMapMonthlyDetails(PPMapMonthlyDetails obj);

        Result<string> GetPPMapMonthlyReportCropDetails(PPMapMonthlyReportModel obj);

        Result<string> GetCropWiseCBODetails(PPMapMonthlyReportModel obj);

        Result<string> GetUniqueCBOCropDetails(PPMapMonthlyReportModel obj);

        Result<string> PPMapDistrictWiseCBOCount(PPMapMonthlyReportModel obj);

        Result<string> GetPublicPPMapMonthlyChartData();

        Result<string> GetBidderReport(BidderReportModel obj);

        Result<DataTable> GetCIIApprovedSubProjectList();

        Result<string> GetDIUWiseCBOStatusReportData(DIUWiseCBOStatusModel obj, string authToken);

        Result<DataTable> SaveExitPolicyDetails(CBOExitPolicyModel obj);

        Result<string> GetExitPolicyDetails(CBOExitPolicyModel obj);

        Result<DataTable> GetExitPolicyCBOList(CboExitPolicyListModel obj);

        Result<DataTable> GetExitPolicyReportData(CBOExitPolicyReport obj);

        Result<string> GeCBOSanctionDetailsReport(DIUWiseCBOStatusModel obj, string authToken);

        Result<string> GetCBOExitPolicyReportCBOList(CBOExitPolicyReportModel obj);
        Result<string> GetCBOExitPolicyDIUReasonCrud(CBOExitPolicyReportModel obj);

        Result<string> GetReleaseDaysAndMonthWiseTrancheReport(TrancheReportModel obj);

        Result<string> GetCBOMNEFormTrackingDetails(CBOMNEFormTrackingModel obj);
        Result<string> GetCBOWiseMNEFormTrackingDetails(CBOMNEFormTrackingModel obj);

        Result<string> GetPendingDeskWiseSectionDetail(DeskWiseSectionDetail obj, string authToken);
        Result<string> GetCBOWiseReportDetail(ApprovedCBOReportModel obj);
        Result<string> GetPIUWiseTrancheReportDetail(PIUWiseTrancheReportModel obj);
        Result<string> GetBuyerWiseCBOReportDetails(BuyerWiseCBOReportModel obj);
        Result<string> GetBuyerWiseTotalEntryDetails(BuyerWiseCBOReportModel obj);
        Result<string> GetBuyerWiseUniqueEntryDetails(BuyerWiseCBOReportModel obj);

        Result<string> GetSuccessStoryWarehouseMaster();
        Result<string> GetSuccessStorySpecilityMaster();
        Result<string> GetSuccessStoryCertificationMaster();
        Result<string> GetSuccessStoryAutoFatchDetails(CBOSuccessStryModel obj);

        Result<DataTable> SaveSuccessStoryDetails(CBOSuccessStryModel obj);
        Result<string> GetSuccessStoryDetails(CBOSuccessStryModel obj);

        Result<string> GetSuccessStoryCBOList(CBOSuccessStryModel obj);

        Result<DataTable> SuccessStoryStausUpdate(CBOSuccessStryModel obj);

        Result<string> GetLandingPageSuccessStoryCBODetails();
        Result<string> GetSocialInclusionData(SocialInclusionData obj);
        Result<string> GetSocialInclusionReportData(SocialInclusionData obj);
        Result<string> GetDIUWsieCBOFirDetails(DIUWiseCBOFirDetailModel obj);
        Result<DataTable> SaveDIUWiseCBOFirDetails(DIUWiseCBOFirDetailModel obj);
        Result<DataTable> UpdateFIRHoldLiveDetails(CBOFirDetailModel obj);
        Result<string> GetSocialTribalInfoData(SocialTribalData obj);
        Result<string> GetCBOWiseProcurementLog(CBOLogsModel obj);
        Result<string> GetCBOChangesRequest(CBOChangesRequestModel obj);
        Result<DataTable> SaveCBOChangesRequest(CBOChangesRequestModel obj);
        Result<DataTable> DeleteCBOChangesRequest(CBOChangesRequestModel obj);

        Result<string> GetCBOCurrentStatusDetails(CBOCurrentStatusModel obj);

        Result<string> SaveAudit2DocumentDetailFromDIUExitPolicyReport(Audit2DocumentDetails obj);

    }
}
