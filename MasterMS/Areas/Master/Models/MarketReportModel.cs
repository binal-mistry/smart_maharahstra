using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class MarketReportModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string datetime { get; set; }
        public string reportname { get; set; }
        public string reportnamelocal { get; set; }
        public string reporttype { get; set; }
        public string reportdocument { get; set; }
        public string reportdocumentlocal { get; set; }
        public bool? isenable { get; set; }
    }

    public class MarketReportDataModel
    {
        public List<MarketReportModel> marketReportModel { get; set; }
        public List<PreviousDateModel> previousDateModel { get; set; }
        public List<CurrentDateModel> currentDateModel { get; set; }
    }
    public class CurrentDateModel
    {
        public int? Id { get; set; }
        public string reportname { get; set; }
        public string reportnamelocal { get; set; }
        public string reporttype { get; set; }
        public string reportdocument { get; set; }
        public string reportdocumentlocal { get; set; }
        public string datetime { get; set; }
        public bool? isenable { get; set; }
    }
    public class PreviousDateModel
    {
        public int? Id { get; set; }
        public string reportname { get; set; }
        public string reportnamelocal { get; set; }
        public string reporttype { get; set; }
        public string reportdocument { get; set; }
        public string reportdocumentlocal { get; set; }
        public string datetime { get; set; }
        public bool? isenable { get; set; }
    }
}
