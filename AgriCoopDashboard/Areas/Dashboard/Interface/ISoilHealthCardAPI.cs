using AgriCoopDashboard.Areas.Dashboard.Model;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace AgriCoopDashboard.Areas.Dashboard.Interface
{
    public interface ISoilHealthCardAPI
    {
        List<TestLabData> getSoilTestLabAPIData(SoilHealthCardAPIModel obj);
        Result<DataTable> getSHCFarmerAPIData(SHCFarmerAPIModel obj);
        Result<DataTable> getPDMCAPIData(PDMCAPIModel obj);
        Result<string> GetSoilTestLabDashboardData(soilDashboardData obj);
        List<ditrictData> GetDistrictList();
        List<subDitrictData> GetSubDistrictList(soilDashboardFilterData obj);
        List<talukaData> GetTalukaList(soilDashboardFilterData obj);
        List<villageData> GetVillageList(soilDashboardFilterData obj);
        List<SHCDDataByFarmerId> GetSHCFarmerDataByFarmerId(Farmer obj);
    }
}
