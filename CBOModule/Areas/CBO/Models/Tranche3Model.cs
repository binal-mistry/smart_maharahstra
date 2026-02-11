using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class Tranche3Model
    {
        public int id { get; set; }
        public int caseid { get; set; }
        public bool istotalamountrisedforfirsttrancheisexpended { get; set; }
        public string utilizationcertificatehiredbycbodoc { get; set; }
        public string attestedcopyofbankpassbookofloanaccountofcbodoc { get; set; }
        public string attestedcopyofbankpassbookofcurrentaccountofcbodoc { get; set; }
        public string cboattestedcpoiesofinvoiceforexpendituredoc { get; set; }
        public bool? isdepositionofequivalentbeneficiarycontributionbyCBO { get; set; }
        public string attestedcopyofbankpassbookofspecialaccountofcbodoc { get; set; }
        public bool? isinspectionbytheconcerneddiuaccountant { get; set; }
        public bool? isfieldvisitbythetecnicalteamoftheproject { get; set; }
        public string thirdtranchedemandcertificatesdoc { get; set; }
        public string amountdisbursed { get; set; }
        public string date { get; set; }
        public string ordercopy { get; set; }
        public bool isactive { get; set; }
        public string userid { get; set; }
        public string createdon { get; set; }
        public string ispolicycompletedornot { get; set; }
        public string reportdocument { get; set; }
        public string insertedbyanotheruser { get; set; }
        public string thirdinstallmentgrantdemanddate { get; set; }
        public string amountdisbursedparta { get; set; }
        public string amountdisbursedpartb { get; set; }
        public string dateb { get; set; }
        public string ordercopyb { get; set; }
        public bool isauditbythecaappointedbytheproject { get; set; }
        public string geotaggedphoto { get; set; }
        public string auditdate { get; set; }
        public string auditreports { get; set; }
        public string piurecommendationlatter { get; set; }
        public string ucbalanceamount { get; set; }
        public string ucutilizedamount { get; set; }

        public string cacertifieddocument { get; set; }
    }
}
