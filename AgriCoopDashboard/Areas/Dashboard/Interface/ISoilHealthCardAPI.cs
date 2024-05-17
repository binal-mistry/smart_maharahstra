using AgriCoopDashboard.Areas.Dashboard.Model;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AgriCoopDashboard.Areas.Dashboard.Interface
{
    public interface ISoilHealthCardAPI
    {
        List<TestLabData> getSoilTestLabAPIData(SoilHealthCardAPIModel obj);
        List<SHCFarmerDetail> getSHCFarmerAPIData(SHCFarmerAPIModel obj);
        List<TestLabData> getPDMCAPIData(PDMCAPIModel obj);
    }
}
