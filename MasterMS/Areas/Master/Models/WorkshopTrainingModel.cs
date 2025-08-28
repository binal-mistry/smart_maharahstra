using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class WorkshopTrainingModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int? Id { get; set; }
        public string datetime { get; set; }
        public int workshoptraining { get; set; }
        public string subject { get; set; }
        public string subjectlocal { get; set; }
        public string photo { get; set; }
        public string name { get; set; }
        public int? workshoptrainingid { get; set; }
        public bool? isenable { get; set; }
    }
}
