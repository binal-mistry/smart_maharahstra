using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class CBOReviewDashboardModel
    {
        public int? chk { get; set; }
        public string diu { get; set; }
        public string piu { get; set; }
        public int? riu { get; set; }
        public string userid { get; set; }
        public int? formid { get; set; }
        public int? worktype { get; set; }
        public int? workcomplete { get; set; }
        public int? projecttype { get; set; }
    }

    public class FormCountModel
    {
        public int? id { get; set; }
        public string name { get; set; }
        public string value { get; set; }

        public int? workscount { get; set; }
        public int? goodscount { get; set; }
        public int? Noofcbobidpublishedcount_goods { get; set; }
        public int? Noofcbobidpublishedcount_works { get; set; }
        public int? technicalevaluationcount_works { get; set; }
        public int? technicalevaluationcount_goods { get; set; }
        public int? workorderissuecount_works { get; set; }
        public int? workorderissuecount_goods { get; set; }
        public int? per14_goodscount { get; set; }
        public int? per15_goodscount { get; set; }
        public int? per100_goodscount { get; set; }
        public int? per24_workscount { get; set; }
        public int? per25_workscount { get; set; }
        public int? per50_workscount { get; set; }
        public int? per75_workscount { get; set; }
        public int? per100_workscount { get; set; }
        public decimal? tranchetotal { get; set; }
        public decimal? totalapprovedcost { get; set; }
        public int? audit1count { get; set; }
        public int? audit2count { get; set; }
    }

    public class FormWiseCBODetailModel
    {
        public string cboname { get; set; }
        public string cbocode { get; set; }
        public string piu { get; set; }
        public string diu { get; set; }
        public string riu { get; set; }
        public decimal? proposalcost { get; set; }
        public decimal? approvedcost { get; set; }
        public string actualdate { get; set; }
        public DateTime? tranche1date { get; set; }
        public DateTime? tranche2date { get; set; }
        public DateTime? tranche3date { get; set; }
        public DateTime? tranche4date { get; set; }
        public string tranche1amount { get; set; }
        public string tranche2amount { get; set; }
        public string tranche3amount { get; set; }
        public string tranche4amount { get; set; }
        public int? Noofcbobidpublishedcount { get; set; }
        public int? technicalevaluationcount { get; set; }
        public int? workorderissuecount { get; set; }
        public decimal? awardcostcount { get; set; }
        public string tendername { get; set; }
        public string percentageworkcomplete { get; set; }
        public decimal? finalrabillamount { get; set; }
    }

    public class ProcurementCBODetailsModel
    {
        public string cboname { get; set; }
        public string cbocode { get; set; }
        public string piu { get; set; }
        public string riu { get; set; }
        public string diu { get; set; }
        public int? noofcbobidpublishedcount { get; set; }
        public int? technicalevaluationcount { get; set; }
        public string actualdate { get; set; }
        public int id { get; set; }
        public decimal? awardcostcount { get; set; }
        public string technicaldate { get; set; }
        public string bidpublishdate { get; set; }
        public string tendername { get; set; }
    }

    public class ProgressReportCBODetailsModel
    {
        public string cboname { get; set; }
        public string cbonumber { get; set; }
        public string diu { get; set; }
        public string piu { get; set; }
        public string riu { get; set; }
        public int? typeofworkid { get; set; }
        public int? tenderid { get; set; }
        public string percentageworkcomplete { get; set; }
        public int? progressreportworkcompletemasterid { get; set; }
        public decimal? finalrabillamount { get; set; }
    }

    public class EslipCBODetailsModel
    {
        public string cboname { get; set; }
        public string cbocode { get; set; }
        public string piu { get; set; }
        public string riu { get; set; }
        public string diu { get; set; }
        public int? primarysenctionuser { get; set; }
        public int? fppaproveduser { get; set; }
        public string bankloansactioncbo { get; set; }
        public decimal? bankloanapprovedcost { get; set; }
        public decimal? bankloanproposaedcost { get; set; }
        public string isloanapprove { get; set; }
        public string bankname { get; set; }
        public string branchname { get; set; }
        public DateTime? applicationdate { get; set; }
        public string emailid { get; set; }
        public string mobileno { get; set; }
        public decimal? loanamount { get; set; }
        public int? procurementcbo { get; set; }
        public int? approvedsubcomponent { get; set; }
        public int? plannedsubproject { get; set; }
        public int? nooftender { get; set; }
        public int? noofbidpublishedcount { get; set; }
        public string bidpublishdate { get; set; }
        public int? tranche1cbo { get; set; }
        public int? tranche2cbo { get; set; }
        public int? tranche3cbo { get; set; }
        public int? tranche4cbo { get; set; }
        public DateTime? trache1date { get; set; }
        public DateTime? trache2date { get; set; }
        public DateTime? trache3date { get; set; }
        public DateTime? trache4date { get; set; }
        public string tranche1total { get; set; }
        public string tranche2total { get; set; }
        public string tranche3total { get; set; }
        public string tranche4total { get; set; }
        public DateTime? orderdate { get; set; }
        public decimal? ProposalCost { get; set; }
        public decimal? approvedcost { get; set; }
        public int? nooftechnicaleveluationcount { get; set; }
        public int? noofworkorderissuecount { get; set; }
        public decimal? awardcost { get; set; }
        public string awarddate { get; set; }
        public string technicaldate { get; set; }
        public string tendername { get; set; }
        public int? auditcount { get; set; }
        public DateTime? auditonecompletedate { get; set; }
        public DateTime? audittwocompletedate { get; set; }
        public string auditorname { get; set; }
        public string esliplist { get; set; }
        public int? uniquecbo { get; set; }
        public int? uniquetender { get; set; }
    }

    public class CBOAuditDetailsModel
    {
        public string cbocode { get; set; }
        public string cboname { get; set; }
        public int? piuid { get; set; }
        public string piu { get; set; }
        public int? riuid { get; set; }
        public string riu { get; set; }
        public int? diuid { get; set; }
        public string diu { get; set; }
        public int? cboformid { get; set; }
        public DateTime? auditonecompletedate { get; set; }
        public DateTime? audit1completedate { get; set; }
        public DateTime? audit2completedate { get; set; }
    }

    public class CboReviewCountModel
    {
        public int preplanningcbo { get; set; }
        public int planningcbo { get; set; }
        public int implementationcbo { get; set; }
        public int finalcbo { get; set; }
    }

    public class PrePlanningCboDetailsModel
    {
        public string cboname { get; set; }
        public string cbocode { get; set; }
        public string piu { get; set; }
        public string riu { get; set; }
        public string diu { get; set; }
        public DateTime? orderdate { get; set; }
        public decimal? ProposalCost { get; set; }
        public decimal? approvedcost { get; set; }
        public int? fppaproveduser { get; set; }
    }

    public class PlanningCboDetailsModel
    {
        public string cboname { get; set; }
        public string cbocode { get; set; }
        public string piu { get; set; }
        public string riu { get; set; }
        public string diu { get; set; }
        public string tranche1total { get; set; }
        public DateTime? trache1date { get; set; }
        public int? tranche1cbo { get; set; }
    }

    public class FinalStageCboDetailsModel
    {
        public string cboname { get; set; }
        public string cbocode { get; set; }
        public string piu { get; set; }
        public string riu { get; set; }
        public string diu { get; set; }
        public string tranche4total { get; set; }
        public DateTime? trache4date { get; set; }
        public int? tranche4cbo { get; set; }
    }

    public class EslipItem
    {
        public string cbonumber { get; set; }
        public string cbouserid { get; set; }
        public string cboname { get; set; }
        public int tenderid { get; set; }
        public DateTime? eslipdate { get; set; }
        public decimal? sharegrants { get;set;}
        public decimal? sharebcloan { get; set; }
        public decimal? bothsharegrants { get; set; }
        public decimal? bothsharebcloan { get; set; }
        public decimal? totalbreakupamount { get; set; }
        public decimal? ExtraContribution { get; set; }
        public DateTime? bankrealisationdate { get; set; }

    }

    public class EslipDetailOutput
    {
        public string CboName { get; set; }
        public string CboCode { get; set; }
        public string Piu { get; set; }
        public string Riu { get; set; }
        public string Diu { get; set; }
        public List<EslipItem> TenderList { get; set; }
    }
}
