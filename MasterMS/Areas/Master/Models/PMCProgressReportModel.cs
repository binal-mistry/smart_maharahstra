using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class PMCProgressReportModel
    {
        public int? chk { get; set; }
        public int? activityid { get; set; }
        public decimal? activitybudget { get; set; }
        public string expensedate { get; set; }
        public string userid { get; set; }
        public int? id { get; set; }
        public int? workcompleteid { get; set; }
        public WorkCompletionDetail WorkCompletionDetail { get;set;}
    }
    public class WorkCompletionDetail
    {
        public int? id { get; set; }
        public string workcompletionid { get; set; }
        public string workcompletiondescription { get; set; }
        public decimal? workcompletionbudget { get; set; }
        public string workcompletionexpensedate { get; set; }
        public string workcompletionremark { get; set; }
        public string workcompletionuploadfile { get; set; }
        public string isupgradationofkondwaslaughterhouse { get; set; }
        public string techauthoritysanctiondate { get; set; }
        public decimal? administartivesanctionamount { get; set; }
        public string administartivesanctiondate { get; set; }
        public string istenderpublished { get; set; }
        public string tenderpublishedfile { get; set; }
        public string workorderdate { get; set; }
        public string workorderfile { get; set; }
        public int? worktype { get; set; }
        public decimal? rabillamount { get; set; }
        public string rabilldate { get; set; }
        public string rabillremark { get; set; }
        
    }
}
