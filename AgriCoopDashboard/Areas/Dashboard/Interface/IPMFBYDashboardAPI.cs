using AgriCoopDashboard.Areas.Dashboard.Model;
using AgriCoopDashboard.Areas.Models;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AgriCoopDashboard.Areas.Dashboard.Interface
{
    public interface IPMFBYDashboardAPI
    {
        List<StateData> GePMFBYStateData(PMFBYAPIModel obj);
        List<StateData> GePMFBYDistrictData(PMFBYAPIModel obj);
        List<StateData> GePMFBYSubDistrictData(PMFBYAPIModel obj);
        List<StateData> GePMFBYBlockData(PMFBYAPIModel obj);
        List<StateData> GePMFBYGrampanchayatData(PMFBYAPIModel obj);
        List<StateData> GePMFBYVillageData(PMFBYAPIModel obj);

        Result<string> GeVanamatiData(VanamatiModel obj);
        Result<string> GetPMFBYDashboardDetails(PMFBYModel obj);
    }
}
