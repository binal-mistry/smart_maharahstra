using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class PressReleaseMasterModel
    {
        public int id { get; set; }
        public string headlineofthenews { get; set; }
        public string headlineofthenewslocal { get; set; }
        public string date { get; set; }
        public string datelocal { get; set; }
        public string keyword { get; set; }
        public string keywordlocal { get; set; }
        public string content { get; set; }
        public string contentlocal { get; set; }
        public string biddoc { get; set; }
        public string biddoclocal { get; set; }
        public bool isactive { get; set; }
        public string userId { get; set; }
        public string createdon { get; set; }
        public string lang { get; set; }
        public bool? isenable {get;set;}
    }
}
