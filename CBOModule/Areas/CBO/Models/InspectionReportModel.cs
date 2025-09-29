using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class InspectionReportModel
    {
        public int id { get; set; }
        public string cboid { get; set; }
        public string photoname { get; set; }
        public List<dynamic> photonames { get; set; }
        public string photosize { get; set; }
        public List<dynamic> photosizes { get; set; }
        public string photolatlong { get; set; }
        public List<dynamic> photolatlongs { get; set; }
        public string inspectedby { get; set; }
        public List<dynamic> inspectedbys { get; set; }
        public string inspectedbyname { get; set; }
        public string filename { get; set; }
        public List<dynamic> filenames { get; set; }
        public string filesize { get; set; }
        public List<dynamic> filesizes { get; set; }
        public string remarks { get; set; }
        public string userid { get; set; }

        public bool isdraft { get; set; }
        public int noofmemberpresent { get; set; }

        public string inspectionuserrole { get; set; }

        public List<dynamic> inspectionuserroles { get; set; }

        public string inspectionofficername { get; set; }

        public string inspectiondatetime { get; set; }

        public string approvedsubproject { get; set; }
        public List<dynamic> approvedsubprojects { get; set; }

        public string address { get; set; }

        public string photoname2 { get; set; }
        public List<dynamic> photonames2 { get; set; }
        public string photosize2 { get; set; }
        public List<dynamic> photosizes2 { get; set; }
        public string photolatlong2 { get; set; }
        public List<dynamic> photolatlongs2 { get; set; }

        public string inspectionreportcomments { get; set; }

    }

    public class InspectedByListModel
    {
        public int id { get; set; }
        public string name { get; set; }
    }

    public class InspectionUserRole
    {
        public int id { get; set; }
        public string name { get; set; }
    }

    public enum userrole
    {
        Directors = 1,
        PCMU = 2,
        PIU = 3,
        RIU = 4,
        DIU = 5

    }

    public class InspectionReportTenderModel
    {
        public int id { get; set; }

        public string subprojectname { get; set; }
    }

    public class OtherInspectionReportModel
    {
        public int id { get; set; }
        public string cboid { get; set; }
        public string activityname { get; set; }
        public string inspectionuserrole { get; set; }
        public List<dynamic> inspectionuserroles { get; set; }
        public string inspectedby { get; set; }
        public List<dynamic> inspectedbys { get; set; }
        public string inspectedbyname { get; set; }
        public int noofmemberpresent { get; set; }
        public string inspectionofficername { get; set; }
        public string inspectiondatetime { get; set; }
        public string visitpurpose { get; set; }
        public string photoname { get; set; }
        public List<dynamic> photonames { get; set; }
        public string photosize { get; set; }
        public List<dynamic> photosizes { get; set; }
        public string photolatlong { get; set; }
        public List<dynamic> photolatlongs { get; set; }
        public string address { get; set; }
        public string photoname2 { get; set; }
        public List<dynamic> photonames2 { get; set; }
        public string photosize2 { get; set; }
        public List<dynamic> photosizes2 { get; set; }
        public string photolatlong2 { get; set; }
        public List<dynamic> photolatlongs2 { get; set; }
        public string remarks { get; set; }
        public string visitreport { get; set; }
        public string userid { get; set; }
        public bool isdraft { get; set; }

    }
}
