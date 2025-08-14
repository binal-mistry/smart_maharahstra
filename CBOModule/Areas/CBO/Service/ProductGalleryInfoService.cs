using CBOModule.Areas.CBO.Interface;
using CBOModule.Areas.CBO.Models;
using CBOModule.Areas.Shared.Models;
using MasterMS.Areas.Shared.Services;
using Newtonsoft.Json;
using Npgsql;
using SmartMaharashtra.Business.Common;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Database.Domain;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Service
{
    public class ProductGalleryInfoService : IProductGalleryInfo
    {
        public HttpClient _httpClient;
        public readonly IHttpClientFactory _httpClientFactory;
        ICustomLogger _customLogger;
        string page = "CBOFPPAPIList";
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;
        private string token = string.Empty;
        private string refresh_token = string.Empty;
        public readonly ICBOAPIList _ICBOAPIList;

        public ProductGalleryInfoService(ICustomLogger customLogger, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList, IHttpClientFactory factory, ICBOAPIList iCBOAPIList)
        {
            _customLogger = customLogger;
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
            _httpClientFactory = factory;
            _ICBOAPIList = iCBOAPIList;
        }
        public Result<string> GetProductCertificateList()
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 14));

            var resultList = _resultListDI.SelectResult("cbo.fngetalldropdownlist", param);
            return resultList;
        }

        public Result<string> GetProductCropList()
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 15));

            var resultList = _resultListDI.SelectResult("cbo.fngetalldropdownlist", param);
            return resultList;
        }

        public Result<string> GetProductTypeList()
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 16));

            var resultList = _resultListDI.SelectResult("cbo.fngetalldropdownlist", param);
            return resultList;
        }

        public Result<string> GetProductUnitList()
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 17));

            var resultList = _resultListDI.SelectResult("cbo.fngetalldropdownlist", param);
            return resultList;
        }
        public Result<string> GetProductGalleryInformation(ProductGalleryModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
            if(obj.id> 0)
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
           
            var resultList = _resultListDI.SelectResult("cbo.fnproductgalleryinfocrud", param);
            return resultList;
        }

        public Result<DataTable> SaveProductGalleryInformation(ProductGalleryModel obj)
        {
            var param = new List<NpgsqlParameter>();
            //Add logic to insert cboform entry for previuosly register cbo
            //var lst = new List<userlst>();
            //foreach (var str in JsonConvert.DeserializeObject<dynamic>(obj.userlst[0].userid))
            //{
            //    userlst objlst = new userlst();
            //    objlst.userid = str;
            //    lst.Add(objlst);
            //}
            //obj.userlst= lst;
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@datajson_productgallerydetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.ProductGalleryInfoModel)));
           // param.Add(_baseRepository.PrepareCommand("@datajson_productgallerydetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.userlst)));
            param.Add(_baseRepository.PrepareCommand("@datajson_productqtyavailibility", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.productQuantityAvailibilities)));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnproductgalleryinfocrud", param);
            //var resultList = _resultListDI.InsertUpdateResult("cbo.fninsertcboformentry_test", param);
            return resultList;
        }

        public Result<DataTable> DeleteProductGalleryInfo(ProductGalleryModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));

                resultList = _resultListDI.InsertUpdateResult("cbo.fnproductgalleryinfocrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetProductGalleryImageList()
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input,5 ));
            
            var resultList = _resultListDI.SelectResult("cbo.fnproductgalleryinfocrud", param);
            return resultList;
        }

        public Result<string> GetProductGalleryReportData(ProductGalleryReportModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 6));
            param.Add(_baseRepository.PrepareCommand("@p_district", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(obj.district)));
            if(obj.agencyid != null)
                param.Add(_baseRepository.PrepareCommand("@p_agencyid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.agencyid));

            var resultList = _resultListDI.SelectResult("cbo.fnproductgalleryinfocrud", param);
            return resultList;
        }

        public Result<DataTable> ForwardProductGalleryFormDetail(CBOFormActionModel obj, string authToken)
        {
            string v_AssignUsers = "";
            var resultList = new Result<DataTable>();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            ForwardEmailDetail forwardEmailDetailObj = new ForwardEmailDetail();
            if (!string.IsNullOrEmpty(obj.role_name))
            {
                string userDetail = string.Empty;
                if (obj.role_name.StartsWith("PIU"))
                {
                    CBOAPIModel cboDetail = new CBOAPIModel();
                    cboDetail.check = 0;
                    cboDetail.UserId = obj.cbo_user_id;
                    var resultCBODetail = _ICBOAPIList.GetCBORegistrationPrimarySactionData(cboDetail).Data;
                    var cboRegistrationDataModel = JsonConvert.DeserializeObject<List<CBORegistrationModel>>(resultCBODetail).FirstOrDefault();
                    if (cboRegistrationDataModel.agencyid == 42) //Updated for Other PIU Forward
                    {
                        userDetail = GetUserList(obj.role_name, authToken, obj.district_id);
                    }
                    else
                    {
                        userDetail = GetUserList(obj.role_name, authToken, (int)cboRegistrationDataModel.agencyid);
                    }
                }
                else
                {
                    userDetail = GetUserList(obj.role_name, authToken, obj.district_id);
                }

                v_AssignUsers = JsonConvert.DeserializeObject<List<OrgatizationWiseUserModel>>(userDetail).Select(x => x.userid).FirstOrDefault();
            }
            else
            {
                var userDetail = GetDistrictWiseUserDetail(obj.user_id, obj.district_id).Data;
                v_AssignUsers = JsonConvert.DeserializeObject<List<OrgatizationWiseUserModel>>(userDetail).Select(x => x.userid).FirstOrDefault();
            }

            if (v_AssignUsers != null)
            {
                var param = new List<NpgsqlParameter>();
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                if (obj.desk_id > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_deskid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.desk_id));
                if (obj.level_id >= 0)
                    param.Add(_baseRepository.PrepareCommand("@p_levelid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.level_id));
                if (!string.IsNullOrEmpty(v_AssignUsers))
                    param.Add(_baseRepository.PrepareCommand("@p_assigneduserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, v_AssignUsers));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.user_id));
                param.Add(_baseRepository.PrepareCommand("@p_status", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.p_status));
                param.Add(_baseRepository.PrepareCommand("@p_formid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.form_id));
                param.Add(_baseRepository.PrepareCommand("@p_remark", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.remark));
                param.Add(_baseRepository.PrepareCommand("@p_forwarded_levelid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.forwarded_level_id != null ? obj.forwarded_level_id : obj.level_id));
                param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.is_active));
                param.Add(_baseRepository.PrepareCommand("@p_flag", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.flag));
                param.Add(_baseRepository.PrepareCommand("@p_productgalleryheaderid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.productgalleryheaderid));
                resultList = _resultListDI.InsertUpdateResult("cbo.fngetproductgallerycboformleveldetail", param);


                return resultList;
            }
            else
            {
                resultList.Message = "PCMU user does not exist. Please contact to administartor.";
                resultList.IsSuccess = false;
                return resultList;
            }
            //var d = Constant.smsSettings.SendSMS(strMessage, senEmailDetailObj[0].mobileNo);

        }

        string GetUserList(string RoleName, string authToken, int districtdId)
        {
            string v_AssignUsers = "";

            var requestUrl = "";
            var RealmID = "Smart_Maharashtra";

            requestUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl + "api/RoleMenu/FetchUsersinRole?Rolename=" + RoleName + "&RealmID=" + RealmID;
            var userData = "";
            var httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUrl);
            List<UserIDAMModel> menus = null;
            httpWebRequest.Headers.Add("Authorization", "Bearer " + authToken);
            httpWebRequest.ContentType = "application/json";
            httpWebRequest.Method = "GET";

            using (HttpWebResponse httpResponse = (HttpWebResponse)httpWebRequest.GetResponse())
            {
                if (httpResponse.StatusCode == HttpStatusCode.OK)
                {
                    using (var reader = new StreamReader(httpResponse.GetResponseStream()))
                    {
                        var apiResponse = reader.ReadToEnd();
                        menus = Conversion.ConvertJSonToObject<List<UserIDAMModel>>(apiResponse).ToList();

                        var properties = new List<string>();
                        for (int i = 0; i < menus.Count; i++)
                        {
                            properties.Add(menus[i].id);
                        }
                        v_AssignUsers = string.Join(",", properties);
                        userData = GetDistrictWiseUserDetail(v_AssignUsers, districtdId).Data;
                    }
                }
            }
            return userData;
            //return menus;
        }
        public Result<string> GetDistrictWiseUserDetail(string user, int districtId)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, user));
            param.Add(_baseRepository.PrepareCommand("@p_orgid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, districtId));

            var response = _resultListDI.SelectResult("cbo.fngetusersbyorgid", param);
            return response;
        }

        public Result<DataTable> RevertedCBOProductGalleryFormDetail(CBOFormActionModel obj, string authToken)
        {
            var funobj = new CommonFunctions();
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            string v_AssignUsers = "";

            if (!string.IsNullOrEmpty(obj.role_name))
            {
                if (obj.reverted_level_id == 0 && obj.role_name == "CBO")
                {
                    var cboUserFormMasterParam = new List<NpgsqlParameter>();

                    cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                    cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                    cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, ""));
                    cboUserFormMasterParam.Add(_baseRepository.PrepareCommand("@p_cbouserformmasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.form_id));

                    var cboUserFormMasterResultList = _resultListDI.SelectResult("cbo.fngetcbouserformmasterdata", cboUserFormMasterParam);
                    var resultDta = JsonConvert.DeserializeObject<List<CBUUserFormMaster>>(cboUserFormMasterResultList.Data);
                    v_AssignUsers = resultDta[0].UserId;

                }
                else
                {
                    var userDetail = GetUserList(obj.role_name, authToken, obj.district_id);
                    v_AssignUsers = JsonConvert.DeserializeObject<List<OrgatizationWiseUserModel>>(userDetail).Select(x => x.userid).FirstOrDefault();
                }
            }
            else
                v_AssignUsers = obj.user_id;

            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            //if (obj.desk_id > 0)
            //    param.Add(_baseRepository.PrepareCommand("@p_deskid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.desk_id));
            if (obj.level_id > 0)
                param.Add(_baseRepository.PrepareCommand("@p_levelid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.level_id));
            if (!string.IsNullOrEmpty(v_AssignUsers))
                param.Add(_baseRepository.PrepareCommand("@p_assigneduserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, v_AssignUsers));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.user_id));
            param.Add(_baseRepository.PrepareCommand("@p_status", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.p_status));
            param.Add(_baseRepository.PrepareCommand("@p_formid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.form_id));
            param.Add(_baseRepository.PrepareCommand("@p_remark", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.remark));
            param.Add(_baseRepository.PrepareCommand("@p_forwarded_levelid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.reverted_level_id != null ? obj.reverted_level_id : obj.level_id));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.is_active));
            param.Add(_baseRepository.PrepareCommand("@p_flag", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.flag));
            param.Add(_baseRepository.PrepareCommand("@p_correctionat", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.correctionat));
            param.Add(_baseRepository.PrepareCommand("@p_revert_doc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.document));
            param.Add(_baseRepository.PrepareCommand("@p_productgalleryheaderid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.productgalleryheaderid));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fngetproductgallerycboformleveldetail", param);
            return resultList;
        }
        public Result<string> GetProductGalleryCBOFormForwardDetaildata(CBOFormActionModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_formid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.form_id));
            param.Add(_baseRepository.PrepareCommand("@p_loginroleid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.role_id));
            param.Add(_baseRepository.PrepareCommand("@p_levelid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, (obj.level_id)));
            param.Add(_baseRepository.PrepareCommand("@p_productgalleryheaderid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, (obj.productgalleryheaderid)));
            param.Add(_baseRepository.PrepareCommand("@p_flag", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, (obj.flag)));

            var resultList = _resultListDI.SelectResult("cbo.fngetproductgallerycboformleveldetail", param);
            return resultList;
        }

        public Result<string> GetDistrictWiseProductGalleryDetail(DistrictWiseProductGalleryDataModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 8));
            if(!string.IsNullOrEmpty(obj.district))
                param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.district));
            if (!string.IsNullOrEmpty(obj.agencyid))
                param.Add(_baseRepository.PrepareCommand("@p_agencyid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, (obj.agencyid)));
            if (!string.IsNullOrEmpty(obj.taluka))
                param.Add(_baseRepository.PrepareCommand("@p_taluka", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, (obj.taluka)));
            if (!string.IsNullOrEmpty(obj.village))
                param.Add(_baseRepository.PrepareCommand("@p_village", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, (obj.village)));
            var resultList = _resultListDI.SelectResult("cbo.fnproductgalleryinfocrud", param);
            return resultList;
        }
    }

}
