using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GrievanceMS.Areas.GrievanceLodge.Models
{
    public class GrievanceModel
    {
        public class LodgeGrievanceModel
        {
            public int id { get; set; }
            public string GrievanceSubject { get; set; }
            public string GrievanceDescription { get; set; }
            public string RaisedUserName { get; set; }
            public string Address { get; set; }
            public string CorrespondenceAddress { get; set; }
            public string MobileNo { get; set; }
            public string EmailId { get; set; }
            public int? StateId { get; set; }
            public int? DistrictId { get; set; }
            public int? TalukaId { get; set; }
            public int? VillageId { get; set; }
            public string PinCode { get; set; }
            public bool isResidenceMH { get; set; }
            public string GrievanceNature { get; set; }
            public string Attachement { get; set; }
            public string Gender { get; set; }
            public int? procurementsubcategory { get; set; }
            public string grievancefor { get; set; }
            public string grievancename { get; set; }
            public string approvedcbo { get; set; }
        }

        public class UserMenuModelIDAM
        {
            public string id { get; set; }
            public string userName { get; set; }
            public string emailID { get; set; }
            public string mobileNo { get; set; }
            public string firstName { get; set; }
            public string last_name { get; set; }
        }
    }
}
