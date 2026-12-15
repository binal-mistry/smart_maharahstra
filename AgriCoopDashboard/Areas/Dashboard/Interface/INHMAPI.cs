using AgriCoopDashboard.Areas.Dashboard.Model;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AgriCoopDashboard.Areas.Dashboard.Interface
{
    public interface INHMAPI
    {
        Result<string> GetNHMFilterData(NHMModel obj);
        Result<string> GetNHMDashboardData(NHMModel obj);
    }
}
