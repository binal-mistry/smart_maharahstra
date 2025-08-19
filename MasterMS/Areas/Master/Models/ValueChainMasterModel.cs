using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class ValueChainMasterModel
    {
        public int valuechainId { get; set; }
        public string valueChainImage { get; set; }
        public string valueChainImageLocal { get; set; }
        public string title { get; set; }
        public string titleLocal { get; set; }
        public string description { get; set; }
        public string descriptionLocal { get; set; }
        public bool isactive { get; set; }
        public string userId { get; set; }
        public string lang { get; set; }
        public bool? isenable { get; set; }
    }
}
