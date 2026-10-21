using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class AIReportDefinition
    {
        public string ReportType { get; set; }

        public Dictionary<string, string> Filters { get; set; }
            = new Dictionary<string, string>();
    }

    public class AIReportColumn
    {
        public string Field { get; set; }
        public string Title { get; set; }
    }
    public class AIReportResponseModel
    {
        public bool Success { get; set; }
        public string Title { get; set; }
        public string Summary { get; set; }
        public List<AIReportColumn> Columns { get; set; }
            = new List<AIReportColumn>();

        public List<Dictionary<string, object>> Rows { get; set; }
            = new List<Dictionary<string, object>>();

        public string Error { get; set; }
    }
}
