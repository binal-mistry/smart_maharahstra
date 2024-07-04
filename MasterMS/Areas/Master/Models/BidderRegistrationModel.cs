using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class BidderRegistrationModel
    {
        public int machineid { get; set; }
        public int machinetypeid { get; set; }
    }

    public class VendorRegistrationDetailsModel
    {
        public int organizationtypeid { get; set; }
        public string companyname { get; set; }
        public string registrationno { get; set; }
        public string firmregistrationdate { get; set; }
        public string contractpersonname { get; set; }
        public string mobileno { get; set; }
        public string alternatemobileno { get; set; }
        public string emailid { get; set; }
        public string companyaddress { get; set; }
        public int compnaystate { get; set; }
        public int compnayregion { get; set; }
        public int compnaydistrict { get; set; }
        public Int32 compnaypincode { get; set; }
        public int businessnatureid { get; set; }
        public string manufactureaddress { get; set; }
        public int manufacturestate { get; set; }
        public int manufactureregion { get; set; }
        public int manufacturedistrict { get; set; }
        public bool ismachinemanufactureservice { get; set; }
        public int machineservicedistrict { get; set; }
        public string othermachine { get; set; }
        public string othermachinetype { get; set; }
        public string othercapacity { get; set; }
        public string companystateother { get; set; }
        public string companyregionother { get; set; }
        public string companydistrictother { get; set; }
        public string manufacturerstateother { get; set; }
        public string manufacturerregionother { get; set; }
        public string manufacturerdistrictother { get; set; }
        public Int32 manufracturingpincode { get; set; }
    }

    public class TechnichalMachinedetailModel
    {
        public int vendorregistrationid { get; set; }
        public int machinecategoryid { get; set; }
        public int capacityid { get; set; }
        public int machinetypeid { get; set; }
        public string technicalspecification { get; set; }
        public string machinephoto { get; set; }
        public bool istestreportavailable { get; set; }
        public string report { get; set; }
    }

    public class BidderRegistrationDetails
    {
        public VendorRegistrationDetailsModel vendorRegistrationDetailsModel { get; set; }

        public List<TechnichalMachinedetailModel> technichalMachinedetailModel { get; set; }
    }
}
