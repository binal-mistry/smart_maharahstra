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
        public int ratingmasterid { get; set; }
    }

    public class FacultyWiseTrainingFeedbackModel
    {
        public int generalratingmasterid { get; set; }
        public int ratingmasterid { get; set; }
    }
}
