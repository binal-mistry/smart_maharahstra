using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TrainingModule.Models
{
    public class TrainingModuleModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? id { get; set; }
        public int eventtype { get; set; }
        public string eventtitle { get; set; }
        public string implemetingagency { get; set; }
        public int month { get; set; }
        public int institute { get; set; }
        public string institutename { get; set; }
        public string implemetingunit { get; set; }
        public int participanttype { get; set; }
        public int? participantdes { get; set; }
        public double batchsize { get; set; }
        public int duration { get; set; }
        public double norms { get; set; }
        public double amount { get; set; }
        public string scheme { get; set; }
        public string batchno { get; set; }
        public string year { get; set; }
        public int? accountcenterid { get; set; }
        public string implemetingunitids { get; set; }
        public string participantdesignationids { get; set; }
        public string implementunitdesignationid { get; set; }
        public List<ImplementationUnitDesignationMapping> participantdesignationlist { get; set; }
        public bool isapproval { get; set; }
        public string role { get; set; }
    }

    public class DropDownModule
    {
        public int check { get; set; }
        public string UserId { get; set; }
    }

    public class ViewPlannedEventModel
    {
        public int? id { get; set; }
        public int check { get; set; }
        public int? eventid { get; set; }
        public int? SchPlannedEventId { get; set; }
        public string userid { get; set; }
        public string fromdate { get; set; }
        public string todate { get; set; }
        public string reportingdate { get; set; }
        public string eventmode { get; set; }
        public string trainingvenue { get; set; }
        public string eventlink { get; set; }
        public string batchno { get; set; }
        public List<FacultyDetails> facultydetails { get; set; }
        public string trainingconame { get; set; }
        public string trainingconumber { get; set; }
        public string trainingcoemail { get; set; }
        public string daywiseschedule { get; set; }
        public string coursematerial { get; set; }
    }

    public class FacultyDetails
    {
        public int? Id { get; set; }
        public int? SchPlannedEventId { get; set; }
        public string NewFacultyName { get; set; }
        public string NewFacultySubeject { get; set; }
    }
    public class Nomination
    {
        public string userid { get; set; }
        public int chk { get; set; }
        public string role { get; set; }
        public int institute { get; set; }
        public int eventtype { get; set; }
        public int trainingsubject { get; set; }
        public int planeventmasterid { get; set; }
        public int scheduledeventmasterid { get; set; }
        public List<ParticipantDetail> participantDetails { get; set; }
        public List<EventAccountCeneterDetail> eventAccountCeneterDetail { get; set; }
        public int? accountcenterid { get; set; }
        public bool iscbotypeparticipant { get; set; }
    }
    public class ParticipantDetail
    {
        public int id { get; set; }
        public int planeventmasterid { get; set; }
        public int scheduledeventmasterid { get; set; }
        public int district { get; set; }
        public int block { get; set; }
        public string gender { get; set; }
        public string employeeid { get; set; }
        public int? designationid { get; set; }
        public string participantname { get; set; }
        public string emailid { get; set; }
        public string contactno { get; set; }
        public int? accountcenterid { get; set; }
        public string cbonumber { get; set; }
        public int? bodmasterid { get; set; }
        public int? cboformtype { get; set; }
        public int? socialcategoryid { get; set; }
        public string cbocode { get; set; }
    }
    public class EventAccountCeneterDetail
    {
        public int eventid { get; set; }
        public int implementingunitid { get; set; }
        public int accountcenterid { get; set; }
    }
    public class ImplementationUnitDetails
    {
        public string implementationunitids { get; set; }
        public bool iscbotype { get; set; }
    }
    public class ImplementationUnitDesignationMapping
    {
        public int? implementationunitdesignationmasterid { get; set; }
        public int? implementationunitid { get; set; }
        public int? designationmasterid { get; set; }
        public string designation_name { get; set; }
    }
    public class saveAndForwardModel
    {
        public int scheduleeventid { get; set; }
        public string userid { get; set; }
        public string loginuserroleid { get; set; }
        public int check { get; set; }
        public int accountcenterid { get; set; }
        public string role { get; set; }
        public int districtid { get; set; }
    }
    public class changestatusnominee
    {
        public int? participantid { get; set; }
        public string userid { get; set; }
        public string role { get; set; }
        public int? approvestatus { get; set; }
    }
    public class NotificationModel
    {
        public string eventtitle { get; set; }
        public string eventlink { get; set; }
        public string eventmode { get; set; }
        public string fromdate { get; set; }
        public string todate { get; set; }
        public string batchno { get; set; }
        public string venue { get; set; }
        public string eventtype { get; set; }
        public string reportingdate { get; set; }
        public List<facultyData> facultydetails { get; set; }
        public string daywiseschedule { get; set; }
        public string coursematerial { get; set; }
        public string trainingconame { get; set; }
        public string trainingconumber { get; set; }
        public string trainingcoemail { get; set; }
        public string institutename { get; set; }

        public List<ParticipantDetail> participantDetails { get; set; }
    }
    public class EventWiseNotificationDetail
    {
        public List<NotificationModel> notificationModels { get; set; }
    }
    public class facultyData
    {
        public string facultyname { get; set; }
        public string facultysubeject { get; set; }
    }
    public class uploadEventDocumentModel
    {
        public int chk { get; set; }
        public int scheduledeventmasterid { get; set; }
        public string document { get; set; }
        public string userid { get; set; }
    }

    public class ActivityBufferTimeModel
    {
        public string activityname { get; set; }
    }
    public class ImplementationwiseDesignationModel
    {
        public int? implementunitid { get; set; }
        public int eventid { get; set; }
        public string userid { get; set; }

        public bool isreplace { get; set; }
    }

    public class ReportModel
    {
        public int chk { get; set; }
        public string financialyear { get; set; }
        public string userid { get; set; }
    }

    public class OrgatizationWiseUserModel
    {
        public int userorgstructuremappingid { get; set; }
        public string userid { get; set; }
        public int orgid { get; set; }
        public int? createdby { get; set; }
        public DateTime createdon { get; set; }
        public bool status { get; set; }
        public bool isdeleted { get; set; }
        public bool isactive { get; set; }

    }

    public class UserIDAMModel
    {
        public string id { get; set; }
        public string userName { get; set; }
        public string email { get; set; }
        public string mobileNo { get; set; }
        public string firstName { get; set; }
        public string roleId { get; set; }
    }

    public class yearWiseTrainingReportModel
    {
        public string institute { get; set; }
        public string fromdate { get; set; }
        public string todate { get; set; }
        public bool isdefaultdata { get; set; }
        public string selectedyear { get; set; }
        public int? implementingagency { get; set; }
    }

    public class trainingDashboardData
    {
        public int? chk { get; set; }
        public int? instituteid { get; set; }
        public int? participanttype { get; set; }
        public string year { get; set; }
        public string userid { get; set; }
        public int? scheduleid { get; set; }
        public string gender { get; set; }
        public string cast { get; set; }
    }
}
