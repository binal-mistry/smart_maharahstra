using AgriCoopDashboard.Areas.Dashboard.Model;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AgriCoopDashboard.Areas.Dashboard.Interface
{
    public interface IAgriDashboardAPI
    {
        Result<string> GetSeasonData(AgriDashboardAPIModel obj);
        Result<string> GetYearData(AgriDashboardAPIModel obj);
        Result<string> GetDashboardData(AgriDashboardAPIModel obj);

        Result<string> GetApplicationDashboardData(AgriDashboardAPIModel obj);
    }
}
