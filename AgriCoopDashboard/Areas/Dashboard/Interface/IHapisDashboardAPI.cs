using AgriCoopDashboard.Areas.Dashboard.Model;
using SmartMaharashtra.Database.Domain.Common;
using System.Data;

namespace AgriCoopDashboard.Areas.Dashboard.Interface
{
    public interface IHapisDashboardAPI
    {
        Result<string> GetHapisDropdownData(HapisDashboardModel obj);

        Result<string> GetHapisDashboardData(HapisDashboardModel obj);
    }
}
