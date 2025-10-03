using CBOModule.Areas.CBO.Interface;
using CBOModule.Areas.CBO.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using SmartMaharashtra.Business.Interfaces.Repository;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MobileProductGalleryInfoController : Controller
    {
        private readonly IBaseRepository baseRepository = new BaseRepository();
        private readonly ICBOAPIList _ICBOAPIList;
        private readonly ICBOFPPAPIList _ICBOFPPAPIList;
        ICustomLogger _customLogger;
        string page = "CBO API List";
        private IHostingEnvironment _hostingEnvironment;
        private string UserManagementUrl = string.Empty;
        private readonly IProductGalleryInfo _IProductGalleryInfo;

        public MobileProductGalleryInfoController(ICustomLogger customLogger, IHostingEnvironment environment, IConfiguration Configuration, IProductGalleryInfo IProductGalleryInfo)
        {
            var AppConfig = new AppSettings();
            Configuration.GetSection(AppSettings.Setting).Bind(AppConfig);
            _customLogger = customLogger;
            _hostingEnvironment = environment;
            UserManagementUrl = AppConfig.UserManagementAPIUrl;
            _IProductGalleryInfo = IProductGalleryInfo;
        }
        [HttpGet, Route("GetProductCropList")]
        public IActionResult GetProductCropList()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            ProductDetails MnEFormsResult = new ProductDetails();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _IProductGalleryInfo.GetProductCropList();
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    var output = JsonConvert.DeserializeObject<List<ProductCropList>>(resultList.Data);
                    MnEFormsResult.ProductCropList = output;

                    result1.data = MnEFormsResult;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                //return BadRequest(JsonConvert.SerializeObject(resultList));
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
               // _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                //return BadRequest(new { message = ex.Message, isException = true });
                return BadRequest(result1);
            }
        }

        [HttpGet, Route("GetProductTypeList")]
        public IActionResult GetProductTypeList()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            ProductDetails MnEFormsResult = new ProductDetails();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _IProductGalleryInfo.GetProductTypeList();
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    var output = JsonConvert.DeserializeObject<List<ProductTypeList>>(resultList.Data);
                    MnEFormsResult.ProductTypeList = output;

                    result1.data = MnEFormsResult;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                //return BadRequest(JsonConvert.SerializeObject(resultList));
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                // _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                //return BadRequest(new { message = ex.Message, isException = true });
                return BadRequest(result1);
            }
        }

        [HttpGet, Route("GetProductUnitList")]
        public IActionResult GetProductUnitList()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            ProductDetails productResult = new ProductDetails();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _IProductGalleryInfo.GetProductUnitList();
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    var output = JsonConvert.DeserializeObject<List<ProductUnitList>>(resultList.Data);
                    productResult.ProductUnitList = output;

                    result1.data = productResult;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                //return BadRequest(JsonConvert.SerializeObject(resultList));
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                // _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                //return BadRequest(new { message = ex.Message, isException = true });
                return BadRequest(result1);
            }
        }

        [HttpGet, Route("GetProductCertificateList")]
        public IActionResult GetProductCertificateList()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            ProductDetails productResult = new ProductDetails();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _IProductGalleryInfo.GetProductCertificateList();
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    var output = JsonConvert.DeserializeObject<List<ProductCertificateList>>(resultList.Data);
                    productResult.ProductCertificateList = output;

                    result1.data = productResult;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                //return BadRequest(JsonConvert.SerializeObject(resultList));
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                // _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                //return BadRequest(new { message = ex.Message, isException = true });
                return BadRequest(result1);
            }
        }

        [HttpPost, Route("GetProductGalleryInformation")]
        public IActionResult GetProductGalleryInformation(ProductGalleryModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            ProductDetails productResult = new ProductDetails();
            List<ProductDetails> productLst = new List<ProductDetails>();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _IProductGalleryInfo.GetProductGalleryInformation(obj);
                var productCropList = _IProductGalleryInfo.GetProductCropList();
                var productUnitList = _IProductGalleryInfo.GetProductUnitList();
                var productTypeList = _IProductGalleryInfo.GetProductTypeList();
                var productCertificateList = _IProductGalleryInfo.GetProductCertificateList();
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    var output = JsonConvert.DeserializeObject<List<ProductGalleryModels>>(resultList.Data);
                    productResult.ProductGalleryModels = output;
                    for(int i = 0; i < productResult.ProductGalleryModels.Count; i++)
                    {
                        if (productResult.ProductGalleryModels[i].imgsize != null && productResult.ProductGalleryModels[i].imgsize != "")
                        {
                            var file = productResult.ProductGalleryModels[i].imgsize.ToString();
                            productResult.ProductGalleryModels[i].imgsize = productResult.ProductGalleryModels[i].imgsize.Replace("\"[", "[").Replace("]\"", "]").Replace("\\", "");
                        }
                        if (!string.IsNullOrEmpty(productResult.ProductGalleryModels[i].productphoto1))
                        {
                            productResult.ProductGalleryModels[i].productphoto1 = productResult.ProductGalleryModels[i].productphoto1.Replace("\"[", "[").Replace("]\"", "]").Replace("\\", "");
                            productResult.ProductGalleryModels[i].photo1 = JsonConvert.DeserializeObject<List<string>>(productResult.ProductGalleryModels[i].productphoto1.ToString());

                        }
                        if (!string.IsNullOrEmpty(productResult.ProductGalleryModels[i].productphoto2))
                            productResult.ProductGalleryModels[i].photo2 = JsonConvert.DeserializeObject<List<string>>(productResult.ProductGalleryModels[i].productphoto2.ToString());
                    
                        if(productCropList != null)
                        {
                            var cropList = JsonConvert.DeserializeObject<List<ProductCropList>>(productCropList.Data);
                            if (productResult.ProductGalleryModels[i].cropid > 0)
                                productResult.ProductGalleryModels[i].cropname = cropList.Find(x => x.id == productResult.ProductGalleryModels[i].cropid).cropname;
                            else
                                productResult.ProductGalleryModels[i].cropname = null;
                        }
                        if (productUnitList != null)
                        {
                            var unitList = JsonConvert.DeserializeObject<List<ProductUnitList>>(productUnitList.Data);
                            if (productResult.ProductGalleryModels[i].unit > 0)
                                productResult.ProductGalleryModels[i].unitname = unitList.Find(x => x.id == productResult.ProductGalleryModels[i].unit).name;
                            else
                                productResult.ProductGalleryModels[i].unitname = null;
                        }
                     
                        if (productTypeList != null)
                        {
                            var typeList = JsonConvert.DeserializeObject<List<ProductTypeList>>(productTypeList.Data);
                            if (productResult.ProductGalleryModels[i].producttypeid > 0)
                                productResult.ProductGalleryModels[i].producttype = typeList.Find(x => x.id == productResult.ProductGalleryModels[i].producttypeid).name;
                            else
                                productResult.ProductGalleryModels[i].producttype = null;
                        }
                        if (productCertificateList != null)
                        {
                            var certificateList = JsonConvert.DeserializeObject<List<ProductCertificateList>>(productCertificateList.Data);
                            if (productResult.ProductGalleryModels[i].certificateid > 0)
                                productResult.ProductGalleryModels[i].certificatename = certificateList.Find(x => x.id == productResult.ProductGalleryModels[i].certificateid).certificatename;
                            else
                                productResult.ProductGalleryModels[i].certificatename = null;
                        }
                        if (!string.IsNullOrEmpty(productResult.ProductGalleryModels[i].imgsize))
                        {
                            productResult.ProductGalleryModels[i].imgsizelst = JsonConvert.DeserializeObject<List<string>>(productResult.ProductGalleryModels[i].imgsize.ToString());
                        }
                        if (productResult.ProductGalleryModels[i].id > 0)
                        {
                            ProductGalleryModel productGallerModel = new ProductGalleryModel();
                            productGallerModel.chk = 3;
                            productGallerModel.id = Convert.ToInt32(productResult.ProductGalleryModels[i].id);
                            productGallerModel.userid = obj.userid;
                            var availibilityQtyDetail = _IProductGalleryInfo.GetProductGalleryInformation(productGallerModel);
                            productResult.ProductGalleryModels[i].ProductAvailibityModels = JsonConvert.DeserializeObject<List<ProductAvailibityModels>>(availibilityQtyDetail.Data);
                        }
                    }
                    result1.data = productResult;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                //return BadRequest(JsonConvert.SerializeObject(resultList));
                return NotFound(result1);
            }
            catch (Exception ex)
            {
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                // _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                //return BadRequest(new { message = ex.Message, isException = true });
                return BadRequest(result1);
            }
        }


        [HttpPost, Route("SaveProductGalleryInformation")]
        public IActionResult SaveProductGalleryInformation(ProductGalleryModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            ProductDetails productResult = new ProductDetails();
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _IProductGalleryInfo.SaveProductGalleryInformation(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "1")
                    {
                        result1.ReturnMessage = "Crop name is already exist";
                        result1.ReturnStatus = true;
                        result1.ResponseCode = (int)HttpStatusCode.OK;
                        return Ok(result1);
                    }
                    else if (resultList.Data.Rows[0][0].ToString() == "2")
                    {
                        if(obj.ProductGalleryInfoModel.id > 0)
                        {
                            result1.ReturnMessage = "Product Gallery Information Updated Successfully";
                            result1.ReturnStatus = true;
                            result1.ResponseCode = (int)HttpStatusCode.OK;
                            return Ok(result1);
                        }
                        else 
                        {
                            result1.ReturnMessage = "Product Gallery Information Save Successfully";
                            result1.ReturnStatus = true;
                            result1.ResponseCode = (int)HttpStatusCode.OK;
                            return Ok(result1);
                        }
                    }                    
                    else
                    {
                        result1.ReturnMessage = obj.id > 0 ? "Error while Updated Product Gallery Information" : "Error while Save Product Gallery Information";
                        result1.ReturnStatus = false;
                        result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                        return BadRequest(result1);
                    }
                    
                }
                result1.ReturnMessage = obj.id > 0 ? "Error while Updated Product Gallery Information" : "Error while Save Product Gallery Information";
                result1.ReturnStatus = false;
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result1);
            }
            catch (Exception ex)
            {
                result1.ReturnMessage = obj.id > 0 ? "Error while Updated Product Gallery Information" : "Error while Save Product Gallery Information";
                result1.ReturnStatus = false;
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(result1);
            }
        }
        [HttpPost, Route("DeleteProductGalleryInfo")]
        public IActionResult DeleteProductGalleryInfo(ProductGalleryModel obj)
        {
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IProductGalleryInfo.DeleteProductGalleryInfo(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    if (resultList.Data.Rows[0][0].ToString() == "4")
                    {
                        result1.ReturnMessage = "Product Gallery Information has been Deleted";
                        result1.ReturnStatus = true;
                        result1.ResponseCode = (int)HttpStatusCode.OK;
                        return Ok(result1);
                    }
                    result1.ReturnStatus = false;
                    result1.ReturnMessage = "Record Not Found!";
                    result1.ResponseCode = (int)HttpStatusCode.NotFound;
                    //return BadRequest(JsonConvert.SerializeObject(resultList));
                    return NotFound(result1);
                }
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)HttpStatusCode.NotFound;
                //return BadRequest(JsonConvert.SerializeObject(resultList));
                return NotFound(result1);

            }
            catch (Exception ex)
            {
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Fail";
                result1.ResponseCode = (int)HttpStatusCode.InternalServerError;
                // _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                //return BadRequest(new { message = ex.Message, isException = true });
                return BadRequest(result1);
            }
        }

        [HttpGet, Route("GetProductGalleryImageList")]
        public IActionResult GetProductGalleryImageList()
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            List<ProductGalleryImageListModel> productGalleryList = new List<ProductGalleryImageListModel>();
            List<Image> imageProductGalleryObject = new List<Image>();
            string basePath = "https://smart-ms-cboapi.smart-mh.org/ProductGalleryImage/";
            TransactionStatusforalldata result = new TransactionStatusforalldata();
            try
            {
                var resultList = _IProductGalleryInfo.GetProductGalleryImageList();
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    productGalleryList = JsonConvert.DeserializeObject<List<ProductGalleryImageListModel>>(resultList.Data);

                    foreach (var x in productGalleryList)
                    {
                        List<string> imageArr = new List<string>();

                        if (!string.IsNullOrEmpty(x.productphoto1))
                        {
                            try
                            {
                                var product1Arr = JsonConvert.DeserializeObject<List<string>>(x.productphoto1);
                                if (product1Arr != null)
                                {
                                    imageArr.AddRange(product1Arr);
                                }
                            }
                            catch (JsonException) { }
                        }

                        if (!string.IsNullOrEmpty(x.productphoto2))
                        {
                            try
                            {
                                var product2Arr = JsonConvert.DeserializeObject<List<string>>(x.productphoto2);
                                if (product2Arr != null)
                                {
                                    imageArr.AddRange(product2Arr);
                                }
                            }
                            catch (JsonException) { }
                        }

                        foreach (var img in imageArr)
                        {
                            if (!string.IsNullOrEmpty(img))
                            {
                                string extension = Path.GetExtension(img).ToLower();

                                if (extension == ".jpg" || extension == ".jpeg" || extension == ".png")
                                {
                                    var imageData = new Image
                                    {
                                        image = Path.Combine(basePath, img),
                                        thumbImage = Path.Combine(basePath, img),
                                        title = x.cboname // You can append description if needed
                                    };

                                    imageProductGalleryObject.Add(imageData);
                                }
                            }
                        }
                    }
                    result.data = imageProductGalleryObject;
                    result.ReturnStatus = true;
                    result.ReturnMessage = "Success";
                    result.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result);
                }
                result.ReturnStatus = false;
                result.ReturnMessage = "Record Not Found!";
                result.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result);
            }
            catch (Exception ex)
            {
                result.ReturnStatus = false;
                result.ReturnMessage = "Fail";
                result.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result);
            }
        }

        [HttpPost, Route("GetProductGalleryReportData")]
        public IActionResult GetProductGalleryReportData(ProductGalleryReportModel obj)
        {
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            List<ProductReportListModel> productGalleryList = new List<ProductReportListModel>();
            TransactionStatusforalldata result = new TransactionStatusforalldata();
            string basePath = "https://smart-ms-cboapi.smart-mh.org/ProductGalleryImage/";
            try
            {
                var resultList = _IProductGalleryInfo.GetProductGalleryReportData(obj);
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    productGalleryList = JsonConvert.DeserializeObject<List<ProductReportListModel>>(resultList.Data);

                    // Parse inner JSON manually
                    foreach (var item in productGalleryList)
                    {
                        item.ParseInnerJson();
                    }

                    result.data = productGalleryList;
                    result.ReturnStatus = true;
                    result.ReturnMessage = "Success";
                    result.ResponseCode = (int)HttpStatusCode.OK;
                    return Ok(result);
                }
                result.ReturnStatus = false;
                result.ReturnMessage = "Record Not Found!";
                result.ResponseCode = (int)HttpStatusCode.NotFound;
                return NotFound(result);
            }
            catch (Exception ex)
            {
                result.ReturnStatus = false;
                result.ReturnMessage = "Fail";
                result.ResponseCode = (int)HttpStatusCode.InternalServerError;
                return BadRequest(result);
            }
        }
    }
}
