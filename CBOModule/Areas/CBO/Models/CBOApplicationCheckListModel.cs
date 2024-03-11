using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class CBOApplicationCheckListModel
    {
        public int id { get; set; }
        public string cbonumber { get; set; }
        public string nameofcboaddress { get; set; }
        public string responsiblepersonname { get; set; }
        public string subprojecttype { get; set; }
        public string legalregistrationact { get; set; }
        public string cboregistrationnumberanddate { get; set; }
        public bool isaspercriteria { get; set; }
        public decimal personalfarmer { get; set; }
        public decimal othersfarmermanufacturer { get; set; }
        public decimal savingsgroup { get; set; }
        public bool isaspercriteriacboshareholders { get; set; }
        public double year { get; set; }
        public decimal rupes { get; set; }
        public bool isaspercriteriaofcbsturnover { get; set; }
        public string buyernameandcontactdetails { get; set; }
        public bool buyerregardingtrustworthiness { get; set; }
        public bool? isbuyeroftogethernessagreement { get; set; }
        public string marketcontactgrowthcase1 { get; set; }
        public bool? marketcontactgrowthcase2 { get; set; }
        public string marketcontactgrowthcase2details { get; set; }
        public bool isinstitutiontrueinsenseallofshareholders { get; set; }
        public string regionalvisitbygivingbycbo { get; set; }
        public string recommenddoneaccordingtocbo { get; set; }
        public string uploaddocument { get; set; }
        public List<dynamic> uploaddocumentdata { get; set; }
        public string userid { get; set; }
        public List<TurnoverfromBusinessModel> turnoverfromBusinessModels { get; set; }
        public List<CBOAgriculturalProduceDetailsModel> cboAgriculturalProduceDetailsModels { get; set; }
        public string roccertificatedoc { get; set; }
        public List<dynamic> roccertificatedocdata { get; set; }
        public string cscertificatedoc { get; set; }
        public List<dynamic> cscertificatedocdata { get; set; }
        public string auditreportdoc { get; set; }
        public List<dynamic> auditreportdocdata { get; set; }
        public string moucopydoc { get; set; }
        public List<dynamic> moucopydocdata { get; set; }
    }

    public class TurnoverfromBusinessModel
    {
        public int id { get; set; }
        public string cbobusiness { get; set; }
        public decimal turnoveramount { get; set; }
    }

    public class CBOAgriculturalProduceDetailsModel
    {
        public int id { get; set; }
        public string cropname { get; set; }
        public decimal buyerfromthecbo { get; set; }
        public string agriculturalproducequality { get; set; }
        public string ratesofcertaintymethod { get; set; }
    }
}
