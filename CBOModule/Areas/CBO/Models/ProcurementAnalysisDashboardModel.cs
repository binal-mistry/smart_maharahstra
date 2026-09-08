using System.Collections.Generic;

namespace CBOModule.Areas.CBO.Models
{
    public class ProcurementAnalysisDashboardCBODetailsModel
    {
        public int id { get; set; }
        public string userid { get; set; }
        public string cboname { get; set; }
        public string cbocode { get; set; }
        public string districtname { get; set; }
    }

    public class WorkTypeList
    {
        public string id { get; set; }
        public string name { get; set; }
    }

    public class WorkTypeListDetails
    {
        public List<WorkTypeList> worktypelist { get; set; }
    }

    public class TenderRangeList
    {
        public int id { get; set; }
        public string name { get; set; }
    }

    public class ProcurementDashboardReportDetails
    {
        public decimal Totaltargetcount { get; set; }

        public decimal TargetTotalTenderCost { get;set;}

        public decimal Totalnoofcbobidpublishedcount { get; set; }
        public decimal BidsPublishedTotalTenderCost { get; set; }

        public decimal Totaltechnicalevaluationcount { get; set; }
        public decimal TechnicalEvaluationTotalTenderCost { get; set; }
        public decimal Totalfincancialvaluationcount { get; set; }
        public decimal FincancialevaluationTotalTenderCost { get; set; }
        public decimal Totalworkorderissuecount { get; set; }
        public decimal WorkorderIssueTotalTenderCost { get; set; }
        public decimal Totalworkcompletioncount { get; set; }
        public decimal WorkCompletionTotalTenderCost { get; set; }
    }
}
