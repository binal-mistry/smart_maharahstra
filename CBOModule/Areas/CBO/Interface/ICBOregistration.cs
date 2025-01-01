using CBOModule.Areas.CBO.Models;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Interface
{
    public interface ICBOregistration
    {

        Result<DataTable> CreateCBOregistration(CBORegistrationModel obj);
        #region CBO DIU Dashboard
        Result<string> GetCBORegisteredUserDetail(CBORegistrationModel obj, string authToken);
        #endregion

        #region Renewable energy source infrast Detail
        Result<string> GetRenewableenergysourceinfrastDetail(RnewableenergysourceinfrastModel obj);
        Result<string> GetRenewableenergysourceinfrastDetailNew(RnewableenergysourceinfrastModelNew obj);
        Result<DataTable> CreateUpdateRenewableenergysourceinfrastDetail(RnewableenergysourceinfrastModel obj);
        Result<DataTable> CreateUpdateRenewableenergysourceinfrastDetailNew(RnewableenergysourceinfrastModelNew obj);
        Result<string> GetYearDetails();
        Result<string> GetMonthdetails(bool? isquarterly);
        Result<string> GetMonthdetailsMonthly(bool? ismonthly);

        Result<string> GetCategoryInfrastructureDetails();
        Result<string> GetTypeofConstructiondetails();
        #endregion

        #region Renewable energy source infrast Detail
        Result<string> GetDropdownlist(int tableid, int? id);

        Result<string> GetGHGEmissionsAgriValueChainDetails(GHGEmissionsAgriValueChainModel obj);

        Result<DataTable> CreateUpdateGHGEmissionsAgriValueChainDetails(GHGEmissionsAgriValueChainModel obj);

        Result<string> GetGHGEmissionsAgriList(PostImplementationModel obj);
        Result<DataTable> DeleteGHGEmissionsAgriDetail(PostImplementationModel obj);

        #endregion

        Result<string> GetSeasonData(AgriDashboardAPIModel obj);
        Result<string> GetYearData(AgriDashboardAPIModel obj);
        Result<string> GetDashboardData(AgriDashboardAPIModel obj);

        Result<string> GetApplicationDashboardData(AgriDashboardAPIModel obj);

        public Result<string> GetCboUserMandependencyReportDetails(MandependencyReportModel obj, string authToken);
        Result<string> GetCropNameListData();
    }
}
