using System.Collections.Generic;

namespace TrainingModule.Models
{
    public class OtherTrainingModuleModel
    {
        public string UserId { get; set; }

        public string batchno { get; set; }

        public string filename { get; set; }

        public List<OtherTrainingDetailsModel> trainingdetails { get; set; } 

    }

    public class OtherTrainingDetailsModel
    {
        public string implemetingagency { get; set; }
        public int eventtype { get; set; }
        public string year { get; set; }
        public int month { get; set; }
        public string fromdate { get; set; }
        public string todate { get; set; }
        public int noofdays { get; set; }
        public string batchno { get; set; }
        public int institute { get; set; }
        public string eventmode { get; set; }
        public string trainingvenue_link { get; set; }
        public int participanttype { get; set; }
        public string expenditure { get; set; }
        public string cboattendancefilename { get; set; }
        public string staffattendancefilename { get; set; }
        public int cbofrompiu { get; set; }
        public int totalcbo { get; set; }
        public int malecbo { get; set; }
        public int femalecbo { get; set; }
        public int scstcbo { get; set; }
        public int othercbo { get; set; }
        public string componentname { get; set; }
        public string trainingname { get; set; }
        public string componentcode { get; set; }
        public int trainingtitleid { get; set; }
        public string typeOfData { get; set; }
        public string participantattendancepdf { get; set; }
        public string eventphoto { get; set; }
        public int uniquecbo { get; set; }
    }

    public class AttachmentDetails
    {
        public string filename { get; set; }
        public string UserId { get; set; }
        public string typeOfData { get; set; }
    }

    public class CBOAttendanceDetails
    {
        public string piu { get; set; }
        public string district { get; set; }
        public string taluka { get; set; }
        public string gender { get; set; }
        public string cast { get; set; }
        public string cbocode { get; set; }
        public string cboname { get; set; }
        public string designation { get; set; }
        public string name { get; set; }
        public string email { get; set; }
        public string contactno { get; set; }
    }

    public class StaffAttendanceDetails
    {
        public string district { get; set; }
        public string taluka { get; set; }
        public string gender { get; set; }
        public string cast { get; set; }
        public string participantDesignation { get; set; }
        public string participantName { get; set; }
        public string email { get; set; }
        public string contactno { get; set; }
    }

    public class AttendanceCountDetails
    {
        public int cbofrompiu { get; set; }
        public int totalcbo { get; set; }
        public int malecbo { get; set; }
        public int femalecbo { get; set; }
        public int scstcbo { get; set; }
        public int othercbo { get; set; }
        public int uniquecbo { get; set; }
    }
    public class OtherTrainingEventReportModel
    {
        public int chk { get; set; }
        public string piu { get; set; }
        public string riu { get; set; }
        public int? diu { get; set; }
        public string cbocode { get; set; }
        public string designation { get; set; }
        public string training_conducted_by { get; set; }
        public int? eventtype { get; set; }
        public string eventid { get; set; }
        public string userid { get; set; }
        public int? institute { get; set; }
        public string implemetingagency { get; set; }
        public string componentname { get; set; }
        public string trainingname { get; set; }
    }
}
