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
    public class PMCWeeklyMarketModel
    {
        public int? chk { get; set; }
        public string userid { get; set; }
        public int? id { get; set; }
        public int? workcompleteid { get; set; }
        public int? marketname { get; set; }
        public string marketdate { get; set; }
        public string fromdate { get; set; }
        public string todate { get; set; }
        public PMCWeeklyMarketDetail PMCWeeklyMarketDetail { get; set; }
        public List<CBOWiseWeeklyMarketDetail> CBOWiseWeeklyMarketDetail { get; set; }
    }
    public class PMCWeeklyMarketDetail
    {
        public int? id  { get; set; }
        public string workcompletionmasterid  { get; set; }
        public int? nameoffarmerweeklymarket  { get; set; }
        public string techsanctionauthorityfile  { get; set; }
        public string techsanctionauthoritydate  { get; set; }
        public decimal? administartiveamount  { get; set; }
        public string administrativedate  { get; set; }
        public string tenderpublishedfile { get; set; }
        public decimal? bidderamount { get; set; }
        public string bidderfile  { get; set; }
        public string workorderdate  { get; set; }
        public decimal? expences { get; set; }
        public string marketplace { get; set; }
        public string cboname { get; set; }
        public int? nooffarmer { get; set; }
        public string cropname  { get; set; }
        public int? broughtquentity { get; set; }
        public string commoditysold { get; set; }
        public decimal? cropwiserate { get; set; }
        public decimal? noofcitizenvisited { get; set; }
        public string dateofmarket  { get; set; }
        public string description { get; set; }
        public string workcompletionuploadfile { get; set; }
        public string workcompletionremark { get; set; }
        public decimal? rabillamount { get; set; }
        public string rabilldate { get; set; }
        public string rabillremark { get; set; }
        public string workcompletionexpensedate { get; set; }
        public string workcompletionrabillfile { get; set; }

    }
    public class CBOWiseWeeklyMarketDetail
    {
        public int? id { get; set; }
        public string cbocode { get; set; }
        public int? nooffarmers { get; set; }
        public int? cropid { get; set; }
        public int? cropquantity { get; set; }
        public int? cropcommodity { get; set; }
        public decimal? croprate { get; set; }
        public int? noofcitizenvisited { get; set; }
       
    }
    public class MRLTestingModel
    {
        public int? id { get; set; }
        public string userid { get; set; }
        public int? chk { get; set; }
        public string farmername { get; set; }
        public string cbocode {get;set;}
        public int? cropid { get; set; }
        public MRLTestingDetail MRLTestingDetail { get; set; }
    }
    public class MRLTestingDetail
    {
        public int? id { get; set; }
        public string cbocode { get; set; }
        public int riu { get; set; }
        public int diu { get; set; }
        public string farmername { get; set; }
        public string farmercontact { get; set; }
        public int cropid { get; set; }
        public string variety { get; set; }
        public string cultivationmethod { get; set; }
        public string lastpesticidespraydate { get; set; }
        public string sampletype { get; set; }
        public string samplecollectiondate { get; set; }
        public string quantitycollected { get; set; }
        public string collectedby { get; set; }
        public string labname { get; set; }
        public string dateofsampledispatch { get; set; }
        public string testresult { get; set; }
        public string detectedpesticides { get; set; }
        public string remarks { get; set; }
        public string mrltestingreportfile { get; set; }
    }
}
