using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class Tranche1Model
    {
        public int id { get; set; }
        public int caseid { get; set; }
        public bool isopeningdedicatedbankac { get; set; }
        public string bankname { get; set; }
        public string bankbranchaddress { get; set; }
        public string bankaccountnumber { get; set; }
        public string ifcscode { get; set; }
        public string grantagreementdoc { get; set; }
        public string sanctionbankloan { get; set; }
        public bool? isspecialaccountforsmart { get; set; }
        public string ismoneydepositedincurrac { get; set; }
        public bool istechnicalapproval { get; set; }
        public bool ishiretallypersonbycbo { get; set; }
        public bool ispurchaseoftallyacbycbo { get; set; }
        public string firsttranchecertificates { get; set; }
        public string amountdisbursed { get; set; }
        public string date { get; set; }
        public string ordercopy { get; set; }
        //public List<Tranche1details> tranchedetail { get; set; }
        public bool isactive { get; set; }
        public string userid { get; set; }
        public string createdon { get; set; }
        public string latestbankstatement { get; set; }
        public string landingbankname { get; set; }
        public string branchname { get; set; }

        /* Load Approval Fields  */
        public string nameofbank { get; set; }
        public string accountnumber { get; set; }
        public decimal loanamount { get; set; }
        public string dateofloansaction { get; set; }
        public string insertedbyanotheruser { get; set; }
        public string grantagreementdate { get; set; }
        public string firstinstallmentgrantdemanddate { get; set; }
        public bool isaifcaseapproval { get; set; }

        public string amountdisbursedparta { get; set; }
        public string amountdisbursedpartb { get; set; }
        public string dateb { get; set; }
        public string ordercopyb { get; set; }

        public string ciiamount { get; set; }
        public string ciidate { get; set; }
        public string ciiordercopy { get; set; }
    }

    public class Tranche1details
    {
        public int tranche1detailid { get; set; }
        public int detailcategoryid { get; set; }
        public string refno { get; set; }
        public string contractdesc { get; set; }
        public int stageid { get; set; }
        public int noofcontract { get; set; }
        public long unitcost { get; set; }
        public long totalcost { get; set; }
        public string procurementmethod { get; set; }
        public string reviewby { get; set; }
        public string expectedbidopeningdate { get; set; }
        public string actualcontractdate { get; set; }
        public long actualcontractamount { get; set; }
        public string comments { get; set; }
        public bool isactive { get; set; }

    }
}
