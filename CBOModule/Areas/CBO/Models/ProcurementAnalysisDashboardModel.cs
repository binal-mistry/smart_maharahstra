using DocumentFormat.OpenXml.VariantTypes;
using Org.BouncyCastle.Utilities;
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

    public class procurementCycleDetailsModel
    {
        public List<ProcurementCycleChart> ProcurementCycleChartData { get; set; }

        public int upto10Lakh { get; set; }
        public int upto70Lakh { get; set; }
        public int above70Lakh { get; set; }

    }

    public class TenderPublishedChartDetailsModel
    {
        public List<TenderResponseChart> TenderResponseChartData { get; set; }

        public int received { get; set; }

        public int qualified { get; set; }
        public decimal avgBidders { get; set; }
    }

    public class CostComplianceDetailsModel
    {
        public List<CostComplianceChart> costComplianceChartData { get; set; }

        public decimal costCompliance { get; set; }
    }

    public class TimeComplianceDetailsModel
    {
        public List<TimeComplianceChart> timeComplianceChartsData { get; set; }
        public int planned { get; set; }
        public int actual { get; set; }
    }

    public class AgeingAnalysisDetailsModel
    {
        public int awardPendingCount { get; set; }
        public string awardPendingCost { get; set; }
        public int subProjectBalanceCount { get; set; }
        public decimal subProjectBalanceApprovalCost { get; set; }
        public decimal totalPendingCost { get; set; }

        public int upto10LakhtotalTenders { get; set; }
        public decimal upto10LakhtenderAmount { get; set; }
        public decimal upto10LakhcontractTenderCost { get; set; }
        public decimal upto10LakheslipCompleted { get; set; }
        public decimal upto10Lakhbalanceexpenses { get; set; }

        public int upto70LakhtotalTenders { get; set; }
        public decimal upto70LakhtenderAmount { get; set; }
        public decimal upto70LakhcontractTenderCost { get; set; }
        public decimal upto70LakheslipCompleted { get; set; }
        public decimal upto70Lakhbalanceexpenses { get; set; }

        public int above70LakhtotalTenders { get; set; }
        public decimal above70LakhtenderAmount { get; set; }
        public decimal above70LakhcontractTenderCost { get; set; }
        public decimal above70LakheslipCompleted { get; set; }
        public decimal above70Lakhbalanceexpenses { get; set; }

        public List<ProcurementAgeingDetailsChart> ProcurementAgeingUpToTenLakhDetailsChartData { get; set; }
        public List<ProcurementAgeingDetailsChart> ProcurementAgeingTenToSeventyLakhDetailsChartData { get; set; }
        public List<ProcurementAgeingDetailsChart> ProcurementAgeingAboveSeventyLakhDetailsChartData { get; set; }
    }

    public class ProcurementGrievanceDetailsModel
    {
        public int procurementGrievance { get; set; }
        public decimal procurementGrievancePercentage { get; set; }
        public int totalGrievance { get; set; }
        public List<GrievanceDetails> grievanceDetails { get; set; }
    }

    public class GrievanceDetails
    {
       public string actiontaken { get; set; }
       public string actiontakendate { get; set; }
        public string assigntoofficer { get; set; }
        public string currentdigoffcer{ get; set; }
        public string districtid { get; set; }
        public string districtname{ get; set; }
        public string grievancecloseddate { get; set; }
        public string grievancecode { get; set; }
        public string grievancenature { get; set; }
        public string grievanceraiseddate { get; set; }
        public string grievancestagelevel { get; set; }
        public int id { get; set; }
        public string isresidencemh { get; set; }
        public string lastaddedremarks { get; set; }
        public int levelid { get; set; }
        public string mode { get; set; }
        public string name { get; set; }
        public string naturename { get; set; }

        public string processflow { get; set; }
        public string procurementsubcategory { get; set; }
        public int srno { get; set; }
        public string statuscode { get; set; }
        public int statusid { get; set; }
        public string statusname { get; set; }
        public string subcategoryname { get; set; }
    }

    public class ReTenderDetailsModel
    {
        public List<RetenderDetailsChart> RetenderDetailsChartData { get; set; }
    }

    public class yearDetails
    {
        public int id { get; set; }
        public string name { get; set; }
    }

    public class bidspublisheddetails
    {
        public string monthname { get; set; }
        public int monthnumber { get; set; }
        public int monthsequence { get; set; }
        public int procurementstageid { get; set; }
        public int noofcbobidpublishedcount { get; set; }
        public decimal? bidspublishedtotaltendercost { get; set; }
    }
    public class fincancialvaluationdetails
    {
        public string monthname { get; set; }
        public int monthnumber { get; set; }
        public int monthsequence { get; set; }
        public int procurementstageid { get; set; }
        public int fincancialvaluationcount { get; set; }
        public decimal? fincancialvaluationtotaltendercost { get; set; }
    }
    public class technicalevaluationdetails
    {
        public string monthname { get; set; }
        public int monthnumber { get; set; }
        public int monthsequence { get; set; }
        public int procurementstageid { get; set; }
        public int technicalevaluationcount { get; set; }
        public decimal? technicalevaluationtotaltendercost { get; set; }
    }
    public class tenderdetails
    {
        public string monthname { get; set; }
        public int monthnumber { get; set; }
        public int monthsequence { get; set; }
        public decimal? targettotaltendercost { get; set; }
    }
    public class workcompletiondetails
    {
        public string monthname { get; set; }
        public int monthnumber { get; set; }
        public int monthsequence { get; set; }
        public int workcompletioncount { get; set; }
        public decimal? workcompletiontotaltendercost { get; set; }
    }
    public class workorderissuedetails
    {
        public string monthname { get; set; }
        public int monthnumber { get; set; }
        public int monthsequence { get; set; }
        public int procurementstageid { get; set; }
        public int workorderissuecount { get; set; }
        public decimal? workorderissuetotaltendercost { get; set; }
    }

    public class ProcurementMonthlyPerformanceDetails
    {
        public List<bidspublisheddetails> bidspublisheddetails { get; set; }
        public List<fincancialvaluationdetails> fincancialvaluationdetails { get; set; }
        public List<technicalevaluationdetails> technicalevaluationdetails { get; set; }
        public List<tenderdetails> tenderdetails { get; set; }
        public List<workcompletiondetails> workcompletiondetails { get; set; }
        public List<workorderissuedetails> workorderissuedetails { get; set; }
    }

    public class BidPublishedAnalysisDetails
    {
        public List<TenderPublishedChart> TenderPublishedChartData { get; set; }
        public List<TenderPublishedChart> TenderPublishedGoodsChartData { get; set; }
        public List<TenderPublishedChart> TenderPublishedWorksChartData { get; set; }
    }

    public class procurementPendencyList
    {
        public string name { get; set; }
        public string organizationstructurename { get; set; }
        public int? organizationstructureid { get; set; }
        public string piu { get; set; }
        public decimal? totaltender { get; set; }
        public int? id { get; set; }
        public string tendername { get; set; }
        public string cbocode { get; set; }
        public string cboname { get; set; }
        public decimal? noofapprovedtender { get; set; }
        public decimal? noofsubmittedtender { get; set; }
        public decimal? goods { get; set; }
        public decimal? works { get; set; }
        public decimal? day7_pending { get; set; }
        public decimal? day15_pending { get; set; }
        public decimal? day30_pending { get; set; }
        public decimal? more_than_30days { get; set; }
    }

    public class YearWiseReportDetails
    {
        public decimal? bidspublishedappliedcost { get; set; }
        public decimal? bidspublishedextraamount { get; set; }
        public decimal? bidspublishedtotaltendercost { get; set; }
        public decimal? contractcompletionrate { get; set; }
        public decimal? endtoenddeliveryrate { get; set; }
        public string financialyear { get; set; }
        public decimal? fincancialvaluationappliedcost { get; set; }
        public decimal? fincancialvaluationcount { get; set; }
        public decimal? fincancialvaluationextraamount { get; set; }
        public decimal? fincancialvaluationtotaltendercost { get; set; }
        public int fy { get; set; }
        public decimal? noofcbobidpublishedcount { get; set; }
        public decimal? procurementinitiationrate { get; set; }
        public decimal? retendercount { get; set; }
        public decimal? target { get; set; }
        public decimal? targettotaltendercost { get; set; }
        public decimal? technicalevaluationappliedcost { get; set; }
        public decimal? technicalevaluationcount { get; set; }
        public decimal? technicalevaluationextraamount { get; set; }
        public decimal? technicalevaluationtotaltendercost { get; set; }
        public decimal? tenderawardconversionrate { get; set; }
        public decimal? workcompletedappliedcost { get; set; }
        public decimal? workcompletedcount { get; set; }
        public decimal? workcompletedextraamount { get; set; }
        public decimal? workcompletedtotaltendercost { get; set; }
        public decimal? workorderissuedappliedcost { get; set; }
        public decimal? workorderissuedcount { get; set; }
        public decimal? workorderissuedextraamount { get; set; }
        public decimal? workorderissuedtotaltendercost { get; set; }

        public int? groupid { get; set; }
        public string groupname { get; set; }
        public string grouptype { get; set; }
        public int? sequence { get; set; }
        public int? sortorder { get; set; }
    }

    public class ProcurementReportDetailsModel
    {
        public int approvedsubcomponent { get; set; }
        public decimal awardcost { get; set; }
        public int balancedsubporoject { get; set; }
        public decimal bidspublishedappliedcost { get; set; }
        public decimal bidspublishedextraamount { get; set; }
        public decimal bidspublishedtotaltendercost { get; set; }
        public string district { get; set; }
        public decimal fincancialvaluationappliedcost { get; set; }
        public int fincancialvaluationcount { get; set; }
        public decimal fincancialvaluationextraamount { get; set; }
        public decimal fincancialvaluationtotaltendercost { get; set; }
        public int noofapprovedcbos { get; set; }
        public int noofcbobidpublishedcount { get; set; }
        public int noofcbos { get; set; }
        public decimal nooftenderworksinprogressrabillcost { get; set; }
        public int nooftenderworksinprogressrpt { get; set; }
        public int nooftenderworksnotstarted { get; set; }
        public decimal nooftenderworksnotstartedawardcost { get; set; }
        public int organizationstructureid { get; set; }
        public int plannedsubproject { get; set; }
        public int progressreportworkstartedcount { get; set; }
        public decimal rabillcost { get; set; }
        public int spacapprovalacount { get; set; }
        public decimal target { get; set; }
        public decimal targetappliedtendercost { get; set; }
        public decimal targetextraamount { get; set; }
        public decimal targettotaltendercost { get; set; }
        public decimal technicalevaluationappliedcost { get; set; }
        public int technicalevaluationcount { get; set; }
        public decimal technicalevaluationextraamount { get; set; }
        public decimal technicalevaluationtotaltendercost { get; set; }
        public decimal workcompletionappliedcost { get; set; }
        public int workcompletioncount { get; set; }
        public decimal workcompletionextraamount { get; set; }
        public decimal workcompletiontotaltendercost { get; set; }
        public decimal workorderissueappliedcost { get; set; }
        public int workorderissuecount { get; set; }
        public decimal workorderissueextraamount { get; set; }

        public decimal workorderissuetotaltendercost { get; set; }
    }

}
