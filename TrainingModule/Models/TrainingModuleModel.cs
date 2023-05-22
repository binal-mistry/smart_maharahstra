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
        public int month { get; set; }
        public int institute { get; set; }
        public string implemetingunit { get; set; }
        public int participanttype { get; set; }
        public int participantdes { get; set; }
        public double batchsize { get; set; }
        public int duration { get; set; }
        public double norms { get; set; }
        public double amount { get; set; }
        public string scheme { get; set; }
    }

    public class DropDownModule
    {
        public int check { get; set; }
        public string UserId { get; set; }
    }
}
