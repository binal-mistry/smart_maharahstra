using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class FPPSectionThree
    {
        public string CBONumber { get; set; }
        public string ProposedSubProjectName { get; set; }
        public string DecidedPriceofCommodity { get; set; }
        public InfrastructureDetails InfrastructureDetails { get; set; }
        public BuyersDetails BuyersDetails { get; set; }
        public List<QualityofAgriProduceModel> QualityofAgriProduceModel { get; set; }
    }
    public class InfrastructureDetails
    {
        public string CBONumber { get; set; }
        public string Grampanchayat { get; set; }
        public string Block { get; set; }
        public string District { get; set; }
        public string State { get; set; }
        public decimal Villagelatitude { get; set; }
        public decimal Villagelongitude { get; set; }
        public int Totalrequiredland { get; set; }
        public bool Islandownedbyorganization { get; set; }
        public string Surveyno { get; set; }
        public decimal Landlatitude { get; set; }
        public decimal Landlongitude { get; set; }
        public bool Isleaseland { get; set; }
        public string Leaselandsurveyno { get; set; }
        public int Tenureofagreement { get; set; }
        public DateTime Dateofagreement { get; set; }
        public decimal Leaselandlatitude { get; set; }
        public decimal Leaselandlongitude { get; set; }
        public int Socialcategoryid { get; set; }
        public bool Isencroachment { get; set; }
        public string Proposedlanduse { get; set; }
        public bool Iselectriccitysupply { get; set; }
        public string Electriccityconnectionholdername { get; set; }
        public int Powerconnectiontypeid { get; set; }
        public string Capacity { get; set; }
        public bool Iswaterrequired { get; set; }
        public string Waterdetailsoffacilities { get; set; }
        public int Wateravailablemonth { get; set; }
        public bool Isroadconnectivity { get; set; }
    }

    public class BuyersDetails
    {
        public string Buyername { get; set; }
        public string Address { get; set; }
        public string Contactnumber { get; set; }
        public string Authorizedpersonname { get; set; }
        public string Designation { get; set; }
        public string Authorizedpersoncontactnumber { get; set; }
        public string Authorizedpersonemail { get; set; }
        public int Buyerorganizationid { get; set; }
        public int Buyerannualproduce { get; set; }
    }

    public class QualityofAgriProduceModel
    {
        public int? Id { get; set; }
        public int? Srno { get; set; }
        public string CBONumber { get; set; }
        public string Commodity { get; set; }
        public string Qualityparameterofproduce { get; set; }
        public string Tearmsandconditions { get; set; }
    }
}
