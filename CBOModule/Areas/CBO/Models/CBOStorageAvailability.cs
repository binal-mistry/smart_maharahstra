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

    public class CBOSuccessStoryModel
    {
        public string cboname { get; set; }
        public string villagelatitude { get; set; }
        public string villagelongitude { get; set; }
        public string cbocode { get;set; }
        public string pcmugrant { get; set; }
        public decimal approvedprojectcostamount { get; set; }

        public string district { get; set; }
        public string infrastructureoutsidephoto { get; set; }
        public string infrastructureinsidephoto { get; set; }
        public string storagecapacity { get; set; }
        public string machinename { get; set; }
        public string machinecapacity { get; set; }
        public string buyername { get; set; }
        public string crop_names { get; set; }
        public string finishedproductname { get; set; }
        public string packingsize { get; set; }
        public string minorderquantity { get; set; }
        public string paymentterms { get; set; }
        public string farmerbenifite { get; set; }
        public string farmerincome { get; set; }
        public string productivity { get; set; }
        public string employment { get; set; }
        public string envoirnmentalimpact { get; set; }
        public string videolink { get; set; }
        public string warehouse_names { get; set; }
        public string specility { get; set; }
        public string certification { get; set; }
        
        public string turnoverdetails { get; set; }

        public List<TurnOverDetails> TurnOverDetailsList { get; set; }
    }

    public class TurnOverDetails
    {
        public string fy { get; set; }
        public string commoditysold { get; set; }
        public string revenuegenerated { get; set; }
    }

}
