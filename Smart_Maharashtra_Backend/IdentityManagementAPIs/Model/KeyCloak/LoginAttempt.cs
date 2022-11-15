using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IdentityManagementAPIs.Model.KeyCloak
{
    public class LoginAttempt
    {

        public string numFailures { get; set; }
        public bool disabled { get; set; }
        public string lastIPFailure { get; set; }
        public string lastFailure { get; set; } 
    }
}
