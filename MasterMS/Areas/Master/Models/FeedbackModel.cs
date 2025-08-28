using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class FeedbackMasterDetailModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string name { get; set; }
        public int district { get; set; }
        public int taluka { get; set; }
        public string feedback { get; set; }
        public string feedbacktype { get; set; }
        public string filename { get; set; }
        public bool? isenable { get; set; }
    }
}
