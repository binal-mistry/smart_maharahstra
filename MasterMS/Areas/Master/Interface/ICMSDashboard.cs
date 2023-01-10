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
    }
}
