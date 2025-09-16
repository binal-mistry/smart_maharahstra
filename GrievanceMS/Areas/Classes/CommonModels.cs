using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GrievanceMS.Areas.Classes
{
    public class CommonModels
    {
        public class DropdownModel
        {
            public int check { get; set; }
            public string userid { get; set; }
            public int? stateid { get; set; }
            public int? districtid { get; set; }
            public int? talukaid { get; set; }
            public int? villageid { get; set; }
            public int? grievanceid { get; set; }
            public string naturename { get; set; }
            public string roleid { get; set; }
            public string loginuser { get; set; }
            public string district { get; set; }
            public string taluka { get; set; } = string.Empty;
        }
        
        public class CommonGetListModel
        {
            public int check { get; set; }
            public string userid { get; set; }
            public string roleid { get; set; }
            public int grievanceid { get; set; }
        }

        public class OTPVerificationModel
        {
            public int check { get; set; }
            public string userid { get; set; }
            public string mobileno { get; set; }
            public string emailid { get; set; }
            public int otpcode { get; set; }
        }

        public class ExpertListModel
        {
            public string expertid { get; set; }
            public string expertname { get; set; }
        }

        public class DiuEmailModel
        {
            public string emailid { get; set; }
            public string username { get; set; }
        }
    }
}
