using System.Collections.Generic;

namespace CBOModule.Areas.CBO.Models
{
    public class CBOAuditModel
    {
        public string userid { get; set; }
        public int diuid { get; set; }
        public int pcheck { get; set; }
        public string cbouserid { get; set; }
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
        public bool riuapprovereject { get; set; }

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
    }

    public class PartOneDetails
    {
        public int id { get; set; }
        public string srno { get; set; }
        public string particulars { get; set; }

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

    }
}
