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
        Result<string> FetchTenderDetails(TenderMasterModel obj);
        Result<DataTable> AddTenderDetails(TenderMasterModel obj);
        Result<DataTable> UpdateTenderDetails(TenderMasterModel obj);
        Result<DataTable> DeleteTenderDetails(TenderMasterModel obj);
        #endregion

        #region Tender Master Data
        Result<string> FetchNewsletterDetails(NewsletterMasterModel obj);
        Result<DataTable> AddNewsletterDetails(NewsletterMasterModel obj);
        Result<DataTable> UpdateNewsletterDetails(NewsletterMasterModel obj);
        Result<DataTable> DeleteNewsletterDetails(NewsletterMasterModel obj);
        #endregion

    }
}
