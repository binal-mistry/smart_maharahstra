using MasterMS.Areas.Master.Models;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Interface
{
    public interface ICMSDashboard
    {
        #region Banner Master Data
        Result<string> FetchBannerMasterData(BannerMasterModel obj);
        Result<DataTable> AddBannerMasterData(BannerMasterModel obj);
        Result<DataTable> UpdateBannerMasterData(BannerMasterModel obj);
        Result<DataTable> DeleteBannerMasterData(BannerMasterModel obj);
        #endregion

        #region Value Chain Master Data
        Result<string> FetchValueChainMasterData(ValueChainMasterModel obj);
        Result<DataTable> AddValueChainMasterData(ValueChainMasterModel obj);
        Result<DataTable> UpdateValueChainMasterData(ValueChainMasterModel obj);
        Result<DataTable> DeleteValueChainMasterData(ValueChainMasterModel obj);
        #endregion

        #region Implementing Agency Master Data
        Result<string> FetchAgencyMasterData(AgencyMasterModel obj);
        Result<DataTable> AddAgencyMasterData(AgencyMasterModel obj);
        Result<DataTable> UpdateAgencyMasterData(AgencyMasterModel obj);
        Result<DataTable> DeleteAgencyMasterData(AgencyMasterModel obj);
        #endregion

        #region External Links Master Data
        Result<string> FetchExternalLinkMasterData(ExternalLinkMasterModel obj);
        Result<DataTable> AddExternalLinkMasterData(ExternalLinkMasterModel obj);
        Result<DataTable> UpdateExternalLinkMasterData(ExternalLinkMasterModel obj);
        Result<DataTable> DeleteExternalLinkMasterData(ExternalLinkMasterModel obj);
        #endregion

        #region Feedback
        Result<string> FetchFeedbackMasterData(FeedbackMasterModel obj);
        Result<DataTable> AddFeedbackMasterData(FeedbackMasterModel obj);
        Result<DataTable> UpdateFeedbackMasterData(FeedbackMasterModel obj);
        Result<DataTable> DeleteFeedbackMasterData(FeedbackMasterModel obj);
        #endregion

        #region Dignitary
        Result<string> FetchDignitaryMasterData(DignitaryMasterModel obj);
        Result<DataTable> AddDignitaryMasterData(DignitaryMasterModel obj);
        Result<DataTable> UpdateDignitaryMasterData(DignitaryMasterModel obj);
        Result<DataTable> DeleteDignitaryMasterData(DignitaryMasterModel obj);
        #endregion

        #region Success Story
        Result<string> FetchSuccessStoryMasterData(SuccessStoryMasterModel obj);
        Result<DataTable> AddSuccessStoryMasterData(SuccessStoryMasterModel obj);
        Result<DataTable> UpdateSuccessStoryMasterData(SuccessStoryMasterModel obj);
        Result<DataTable> DeleteSuccessStoryMasterData(SuccessStoryMasterModel obj);
        #endregion

        #region Market Intelligence & Risk Integration
        Result<string> FetchIntelligenceMasterData(IntelligenceMasterModel obj);
        Result<DataTable> AddIntelligenceMasterData(IntelligenceMasterModel obj);
        Result<DataTable> UpdateIntelligenceMasterData(IntelligenceMasterModel obj);
        Result<DataTable> DeleteIntelligenceMasterData(IntelligenceMasterModel obj);
        #endregion

        #region Photo Gallary Master
        Result<string> FetchPhotoGalleryMasterData(PhotoGalleryMasterModel obj);
        Result<DataTable> AddPhotoGalleryMasterData(PhotoGalleryMasterModel obj);
        Result<DataTable> UpdatePhotoGalleryMasterData(PhotoGalleryMasterModel obj);
        Result<DataTable> DeletePhotoGalleryMasterData(PhotoGalleryMasterModel obj);
        #endregion

        #region Video Gallary Master
        Result<string> FetchVideoGalleryMasterData(VideoGalleryMasterModel obj);
        Result<DataTable> AddVideoGalleryMasterData(VideoGalleryMasterModel obj);
        Result<DataTable> UpdateVideoGalleryMasterData(VideoGalleryMasterModel obj);
        Result<DataTable> DeleteVideoGalleryMasterData(VideoGalleryMasterModel obj);
        #endregion


        #region Footer Master Data for FooterLocationandFollowOnMaster, ContactDetailsMaster
        Result<string> FetchMediaLinkDetails(MediaLinkModel obj);
        Result<DataTable> AddMediaLinkDetails(MediaLinkModel obj);
        Result<DataTable> UpdateMediaLinkDetails(MediaLinkModel obj);
        Result<DataTable> DeleteMediaLinkDetails(MediaLinkModel obj);

        Result<string> FatchContactDetails(ContactDetailsModel obj);
        Result<DataTable> AddContactDetails(ContactDetailsModel obj);
        Result<DataTable> UpdateContactDetails(ContactDetailsModel obj);
        Result<DataTable> DeleteContactDetails(ContactDetailsModel obj);
        #endregion

        #region Events Master Data
        Result<string> FetchEventDetails(EventMasterModel obj);
        Result<DataTable> AddEventDetails(EventMasterModel obj);
        Result<DataTable> UpdateEventDetails(EventMasterModel obj);
        Result<DataTable> DeleteEventDetails(EventMasterModel obj);
        #endregion

        #region Tender Master Data
        Result<string> FatchTenderAgenciesMaster(TenderMasterModel obj);
        Result<string> FetchTenderCBODistrictMaster(TenderMasterModel obj);
        Result<string> FetchTenderImplementingUnitMaster();
        Result<string> FetchTenderDetails(TenderMasterModel obj);
        Result<DataTable> AddTenderDetails(TenderMasterModel obj);
        Result<DataTable> UpdateTenderDetails(TenderMasterModel obj);
        Result<DataTable> DeleteTenderDetails(TenderMasterModel obj);
        Result<DataTable> AddTenderDocumentValidateDetails(TenderDocumentValidateModel obj);

        #endregion

        #region News letter Details
        Result<string> FetchNewsletterDetails(NewsletterMasterModel obj);
        Result<DataTable> AddNewsletterDetails(NewsletterMasterModel obj);
        Result<DataTable> UpdateNewsletterDetails(NewsletterMasterModel obj);
        Result<DataTable> DeleteNewsletterDetails(NewsletterMasterModel obj);
        #endregion

        #region Menu Master Data
        Result<string> FetchMenuMasterData(MenuMasterModel obj);
        Result<string> GetMenuMasterData(MenuMasterModel obj);
        Result<string> FetchSiteMapMasterData(MenuMasterModel obj);
        Result<DataTable> AddMenuMasterData(MenuMasterModel obj);
        Result<DataTable> UpdateMenuMasterData(MenuMasterModel obj);
        Result<DataTable> DeleteMenuMasterData(MenuMasterModel obj);
        #endregion

        #region Follow On Master
        Result<string> FetchFollowOnMasterData(FollowOnMasterModel obj);
        Result<DataTable> AddFollowOnMasterData(FollowOnMasterModel obj);
        Result<DataTable> UpdateFollowOnMasterData(FollowOnMasterModel obj);
        Result<DataTable> DeleteFollowOnMasterData(FollowOnMasterModel obj);
        #endregion

        #region Location Master
        Result<string> FetchLocationMasterData(LocationMasterModel obj);
        Result<DataTable> AddLocationMasterData(LocationMasterModel obj);
        Result<DataTable> UpdateLocationMasterData(LocationMasterModel obj);
        Result<DataTable> DeleteLocationMasterData(LocationMasterModel obj);
        #endregion

        #region Section Data
        Result<string> FetchSectionMasterData(SectionDataModel obj);
        Result<DataTable> AddSectionMasterData(SectionDataModel obj);
        Result<DataTable> UpdateSectionMasterData(SectionDataModel obj);
        Result<DataTable> DeleteSectionMasterData(SectionDataModel obj);
        #endregion

        #region About Smart Master
        Result<string> FetchAboutSmartMaster(AboutSmartModel obj);
        Result<DataTable> AddAboutSmartMaster(AboutSmartModel obj);
        Result<DataTable> UpdateAboutSmartMaster(AboutSmartModel obj);
        Result<DataTable> DeleteAboutSmartMaster(AboutSmartModel obj);
        #endregion

        #region Project Structure Master
        Result<string> FetchProjectStructureMaster(ProjectStructureModel obj);
        Result<DataTable> AddProjectStructureMaster(ProjectStructureModel obj);
        Result<DataTable> UpdateProjectStructureMaster(ProjectStructureModel obj);
        Result<DataTable> DeleteProjectStructureMaster(ProjectStructureModel obj);
        #endregion

        #region Project Steering Committee Master
        Result<string> FetchProjectSteeringCommitteeMaster(ProjectSteeringCommitteeMasterModel obj);
        Result<DataTable> AddProjectSteeringCommitteeMaster(ProjectSteeringCommitteeMasterModel obj);
        Result<DataTable> UpdateProjectSteeringCommitteeMaster(ProjectSteeringCommitteeMasterModel obj);
        Result<DataTable> DeleteProjectSteeringCommitteeMaster(ProjectSteeringCommitteeMasterModel obj);
        #endregion

        #region PCMU Team Master

        Result<string> FetchWhosWhoPagelist(PCMUTeamMasterModel obj);
        Result<string> FetchPCMUTeamMaster(PCMUTeamMasterModel obj);
        Result<DataTable> AddPCMUTeamMaster(PCMUTeamMasterModel obj);
        Result<DataTable> UpdatePCMUTeamMaster(PCMUTeamMasterModel obj);
        Result<DataTable> DeletePCMUTeamMaster(PCMUTeamMasterModel obj);
        #endregion

        #region All Tender Master         
        Result<string> GetTenderStatusMaster();
        Result<string> GetTenderFormOfContractMaster();
        Result<string> GetTenderCategoryMaster();
        Result<string> GetTenderTypeMaster();

        #endregion

        #region Press Release Master
        Result<string> FetchPressReleaseMaster(PressReleaseMasterModel obj);
        Result<DataTable> AddPressReleaseMaster(PressReleaseMasterModel obj);
        Result<DataTable> UpdatePressReleaseMaster(PressReleaseMasterModel obj);
        Result<DataTable> DeletePressReleaseMaster(PressReleaseMasterModel obj);
        #endregion

        #region News Article Master
        Result<string> FetchNewsArticleMaster(NewsArticleModel obj);
        Result<DataTable> AddNewsArticleMaster(NewsArticleModel obj);
        Result<DataTable> UpdateNewsArticleMaster(NewsArticleModel obj);
        Result<DataTable> DeleteNewsArticleMaster(NewsArticleModel obj);
        #endregion

        #region Guide Line Master
        Result<string> FetchGuideLineMaster(GuideLineModel obj);
        Result<DataTable> AddGuideLineMaster(GuideLineModel obj);
        Result<DataTable> UpdateGuideLineMaster(GuideLineModel obj);
        Result<DataTable> DeleteGuideLineMaster(GuideLineModel obj);
        #endregion

        Result<DataTable> AddFeedbackFormData(FeedbackModel obj);
        Result<string> FetchFeedbackDetails(FeedbackModel obj);

        #region Common Document Master
        Result<string> FetchMenuDetailsPageList(CommonDocumentModel obj);
        Result<string> FetchCommonDocumentMaster(CommonDocumentModel obj);
        Result<DataTable> AddCommonDocumentMaster(CommonDocumentModel obj);
        Result<DataTable> UpdateCommonDocumentMaster(CommonDocumentModel obj);
        Result<DataTable> DeleteCommonDocumentMaster(CommonDocumentModel obj);
        #endregion

        #region Common Project Component Master
        Result<string> FetchProjectComponentPageList(CommonProjectComponentModel obj);
        Result<string> FetchCommonProjectComponentMaster(CommonProjectComponentModel obj);
        Result<DataTable> AddCommonProjectComponentMaster(CommonProjectComponentModel obj);
        Result<DataTable> UpdateCommonProjectComponentMaster(CommonProjectComponentModel obj);
        Result<DataTable> DeleteCommonProjectComponentMaster(CommonProjectComponentModel obj);
        #endregion

        Result<string> FetchSiteVisitCountData(SiteVisitModel obj);
        Result<DataTable> AddSiteVisitCountData(SiteVisitModel obj);
        Result<DataTable> AddLoggedInUserCountData(SiteVisitModel obj);

        #region Infomative Master Data
        Result<string> FetchInfomativeMasterData(InfomativeMasterModel infoModel);
        Result<DataTable> AddInfomativeMasterData(InfomativeMasterModel infoModel);
        Result<DataTable> UpdateInfomativeMasterData(InfomativeMasterModel infoModel);
        Result<DataTable> DeleteInfomativeMasterData(InfomativeMasterModel infoModel);
        #endregion

        Result<string> FetchTenderCBOProposalSaction(TenderMasterModel obj);

        #region Market Reports Master
        Result<string> GetMarketReportsDetails(MarketReportModel obj);
        Result<DataTable> AddMarketReportsMaster(MarketReportModel obj);
        Result<DataTable> UpdateMarketReportsMaster(MarketReportModel obj);
        Result<DataTable> DeleteMarketReportsMaster(MarketReportModel obj);
        #endregion

        #region Commodity Market
        Result<string> FetchcommoditymarketMaster(CommodityMarketModel obj);
        Result<DataTable> AddcommoditymarketMaster(CommodityMarketModel obj);
        Result<DataTable> UpdatecommoditymarketMaster(CommodityMarketModel obj);
        Result<DataTable> DeletecommoditymarketMaster(CommodityMarketModel obj);
        #endregion

        #region Early Warning
        Result<string> FetchEarlyWarningSignalMaster(EarlyWarningSignals obj);
        Result<DataTable> AddEarlyWarningSignalMaster(EarlyWarningSignals obj);
        Result<DataTable> UpdateEarlyWarningSignalMaster(EarlyWarningSignals obj);
        Result<DataTable> DeleteEarlyWarningSignalMaster(EarlyWarningSignals obj);
        #endregion

        #region Crisis Management Plan
        Result<string> FetchCrisisMangementPlanMaster(CrisisManagementPlanModel obj);
        Result<DataTable> AddCrisisMangementPlanMaster(CrisisManagementPlanModel obj);
        Result<DataTable> UpdateCrisisMangementPlanMaster(CrisisManagementPlanModel obj);
        Result<DataTable> DeleteCrisisMangementPlanMaster(CrisisManagementPlanModel obj);
        #endregion

        #region Knowledge Repository
        Result<string> FetchKnowledgeRepositoryDetails(KnowledgeRepositoryModel obj);
        Result<DataTable> AddKnowledgeRepositoryMaster(KnowledgeRepositoryModel obj);
        Result<DataTable> UpdateKnowledgeRepositoryMaster(KnowledgeRepositoryModel obj);
        Result<DataTable> DeleteKnowledgeRepositoryMaster(KnowledgeRepositoryModel obj);
        #endregion

        #region Workshop Training Master
        Result<string> GetWorkshopTrainingDetails(WorkshopTrainingModel obj);
        Result<DataTable> AddWorkshopTrainingMaster(WorkshopTrainingModel obj);
        Result<DataTable> UpdateWorkshopTrainingMaster(WorkshopTrainingModel obj);
        Result<DataTable> DeleteWorkshopTrainingMaster(WorkshopTrainingModel obj);
        Result<string> GetWorkshopTrainingDataMaster();
        #endregion

        #region Feedback Master
        Result<string> GetFeedbackDetails(FeedbackMasterDetailModel obj);
        Result<DataTable> AddFeedbackMaster(FeedbackMasterDetailModel obj);
        //Result<DataTable> UpdateFeedbackMaster(FeedbackMasterDetailModel obj);
        Result<DataTable> DeleteFeedbackMaster(FeedbackMasterDetailModel obj);
        #endregion

        #region News Master
        Result<string> GetNewsDetails(NewsDetailModel obj);
        Result<DataTable> AddNewsMaster(NewsDetailModel obj);
        Result<DataTable> UpdateNewsMaster(NewsDetailModel obj);
        Result<DataTable> DeleteNewsMaster(NewsDetailModel obj);
        #endregion

        #region Event Master
        Result<string> GetEventDetails(EventDetailModel obj);
        Result<DataTable> AddEventDetailMaster(EventDetailModel obj);
        Result<DataTable> UpdateEventDetailMaster(EventDetailModel obj);
        Result<DataTable> DeleteEventDetailMaster(EventDetailModel obj);
        #endregion

        #region Photo Gallery Master Model
        List<PhotoGalleryModel> GetPhotoGalleryDetailMaster(PhotoGalleryModel obj,bool isWrkshopandtraning = false);
        Result<DataTable> AddPhotoGalleryDetailMaster(PhotoGalleryModel obj);
        Result<DataTable> UpdatePhotoGalleryDetailMaster(PhotoGalleryModel obj);
        Result<DataTable> DeletePhotoGalleryDetailMaster(PhotoGalleryModel obj);
        #endregion

        #region Mobile Application Get DropDownList
        List<DistrictListModel> GetDistrictList();
        List<TalukaListModel> GetTalukaList(int districtId);
        List<VillageListModel> GetVillageList(int talukaId);
        List<SocialcategoryListModel> GetSocialcategoryMaster();
        List<GenderListModel> GetGenderList();
        Result<DataTable> SaveMarketIntelligenceRegistrationDetails(MarketIntelligenceRegistrationModel marketIntelligenceRegistrationModel);
        Result<DataTable> MarketIntelligenceRegistrationCreateOTP(string mobileNumber);
        Result<DataTable> MarketIntelligenceRegistrationVerifiedotpDetails(MarketIntelligenceOTPModel marketIntelligenceOTPModel);
        List<MarketlistModel> GetMarketList(string district);
        List<CommodityListModel> GetCommodityList(string market);
        List<MarketPriceListModel> GetMarketPriceList(MarketPriceInput marketPriceInput);
        List<EventTraningDetails> GetEventDetailsUserwise(string mobileNumber);

        Result<DataTable> checkuserExists(string mobileNumber);

        Result<DataTable> SavedViewedNocification(List<EventTraningDetails> eventDetailsMobileModels, string mobileNumber);
        List<versionDetails> GetversionDetail();

        Result<string> GetOrganizationTypeList();

        Result<string> GetNatureOfBusinessList();

        Result<string> GetMachineList();

        Result<string> GetCapacityList(BidderRegistrationModel bidderRegistrationModel);

        Result<string> GetMachineTypeList(BidderRegistrationModel bidderRegistrationModel);

        Result<DataTable> SaveVendorRegisterDetails(BidderRegistrationDetails bidderRegistrationDetails);
        #endregion

        Result<string> GetMarketIntelligenceMobileAppData();


        #region FAQ Master Data
        Result<string> FetchFAQDepartmentListData(FaqMasterModel obj);

        Result<string> FetchFAQMasterData(FaqMasterModel obj);
        
        Result<DataTable> AddFaqMasterData(FaqMasterModel obj);

        Result<DataTable> UpdateFaqMasterData(FaqMasterModel obj);
        
        Result<DataTable> DeleteFaqMasterData(FaqMasterModel obj);

        Result<string> GetFAQList(FaqMasterModel obj);
        #endregion
    }
}
