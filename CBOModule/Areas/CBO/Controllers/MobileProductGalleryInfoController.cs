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
        [HttpPost, Route("GetProductCropList")]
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

        [HttpPost, Route("GetProductTypeList")]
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

        [HttpPost, Route("GetProductUnitList")]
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

        [HttpPost, Route("GetProductCertificateList")]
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
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            try
            {
                var resultList = _IProductGalleryInfo.GetProductGalleryInformation(obj);
                
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    var output = JsonConvert.DeserializeObject<List<ProductGalleryModels>>(resultList.Data);
                    productResult.ProductGalleryModels = output;
                    for(int i = 0; i < productResult.ProductGalleryModels.Count; i++)
                    {
                        if(!string.IsNullOrEmpty(productResult.ProductGalleryModels[i].productphoto1))
                            productResult.ProductGalleryModels[i].photo1 = JsonConvert.DeserializeObject<List<string>>(productResult.ProductGalleryModels[i].productphoto1.ToString());
                        if (!string.IsNullOrEmpty(productResult.ProductGalleryModels[i].productphoto2))
                            productResult.ProductGalleryModels[i].photo2 = JsonConvert.DeserializeObject<List<string>>(productResult.ProductGalleryModels[i].productphoto2.ToString());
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
                        if(obj.id > 0)
                        {
                            result1.ReturnMessage = "Product Gallery Information Updated Successfully";
                            result1.ReturnStatus = true;
                            result1.ResponseCode = (int)HttpStatusCode.OK;
                            return Ok(result1);
                        }
                        else 
                        {
                            result1.ReturnMessage = "Product Gallery Information Save Successfully";
                            result1.ReturnStatus = false;
                            result1.ResponseCode = (int)HttpStatusCode.NotFound;
                            return NotFound(result1);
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
    }
}
