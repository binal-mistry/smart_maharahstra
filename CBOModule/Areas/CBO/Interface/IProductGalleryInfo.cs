using CBOModule.Areas.CBO.Models;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Interface
{
    public interface IProductGalleryInfo
    {
        Result<string> GetProductCropList();
        Result<string> GetProductTypeList();
        Result<string> GetProductUnitList();
        Result<string> GetProductCertificateList();
        Result<string> GetProductGalleryInformation(ProductGalleryModel obj);
        Result<DataTable> SaveProductGalleryInformation(ProductGalleryModel obj);
        Result<DataTable> DeleteProductGalleryInfo(ProductGalleryModel obj);
        Result<string> GetProductGalleryImageList();
        Result<string> GetProductGalleryReportData(ProductGalleryReportModel obj);
        Result<DataTable> ForwardProductGalleryFormDetail(CBOFormActionModel obj, string authtoken);
        Result<DataTable> RevertedCBOProductGalleryFormDetail(CBOFormActionModel obj, string authToken);
        Result<string> GetProductGalleryCBOFormForwardDetaildata(CBOFormActionModel obj);
        Result<string> GetDistrictWiseProductGalleryDetail(DistrictWiseProductGalleryDataModel obj);

    }
}
