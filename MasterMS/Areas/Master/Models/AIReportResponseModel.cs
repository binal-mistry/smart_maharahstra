using System.Collections.Generic;

namespace MasterMS.Areas.Master.Models
{
    public class AIReportDefinition
    {
        public string ReportType { get; set; } = "dynamic";

        public List<string> Tables { get; set; }
            = new List<string>();

        public List<string> Columns { get; set; }
            = new List<string>();

        public List<AIReportAggregate> Aggregates { get; set; }
            = new List<AIReportAggregate>();

        public Dictionary<string, string> Filters { get; set; }
            = new Dictionary<string, string>();

        public List<string> GroupBy { get; set; }
            = new List<string>();

        public List<AIReportOrderBy> OrderBy { get; set; }
            = new List<AIReportOrderBy>();

        public List<AIReportJoin> Joins { get; set; }
            = new List<AIReportJoin>();
    }

    public class AIReportAggregate
    {
        public string Function { get; set; }
        public string Column { get; set; }
        public bool Distinct { get; set; }
        public string Alias { get; set; }
    }

    public class AIReportOrderBy
    {
        public string Column { get; set; }
        public string Direction { get; set; } = "ASC";
    }

    public class AIReportJoin
    {
        public string LeftTable { get; set; }
        public string LeftColumn { get; set; }
        public string RightTable { get; set; }
        public string RightColumn { get; set; }
        public string JoinType { get; set; } = "INNER";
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
