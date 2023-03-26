using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GrievanceMS.Areas.GrievanceLodgeStatus.Models
{
    public class GrievanceStatusModel
    {
        public string userid { get; set; }
        public string contactno { get; set; }
        public string grievancecode { get; set; }
        public int srno { get; set; }
        public int grievanceid { get; set; }
        public string grievancenature { get; set; }
        public string naturename { get; set; }
        public string grievancedescription { get; set; }
        public string createdon { get; set; }
        public string name { get; set; }
        public int levelid { get; set; }
        public string levelname { get; set; }
        public int statusid { get; set; }
        public string statusname { get; set; }
        public string mobileno { get; set; }
        public string designatedofficer { get; set; }
        public string attachement { get; set; }
        public string attachementname { get; set; }
        public string remarksbyauthority { get; set; }
        public bool isreopen { get; set; }
    }
}
