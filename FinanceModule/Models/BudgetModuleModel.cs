using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinanceModule.Models
{
    public class BudgetModuleModel
    {
        public int? check { get; set; }
        public string UserId { get; set; }
        public int? componentid { get; set; }
        public string componentname { get; set; }
        public int? subcomponentid { get; set; }
        public string subcomponentname { get; set; }
        public int? activityid { get; set; }
        public string activityname { get; set; }
        public int? subactivityid { get; set; }
        public string subactivityname { get; set; }
        public string costtableactivity { get; set; }
        public int? objectcode { get; set; }
        public int? categoryid { get; set; }
        public int? physicalbudget { get; set; }
        public int? financialbudget { get; set; }
        public bool isHeader { get; set; }
        public string financeyear { get; set; }
        public string CurrentFinancalYear { get; set; }
        public string month { get; set; }
        public int? CostDataId { get; set; }
        public string RoleId { get; set; }
        public string LoginUserRoleId { get; set; }
        public string SelectedRoleId { get; set; }
        public string OrgId { get; set; }
        public double? a1 { get; set; }
        public double? a2 { get; set; }
        public double? a3 { get; set; }
        public double? a4 { get; set; }
        public double? a5 { get; set; }
        public double? a6 { get; set; }
        public double? a7 { get; set; }
        public double? a8 { get; set; }
        public double? a9 { get; set; }
        public double? a10 { get; set; }
        public double? a11 { get; set; }
        public double? a12 { get; set; }

        public double? b1 { get; set; }
        public double? b2 { get; set; }
        public double? b3 { get; set; }
        public double? b4 { get; set; }
        public double? b5 { get; set; }
        public double? b6 { get; set; }
        public double? b7 { get; set; }
        public double? b8 { get; set; }
        public double? b9 { get; set; }
        public double? b10 { get; set; }
        public double? b11 { get; set; }
        public double? b12 { get; set; }

        public string AllOrgIds { get; set; }
        public string AllRoles { get; set; }

        public int? LevelId { get; set; }
        public string LoginBy { get; set; }
        public string RoleName { get; set; }
        public bool isNodelOfficer { get; set; }
    }

    public class EstimateBudgetModelUpdate
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public string RoleId { get; set; }
        public string SelectedRoleId { get; set; }
        public List<BudgetModuleModel> PhyFinEstBudgetModel { get; set; }
        public List<BudgetModuleModel> financeModuleModelsNew { get; set; }
        public string SelectedFinancialYear { get; set; }
        public int SelectedMonth { get; set; }
        public string MonthArr { get; set; }
        public int OrgId { get; set; }
        public bool EditByOtherUser { get; set; }
        public string RoleName { get; set; }
        public int? LevelId { get; set; }
    }

    public class BudgetReportModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public string RoleId { get; set; }
        public string OrgId { get; set; }
        public int ReportType { get; set; }        
        public string FinancialYearStart { get; set; }
        public string FinancialYearEnd { get; set; }
        public int ReportForm { get; set; }

    }
}
