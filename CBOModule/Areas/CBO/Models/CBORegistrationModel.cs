using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class CBORegistrationModel
    {
        public int id { get; set; }
        public string registrationid { get; set; }
        public int? district { get; set; }
        public string districtname { get; set; }
        public int? taluka { get; set; }
        public int? village { get; set; }
        public int farmerdetail { get; set; }
        public string cboname { get; set; }
        public string responsiblemanager { get; set; }
        public string responsiblemanagermobile { get; set; }
        public string cbomobile { get; set; }
        public string cboemail { get; set; }
        public string cbousername { get; set; }
        public string password { get; set; }
        public string CBOAutoCode { get; set; }
        public int? agencyid { get; set; }
        public string fromdate { get; set; }
        public string todate { get; set; }
        public int? year { get; set; }
        public string districtid { get; set; }
        public string userid { get; set; }
        public int? riu { get;set; }
        public string implementingagency { get; set; }
    }

    public class UserMenuModelUI
    {
        public int? menuID { get; set; }
        public string title { get; set; }
        public string routerlink { get; set; } = "Geofencetype";
        public bool isParentMenu { get; set; }
        public int? parentMenuID { get; set; }
        public int? permissions { get; set; }
        public int? displaySeqNo { get; set; }
        public IEnumerable<UserMenuModelUI> children { get; set; }
        public string icon { get; set; }
        public int? menumappingid { get; set; }
        public bool licence { get; set; }

    }

    public class UserMenuModelIDAM
    {
        public string roleID { get; set; }
        public string roleName { get; set; }
        public int? menuID { get; set; }
        public string menuName { get; set; }
        public string menuUrl { get; set; } = "Geofencetype";
        public bool isParentMenu { get; set; }
        public int? parentMenuID { get; set; }
        public int? permissions { get; set; }
        public int? displaySeqNo { get; set; }
        public int? menumappingid { get; set; }

        public IEnumerable<UserMenuModelIDAM> children { get; set; }
        public string imgUrl { get; set; }

    }
}
