using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO
{
    public class TrainingDetailsModel
    {
        public int id { get; set; }
        public string cbonumber { get; set; }
        public string trainingname { get; set; }
        public string duration { get; set; }
        public string organizingagencyname { get; set; }
        public string topicscovered { get; set; }
        public string participatedtrainingmembername { get; set; }
        public bool isactive { get; set; }
        public string userId { get; set; }
        public string createdon { get; set; }
    }
}
