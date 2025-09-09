namespace MasterMS.Areas.Master.Models
{
    public class FaqMasterModel
    {
        public int chk { get; set; }
        public string userid { get; set; }

        public int id { get; set; }
        public int department { get; set; }
        public string question { get; set; }
        public string answer { get; set; }
        public string faqfile { get; set; }
        public int sequence { get; set; }
        public bool isactive { get; set; }
        public bool? isenable { get; set; }

    }
}
