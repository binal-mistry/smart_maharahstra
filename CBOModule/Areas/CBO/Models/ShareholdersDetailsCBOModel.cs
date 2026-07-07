using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO
{
    public class ShareholdersDetailsCBOModel
    {
        public int id { get; set; }
        public string cbonumber { get; set; }
        public List<shareholdersdetailscbomaster> shareholdersdetailscbomasters { get; set; }
        public bool isactive { get; set; }
        public string userid { get; set; }
        public string createdon { get; set; }
    }

    public class shareholdersdetailscbomaster
    {

        public int shareholdersdetailscbomasterid { get; set; }
        public int totalnoshareholders { get; set; }
        public bool male { get; set; }
        public bool female { get; set; }
        public string scheduledcastes { get; set; }
        public string scheduledtribes { get; set; }
        public string marginalfarmers { get; set; }
        public string smallfarmers { get; set; }
        public string mediumfarmer { get; set; }
        public string bigfarmers { get; set; }
        public string tenants { get; set; }
        public string landless { get; set; }
        public bool isactive { get; set; }
        public int totalmale { get; set; }
        public int totalfemale { get; set; }
        public string cbonumber { get; set; }
    }

    public class ShareholderDetails
    {
        public int? Id { get; set; }
        public string FpcName { get; set; }
        public string MemberName { get; set; }
        public string Gender { get; set; }
        public string District { get; set; }
        public string Taluka { get; set; }
        public string Village { get; set; }

        public string SmallOrMarginal { get; set; }
        public string SocialCategory { get; set; }
        public string MobileNo { get; set; }
        public bool IsActive { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public string Tenants { get; set; }
        public string LandLease { get; set; }
        public string extractBelongsToWomen { get; set; }
        public string LandDetails { get; set; }
    }

    public class BoardOfDirectorDetails
    {
        public int? Id { get; set; }
        public string BodName { get; set; }
        public string Gender { get; set; }
        public string SocialCategory { get; set; }
        public string LandHolding { get; set; }
        public string Designation { get; set; }
        public string Education { get; set; }
        public string PanNo { get; set; }
        public string AadharNo { get; set; }
        public string MobileNo { get; set; }
        public string Command { get; set; }
        public string NumberOfWomenBodsWithSignature { get; set; }
        public bool? IsActive { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public string Tenants { get; set; }
        public string LandLease { get; set; }
        public string extractBelongsToWomen { get; set; }
        public string LandDetails { get; set; }
    }


    public class AttachmentDetails
    {
        public string filename { get; set; }
        public string UserId { get; set; }
        public string typeOfData { get; set; }
    }

    public enum ExcelUploadType
    {
        [Description("ShareholdersData")]
        ShareholdersData,
        [Description("BoardOfDirectorsData")]
        BoardOfDirectorsData,
        [Description("BankStatementData")]
        BankStatementData,
        [Description("SocialInclusionData")]
        SocialInclusionData,
        [Description("SocialTribalInfo")]
        SocialTribalInfo
    }

    public class UserDetail
    {
        public int check { get; set; }
        public string userId { get; set; }
        public string districtid { get; set; }
        public int riu { get; set; }
        public int agencyid { get; set; }
    }

    public class ShareholderOrBoDModel
    {
        public int? Check { get; set; }
        public string ModifiedBy { get; set; }
        public int id { get; set; }
    }


}
