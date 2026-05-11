namespace CBOModule.Areas.CBO.Models
{
    public class PPMapMonthlyDetails
    {
        public int id { get; set; }
        public string contactpersonnumber { get; set; }
        public string contactname { get; set; }
        public int nameofinfrastructure { get; set; }
        public string capacity{ get; set; }
        public string cropcategory { get; set; }
        public string cropsubcategory { get; set; }
        public string quantity { get; set; }
        public string revenue { get; set; }
        public string buyername { get; set; }
        public string proofoftrade { get; set; }
        public int cropmasterid { get; set; }
        public string userid { get; set; }
        public string cbonumber { get; set; }
        public int yearid { get; set; }
        public int  monthid { get; set; }
    }

    public class PPMapMonthlyReportModel
    {
        public int diu { get; set; }
        public string riu { get; set; }
        public string piu { get; set; }
        public string yearid { get; set; }
        public string userid { get; set; }
        public string crop { get; set; }
        public int chk { get; set; }
        public string projecttype { get; set; }
    }
}
