using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TrainingModule.Models
{
    public class FeedbackModel
    {
        public int scheduleid { get; set; }
        public int eventid { get; set; }
        public int participantid { get; set; }
        public string suggestion { get; set; }
        public DateTime createdon { get; set; }
        public List<GeneralFeedbackModel> generalfeedbackdata { get; set; }
        public List<FacultyWiseTrainingFeedbackModel> facultywisetrainingfeedbackdata { get; set; }
    }
    public class GeneralFeedbackModel
    {
        public int generalratingmasterid { get; set; }
        public int? ratingmasterid { get; set; }
    }

    public class FacultyWiseTrainingFeedbackModel
    {
        public string nameoffaculty { get; set; }
        public string trainingsubject { get; set; }
        public int? ratingmasterid { get; set; }
    }

    public class GeneratefeedbackModel
    {
        public int scheduleid { get; set; }
        public int eventid { get; set; }
        public string eventtitle { get; set; }
        public string schedulelink { get; set; }
        public string batchno { get; set; }
        public string venue { get; set; }
        public string fromdate { get; set; }
        public string feedbackgenerateddate { get; set; }
        public DateTime createdon { get; set; }
        public string createdby { get; set; }

        public int check { get; set; }
        public int? typeofeventid { get; set; }
        public int? monthid { get; set; }
        public bool iscbotypeparticipant { get; set; }

    }
    public class employee
    {
        public int id { get; set; }
        public string emailid { get; set; }
        public string contactno { get; set; }
    }
}
