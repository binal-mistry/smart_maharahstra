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
}
