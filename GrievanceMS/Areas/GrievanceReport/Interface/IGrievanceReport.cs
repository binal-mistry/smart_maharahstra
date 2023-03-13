using GrievanceMS.Areas.GrievanceReport.Models;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GrievanceMS.Areas.GrievanceReport.Interface
{
    public interface IGrievanceReport
    {
        Result<string> GetGrievanceReportData(GrievanceReportModel obj);
    }
}
