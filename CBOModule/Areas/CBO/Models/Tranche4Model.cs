using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class Tranche4Model
    {
        public int id { get; set; }
        public bool isauditbythecaappointedbytheproject { get; set; }
        public bool isfieldvisitbythetecnicalteamoftheproject { get; set; }
        public string attestedcopyOfbankpassbookloanamountofcbodoc { get; set; }
        public string amountdisbursed { get; set; }
        public string date { get; set; }
        public string ordercopy { get; set; }
        public bool isactive { get; set; }
        public string userid { get; set; }
        public string createdon { get; set; }
        public string tranchdemandcertificate { get; set; }
        public string projectcompletionreport { get; set; }
        public string insertedbyanotheruser { get; set; }
        public string auditdate { get; set; }
        public string finalinstallmentgrantdemanddate { get; set; }
        public string computationgrantdate { get; set; }
        public string projectcompleteddate { get; set; }
        public string amountdisbursedparta { get; set; }
        public string amountdisbursedpartb { get; set; }
        public string dateb { get; set; }
        public string ordercopyb { get; set; }
        public string auditreports { get; set; }
        public string fieldvisitreport { get; set; }
        public string geotaggedphoto { get; set; }
        public string audituc { get; set; }
        public string piurecommendationlatter { get; set; }
        public string attestedcopyofinvoice { get; set; }
        public string ucbalanceamount { get; set; }
        public string ucutilizedamount { get; set; }
    }
}
