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
    }
}
