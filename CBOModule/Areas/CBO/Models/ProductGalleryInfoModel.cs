using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class ProductGalleryInfoModel
    {
        public int id { get; set; }
        public string cbocode { get; set; }
        public string cboname { get; set; }
        public int? cropid { get; set; }
        public int? unit { get; set; }
        public int? retailprice { get; set; }
        public string size { get; set; }
        public int? availableqty { get; set; }
        public string productspecification { get; set; }
        public string specialcharacteristics { get; set; }
        public string expirydate { get; set; }
        public int? producttypeid { get; set; }
        public string referencename { get; set; }
        public string contactdetail { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
        public int? certificateid { get; set; }
        public string productphoto1 { get; set; }
        public string productphoto2 { get; set; }
        public string productdescription { get; set; }
        public string healthrelatedbenefit { get; set; }
        public string resontopurchaseproduct { get; set; }
        public string descriptionandtestingnote { get; set; }       
        public int? quantityavalibilityid { get; set; }
        public string othercrop { get; set; }
        public string otherunit { get; set; }
        public string othercertificate { get; set; }
        public string otherproduct { get; set; }
        public string imgsize { get; set; }
    }
    public class userlst
    {
        public string userid { get; set; }
    }
    public class productQuantityAvailibility
    {
        public int id { get; set; }
        public int? productgalleryinfoid { get; set; }
        public string jan { get; set; }
        public string feb { get; set; }
        public string march { get; set; }
        public string april { get; set; }
        public string may { get; set; }
        public string june { get; set; }
        public string july { get; set; }
        public string aug { get; set; }
        public string sep { get; set; }
        public string oct { get; set; }
        public string nov { get; set; }
        public string dec { get; set; }
        public bool isactive { get; set; }
        public string year { get; set; }
    }
    public class ProductGalleryModel
    {
        public int id { get; set; }
        public string userid { get; set; }
        public int chk { get; set; }
        public ProductGalleryInfoModel ProductGalleryInfoModel { get; set; }
        public List<productQuantityAvailibility> productQuantityAvailibilities { get; set; }
        public List<userlst> userlst { get; set; }
    }
    public class ProductGalleryReportModel
    {
        public string district { get; set; }
        public string agencyid { get; set; }
    }
    public class DistrictWiseProductGalleryDataModel
    {
        public string district { get; set; }
        public string agencyid { get; set; }
        public string statusid { get; set; }
        public string taluka { get; set; }
        public string village { get; set; }
    }
}
