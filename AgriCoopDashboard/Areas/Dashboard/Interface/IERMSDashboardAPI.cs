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
        Result<string> GetStateConsolidatedMPR(ERMSDashboardModel obj);
        Result<string> GetManPowerList(ERMSDashboardModel obj);
        Result<string> GetDistrictWiseManpowerEntriesStatus();
        Result<string> GetOpeningBalance(ERMSDashboardModel obj);
        Result<string> GetManPowerPayment(ManPowerPaymentModel obj);
        Result<string> GetDeactivatedPersonDetailsList(ManPowerPaymentModel obj);
    }
}
