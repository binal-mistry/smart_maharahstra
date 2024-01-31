using AgriCoopDashboard.Areas.Models;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AgriCoopDashboard.Areas.Dashboard.Interface
{
    public interface IEParwanaDashboardAPI
    {
        Result<string> getEParwanaDashboardData(EParwanaAPIModel obj);
        Result<string> getFertilizerDashboardData(EParwanaAPIModel obj);
        Result<string> getInsecticideDashboardData(EParwanaAPIModel obj);
        Result<string> getSeedDashboardData(EParwanaAPIModel obj);
        Result<string> getAnalyticsDashboardData(EParwanaAPIModel obj);
    }
}
