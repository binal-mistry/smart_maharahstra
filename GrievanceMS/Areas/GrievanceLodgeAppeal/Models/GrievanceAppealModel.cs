using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GrievanceMS.Areas.GrievanceLodgeAppeal.Models
{
    public class GrievanceAppealModel
    {
        public int check { get; set; }
        public string userid { get; set; }
        public int grievanceid { get; set; }
        public int statusid { get; set; }
        public string userremarks { get; set; }
        public string attachment { get; set; }
        public int? levelid { get; set; }
    }
}
