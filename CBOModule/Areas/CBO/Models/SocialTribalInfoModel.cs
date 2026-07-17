using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class SocialTribalInfoModel
    {
        public int? nooffpp { get; set; }
        public int? piu { get; set; }
        public string spacno { get; set; }
        public int? division { get; set; }
        public int? district { get; set; }
        public int? village { get; set; }
        public string schedulearea { get; set; }
        public string cbocode { get; set; }
        public string cboname { get; set; }
        public string nameoffpc { get; set; }
        public int? shnoofvillagecovered { get; set; }
        public int? shnoofpesavillage { get; set; }
        public int? shtotalno { get; set; }
        public int? shmale { get; set; }
        public int? shfemale { get; set; }
        public int? shsmallandmarginal { get; set; }
        public int? shsc { get; set; }
        public int? shst { get; set; }
        public string shpercentageofst { get; set; }
        public int? shpvtgs { get; set; }
        public int? bodtotalno { get; set; }
        public int? bodmale { get; set; }
        public int? bodfemale { get; set; }
        public int? bodsc { get; set; }
        public int? bodst { get; set; }
        public int? bodpvtgs { get; set; }
        public int? noofwomenhavinglandentitle { get; set; }
        public string commodity { get; set; }
        public string infrastructure { get; set; }
        public string weatherinfraisinpesavillage { get; set; }
        public string ispesavillageproceeding { get; set; }
        public string ispesavillageconsentletterofgramsabha { get; set; }
        public string infrastructurelandtype { get; set; }
        public string transferedonthenameofcbo { get; set; }
        public string leasedtocbo { get; set; }
        public string govleasedagreementcompleted { get; set; }
        public string landisownedbycbo { get; set; }
        public string landisavailedon29yearsreg { get; set; }
        public string socialcategoryoflandowener { get; set; }
        public string socialscreeningreportbydiu { get; set; }
        public string socialactionplanpreparedaccurately { get; set; }
        public string landnonencroachmentcertificate { get; set; }
        public string percentageofstshareholder { get; set; }
        public string percentageofpvtgsshareholder { get; set; }
        public string percentageofstbod { get; set; }
        public string percentageofpvtgsbod { get; set; }
        public string percentageofwomenshareholder { get; set; }
        public string percentageofwomenbod { get; set; }        
    }
    public class SocialTribalData
    {
        public int chk { get; set; }
        public string district { get; set; }
        public string division { get; set; }
        public string piu { get; set; }
        public string schedulearea { get; set; }
        public string projecttype { get; set; }
    }
}
