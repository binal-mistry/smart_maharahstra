using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class EslipModel
    {
        public long id { get; set; }
        public string cbouserid { get; set; }
        public string cbonumber { get; set; }
        public string cboname { get; set; }
        public int districtid { get; set; }
        public string districtname { get; set; }
        public string workstartdate { get; set; }
        public bool isloancase { get; set; } = false;
        public string bankname { get; set; }
        public string branchname { get; set; }
        public decimal? loanamount { get; set; }
        public string currentaccountnumber { get; set; }
        public string loanaccountnumber { get; set; }
        public int paymentforid { get; set; }
        public string vendorname { get; set; }
        public string vendorifsccode { get; set; }
        public string vendorbankaccountnumber { get; set; }
        public string gstnumber { get; set; }
        public string billno { get; set; }
        public DateTime? billdate { get; set; }
        public decimal? basic { get; set; }
        public decimal? gst { get; set; }
        public decimal? cgst { get; set; }
        public decimal? sgst { get; set; }
        public decimal? totalbillamount { get; set; }
        public int paymentnature { get; set; }
        public string otherpaymentdescription { get; set; }
        public long tenderid { get; set; }
        public decimal? tendercost { get; set; }
        public int? typeofworkid { get; set; }
        public string typeofworkname { get; set; }
        public decimal? totalcost { get; set; }
        public decimal? amountspent { get; set; }
        public decimal? balanceamount { get; set; }
        public string sec94j94c { get; set; }
        public decimal? tdsamount { get; set; }
        public decimal? labourcess { get; set; }
        public decimal? royalty { get; set; }
        public decimal? labourinsurance { get; set; }
        public decimal retentions { get; set; }
        public string other { get; set; }
        public decimal? otheramount { get; set; }
        public decimal? netamount { get; set; }
        public decimal? sharegrants { get; set; }
        public decimal? sharebcloan { get; set; }
        public decimal? cbocontributionextraamount { get; set; }
        public decimal? totalbreakupamount { get; set; }
        public int? statusid { get; set; }
        public string createdby { get; set; }
        public string billdocattachment { get; set; }
        public string quatationsdocattachment { get; set; }
        public decimal? senctiongrantamount { get; set; }
        public string eslipnumber { get; set; }
        public string chequeno { get; set; }
        public string expensesdetails { get; set; }
        public string tendername { get; set; }
        public string paymentforname { get; set; }
        public string paymenttypename { get; set; }
        public List<dynamic> billdocattachmentdetails { get; set; }
        public List<dynamic> quatationsdocattachmentdetails { get; set; }
        public decimal? tenderappiedamountsharegrants { get; set; }
        public decimal? existingeslipnetamount { get; set; }
        public decimal? sharegrantsdeductions { get; set; }
        public decimal? sharebcloandeductions { get; set; }
        public decimal? cbocontributionextraamountdeductions { get; set; }
        public decimal? totalbreakupamountdeductions { get; set; }
        public decimal? basictotalbillamount { get; set; }
        public decimal? totalrabillamount { get; set; }
        public decimal? totaltranche { get; set; }
        public decimal? totalsharegrants { get; set; }
        public decimal? totaltranchecii { get; set; }
        public decimal? trancheonetwoandthreetotal { get; set; }
        public decimal? trancheoneandtwototal { get; set; }
        public decimal? totalsharegrantsdeductions { get; set; }
        public decimal? actualtotalsharegrants { get; set; }
        public decimal? actualtotalsharegrantsdeductions { get; set; }
        public string ispolicycompletedornot { get; set; }
        public string reportdocument { get; set; }
        public DateTime? auditdate { get; set; }
        public string auditreports { get; set; }
        public bool? isauditbythecaappointedbytheproject { get; set; }
        public bool? isTranche4Eslip { get; set; }
        public DateTime? eslipexpirationdate { get; set; }
        public DateTime? modifiedon { get; set; }
        public DateTime? BankRealisationDate { get; set; }
        public bool? isSuperUser { get; set; }
        //public string barcode { get; set; }

        //public EslipModel(long id_, int districtid_, string districtname_, string bankname_, string branchname_, string loanamount_, string currentaccountnumber_, string loanaccountnumber_, string vendorname_, string gstnumber_, string billno_, DateTime billdate_, decimal basic_, decimal gst_, decimal cgst_, decimal sgst_, decimal totalbillamount_, int paymentnature_, long tenderid_, decimal tendercost_, decimal totalcost_, decimal amountspent_, decimal balanceamount_, string sec94j94c_, decimal tdsamount_, decimal labourcess_, decimal royalty_, decimal labourinsurance_, decimal retentions_, string other_, decimal otheramount_, decimal netamount_, decimal sharegrants_, decimal sharebcloan_, decimal totalbreakupamount_, byte[] createdby_)
        //{
        //    this.id = id_;
        //    this.districtid = districtid_;
        //    this.districtname = districtname_;
        //    this.bankname = bankname_;
        //    this.branchname = branchname_;
        //    this.loanamount = loanamount_;
        //    this.currentaccountnumber = currentaccountnumber_;
        //    this.loanaccountnumber = loanaccountnumber_;
        //    this.vendorname = vendorname_;
        //    this.gstnumber = gstnumber_;
        //    this.billno = billno_;
        //    this.billdate = billdate_;
        //    this.basic = basic_;
        //    this.gst = gst_;
        //    this.cgst = cgst_;
        //    this.sgst = sgst_;
        //    this.totalbillamount = totalbillamount_;
        //    this.paymentnature = paymentnature_;
        //    this.tenderid = tenderid_;
        //    this.tendercost = tendercost_;
        //    this.totalcost = totalcost_;
        //    this.amountspent = amountspent_;
        //    this.balanceamount = balanceamount_;
        //    this.sec94j94c = sec94j94c_;
        //    this.tdsamount = tdsamount_;
        //    this.labourcess = labourcess_;
        //    this.royalty = royalty_;
        //    this.labourinsurance = labourinsurance_;
        //    this.retentions = retentions_;
        //    this.other = other_;
        //    this.otheramount = otheramount_;
        //    this.netamount = netamount_;
        //    this.sharegrants = sharegrants_;
        //    this.sharebcloan = sharebcloan_;
        //    this.totalbreakupamount = totalbreakupamount_;
        //    this.createdby = createdby;
        //}
    }

    public class EslipBankRealisationDateModel
    {
        public int? Id { get; set; }
        public DateTime? BankRealisationDate { get; set; }
    }

    public class CBOCommonDetails
    {
        public int check { get; set; }
        public string districtid { get; set; }
        public string cbonumber { get; set; }
        public string cbouserid { get; set; }
    }
    public class EslipModelView
    {
        public List<EslipModel> eslipmodel { get; set; }
    }
}