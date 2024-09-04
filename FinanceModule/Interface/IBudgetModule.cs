using FinanceModule.Models;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace FinanceModule.Interface
{
    public interface IBudgetModule
    {
        Result<string> GetDashboardTotalFigureFYWise(BudgetModuleModel obj);
        Result<string> CheckDataSendToNextLevel(BudgetModuleModel obj);
        Result<DataTable> GetEstimateBudgetDetails(BudgetModuleModel obj);
        Result<DataTable> UpdatePFBudgetEstimateDetails(EstimateBudgetModelUpdate obj);
        Result<string> SendToNextLevel(BudgetModuleModel obj);

        Result<DataTable> GetFourMonthBudgetDemandData(BudgetModuleModel obj);        
        Result<DataTable> GetEightMonthBudgetDemandData(BudgetModuleModel obj);
        Result<DataTable> GetElevenMonthBudgetDemandData(BudgetModuleModel obj);

        Result<DataTable> GetSupplementaryBudgetDetails(BudgetModuleModel obj);
        Result<DataTable> GetAccountingCenterList_Budget(FinanceDashboardModel obj);
        Result<DataTable> GetUnitWiseBudgetReportData(BudgetReportModel obj);
        Result<string> GetFourMonthlyBudgetReportData(BudgetReportModel obj);
        Result<string> GetUnitWiseYearlyBudgetReportData(BudgetReportModel obj);
        Result<string> GetObjectWiseYearlyBudgetReportData(BudgetReportModel obj);
        Result<string> GetActivityWiseYearlyBudgetReportData(BudgetReportModel obj);
        Result<DataTable> GetTallyFourMonthBudgetData(BudgetModuleModel obj);

    }
}
