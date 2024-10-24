using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO
{
    public class GeneralinformationModel
    {
        public int id { get; set; }
        public string cbonumber { get; set; }
        public string communitybasedorganizationname { get; set; }
        public string address { get; set; }
        public string name { get; set; }
        public string designation { get; set; }
        public string mobilenumber { get; set; }
        public string email { get; set; }
        public bool isactive { get; set; }
        public string userId { get; set; }
        public string createdon { get; set; }
        public string approvalshareholderlist { get; set; }
    }
}
