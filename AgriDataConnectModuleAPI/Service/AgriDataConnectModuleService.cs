using AgriDataConnectModuleAPI.Interface;
using MasterMS.Areas.Shared.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Npgsql;
using SmartMaharashtra.Business.Common;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace AgriDataConnectModuleAPI.Service
{
    public class AgriDataConnectModuleService : IAgriDataConnectModule
    {
        string page = "Agri Data Connect Module Services";
        ICustomLogger _customLogger;

        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;
        public readonly IHttpClientFactory _httpClientFactory;
        public HttpClient _httpClient;

        private readonly string _baseUrl = Constant.IDAMConfigurationConfig.IDAMWebAPIUrl;
        private readonly string _basestaginglinkUrl = Constant.siteConfiguration.staginglink;
        private readonly string _baseliveLinkUrl = Constant.siteConfiguration.liveLink;
        string token = string.Empty;
        string refresh_token = string.Empty;
        private IHostingEnvironment _hostingEnvironment;
        public AgriDataConnectModuleService(ICustomLogger customLogger, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList, IOptions<EmailSettings> emailsettings, IHostingEnvironment environment, IOptions<SMSSettings> smsSettings)
        {
            _customLogger = customLogger;
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
            Constant.EmailSettings = emailsettings.Value;
            _hostingEnvironment = environment;
            Constant.smsSettings = smsSettings.Value;
        }

        public Result<string> GetInputtypeDetails(SchemeDesignModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));

                resultList = _resultListDI.SelectResult("agridata.fnschemedesignmastercrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetSchemeDesignmasterDetails(SchemeDesignModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

                resultList = _resultListDI.SelectResult("agridata.fnschemedesignmastercrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetSchemetemplteDesignmasterDetails(SchemeDesignModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

                resultList = _resultListDI.SelectResult("agridata.fnschemedesignmastercrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> DeleteSchemetemplteDesignmasterDetails(SchemeDesignModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

                resultList = _resultListDI.InsertUpdateResult("agridata.fnschemedesignmastercrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetSchemetemDistrictList(SchemeDesignModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 7));

                resultList = _resultListDI.SelectResult("agridata.fnschemedesignmastercrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> AddUpdateSchemeDesign(SchemeDesignModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
                param.Add(_baseRepository.PrepareCommand("@p_schemename", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.schemename));
                param.Add(_baseRepository.PrepareCommand("@p_schemedate", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, Convert.ToDateTime(obj.schemedate)));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
                if (obj.schemeatemplate != null && obj.schemeatemplate.Count > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_schemeatemplate", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(obj.schemeatemplate)));
                if (obj.schemebtemplate != null && obj.schemebtemplate.Count > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_schemebtemplate", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(obj.schemebtemplate)));
                if (obj.schemectemplate != null && obj.schemectemplate.Count > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_schemectemplate", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(obj.schemectemplate)));

                resultList = _resultListDI.InsertUpdateResult("agridata.fnschemedesignmastercrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> DeleteSchemeDesign(SchemeDesignModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 6));
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
                param.Add(_baseRepository.PrepareCommand("@p_schemetemplatetype", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.schemetemplatetype));
                if (obj.schemeatemplateid > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_schemeatemplateid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.schemeatemplateid));
                if (obj.schemebtemplateid > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_schemebtemplateid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.schemebtemplateid));
                if (obj.schemectemplateid > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_schemectemplateid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.schemectemplateid));


                resultList = _resultListDI.InsertUpdateResult("agridata.fnschemedesignmastercrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetSchemeDesignedTemplateDetails(SchemeDesignModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
                if (obj.schemeatemplateid > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_schemeatemplateid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.schemeatemplateid));
                if (obj.schemebtemplateid > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_schemebtemplateid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.schemebtemplateid));
                if (obj.schemectemplateid > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_schemectemplateid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.schemectemplateid));
                param.Add(_baseRepository.PrepareCommand("@p_schemetemplatetype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.schemetemplatetype));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

                resultList = _resultListDI.SelectResult("agridata.fnschemeacrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetSchemeDesignedTemplateData(SchemeDesignModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
                param.Add(_baseRepository.PrepareCommand("@p_schemeatemplateid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.schemeatemplateid));
                param.Add(_baseRepository.PrepareCommand("@p_schemetemplatetype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.schemetemplatetype));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

                resultList = _resultListDI.SelectResult("agridata.fnschemeacrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> AddUpdateSchemeTemplatedata(SchemeTemplatedataModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
                if (obj.schemeatempdatalist != null && obj.schemeatempdatalist.Count > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_schemeatemplatedata", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(obj.schemeatempdatalist)));
                if (obj.schemebtempdatalist != null && obj.schemebtempdatalist.Count > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_schemebtemplatedata", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(obj.schemebtempdatalist)));
                if (obj.schemectempdatalist != null && obj.schemectempdatalist.Count > 0)
                    param.Add(_baseRepository.PrepareCommand("@p_schemectemplatedata", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(obj.schemectempdatalist)));

                resultList = _resultListDI.InsertUpdateResult("agridata.fnschemeacrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetSchemeMasterDetails(SchemeModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

                resultList = _resultListDI.SelectResult("agridata.fnschememastercrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<string> GetSchemeDesignMasterList(SchemeModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

                resultList = _resultListDI.SelectResult("agridata.fnschememastercrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> AddUpdateSchemeMasterDetails(SchemeModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
                param.Add(_baseRepository.PrepareCommand("@p_schemedesignmasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.schemedesignmasterid));
                param.Add(_baseRepository.PrepareCommand("@p_assigntousers", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.assigntousers));
                param.Add(_baseRepository.PrepareCommand("@p_startdate", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, Convert.ToDateTime(obj.startdate)));
                param.Add(_baseRepository.PrepareCommand("@p_enddate", NpgsqlTypes.NpgsqlDbType.Date, ParameterDirection.Input, Convert.ToDateTime(obj.enddate)));
                param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));

                resultList = _resultListDI.InsertUpdateResult("agridata.fnschememastercrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }

        public Result<DataTable> DeleteSchemeMasterDetails(SchemeModel obj)
        {
            var jString = JsonConvert.SerializeObject(obj);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
                param.Add(_baseRepository.PrepareCommand("@p_schemedesignmasterid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.schemedesignmasterid));
                param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));

                resultList = _resultListDI.InsertUpdateResult("agridata.fnschememastercrud", param);
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                resultList.Message = ex.Message;
            }
            return resultList;
        }
    }
}
