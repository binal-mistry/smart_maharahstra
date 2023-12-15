using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Models
{
    public class ProductDetails
    {
        public List<ProductCropList> ProductCropList { get; set; }
        public List<ProductTypeList> ProductTypeList { get; set; }
        public List<ProductUnitList> ProductUnitList { get; set; }
        public List<ProductCertificateList> ProductCertificateList { get; set; }
        public List<ProductGalleryModels> ProductGalleryModels { get; set; }
        public List<ProductAvailibityModels> ProductAvailibityModels { get; set; }
    }
    public class ProductCropList
    {
        public int id { get; set; }
        public string cropname { get; set; }
    }

    public class ProductTypeList
    {
        public int id { get; set; }
        public string name { get; set; }
    }

    public class ProductUnitList
    {
        public int id { get; set; }
        public string name { get; set; }
    }
    public class ProductCertificateList
    {
        public int id { get; set; }
        public string certificatename { get; set; }
    }
    
    public class ProductGalleryModels
    {
        public int id { get; set; }
        public string cbocode { get; set; }
        public string cboname { get; set; }
        public int? cropid { get; set; }
        public int? unit { get; set; }
        public int? retailprice { get; set; }
        public string size { get; set; }
        public int? availableqty { get; set; }
        public int? certificateid { get; set; }
        public int? producttypeid { get; set; }
        public string specialcharacteristics { get; set; }
        public string expirydate { get; set; }
        public string referencename { get; set; }
        public string contactdetail { get; set; }
        public string latitude { get; set; }
        public string logitude { get; set; }
        public string productspecification { get; set; }
        public string productphoto1 { get; set; }
        public string descriptionandtestingnote { get; set; }
        public string productphoto2 { get; set; }
        public string productdescription { get; set; }
        public string healthrelatedbenefit { get; set; }
        public string cropname { get; set; }
        public string resontopurchaseproduct { get; set; }
        public string quantityavalibilityid { get; set; }
        public string unitname { get; set; }
        public string producttype { get; set; }
        public string certificatename { get; set; }
        public string othercrop { get; set; }
        public string otherunit { get; set; }
        public string othercertificate { get; set; }
        public string otherproduct { get; set; }
        public List<string> photo1 { get; set; }
        public List<string> photo2 { get; set; }
        public List<ProductAvailibityModels> ProductAvailibityModels { get; set; }
        public string imgsize { get; set; }
        public List<string> imgsizelst { get; set; }
    }
    public class ProductAvailibityModels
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
        public string yearname { get; set; }
    }
}
