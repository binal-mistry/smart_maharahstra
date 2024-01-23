using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class LoginUserReponse
    {
        public string organizationstructuretype { get; set; }
        public int organizationstructureid { get; set; }
        public string district { get; set; }
        public string accountcentername { get; set; }
        public int accountcenterid { get; set; }
    }
}
