using System.Collections.Generic;

namespace CBOModule.Areas.CBO.Models
{
    public class CBOAuditModel
    {
        public string userid { get; set; }
        public int? diuid { get; set; }
        public int pcheck { get; set; }
        public string cbouserid { get; set; }
        public int? cboformid { get; set; }
        public bool isAuditOneLevelZero { get; set; }
        public int? piu { get; set; }
        public int? riu { get; set; }
        public string columntype {get;set;}
        public int? auditformid { get; set; }
        public string auditorid { get; set; }
    }

    public class PreAuditOneModel
    {
        public string userid { get; set; }
        public bool saveasdraft { get; set; }

        public int check { get; set; }

        public List<PreAuditOneDetails> PreAuditOneDetails { get; set; }

    }

    public class PreAuditOneDetails
    {
        public int preauditoneid { get; set; }
        public string diuuserid { get; set; }

        public string riuuserid { get; set; }
        public string cbouserid { get; set; }
        public bool isdiuhasvalue { get; set; }

        public string diudetails { get; set; }
        public string diufileupload { get; set; }
        public bool riuapprovedreject { get; set; }

        public string riuremarks { get; set; }
        public string riuinspectionreport { get; set; }

    }

    public class AuditOneModel
    {
        public string userid { get; set; }
        public bool saveasdraft { get; set; }

        public int check { get; set; }
        public List<PartOneDetails> PartOneDetails { get; set; }
        public List<PartTwoDetails> PartTwoDetails { get; set; }

        public string cbouserid { get; set; }
    }

    public class PartOneDetails
    {
        public int id { get; set; }
        public string srno { get; set; }
        public string particulars { get; set; }

        public string cbouserid { get; set; }
        public string userid { get; set; }
        public bool? isauditorhasvalue { get; set; }
        public string details { get; set; }
        public string fileuploads{get;set;}
        public bool? isfileupload { get; set; }

    }
    public class PartTwoDetails
    {
        public int id { get; set; }
        public string srno { get; set; }
        public string particulararea { get; set; }
        public string subquestions { get; set; }
        public bool? isparent { get; set; }

        public int? parentid { get; set; }
        public int? sactionid { get; set; }

        public string cbouserid { get; set; }
        public string userid { get; set; }
        public string auditorobservation { get; set; }
        public string auditorsupportingdocuments { get; set; }
        public string cbocompliance1 { get; set; }
        public string cbosupportingdocuments { get; set; }
        public string cbocompliance2 { get; set; }
        public string cbosupportingdocuments2 { get; set; }
        public string cbocompliance3 { get; set; }
        public string cbosupportingdocuments3 { get; set; }
        public bool? auditorstatuspara { get; set; }
        public string reason { get; set; }

        public bool? auditorstatuspara2 { get; set; }
        public string reason2 { get; set; }

        public bool? auditorstatuspara3 { get; set; }
        public string reason3 { get; set; }

        public bool? islist { get; set; }
        public int? sequance { get; set; }

    }

    public class cboAuditorMappingModel
    {
        public int pcheck { get; set; }
        public string cbouserid { get; set; }
        public string audit1auditoruserid { get; set; }

        public string audit2auditoruserid { get; set; }
        public string oldauditoruserid { get; set; }
        public string loginuserid { get; set; }

        public bool isspecialaudit { get; set; }
    }
}
