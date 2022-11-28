using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace IdentityManagementAPIs.Model.KeyCloak
{
    public class LoginModel
    {
        public string username { get; set; }

        public string email { get; set; }

        [Required(ErrorMessage = "Old Password required")]
        [Display(Name = "Old Password")]
        public string password { get; set; }
        [Required(ErrorMessage = "New Password required")]
        [Display(Name = "New Password")]
        public string newpassword { get; set; }

        [Required(ErrorMessage = "Confirm Password required")]
        [Display(Name = "Confirm Password")]
        [CompareAttribute("newpassword", ErrorMessage = "Password doesn't match.")]
        public string confirmpassword { get; set; }
        public bool status { get; set; }
    }

    public class PasswordRetrieve
    {
        [Display(Name = "Username")]
        public string username { get; set; }

        public string userid { get; set; }

        public string email { get; set; }

        [Required(ErrorMessage = "New Password required")]
        [Display(Name = "New Password")]
        public string newpassword { get; set; }

        [Required(ErrorMessage = "Confirm Password required")]
        [Display(Name = "Confirm Password")]
        [CompareAttribute("newpassword", ErrorMessage = "Password doesn't match.")]
        public string confirmpassword { get; set; }
        public bool status { get; set; }
        public string firstName { get; internal set; }
        public string lastName { get; internal set; }
    }
}
