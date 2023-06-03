using FinanceModule.Models;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace FinanceModule.Interface
{
    public interface IFinanceDashboard
    {
        Result<DataTable> GetCategoryWiseData(FinanceDashboardModel obj);
        Result<DataTable> GetCategoryWiseData_BarChart(FinanceDashboardModel obj);
        Result<DataTable> GetComponentWiseData_HoriBarChart(FinanceDashboardModel obj);
        Result<DataTable> GetImplementingUnitWiseData_Chart(FinanceDashboardModel obj);
        Result<DataTable> GetAccountingCenterList(FinanceDashboardModel obj, string authToken);
        Result<string> GetGetWebfromDashboardFinancialData(FinanceDashboardModel obj);
    }
}
