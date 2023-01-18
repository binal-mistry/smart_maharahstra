using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class FeedbackMasterModel
    {
        public Int64 feedBackId { get; set; }
        public string feedbackName { get; set; }
        public string feedbackNameLocal { get; set; }
        public Int32 feedbackTypeId { get; set; }
        public bool isActive { get; set; }
        public Int64 userId { get; set; }
        public string lang { get; set; }
    }
}
