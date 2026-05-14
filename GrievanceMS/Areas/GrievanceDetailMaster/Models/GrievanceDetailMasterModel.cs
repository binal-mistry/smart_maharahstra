using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GrievanceMS.Areas.GrievanceDetailMaster.Models
{
    public class GrievanceDetailMasterModel
    {
        public int id { get; set; }
        public int grievanceid { get; set; }
        public string grievancetype { get; set; }
        public string employeename { get; set; }
        public string employeenamelocal { get; set; }
        public string designation { get; set; }
        public string designationlocal { get; set; }
        public string officer { get; set; }
        public string officerlocal { get; set; }
        public string officerdesignation { get; set; }
        public string officerdesignationlocal { get; set; }
        public string mobileno { get; set; }
        public bool isactive { get; set; }
        public string userId { get; set; }
        public string lang { get; set; }
        public int sequence { get; set; }
        public bool? isenable { get; set; }

    }
    public class GrievanceDashboardDataModel
    {
        public int? chk { get; set; }
        public string processflow { get; set; }
        public int? level { get; set; }
        public string diu { get; set; }
        public int? nature { get; set; }
        public string residense { get; set; }
    }
}
