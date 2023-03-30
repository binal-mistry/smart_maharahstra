using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class CBOFormActionModel
    {
        public int? desk_id { get; set; }
        public int? level_id { get; set; }
        public string role_id { get; set; }
        public string assigned_userid { get; set; }
        public int? flag { get; set; }
        public int? form_id { get; set; }
        public int? p_status { get; set; }
        public string role_name { get; set; }
        public string user_id { get; set; }
        public string remark { get; set; }
        public int? forwarded_level_id { get; set; }
        public bool is_active { get; set; }
        public int? reverted_level_id { get; set; }
        public string correctionat { get; set; }
        public string document { get; set; }
    }
    public class UserIDAMModel
    {
        public string id { get; set; }
        public string userName { get; set; }
        public string emailID { get; set; }
        public string mobileNo { get; set; }
        public string firstName { get; set; }
    }
    public class OrgatizationWiseUserModel{
        public int userorgstructuremappingid { get;set; }
        public string userid { get;set; }
        public int orgid { get;set; }
        public int? createdby { get; set; }
       public DateTime createdon { get; set; }
        public bool status { get; set; }
        public bool isdeleted { get; set; }
        public bool isactive { get; set; }

    }
    public class CBOUserSectionDetail
    {
        public int count { get; set; }
        public DateTime createdon { get; set; }
        public string action_taken { get; set; }
        public string deskname { get; set; }
        public string level { get; set; }
        public DateTime action_taken_date { get; set; }
        public string registrationid{ get; set; }
        public string responsible_officer { get; set; }
        public string userid { get; set; }
        public string districtname { get; set; }
        public int? district { get; set; }
        public string userName { get; set; }
        public string id { get; set; }
    }
}
