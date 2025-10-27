using AgriCoopDashboard.Areas.Dashboard.Model;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AgriCoopDashboard.Areas.Dashboard.Interface
{
    public interface IERMSDashboardAPI
    {
        Result<string> GetStateConsolidatedMPR(ERMSDashboardModel obj, string authToken);
        Result<string> GetManPowerList(ERMSDashboardModel obj, string authToken);
        Result<string> GetDistrictWiseManpowerEntriesStatus();
        Result<string> GetOpeningBalance(ERMSDashboardModel obj, string authToken);
        Result<string> GetManPowerPayment(ManPowerPaymentModel obj, string authToken);
        Result<string> GetDeactivatedPersonDetailsList(ManPowerPaymentModel obj, string authToken);
    }
}
