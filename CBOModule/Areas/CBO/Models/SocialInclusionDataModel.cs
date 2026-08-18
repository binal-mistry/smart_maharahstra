using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class SocialInclusionDataModel
    {
        public int? id { get; set; }
        public int? nooffpp { get; set; }
        public int? piu { get; set; }
        public string spacno { get; set; }
        public string spacdate { get; set; }
        public int? division { get; set; }
        public int? district { get; set; }
        public int? village { get; set; }
        public string cbocode { get; set; }
        public string cboname { get; set; }
        public string nameoffpc { get; set; }
        public int? fppnoofvillagecobvered { get; set; }
        public int? fpptotalno { get; set; }
        public int? fppmale { get; set; }
        public int? fppfemale { get; set; }
        public int? fppsmallandmarginal { get; set; }
        public int? fppsc { get; set; }
        public int? fppst { get; set; }
        public int? fpptenants { get; set; }
        public int? fpplandless { get; set; }
        public int? shnoofvillagecobvered { get; set; }
        public int? shtotalno { get; set; }
        public int? shmale { get; set; }
        public int? shfemale { get; set; }
        public int? shsmallandmarginal { get; set; }
        public int? shsc { get; set; }
        public int? shst { get; set; }
        public int? shtenants { get; set; }
        public int? shlandless { get; set; }
        public int? bodfpptotal { get; set; }
        public int? bodfppmale { get; set; }
        public int? bodfppfemale { get; set; }
        public int? bodfppsc { get; set; }
        public int? bodfppst { get; set; }
        public int? bodfppnoofwomen { get; set; }
        public int? bodtotal { get; set; }
        public int? bodmale { get; set; }
        public int? bodfemale { get; set; }
        public int? bodsc { get; set; }
        public int? bodst { get; set; }
        public int? bodnoofwomen { get; set; }
        public int? fpplandentitlement { get; set; }
        public int? landentitlement { get; set; }
        public string iswomenfpc { get; set; }
        public string fullytribalfpc { get; set; }
        public string partlytribalfpc { get; set; }
        public string commodity { get; set; }
        public string projectactivity { get; set; }
        public string infrastructurelandtype { get; set; }
        public string transferedonthenameofcbo { get; set; }
        public string leasedtocbo { get; set; }
        public string isgovleaseagreementcompleted { get; set; }
        public string islandowenedbycbo { get; set; }
        public string isprivateleaseagreementcompleted { get; set; }
        public string socialcategoryoflandowner { get; set; }
        public string issocialscreeningreportedbydiu { get; set; }
        public string issocialactionplanaccuratelyprepared { get; set; }
        public string islandnonencroachmentcertificateattched { get; set; }
        public string istribalpesavillagesproceeding { get; set; }
        public string istribalpesavillagesconsetlatterattached { get; set; }
        public string fppmaleper { get; set; }
        public string fppfemaleper { get; set; }
        public string fppsmallandmarginalper { get; set; }
        public string fppscper { get; set; }
        public string fppstper { get; set; }
        public string shmaleper { get; set; }
        public string shfemaleper { get; set; }
        public string shnooffpplessthan30per { get; set; }
        public string shsmallandmarginalper { get; set; }
        public string shnooffpplessthan80per { get; set; }
        public string shscper { get; set; }
        public string shnooffpplessthan7per { get; set; }
        public string shstper { get; set; }
        public string shnooffpplessthan6per { get; set; }
        public string bodfppmaleper { get; set; }
        public string bodfppfemaleper { get; set; }
        public string bodfppscper { get; set; }
        public string bodfppstper { get; set; }
        public string bodfppnoofwomenper { get; set; }        
        public string bodmaleper { get; set; }
        public string bodfemaleper { get; set; }
        public string bodnooffpplessthan20per { get; set; }
        public string bodscper { get; set; }
        public string bodstper { get; set; }
        public string bodnoofwomenper { get; set; }
        public string fpplandentitlementper { get; set; }
        public string landentitlementper { get; set; }
        public string sheetname { get; set; }
    }
    public class ValidationError
    {
        public string SheetName { get; set; }
        public int RowNo { get; set; }
        public int ColumnNo { get; set; }
        public string Value { get; set; }
        public string ErrorMessage { get; set; }
    }
    public class SocialInclusionData
    {
        public int chk { get; set; }
        public string district { get; set; }
        public string division { get; set; }
        public string piu { get; set; }
        public string reporttype { get; set; }
        public string projecttype { get; set; }
        public string completedcbo { get; set; }
    }

    public class CBOData
    {
        public string cbocode { get; set; }
        public string cboname { get; set; }
        public int? piuid { get; set; }
        public int? riuid { get; set; }
        public int? distrcitid { get; set; }
        public int? villageid { get; set; }
    }
}
