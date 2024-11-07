using CBOModule.Areas.CBO.Interface;
using CBOModule.Areas.CBO.Models;
using MasterMS.Areas.Shared.Services;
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

namespace CBOModule.Areas.CBO.Service
{
    public class CBOFPPAPIListService : ICBOFPPAPIList
    {
        public HttpClient _httpClient;
        public readonly IHttpClientFactory _httpClientFactory;
        ICustomLogger _customLogger;
        string page = "CBOFPPAPIList";
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;
        private string token = string.Empty;
        private string refresh_token = string.Empty;

        public CBOFPPAPIListService(ICustomLogger customLogger, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList, IHttpClientFactory factory)
        {
            _customLogger = customLogger;
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
            _httpClientFactory = factory;
        }
        #region Section 1
        #region General information Master Data
        public Result<string> GetGeneralinformationMasterData(GeneralinformationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            if(obj.cbonumber != null)
                param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));

            var resultList = _resultListDI.SelectResult("cbo.fngeneralinformationmastercrud", param);
            return resultList;
        }

        public Result<DataTable> AddGeneralinformationMasterData(GeneralinformationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_communitybasedorganizationname", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.communitybasedorganizationname));
            param.Add(_baseRepository.PrepareCommand("@p_address", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.address));
            param.Add(_baseRepository.PrepareCommand("@p_name", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.name));
            param.Add(_baseRepository.PrepareCommand("@p_designation", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.designation));
            param.Add(_baseRepository.PrepareCommand("@p_mobilenumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.mobilenumber));
            param.Add(_baseRepository.PrepareCommand("@p_email", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.email));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));


            var resultList = _resultListDI.InsertUpdateResult("cbo.fngeneralinformationmastercrud", param);
            return resultList;
        }

        public Result<DataTable> UpdateGeneralinformationMasterData(GeneralinformationModel obj)
        {
            var param = new List<NpgsqlParameter>();
           
            if(obj.approvalshareholderlist != null)
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
                param.Add(_baseRepository.PrepareCommand("@p_approvalshareholderlist", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.approvalshareholderlist));
                param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));
            }
            else
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
                param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbonumber));
                param.Add(_baseRepository.PrepareCommand("@p_communitybasedorganizationname", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.communitybasedorganizationname));
                param.Add(_baseRepository.PrepareCommand("@p_address", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.address));
                param.Add(_baseRepository.PrepareCommand("@p_name", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.name));
                param.Add(_baseRepository.PrepareCommand("@p_designation", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.designation));
                param.Add(_baseRepository.PrepareCommand("@p_mobilenumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.mobilenumber));
                param.Add(_baseRepository.PrepareCommand("@p_email", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.email));
                param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));
                param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));
            }

            var resultList = _resultListDI.InsertUpdateResult("cbo.fngeneralinformationmastercrud", param);
            return resultList;
        }

        public Result<DataTable> DeleteGeneralinformationMasterData(GeneralinformationModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fngeneralinformationmastercrud", param);
            return resultList;
        }
        #endregion

        #region About Registration Organization Master Data
        public Result<string> GetOrganizationtypeMaster()
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 5));

            var resultList = _resultListDI.SelectResult("cbo.fnaboutregistrationorganizationmastercrud", param);
            return resultList;
        }

        public Result<string> GetAboutRegistrationOrganizationMasterData(AboutRegistrationOrganizationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.SelectResult("cbo.fnaboutregistrationorganizationmastercrud", param);
            return resultList;
        }

        public Result<DataTable> AddAboutRegistrationOrganizationMasterData(AboutRegistrationOrganizationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_organizationtypeid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.organizationtypeid));
            param.Add(_baseRepository.PrepareCommand("@p_isregistered", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isregistered));
            if (obj.isregistered != false)
                param.Add(_baseRepository.PrepareCommand("@p_actdescription", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.actdescription));

            param.Add(_baseRepository.PrepareCommand("@p_registrationyear", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.registrationyear));
            param.Add(_baseRepository.PrepareCommand("@p_registrationnumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.registrationnumber));
            param.Add(_baseRepository.PrepareCommand("@p_pannumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.pannumber));
            param.Add(_baseRepository.PrepareCommand("@p_aadharnumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.aadharnumber));
            param.Add(_baseRepository.PrepareCommand("@p_capitaloforganization", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.capitaloforganization));
            param.Add(_baseRepository.PrepareCommand("@p_paidupcapitalorganization", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.paidupcapitalorganization));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));


            var resultList = _resultListDI.InsertUpdateResult("cbo.fnaboutregistrationorganizationmastercrud", param);
            return resultList;
        }

        public Result<DataTable> UpdateAboutRegistrationOrganizationMasterData(AboutRegistrationOrganizationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_organizationtypeid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.organizationtypeid));
            param.Add(_baseRepository.PrepareCommand("@p_isregistered", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isregistered));
            if (obj.isregistered != false)
                param.Add(_baseRepository.PrepareCommand("@p_actdescription", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.actdescription));

            param.Add(_baseRepository.PrepareCommand("@p_registrationyear", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.registrationyear));
            param.Add(_baseRepository.PrepareCommand("@p_registrationnumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.registrationnumber));
            param.Add(_baseRepository.PrepareCommand("@p_pannumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.pannumber));
            param.Add(_baseRepository.PrepareCommand("@p_aadharnumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.aadharnumber));
            param.Add(_baseRepository.PrepareCommand("@p_capitaloforganization", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.capitaloforganization));
            param.Add(_baseRepository.PrepareCommand("@p_paidupcapitalorganization", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.paidupcapitalorganization));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnaboutregistrationorganizationmastercrud", param);
            return resultList;
        }

        public Result<DataTable> DeleteAboutRegistrationOrganizationMasterData(AboutRegistrationOrganizationModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnaboutregistrationorganizationmastercrud", param);
            return resultList;
        }
        #endregion

        #region Details Board Memebers Master Data
        public Result<string> GetSocialcategoryMaster()
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));

            var resultList = _resultListDI.SelectResult("cbo.fndetailsboardmemebersmastercrud", param);
            return resultList;
        }

        public Result<string> GetDetailsBoardMemebersMasterData(DetailsBoardMemebersModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.SelectResult("cbo.fndetailsboardmemebersmastercrud", param);
            return resultList;
        }
        public Result<DataTable> AddDetailsBoardMemebersMasterData(DetailsBoardMemebersModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_boardmemebersmaster_json", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(obj.detailsBoardMemebersdatalists)));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));


            var resultList = _resultListDI.InsertUpdateResult("cbo.fndetailsboardmemebersmastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateDetailsBoardMemebersMasterData(DetailsBoardMemebersModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_boardmemebersmaster_json", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(obj.detailsBoardMemebersdatalists)));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, DateTime.Now));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fndetailsboardmemebersmastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteDetailsBoardMemebersMasterData(DetailsBoardMemebersdatalist obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.boardmemebersmasterid));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
            //param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, userid));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fndetailsboardmemebersmastercrud", param);
            return resultList;
        }
        #endregion

        #region Training Details Master Data
        public Result<string> GetTrainingDetailsMasterData(TrainingDetailsModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));

            var resultList = _resultListDI.SelectResult("cbo.fntrainingdetailsmastercrud", param);
            return resultList;
        }
        public Result<DataTable> AddTrainingDetailsMasterData(TrainingDetailsModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_trainingname", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.trainingname));
            param.Add(_baseRepository.PrepareCommand("@p_duration", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.duration));
            param.Add(_baseRepository.PrepareCommand("@p_organizingagencyname", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.organizingagencyname));
            param.Add(_baseRepository.PrepareCommand("@p_topicscovered", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.topicscovered));
            param.Add(_baseRepository.PrepareCommand("@p_participatedtrainingmembername", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.participatedtrainingmembername));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));


            var resultList = _resultListDI.InsertUpdateResult("cbo.fntrainingdetailsmastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateTrainingDetailsMasterData(TrainingDetailsModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_trainingname", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.trainingname));
            param.Add(_baseRepository.PrepareCommand("@p_duration", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.duration));
            param.Add(_baseRepository.PrepareCommand("@p_organizingagencyname", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.organizingagencyname));
            param.Add(_baseRepository.PrepareCommand("@p_topicscovered", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.topicscovered));
            param.Add(_baseRepository.PrepareCommand("@p_participatedtrainingmembername", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.participatedtrainingmembername));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, DateTime.Now));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fntrainingdetailsmastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteTrainingDetailsMasterData(TrainingDetailsModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fntrainingdetailsmastercrud", param);
            return resultList;
        }
        #endregion

        #region Share holders Details CBO Master Data
        public Result<string> GetShareholdersDetailsCBOMasterData(ShareholdersDetailsCBOModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.SelectResult("cbo.fnshareholdersdetailscbomastercrud", param);
            return resultList;
        }

        public Result<DataTable> AddShareholdersDetailsCBOMasterData(ShareholdersDetailsCBOModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_shareholdersdetailscbomaster_json", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(obj.shareholdersdetailscbomasters)));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));


            var resultList = _resultListDI.InsertUpdateResult("cbo.fnshareholdersdetailscbomastercrud", param);
            return resultList;
        }

        public Result<DataTable> UpdateShareholdersDetailsCBOMasterData(ShareholdersDetailsCBOModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_shareholdersdetailscbomaster_json", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(obj.shareholdersdetailscbomasters)));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, DateTime.Now));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnshareholdersdetailscbomastercrud", param);
            return resultList;
        }

        public Result<DataTable> DeleteShareholdersDetailsCBOMasterData(ShareholdersDetailsCBOModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnshareholdersdetailscbomastercrud", param);
            return resultList;
        }
        #endregion

        #region Other Participating Details CBO Master Data
        public Result<string> GetOtherParticipatingDetailsCBOMasterData(OtherParticipatingDetailsCBOModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));

            var resultList = _resultListDI.SelectResult("cbo.fnotherparticipatingdetailscbomastercrud", param);
            return resultList;
        }

        public Result<DataTable> AddOtherParticipatingDetailsCBOMasterData(OtherParticipatingDetailsCBOModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_agencyname", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.agencyname));
            param.Add(_baseRepository.PrepareCommand("@p_address", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.address));
            param.Add(_baseRepository.PrepareCommand("@p_contactperson", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.contactperson));
            param.Add(_baseRepository.PrepareCommand("@p_contactno", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.contactno));
            param.Add(_baseRepository.PrepareCommand("@p_totalnumbermembersshareholders", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.totalnumbermembersshareholders));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));


            var resultList = _resultListDI.InsertUpdateResult("cbo.fnotherparticipatingdetailscbomastercrud", param);
            return resultList;
        }

        public Result<DataTable> UpdateOtherParticipatingDetailsCBOMasterData(OtherParticipatingDetailsCBOModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_agencyname", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.agencyname));
            param.Add(_baseRepository.PrepareCommand("@p_address", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.address));
            param.Add(_baseRepository.PrepareCommand("@p_contactperson", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.contactperson));
            param.Add(_baseRepository.PrepareCommand("@p_contactno", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.contactno));
            param.Add(_baseRepository.PrepareCommand("@p_totalnumbermembersshareholders", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.totalnumbermembersshareholders));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, DateTime.Now));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnotherparticipatingdetailscbomastercrud", param);
            return resultList;
        }

        public Result<DataTable> DeleteOtherParticipatingDetailsCBOMasterData(OtherParticipatingDetailsCBOModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnotherparticipatingdetailscbomastercrud", param);
            return resultList;
        }
        #endregion

        #region  Licenses Obtained CBO Details Master Data
        public Result<string> GetLicensesObtainedCBODetailsMasterData(LicensesObtainedCBODetailsModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.SelectResult("cbo.fnlicensesobtainedcbodetailsmastercrud", param);
            return resultList;
        }

        public Result<DataTable> AddLicensesObtainedCBODetailsMasterData(LicensesObtainedCBODetailsModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_licensesobtainedcbodetailsmaster_json", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(obj.licensesObtainedCBODetailslists)));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));


            var resultList = _resultListDI.InsertUpdateResult("cbo.fnlicensesobtainedcbodetailsmastercrud", param);
            return resultList;
        }

        public Result<DataTable> UpdateLicensesObtainedCBODetailsMasterData(LicensesObtainedCBODetailsModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_licensesobtainedcbodetailsmaster_json", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(obj.licensesObtainedCBODetailslists)));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, DateTime.Now));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnlicensesobtainedcbodetailsmastercrud", param);
            return resultList;
        }

        public Result<DataTable> DeleteLicensesObtainedCBODetailsMasterData(LicensesObtainedCBODetailsModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnlicensesobtainedcbodetailsmastercrud", param);
            return resultList;
        }
        #endregion

        #region Movable Immovable Property Details Organization Master
        public Result<string> GetMovableImmovablePropertyDetailsOrganizationMasterData(MovableImmovablePropertyDetailsOrganizationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));

            var resultList = _resultListDI.SelectResult("cbo.fnmovableimmovablepropertydetailsorganizationmastercrud", param);
            return resultList;
        }

        public Result<DataTable> AddMovableImmovablePropertyDetailsOrganizationMasterData(MovableImmovablePropertyDetailsOrganizationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_assettypeid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.assettypeid));
            param.Add(_baseRepository.PrepareCommand("@p_unit", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.unit));
            param.Add(_baseRepository.PrepareCommand("@p_totalunits", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.totalunits));
            param.Add(_baseRepository.PrepareCommand("@p_presentmarketvalueperunit", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.presentmarketvalueperunit));
            param.Add(_baseRepository.PrepareCommand("@p_totalmarketvalue", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.totalmarketvalue));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));


            var resultList = _resultListDI.InsertUpdateResult("cbo.fnmovableimmovablepropertydetailsorganizationmastercrud", param);
            return resultList;
        }

        public Result<DataTable> UpdateMovableImmovablePropertyDetailsOrganizationMasterData(MovableImmovablePropertyDetailsOrganizationModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_assettypeid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.assettypeid));
            param.Add(_baseRepository.PrepareCommand("@p_unit", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.unit));
            param.Add(_baseRepository.PrepareCommand("@p_totalunits", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.totalunits));
            param.Add(_baseRepository.PrepareCommand("@p_presentmarketvalueperunit", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.presentmarketvalueperunit));
            param.Add(_baseRepository.PrepareCommand("@p_totalmarketvalue", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.totalmarketvalue));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, DateTime.Now));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnmovableimmovablepropertydetailsorganizationmastercrud", param);
            return resultList;
        }

        public Result<DataTable> DeleteMovableImmovablePropertyDetailsOrganizationMasterData(MovableImmovablePropertyDetailsOrganizationModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnmovableimmovablepropertydetailsorganizationmastercrud", param);
            return resultList;
        }
        #endregion

        #region Ongoing Farmers Business CBO Details Master Data
        public Result<string> GetOngoingFarmersBusinessCBODetailsMasterData(OngoingFarmersBusinessCBODetailsModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));

            var resultList = _resultListDI.SelectResult("cbo.fnongoingfarmersbusinesscbodetailsmastercrud", param);
            return resultList;
        }

        public Result<DataTable> AddOngoingFarmersBusinessCBODetailsMasterData(OngoingFarmersBusinessCBODetailsModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_businessactivityid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.businessactivityid));
            param.Add(_baseRepository.PrepareCommand("@p_memberofcbo", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.memberofcbo));
            param.Add(_baseRepository.PrepareCommand("@p_nonmember", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.nonmember));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));


            var resultList = _resultListDI.InsertUpdateResult("cbo.fnongoingfarmersbusinesscbodetailsmastercrud", param);
            return resultList;
        }

        public Result<DataTable> UpdateOngoingFarmersBusinessCBODetailsMasterData(OngoingFarmersBusinessCBODetailsModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_businessactivityid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.businessactivityid));
            param.Add(_baseRepository.PrepareCommand("@p_memberofcbo", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.memberofcbo));
            param.Add(_baseRepository.PrepareCommand("@p_nonmember", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.nonmember));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, DateTime.Now));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnongoingfarmersbusinesscbodetailsmastercrud", param);
            return resultList;
        }

        public Result<DataTable> DeleteOngoingFarmersBusinessCBODetailsMasterData(OngoingFarmersBusinessCBODetailsModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnongoingfarmersbusinesscbodetailsmastercrud", param);
            return resultList;
        }
        #endregion

        #region Annual Turnover CBO Master Data
        public Result<string> GetAnnualTurnoverCBOMasterData(AnnualTurnoverCBOModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));

            var resultList = _resultListDI.SelectResult("cbo.fnannualturnovercbomastercrud", param);
            return resultList;
        }

        public Result<DataTable> AddAnnualTurnoverCBOMasterData(AnnualTurnoverCBOModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_annualturnover", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.annualturnover));
            param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));


            var resultList = _resultListDI.InsertUpdateResult("cbo.fnannualturnovercbomastercrud", param);
            return resultList;
        }

        public Result<DataTable> UpdateAnnualTurnoverCBOMasterData(AnnualTurnoverCBOModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_annualturnover", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.annualturnover));
            param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.year));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, DateTime.Now));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnannualturnovercbomastercrud", param);
            return resultList;
        }

        public Result<DataTable> DeleteAnnualTurnoverCBOMasterData(AnnualTurnoverCBOModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnannualturnovercbomastercrud", param);
            return resultList;
        }
        #endregion
        #endregion

        #region Section 2
        #region Major Crops Details Selected sub Project Master Data

        public Result<string> GetMajorCropsDetailsSelectedsubProjectMasterData(MajorCropsDetailsSelectedsubProjectModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.SelectResult("cbo.fnmajorcropsdetailsselectedsubprojectmastercrud", param);
            return resultList;
        }

        public Result<DataTable> AddMajorCropsDetailsSelectedsubProjectMasterData(MajorCropsDetailsSelectedsubProjectModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_majorcropsdetailsselectedsubprojectmaster_json", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(obj.majorCropsDetailsSelectedsubProjectModellists)));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));


            var resultList = _resultListDI.InsertUpdateResult("cbo.fnmajorcropsdetailsselectedsubprojectmastercrud", param);
            return resultList;
        }

        public Result<DataTable> UpdateMajorCropsDetailsSelectedsubProjectMasterData(MajorCropsDetailsSelectedsubProjectModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_majorcropsdetailsselectedsubprojectmaster_json", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(obj.majorCropsDetailsSelectedsubProjectModellists)));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnmajorcropsdetailsselectedsubprojectmastercrud", param);
            return resultList;
        }

        public Result<DataTable> DeleteMajorCropsDetailsSelectedsubProjectMasterData(MajorCropsDetailsSelectedsubProjectModellist obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.majorcropsdetailsselectedsubprojectmasterid));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
            //param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnmajorcropsdetailsselectedsubprojectmastercrud", param);
            return resultList;
        }
        #endregion

        #region Details Agro Produce Aggregated Sold By CBO Master Data

        public Result<string> GetDetailsAgroProduceAggregatedSoldByCBOMasterData(DetailsAgroProduceAggregatedSoldByCBOModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));

            var resultList = _resultListDI.SelectResult("cbo.fndetailsagroproduceaggregatedsoldbycbomastercrud", param);
            return resultList;
        }

        public Result<DataTable> AddDetailsAgroProduceAggregatedSoldByCBOMasterData(DetailsAgroProduceAggregatedSoldByCBOModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_processor", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.processor));
            param.Add(_baseRepository.PrepareCommand("@p_exporter", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.exporter));
            param.Add(_baseRepository.PrepareCommand("@p_organizedretailchain", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.organizedretailchain));
            param.Add(_baseRepository.PrepareCommand("@p_directmarketinglicensedmlholder", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.directmarketinglicensedmlholder));
            param.Add(_baseRepository.PrepareCommand("@p_otherspecify", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.otherspecify));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));


            var resultList = _resultListDI.InsertUpdateResult("cbo.fndetailsagroproduceaggregatedsoldbycbomastercrud", param);
            return resultList;
        }

        public Result<DataTable> UpdateDetailsAgroProduceAggregatedSoldByCBOMasterData(DetailsAgroProduceAggregatedSoldByCBOModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_processor", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.processor));
            param.Add(_baseRepository.PrepareCommand("@p_exporter", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.exporter));
            param.Add(_baseRepository.PrepareCommand("@p_organizedretailchain", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.organizedretailchain));
            param.Add(_baseRepository.PrepareCommand("@p_directmarketinglicensedmlholder", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.directmarketinglicensedmlholder));
            param.Add(_baseRepository.PrepareCommand("@p_otherspecify", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.otherspecify));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fndetailsagroproduceaggregatedsoldbycbomastercrud", param);
            return resultList;
        }

        public Result<DataTable> DeleteDetailsAgroProduceAggregatedSoldByCBOMasterData(DetailsAgroProduceAggregatedSoldByCBOModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fndetailsagroproduceaggregatedsoldbycbomastercrud", param);
            return resultList;
        }
        #endregion

        #region Existing Value Chain key crops Master Data

        public Result<string> GetExistingValueChainkeycropsMasterData(ExistingValueChainkeycropsModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));

            var resultList = _resultListDI.SelectResult("cbo.fnexistingvaluechainkeycropsmastercrud", param);
            return resultList;
        }

        public Result<DataTable> AddExistingValueChainkeycropsMasterData(ExistingValueChainkeycropsModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_q1", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.q1));
            param.Add(_baseRepository.PrepareCommand("@p_q2", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.q2));
            param.Add(_baseRepository.PrepareCommand("@p_q3", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.q3));
            param.Add(_baseRepository.PrepareCommand("@p_q4", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.q4));
            param.Add(_baseRepository.PrepareCommand("@p_q4details", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.q4details));
            param.Add(_baseRepository.PrepareCommand("@p_otherspecify", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.otherspecify));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));


            var resultList = _resultListDI.InsertUpdateResult("cbo.fnexistingvaluechainkeycropsmastercrud", param);
            return resultList;
        }

        public Result<DataTable> UpdateExistingValueChainkeycropsMasterData(ExistingValueChainkeycropsModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_q1", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.q1));
            param.Add(_baseRepository.PrepareCommand("@p_q2", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.q2));
            param.Add(_baseRepository.PrepareCommand("@p_q3", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.q3));
            param.Add(_baseRepository.PrepareCommand("@p_q4", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.q4));
            param.Add(_baseRepository.PrepareCommand("@p_q4details", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.q4details));
            param.Add(_baseRepository.PrepareCommand("@p_otherspecify", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.otherspecify));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, DateTime.Now));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnexistingvaluechainkeycropsmastercrud", param);
            return resultList;
        }

        public Result<DataTable> DeleteExistingValueChainkeycropsMasterData(ExistingValueChainkeycropsModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnexistingvaluechainkeycropsmastercrud", param);
            return resultList;
        }
        #endregion
        #endregion


        #region Section 4 Sub Project Implementation Plan 
        #region Implementation Key Activities Proposed Under Sub Project Master Data

        public Result<string> GetImplementationKeyActivitiesProposedUnderSubprojectMasterData(ImplementationKeyActivitiesProposedUnderSubprojectModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));

            var resultList = _resultListDI.SelectResult("cbo.fnimplementationkeyactivitiesproposedundersubprojectmastercrud", param);
            return resultList;
        }

        public Result<DataTable> AddImplementationKeyActivitiesProposedUnderSubprojectMasterData(ImplementationKeyActivitiesProposedUnderSubprojectModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_yeardetailsmaster_json", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(obj.yeardetailsmaster)));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));


            var resultList = _resultListDI.InsertUpdateResult("cbo.fnimplementationkeyactivitiesproposedundersubprojectmastercrud", param);
            return resultList;
        }

        public Result<DataTable> UpdateImplementationKeyActivitiesProposedUnderSubprojectMasterData(ImplementationKeyActivitiesProposedUnderSubprojectModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_yeardetailsmaster_json", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(obj.yeardetailsmaster)));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnimplementationkeyactivitiesproposedundersubprojectmastercrud", param);
            return resultList;
        }

        public Result<DataTable> DeleteImplementationKeyActivitiesProposedUnderSubprojectMasterData(ImplementationKeyActivitiesProposedUnderSubprojectModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnimplementationkeyactivitiesproposedundersubprojectmastercrud", param);
            return resultList;
        }
        #endregion
        #endregion

        #region Section 7 
        #region SOCIAL ACTION PLAN 

        public Result<string> GetSocialActionPlanMasterData(SocialActionPlanModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_particulartableno", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.particulartableno));

            var resultList = _resultListDI.SelectResult("cbo.fnsocialactionplanmastercrud", param);
            return resultList;
        }

        public Result<DataTable> AddSocialActionPlanMasterData(SocialActionPlanModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_particularmaster_json", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(obj.particularmasterjson)));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            //param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, true));


            var resultList = _resultListDI.InsertUpdateResult("cbo.fnsocialactionplanmastercrud", param);
            return resultList;
        }


        #endregion
        #endregion

        #region Section 8
        public Result<string> GetAgricultureSubprojectMasterData(AgricultureSubProjectPracticeModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.SelectResult("cbo.fnagriculturesubprojectcrud", param);
            return resultList;
        }

        public Result<DataTable> SaveAgricultureSubprojectDetail(AgricultureSubProjectPracticeModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@datajson_agriculturesubprojectdetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input,JsonConvert.SerializeObject(obj.AgricultrureSubprojectDetail)));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnagriculturesubprojectcrud", param);
            return resultList;
        }
        public Result<string> GetEnvironmentalComplianceMasterData(EnvironmentalComplianceMasterDetail obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.SelectResult("cbo.fnagriculturesubprojectcrud", param);
            return resultList;
        }
        public Result<DataTable> SaveEnvironmentalComplianceDetail(EnvironmentalComplianceMasterDetail obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@datajson_environmentalcompliancedetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.EnvironmentalComplianceDetail)));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnagriculturesubprojectcrud", param);
            return resultList;
        }
        public Result<string> GetEnvironmentalSafeguardMasterData(EnvironmentalSafeguardMasterDetail obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.SelectResult("cbo.fnagriculturesubprojectcrud", param);
            return resultList;
        }
        public Result<DataTable> SaveEnvironmentalSafeguardDetail(EnvironmentalSafeguardMasterDetail obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 5));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@datajson_environmentalsafeguarddetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.EnvironmentalSafeguardDetail)));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnagriculturesubprojectcrud", param);
            return resultList;
        }
        #endregion

        #region Legal Compliance
        public Result<string> GetLegalCompliaceMasterData(LegalComplianceModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.sourceid));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.SelectResult("cbo.fnleagalcompliancecrud", param);
            return resultList;
        }

        public Result<DataTable> SaveLegalComplianceDetail(LegalComplianceModel obj)
        {
            var param = new List<NpgsqlParameter>();
            

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
            param.Add(_baseRepository.PrepareCommand("@datajson_legalcompliancedetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj.LegalComplianceDetail)));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fnleagalcompliancecrud", param);
            return resultList;
        }
        #endregion

        public Result<string> Getcheckfppsectiondetails(string userid)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, userid));

            var resultList = _resultListDI.SelectResult("cbo.fncheckfppsectiondetails", param);
            return resultList;
        }
        public Result<string> GetcheckProcurementdetails(string userid)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, userid));            
            var resultList = _resultListDI.SelectResult("cbo.fncheckProcurementdetails", param);
            return resultList;
        }
        public Result<DataTable> DeleteDetailsShareholdersDetailsCBOMasterData(shareholdersdetailscbomaster obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.shareholdersdetailscbomasterid));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
            //param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, userid));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));
            var resultList = _resultListDI.InsertUpdateResult("cbo.fnshareholdersdetailscbomastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteLicensesObtainedCBODetailsMasterData(LicensesObtainedCBODetailslist obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.licensesobtainedcbodetailsmasterid));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
            //param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, userid));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));
            var resultList = _resultListDI.InsertUpdateResult("cbo.fnlicensesobtainedcbodetailsmastercrud", param);
            return resultList;
        }

        public Result<string> GetCropProductionMasterData()
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));

            var resultList = _resultListDI.SelectResult("cbo.fncropproductioncrud", param);
            return resultList;
        }

        public Result<DataTable> AddProductionCropsDetails(ProductionCropsDetailsModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_productioncropsdetails_json", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(obj.productionCropsDetailsSelectedsubProjectModellist)));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fncropproductioncrud", param);
            return resultList;
        }

        public Result<DataTable> DeleteProductionCropsDetails(ProductionCropsDetailsModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("cbo.fncropproductioncrud", param);
            return resultList;
        }

        public Result<string> GetProductioncropsDetailsList(ProductionCropsDetailsModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
            param.Add(_baseRepository.PrepareCommand("@p_cbonumber", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.cbonumber));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.SelectResult("cbo.fncropproductioncrud", param);
            return resultList;
        }

    }
}
