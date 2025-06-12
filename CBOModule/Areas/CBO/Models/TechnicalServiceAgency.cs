using DocumentFormat.OpenXml.Office2010.ExcelAc;
using System.Collections.Generic;

namespace CBOModule.Areas.CBO.Models
{
    public class TechnicalServiceAgency
    {
        public int id { get; set; }
        public string userid { get; set; }
        public int piuid { get; set; }

        public int assessmentid { get; set; }
        public TechnicalServiceAgencyInfo technicalserviceagencyinfo { get; set; }
        public List<ContractDetails> contractdetails { get; set; }
    }

    public class TechnicalServiceAgencyInfo
    {
        public int id { get; set; }
        public int piuname { get; set; }
        public string assismentname { get; set; }
        public string technicalserviceprovidername { get; set; }
        public string contractsigndate { get; set; }
        public string fromdate { get; set; }
        public string todate { get; set; }
        public  int noofmonth { get; set; }
        public string contractamount { get; set; }
        public string contractsignfile { get; set; }
        public string extensionfromdate { get; set; }
        public string extensiontodate { get; set; }
        public int? extensionnoofmonth { get; set; }
        public string extensioncontractamount { get; set; }
        public string extensioncontractsignfile { get; set; }
    }

    public class ContractDetails
    {
        public int id { get; set; }
        public string deliverabledetails { get; set; }
        public string deliverablecompletionfromdate { get;set;}
        public string deliverablecompletiontodate { get;set;}
        public int deliverablecompletionperiod { get;set;}
        public string workcompletedfromdate { get;set; }
        public string workcompletedtodate { get;set;}
        public int deliverablecompletionmonth { get;set;}
        public string delayreason { get;set;}
        public string contractpayment { get;set;}
        public string paymentamount { get;set;}
        public string reportdate { get;set; }
        public string reportfile { get;set;}
        public string contractdonepayment { get;set;}
        public string Paymentmadeagainstdeliverable { get;set;}
        public string pendingbill { get;set;}
        public string paymentdate { get;set;}
        public string remark { get;set; }
        public string actualworkdescription { get; set; }
        public int? paymenttype { get; set; }
        public int? uniquedeliverables { get; set; }
        public int? uniquepaymenttype { get; set; }
        public int? partpaymenttype { get; set; }
        public List<DeliverableActualWorkCompletionDetail> DeliverableActualWorkCompletionDetails { get; set; }
    }
    public class DeliverableActualWorkCompletionDetail
    {
        public string deliverabledetails { get; set; }
        public int? uniquedeliverables { get; set; }
        public int? uniquepaymenttype { get; set; }
        public string deliverablecompletionfromdate { get; set; }
        public string deliverablecompletiontodate { get; set; }
        public int deliverablecompletionperiod { get; set; }
        public string workcompletedfromdate { get; set; }
        public string workcompletedtodate { get; set; }
        public int deliverablecompletionmonth { get; set; }
        public string delayreason { get; set; }
        public string contractpayment { get; set; }
        public string paymentamount { get; set; }
        public string reportdate { get; set; }
        public string reportfile { get; set; }
        public string contractdonepayment { get; set; }
        public string Paymentmadeagainstdeliverable { get; set; }
        public string pendingbill { get; set; }
        public string paymentdate { get; set; }
        public string remark { get; set; }
        public string actualworkdescription { get; set; }
        public int? paymenttype { get; set; }
        public int? partpaymenttype { get; set; }
    }
    public class TechnicalServiceAgencyDetailsList
    {
        public int UniqueNumber { get; set; }
        public int uniquecontract { get; set; }
        public int techid { get; set; }
        public string assismentname { get; set; }
        public string technicalserviceprovidername { get; set; }
        public string contractamount { get; set; }
        public string contractsigndate { get; set; }
        public string deliverabledetails { get; set; }
        public string deliverablecompletionperiod { get; set; }
        public string actualperiod { get; set; }
        public string delayreason { get; set; }
        public string contractpayment { get; set; }
        public string reportdate { get; set; }
        public string billamount { get; set; }
        public string paymentmadeagainstdeliverable { get; set; }
        public string pendingbill { get; set; }
        public string paymentdate { get; set; }
        public string actualworkdescription { get; set; }
        public string reportfile { get; set; }
        public string piuname { get; set; }
        public string paymenttype { get; set; }
        public int? partpaymenttype { get; set; }
        public int UniquedeliverabledetailsNumber { get; set; }
        public int UniqueDeliverabledetails { get; set; }

    }

    public class TechnicalServiceAgencyReportData
    {
        public int UniqueNumber { get; set; }
        public int uniquecontract { get; set; }
        public int techid { get; set; }
        public string assismentname { get; set; }
        public string technicalserviceprovidername { get; set; }
        public string contractamount { get; set; }
        public string contractsigndate { get; set; }
        public string piuname { get; set; }
        public int UniquedeliverabledetailsNumber { get; set; }
        public int UniqueDeliverabledetails { get; set; }
        public List<TechnicalServiceAgencyReportContractDetails> technicalServiceAgencyReportContractDetails { get; set; }
    }

    public class TechnicalServiceAgencyReportContractDetails
    {
        public string deliverabledetails { get; set; }
        public string deliverablecompletionperiod { get; set; }
        public string actualperiod { get; set; }
        public string delayreason { get; set; }
        public string contractpayment { get; set; }
        public string reportdate { get; set; }
        public string billamount { get; set; }
        public string paymentmadeagainstdeliverable { get; set; }
        public string pendingbill { get; set; }
        public string paymentdate { get; set; }
        public string actualworkdescription { get; set; }
        public string reportfile { get; set; }
        public string paymenttype { get; set; }
        public int? partpaymenttype { get; set; }
        public int? UniqueDeliverabledetails { get; set; }
        public List<TechnicalServiceAgencyReportContractDetails> paymentWiseTSAReportData { get; set; }

    }
}
