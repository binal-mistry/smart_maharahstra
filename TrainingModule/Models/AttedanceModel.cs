using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TrainingModule.Models
{
    public class AttedanceModel
    {
        public int scheduleid { get; set; }
        public string scheduleplandate { get; set; }
        public string createdby { get; set; }
        public List<Trainingattedance> trainingattedancedata { get; set; }
    }
    public class Trainingattedance
    {

        public Int64 id { get; set; }
        public Int64 planid { get; set; }
        public Int64 scheduleid { get; set; }
        public string scheduleplandatestr { get; set; }

        public string scheduleplandate { get; set; }
        public Int64 trainingassigneuserid { get; set; }
        public bool ispresent { get; set; }
        public bool isactive { get; set; }
    }
    public class EventAttadanceAttachmentModel {        
        public int id { get; set; }
        public int eventid { get; set; }
        public string eventdate { get; set; }
        public string attachment { get; set; }
        public bool isactive { get; set; }
        public string createdby { get; set; }
    }
}
