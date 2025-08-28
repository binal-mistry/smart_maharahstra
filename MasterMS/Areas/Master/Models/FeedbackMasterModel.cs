using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class FeedbackMasterModel
    {
        public int feedBackId { get; set; }
        public string feedbackName { get; set; }
        public string feedbackNameLocal { get; set; }
        public int feedbackTypeId { get; set; }
        public bool isActive { get; set; }
        public string userId { get; set; }
        public string lang { get; set; }
        public string radioBtnValues { get; set; }
        public string radioBtnValuesLocal { get; set; }
        public bool? isenable { get; set; }
    }

    public class FeedbackModel
    {
        public int check { get; set; }
        public string feedbackId { get; set; }
        public string fullName { get; set; }
        public string mobileNo { get; set; }
        public string emailAddress { get; set; }
        public string gender { get; set; }
        public string message { get; set; }
        public string userId { get; set; }
        public string lang { get; set; }
        public int otpcode { get; set; }
    }
}
