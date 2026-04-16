using System.Collections.Generic;

namespace CBOModule.Areas.CBO.Models
{
    public class CBOStorageAvailability
    {
        public int id { get; set; }
        public string userid { get; set; }

        public string cbocode { get; set; }

        public storageavailabilityinfo storageavailabilityinfo { get; set; }

        public List<productQuantityAvailibilities> productQuantityAvailibilities { get; set; }
    }

    public class storageavailabilityinfo
    {
        public int id { get; set; }

        public string cboname { get; set; }
        public string address { get; set; }
        public string contactperson { get; set; }
        public string contactnumber { get; set; }
        public string typeofstorage { get; set; }
        public string capacity { get; set; }
        public string certification { get; set; }

        public int certificationtype { get; set; }
        public int totalquantityavailable { get; set; }
        public int storagespaceavailable { get; set; }
        public string fromdate { get; set; }
        public string todate { get; set; }

    }

    public class productQuantityAvailibilities
    {
        public int id { get; set; }
        public int productioncropmasterid { get; set; }
        public string cbonumber { get; set; }

        public string crop { get; set; }

        public string cropcategory { get; set; }
        public string quantity { get; set; }
    }

    public class CertificationModel
    {
        public int id { get; set; }

        public string certificatename { get; set; }
    }

    public class CBOExitPolicyModel
    {
        public int id { get; set; }
        public string userid { get; set; }
        public string photo1 { get; set; }
        public string photo2 { get; set; }        
        public string video1 { get; set; }
        public string villagelatitude { get; set; }
        public string villagelongitude { get; set; }

        public bool iscbosubmited { get; set; }
        public string diuselfieoncbosite { get; set; }

        public bool iscbostartedexitprocess { get; set; }
        public bool isdiushowmenu { get; set; }
        public bool isdiusubmited { get;set; }
    }

}
