using MasterMS.Areas.Master.Models;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Interface
{
    public interface IMonthlyReport
    {
        Result<DataTable> SaveMonthlyReport(MonthlyReportModel monthlyReportModel);
        Result<string> GetMonthlyReportData(MonthlyReportModel monthlyReportModel);
        Result<string> GetMonthlyTimeSheetData(MonthlyReportModel monthlyReportModel);
    }
}
