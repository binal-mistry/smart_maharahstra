using CBOModule.Areas.CBO.Models;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Interface
{
    public interface ICBOFPPAPIList
    {
        #region Section 1
        #region General information Master Data
        Result<string> GetGeneralinformationMasterData(GeneralinformationModel obj);
        Result<DataTable> AddGeneralinformationMasterData(GeneralinformationModel obj);
        Result<DataTable> UpdateGeneralinformationMasterData(GeneralinformationModel obj);
        Result<DataTable> DeleteGeneralinformationMasterData(GeneralinformationModel obj);
        #endregion

        #region About Registration Organization Master Data

        Result<string> GetOrganizationtypeMaster();
        Result<string> GetAboutRegistrationOrganizationMasterData(AboutRegistrationOrganizationModel obj);
        Result<DataTable> AddAboutRegistrationOrganizationMasterData(AboutRegistrationOrganizationModel obj);
        Result<DataTable> UpdateAboutRegistrationOrganizationMasterData(AboutRegistrationOrganizationModel obj);
        Result<DataTable> DeleteAboutRegistrationOrganizationMasterData(AboutRegistrationOrganizationModel obj);
        #endregion

        #region Details Board Memebers Master Data

        Result<string> GetSocialcategoryMaster();
        Result<string> GetDetailsBoardMemebersMasterData(DetailsBoardMemebersModel obj);
        Result<DataTable> AddDetailsBoardMemebersMasterData(DetailsBoardMemebersModel obj);
        Result<DataTable> UpdateDetailsBoardMemebersMasterData(DetailsBoardMemebersModel obj);
        Result<DataTable> DeleteDetailsBoardMemebersMasterData(DetailsBoardMemebersdatalist obj);
        #endregion

        #region Training Details Master Data
        Result<string> GetTrainingDetailsMasterData(TrainingDetailsModel obj);
        Result<DataTable> AddTrainingDetailsMasterData(TrainingDetailsModel obj);
        Result<DataTable> UpdateTrainingDetailsMasterData(TrainingDetailsModel obj);
        Result<DataTable> DeleteTrainingDetailsMasterData(TrainingDetailsModel obj);
        #endregion

        #region Share holders Details CBO MasterData
        Result<string> GetShareholdersDetailsCBOMasterData(ShareholdersDetailsCBOModel obj);
        Result<DataTable> AddShareholdersDetailsCBOMasterData(ShareholdersDetailsCBOModel obj);
        Result<DataTable> UpdateShareholdersDetailsCBOMasterData(ShareholdersDetailsCBOModel obj);
        Result<DataTable> DeleteShareholdersDetailsCBOMasterData(ShareholdersDetailsCBOModel obj);
        #endregion

        #region Other Participating Details CBO Master Data
        Result<string> GetOtherParticipatingDetailsCBOMasterData(OtherParticipatingDetailsCBOModel obj);
        Result<DataTable> AddOtherParticipatingDetailsCBOMasterData(OtherParticipatingDetailsCBOModel obj);
        Result<DataTable> UpdateOtherParticipatingDetailsCBOMasterData(OtherParticipatingDetailsCBOModel obj);
        Result<DataTable> DeleteOtherParticipatingDetailsCBOMasterData(OtherParticipatingDetailsCBOModel obj);
        #endregion

        #region  Movable Immovable Property Details Organization Master Data
        Result<string> GetMovableImmovablePropertyDetailsOrganizationMasterData(MovableImmovablePropertyDetailsOrganizationModel obj);
        Result<DataTable> AddMovableImmovablePropertyDetailsOrganizationMasterData(MovableImmovablePropertyDetailsOrganizationModel obj);
        Result<DataTable> UpdateMovableImmovablePropertyDetailsOrganizationMasterData(MovableImmovablePropertyDetailsOrganizationModel obj);
        Result<DataTable> DeleteMovableImmovablePropertyDetailsOrganizationMasterData(MovableImmovablePropertyDetailsOrganizationModel obj);
        #endregion

        #region  Licenses Obtained CBO Details Master Data
        Result<string> GetLicensesObtainedCBODetailsMasterData(LicensesObtainedCBODetailsModel obj);
        Result<DataTable> AddLicensesObtainedCBODetailsMasterData(LicensesObtainedCBODetailsModel obj);
        Result<DataTable> UpdateLicensesObtainedCBODetailsMasterData(LicensesObtainedCBODetailsModel obj);
        Result<DataTable> DeleteLicensesObtainedCBODetailsMasterData(LicensesObtainedCBODetailsModel obj);
        #endregion

        #region  Ongoing Farmers Business CBO Details Master Data
        Result<string> GetOngoingFarmersBusinessCBODetailsMasterData(OngoingFarmersBusinessCBODetailsModel obj);
        Result<DataTable> AddOngoingFarmersBusinessCBODetailsMasterData(OngoingFarmersBusinessCBODetailsModel obj);
        Result<DataTable> UpdateOngoingFarmersBusinessCBODetailsMasterData(OngoingFarmersBusinessCBODetailsModel obj);
        Result<DataTable> DeleteOngoingFarmersBusinessCBODetailsMasterData(OngoingFarmersBusinessCBODetailsModel obj);
        #endregion

        #region  Annual Turnover CBO Master Data
        Result<string> GetAnnualTurnoverCBOMasterData(AnnualTurnoverCBOModel obj);
        Result<DataTable> AddAnnualTurnoverCBOMasterData(AnnualTurnoverCBOModel obj);
        Result<DataTable> UpdateAnnualTurnoverCBOMasterData(AnnualTurnoverCBOModel obj);
        Result<DataTable> DeleteAnnualTurnoverCBOMasterData(AnnualTurnoverCBOModel obj);
        #endregion
        #endregion

        #region Section 2
        #region Major Crops Details Selected sub Project Master Data
        Result<string> GetMajorCropsDetailsSelectedsubProjectMasterData(MajorCropsDetailsSelectedsubProjectModel obj);
        Result<DataTable> AddMajorCropsDetailsSelectedsubProjectMasterData(MajorCropsDetailsSelectedsubProjectModel obj);
        Result<DataTable> UpdateMajorCropsDetailsSelectedsubProjectMasterData(MajorCropsDetailsSelectedsubProjectModel obj);
        Result<DataTable> DeleteMajorCropsDetailsSelectedsubProjectMasterData(MajorCropsDetailsSelectedsubProjectModellist obj);
        #endregion

        #region Details Agro Produce Aggregated Sold By CBO Master Data
        Result<string> GetDetailsAgroProduceAggregatedSoldByCBOMasterData(DetailsAgroProduceAggregatedSoldByCBOModel obj);
        Result<DataTable> AddDetailsAgroProduceAggregatedSoldByCBOMasterData(DetailsAgroProduceAggregatedSoldByCBOModel obj);
        Result<DataTable> UpdateDetailsAgroProduceAggregatedSoldByCBOMasterData(DetailsAgroProduceAggregatedSoldByCBOModel obj);
        Result<DataTable> DeleteDetailsAgroProduceAggregatedSoldByCBOMasterData(DetailsAgroProduceAggregatedSoldByCBOModel obj);
        #endregion

        #region Existing Value Chain key crops Master Data
        Result<string> GetExistingValueChainkeycropsMasterData(ExistingValueChainkeycropsModel obj);
        Result<DataTable> AddExistingValueChainkeycropsMasterData(ExistingValueChainkeycropsModel obj);
        Result<DataTable> UpdateExistingValueChainkeycropsMasterData(ExistingValueChainkeycropsModel obj);
        Result<DataTable> DeleteExistingValueChainkeycropsMasterData(ExistingValueChainkeycropsModel obj);
        #endregion
        #endregion


        #region Section 4 Sub Project Implementation Plan 
        #region Implementation Key Activities Proposed Under Sub Project Master Data
        Result<string> GetImplementationKeyActivitiesProposedUnderSubprojectMasterData(ImplementationKeyActivitiesProposedUnderSubprojectModel obj);
        Result<DataTable> AddImplementationKeyActivitiesProposedUnderSubprojectMasterData(ImplementationKeyActivitiesProposedUnderSubprojectModel obj);
        Result<DataTable> UpdateImplementationKeyActivitiesProposedUnderSubprojectMasterData(ImplementationKeyActivitiesProposedUnderSubprojectModel obj);
        Result<DataTable> DeleteImplementationKeyActivitiesProposedUnderSubprojectMasterData(ImplementationKeyActivitiesProposedUnderSubprojectModel obj);
        #endregion
        #endregion

        #region Section 7 
        #region SOCIAL ACTION PLAN 
        Result<string> GetSocialActionPlanMasterData(SocialActionPlanModel obj);
        Result<DataTable> AddSocialActionPlanMasterData(SocialActionPlanModel obj);
        #endregion
        #endregion
        #region section 8
        Result<string> GetAgricultureSubprojectMasterData(AgricultureSubProjectPracticeModel obj);
        Result<DataTable> SaveAgricultureSubprojectDetail(AgricultureSubProjectPracticeModel obj);
        Result<string> GetEnvironmentalComplianceMasterData(EnvironmentalComplianceMasterDetail obj);
        Result<DataTable> SaveEnvironmentalComplianceDetail(EnvironmentalComplianceMasterDetail obj);
        Result<string> GetEnvironmentalSafeguardMasterData(EnvironmentalSafeguardMasterDetail obj);
        Result<DataTable> SaveEnvironmentalSafeguardDetail(EnvironmentalSafeguardMasterDetail obj);
        #endregion

        #region legal compliance
        Result<string> GetLegalCompliaceMasterData(LegalComplianceModel obj);
        Result<DataTable> SaveLegalComplianceDetail(LegalComplianceModel obj);
        #endregion
        public Result<string> Getcheckfppsectiondetails(string userid);
        public Result<string> GetcheckProcurementdetails(string userid);
        Result<DataTable> DeleteDetailsShareholdersDetailsCBOMasterData(shareholdersdetailscbomaster obj);
        Result<DataTable> DeleteLicensesObtainedCBODetailsMasterData(LicensesObtainedCBODetailslist obj);
        Result<string> GetCropProductionMasterData();
        Result<DataTable> AddProductionCropsDetails(ProductionCropsDetailsModel obj);
        Result<DataTable> DeleteProductionCropsDetails(ProductionCropsDetailsModel obj);
        Result<string> GetProductioncropsDetailsList(ProductionCropsDetailsModel obj);
    }
}
