using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GrievanceMS.Areas.AdminGrievance.Models
{
    public class UpdateGrievanceStatusModel
    {
        public int check { get; set; }
        public int userid { get; set; }
        public int grievanceid { get; set; }
        public int statusid { get; set; }
        public string remarks { get; set; }
        public string attachments { get; set; }
    }
}
