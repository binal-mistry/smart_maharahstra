using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GrievanceMS.Areas.AdminGrievance.Models
{
    public class UpdateGrievanceStatusModel
    {
        public int check { get; set; }
        public string UserId { get; set; }
        public int GrievanceID { get; set; }
        public int StatusId { get; set; }
        public int DistrictId { get; set; }
        public string Remarks { get; set; }
        public string Attachment { get; set; }
        public string ExpertUserId { get; set; }
        public int? LevelId { get; set; }
        public string NatureName { get; set; }
        public bool isReopened { get; set; }
        public int? accountcenterid { get; set; }
    }
}
