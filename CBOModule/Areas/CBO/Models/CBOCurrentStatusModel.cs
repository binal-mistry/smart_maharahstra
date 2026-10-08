using DocumentFormat.OpenXml.Office2010.ExcelAc;
using System.Collections.Generic;

namespace CBOModule.Areas.CBO.Models
{
    public class CBOCurrentStatusModel
    {
        public int chk { get; set; }
        public string cbouserid { get; set; }
        public string cbocode { get; set; }
    }

    public class CBOCurrentStatusDetails
    {
        public int? approvedComponentCount { get; set; }
        public decimal? approvedComponentCost { get; set; }
        public decimal? expentitureamount { get; set; }
        public decimal? approvedprojectcostamount { get; set; }
        public decimal? ciiapprovedtotal { get; set; }
        public int? noOfTenders { get; set; }
        public int? goodsTenderCompleted { get; set; }
        public int? goodsTenderPending { get; set; }
        public int? worksTenderCompleted { get; set; }
        public int? worksTenderPending { get; set; }
        public decimal? grantAmount { get; set; }
        public decimal? bcLoanAmount { get; set; }
        public decimal? totalESlipAmount { get; set; }
        public decimal? extraContribution { get; set; }
        public decimal? totaltranche { get; set; }
        public int? pendingComponentCount { get; set; }
        public int? tenderCountESlipPending { get; set; }
        public int? pendingGoodsTender { get; set; }
        public int? pendingWorksTender { get; set; }
        public decimal? trancheNotSpendAmount { get; set; }
        public int? tenderCountPending { get; set; }
        public bool? preaudit1 { get; set; }
        public bool? audit1 { get; set; }
        public bool? preaudit2 { get; set; }
        public bool? audit2 { get; set; }
        public bool? isspecialaudit { get; set; }
        public bool? specialpreaudit { get; set; }
        public bool? specialaudit { get; set; }
        public string pendingGoodsTenderDetails { get; set; }
        public string pendingWorksTenderDetails { get; set; }
        public string tenderEslipPendingDetails { get; set; }
        public string pendingComponentDetails { get; set; }
        public List<TenderNameList> pendingGoodsTenderList { get; set; }
        public List<TenderNameList> pendingWorksTenderList { get; set; }
        public List<TenderNameList> tenderEslipPendingList { get; set; }
        public List<ComponentNameList> pendingComponentNameList { get; set; }
    }

    public class TenderNameList
    {
        public string tendername { get; set; }
    }

    public class ComponentNameList
    {
        public string equipment { get; set; }
    }
}
