using MasterMS.Areas.Master.Interface;
using MasterMS.Areas.Master.Models;
using MasterMS.Areas.Shared.Models;
using MasterMS.Areas.Shared.Services;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Npgsql;
using SmartMaharashtra.Business.Common;
using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;

namespace MasterMS.Areas.Master.Service
{
    public class CMSDashboardService : ICMSDashboard
    {
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;
        private string agricoopConnectionString = "Server=10.10.250.2;Port=2433;UserId=postgres;Password=postgres;Database=agricoop_mh";

        public CMSDashboardService(IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList, IOptions<SMSSettings> smsSettings)
        {
            _baseRepository = baseRepository.ElementAt(0);
            _resultListDI = resultList.ElementAt(0);
            Constant.smsSettings = smsSettings.Value;
        }
        #region Banner Master Data
        public Result<string> FetchBannerMasterData(BannerMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            if (obj.lang != null)
                param.Add(_baseRepository.PrepareCommand("@p_lang", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.lang));

            var resultList = _resultListDI.SelectResult("masterms.fnbannermastercrud", param);
            return resultList;
        }
        public Result<DataTable> AddBannerMasterData(BannerMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            //param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.orgid));
            param.Add(_baseRepository.PrepareCommand("@p_img", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.banneimage));
            param.Add(_baseRepository.PrepareCommand("@p_imglocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.bannerimagelocal));
            param.Add(_baseRepository.PrepareCommand("@p_imgtitle", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.imagetitle));
            param.Add(_baseRepository.PrepareCommand("@p_imgtitlelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.imagetitlelocal));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));
            if (obj.sequence != null)
                param.Add(_baseRepository.PrepareCommand("@p_sequence", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.sequence));
            var resultList = _resultListDI.InsertUpdateResult("masterms.fnbannermastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateBannerMasterData(BannerMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.bannerId));
            param.Add(_baseRepository.PrepareCommand("@p_img", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.banneimage));
            param.Add(_baseRepository.PrepareCommand("@p_imglocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.bannerimagelocal));
            param.Add(_baseRepository.PrepareCommand("@p_imgtitle", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.imagetitle));
            param.Add(_baseRepository.PrepareCommand("@p_imgtitlelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.imagetitlelocal));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_isenable", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isenable));
            if (obj.sequence != null)
                param.Add(_baseRepository.PrepareCommand("@p_sequence", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.sequence));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnbannermastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteBannerMasterData(BannerMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.bannerId));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnbannermastercrud", param);
            return resultList;
        }
        #endregion

        #region Value Chain Master Data
        public Result<string> FetchValueChainMasterData(ValueChainMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            if (obj.lang != null)
                param.Add(_baseRepository.PrepareCommand("@p_lang", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.lang));

            var resultList = _resultListDI.SelectResult("masterms.fnvaluechainmastercrud", param);
            return resultList;
        }
        public Result<DataTable> AddValueChainMasterData(ValueChainMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.valuechainId));
            param.Add(_baseRepository.PrepareCommand("@p_img", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.valueChainImage));
            param.Add(_baseRepository.PrepareCommand("@p_imglocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.valueChainImageLocal));
            param.Add(_baseRepository.PrepareCommand("@p_title", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.title));
            param.Add(_baseRepository.PrepareCommand("@p_titlelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.titleLocal));
            param.Add(_baseRepository.PrepareCommand("@p_description", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.description));
            param.Add(_baseRepository.PrepareCommand("@p_descriptionlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.descriptionLocal));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));
            if (obj.lang != null)
                param.Add(_baseRepository.PrepareCommand("@p_lang", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.lang));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnvaluechainmastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateValueChainMasterData(ValueChainMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.valuechainId));
            param.Add(_baseRepository.PrepareCommand("@p_img", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.valueChainImage));
            param.Add(_baseRepository.PrepareCommand("@p_imglocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.valueChainImageLocal));
            param.Add(_baseRepository.PrepareCommand("@p_title", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.title));
            param.Add(_baseRepository.PrepareCommand("@p_titlelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.titleLocal));
            param.Add(_baseRepository.PrepareCommand("@p_description", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.description));
            param.Add(_baseRepository.PrepareCommand("@p_descriptionlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.descriptionLocal));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));
            param.Add(_baseRepository.PrepareCommand("@p_isenable", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isenable));
            if (obj.lang != null)
                param.Add(_baseRepository.PrepareCommand("@p_lang", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.lang));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnvaluechainmastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteValueChainMasterData(ValueChainMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.valuechainId));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnvaluechainmastercrud", param);
            return resultList;
        }
        #endregion

        #region Agency Master Data
        public Result<string> FetchAgencyMasterData(AgencyMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));

            var resultList = _resultListDI.SelectResult("masterms.fnagenciesmastercrud", param);
            return resultList;
        }
        public Result<DataTable> AddAgencyMasterData(AgencyMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_logo", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.agencyLogo));
            param.Add(_baseRepository.PrepareCommand("@p_agenciesurl", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.agencyUrl));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnagenciesmastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateAgencyMasterData(AgencyMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.agencyId));
            param.Add(_baseRepository.PrepareCommand("@p_logo", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.agencyLogo));
            param.Add(_baseRepository.PrepareCommand("@p_agenciesurl", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.agencyUrl));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));
            param.Add(_baseRepository.PrepareCommand("@p_isenable", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isenable));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnagenciesmastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteAgencyMasterData(AgencyMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.agencyId));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnagenciesmastercrud", param);
            return resultList;
        }
        #endregion

        #region External Link Master Data
        public Result<string> FetchExternalLinkMasterData(ExternalLinkMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));

            var resultList = _resultListDI.SelectResult("masterms.fnexternallinkmastercrud", param);
            return resultList;
        }
        public Result<DataTable> AddExternalLinkMasterData(ExternalLinkMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_logo", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.externalLinkLogo));
            param.Add(_baseRepository.PrepareCommand("@p_externallinkurl", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.externalLinkUrl));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnexternallinkmastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateExternalLinkMasterData(ExternalLinkMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.externalLinkId));
            param.Add(_baseRepository.PrepareCommand("@p_logo", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.externalLinkLogo));
            param.Add(_baseRepository.PrepareCommand("@p_externallinkurl", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.externalLinkUrl));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_isenable", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isenable));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnexternallinkmastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteExternalLinkMasterData(ExternalLinkMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.externalLinkId));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnexternallinkmastercrud", param);
            return resultList;
        }
        #endregion

        #region Feedback
        public Result<string> FetchFeedbackMasterData(FeedbackMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            if (obj.lang != null)
                param.Add(_baseRepository.PrepareCommand("@p_lang", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.lang));

            var resultList = _resultListDI.SelectResult("masterms.fnfeedbackmastercrud", param);
            return resultList;
        }
        public Result<DataTable> AddFeedbackMasterData(FeedbackMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_fieldname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.feedbackName));
            param.Add(_baseRepository.PrepareCommand("@p_fieldnamelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.feedbackNameLocal));
            param.Add(_baseRepository.PrepareCommand("@p_fieldtypeid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.feedbackTypeId));
            if (!string.IsNullOrEmpty(obj.radioBtnValues))
                param.Add(_baseRepository.PrepareCommand("@p_radiobtnvalues", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.radioBtnValues));

            if (!string.IsNullOrEmpty(obj.radioBtnValuesLocal))
                param.Add(_baseRepository.PrepareCommand("@p_radiobtnvalueslocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.radioBtnValuesLocal));

            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));
            if (obj.lang != null)
                param.Add(_baseRepository.PrepareCommand("@p_lang", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.lang));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnfeedbackmastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateFeedbackMasterData(FeedbackMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.feedBackId));
            param.Add(_baseRepository.PrepareCommand("@p_fieldname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.feedbackName));
            param.Add(_baseRepository.PrepareCommand("@p_fieldnamelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.feedbackNameLocal));
            param.Add(_baseRepository.PrepareCommand("@p_fieldtypeid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.feedbackTypeId));
            if (!string.IsNullOrEmpty(obj.radioBtnValues))
                param.Add(_baseRepository.PrepareCommand("@p_radiobtnvalues", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.radioBtnValues));
            if (!string.IsNullOrEmpty(obj.radioBtnValuesLocal))
                param.Add(_baseRepository.PrepareCommand("@p_radiobtnvalueslocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.radioBtnValuesLocal));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));
            if (obj.lang != null)
                param.Add(_baseRepository.PrepareCommand("@p_lang", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.lang));
            param.Add(_baseRepository.PrepareCommand("@p_isenable", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isenable));


            var resultList = _resultListDI.InsertUpdateResult("masterms.fnfeedbackmastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteFeedbackMasterData(FeedbackMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.feedBackId));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnfeedbackmastercrud", param);
            return resultList;
        }
        #endregion

        #region Dignitary
        public Result<string> FetchDignitaryMasterData(DignitaryMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            if (obj.lang != null)
                param.Add(_baseRepository.PrepareCommand("@p_lang", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.lang));

            var resultList = _resultListDI.SelectResult("masterms.fndignitariesmastercrud", param);
            return resultList;
        }
        public Result<DataTable> AddDignitaryMasterData(DignitaryMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_name", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.dignitaryName));
            param.Add(_baseRepository.PrepareCommand("@p_namelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.dignitaryNameLocal));
            param.Add(_baseRepository.PrepareCommand("@p_designation", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.designation));
            param.Add(_baseRepository.PrepareCommand("@p_designationlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.designationLocal));
            param.Add(_baseRepository.PrepareCommand("@p_photo", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.dignitaryImage));
            param.Add(_baseRepository.PrepareCommand("@p_title", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.dignitaryTitle));
            param.Add(_baseRepository.PrepareCommand("@p_titlelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.dignitaryTitleLocal));
            param.Add(_baseRepository.PrepareCommand("@p_closetootltip", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.closedTooltip));
            param.Add(_baseRepository.PrepareCommand("@p_closetootltiplocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.closedTooltipLocal));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fndignitariesmastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateDignitaryMasterData(DignitaryMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.dignitaryId));
            param.Add(_baseRepository.PrepareCommand("@p_name", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.dignitaryName));
            param.Add(_baseRepository.PrepareCommand("@p_namelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.dignitaryNameLocal));
            param.Add(_baseRepository.PrepareCommand("@p_designation", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.designation));
            param.Add(_baseRepository.PrepareCommand("@p_designationlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.designationLocal));
            param.Add(_baseRepository.PrepareCommand("@p_photo", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.dignitaryImage));
            param.Add(_baseRepository.PrepareCommand("@p_title", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.dignitaryTitle));
            param.Add(_baseRepository.PrepareCommand("@p_titlelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.dignitaryTitleLocal));
            param.Add(_baseRepository.PrepareCommand("@p_closetootltip", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.closedTooltip));
            param.Add(_baseRepository.PrepareCommand("@p_closetootltiplocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.closedTooltipLocal));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));
            param.Add(_baseRepository.PrepareCommand("@p_isenable", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isenable));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fndignitariesmastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteDignitaryMasterData(DignitaryMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.dignitaryId));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fndignitariesmastercrud", param);
            return resultList;
        }
        #endregion

        #region Success Story
        public Result<string> FetchSuccessStoryMasterData(SuccessStoryMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            if (obj.lang != null)
                param.Add(_baseRepository.PrepareCommand("@p_lang", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.lang));
            if (!string.IsNullOrEmpty(obj.userId))
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));
            var resultList = _resultListDI.SelectResult("masterms.fnsuccessstoriesmastercrud", param);
            return resultList;
        }
        public Result<DataTable> AddSuccessStoryMasterData(SuccessStoryMasterModel obj)
        {
            try
            {
                var param = new List<NpgsqlParameter>();

                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                if (obj.sectionTitle != null)
                    param.Add(_baseRepository.PrepareCommand("@p_sectiontitle", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.sectionTitle));
                if (obj.sectionTitleLocal != null)
                    param.Add(_baseRepository.PrepareCommand("@p_sectiontitlelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.sectionTitleLocal));
                param.Add(_baseRepository.PrepareCommand("@p_img", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.storyImage));
                param.Add(_baseRepository.PrepareCommand("@p_imglocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.storyImageLocal));
                param.Add(_baseRepository.PrepareCommand("@p_storytitle", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.storyTitle));
                param.Add(_baseRepository.PrepareCommand("@p_storytitlelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.storyTitleLocal));
                param.Add(_baseRepository.PrepareCommand("@p_storydescription", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.storyDesc));
                param.Add(_baseRepository.PrepareCommand("@p_storydescriptionlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.storyDescLocal));
                param.Add(_baseRepository.PrepareCommand("@p_doc", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.storyDoc));
                param.Add(_baseRepository.PrepareCommand("@p_doclocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.storyDocLocal));
                param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));
                param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
                param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));
                if (obj.lang != null)
                    param.Add(_baseRepository.PrepareCommand("@p_lang", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.lang));
                if (obj.sequence != null)
                    param.Add(_baseRepository.PrepareCommand("@p_sequence", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.sequence));

                var resultList = _resultListDI.InsertUpdateResult("masterms.fnsuccessstoriesmastercrud", param);
                return resultList;
            }
            catch (Exception ex)
            {

            }
            return null;

        }
        public Result<DataTable> UpdateSuccessStoryMasterData(SuccessStoryMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.successStoryId));
            if (obj.sectionTitle != null)
                param.Add(_baseRepository.PrepareCommand("@p_sectiontitle", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.sectionTitle));
            if (obj.sectionTitleLocal != null)
                param.Add(_baseRepository.PrepareCommand("@p_sectiontitlelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.sectionTitleLocal));
            param.Add(_baseRepository.PrepareCommand("@p_img", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.storyImage));
            param.Add(_baseRepository.PrepareCommand("@p_imglocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.storyImageLocal));
            param.Add(_baseRepository.PrepareCommand("@p_storytitle", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.storyTitle));
            param.Add(_baseRepository.PrepareCommand("@p_storytitlelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.storyTitleLocal));
            param.Add(_baseRepository.PrepareCommand("@p_storydescription", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.storyDesc));
            param.Add(_baseRepository.PrepareCommand("@p_storydescriptionlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.storyDescLocal));
            param.Add(_baseRepository.PrepareCommand("@p_doc", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.storyDoc));
            param.Add(_baseRepository.PrepareCommand("@p_doclocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.storyDocLocal));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));
            param.Add(_baseRepository.PrepareCommand("@p_isenable", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isenable));
            if (obj.lang != null)
                param.Add(_baseRepository.PrepareCommand("@p_lang", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.lang));
            if (obj.sequence != null)
                param.Add(_baseRepository.PrepareCommand("@p_sequence", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.sequence));
            var resultList = _resultListDI.InsertUpdateResult("masterms.fnsuccessstoriesmastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteSuccessStoryMasterData(SuccessStoryMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.successStoryId));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnsuccessstoriesmastercrud", param);
            return resultList;
        }
        #endregion

        #region Market Intelligence & Risk Integration
        public Result<string> FetchIntelligenceMasterData(IntelligenceMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            if (obj.lang != null)
                param.Add(_baseRepository.PrepareCommand("@p_lang", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.lang));

            var resultList = _resultListDI.SelectResult("masterms.fnmarketandriskmigrationmastercrud", param);
            return resultList;
        }
        public Result<DataTable> AddIntelligenceMasterData(IntelligenceMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_sectiontitle", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.sectionTitle));
            param.Add(_baseRepository.PrepareCommand("@p_sectiontitlelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.sectionTitleLocal));
            param.Add(_baseRepository.PrepareCommand("@p_imgicon", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.imageIcon));
            param.Add(_baseRepository.PrepareCommand("@p_title", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.title));
            param.Add(_baseRepository.PrepareCommand("@p_titlelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.titleLocal));
            param.Add(_baseRepository.PrepareCommand("@p_description", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.description));
            param.Add(_baseRepository.PrepareCommand("@p_descriptionlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.descriptionLocal));
            param.Add(_baseRepository.PrepareCommand("@p_doc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.document));
            param.Add(_baseRepository.PrepareCommand("@p_doclocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.documentLocal));
            param.Add(_baseRepository.PrepareCommand("@p_linktext", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.linkText));
            param.Add(_baseRepository.PrepareCommand("@p_linktextlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.linkTextLocal));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnmarketandriskmigrationmastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateIntelligenceMasterData(IntelligenceMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_sectiontitle", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.sectionTitle));
            param.Add(_baseRepository.PrepareCommand("@p_sectiontitlelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.sectionTitleLocal));
            param.Add(_baseRepository.PrepareCommand("@p_imgicon", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.imageIcon));
            param.Add(_baseRepository.PrepareCommand("@p_title", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.title));
            param.Add(_baseRepository.PrepareCommand("@p_titlelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.titleLocal));
            param.Add(_baseRepository.PrepareCommand("@p_description", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.description));
            param.Add(_baseRepository.PrepareCommand("@p_descriptionlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.descriptionLocal));
            param.Add(_baseRepository.PrepareCommand("@p_doc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.document));
            param.Add(_baseRepository.PrepareCommand("@p_doclocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.documentLocal));
            param.Add(_baseRepository.PrepareCommand("@p_linktext", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.linkText));
            param.Add(_baseRepository.PrepareCommand("@p_linktextlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.linkTextLocal));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_isenable", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isenable));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnmarketandriskmigrationmastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteIntelligenceMasterData(IntelligenceMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnmarketandriskmigrationmastercrud", param);
            return resultList;
        }
        #endregion

        #region Photo Gallary Master
        public Result<string> FetchPhotoGalleryMasterData(PhotoGalleryMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            if (obj.lang != null)
                param.Add(_baseRepository.PrepareCommand("@p_lang", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.lang));
            if (!string.IsNullOrEmpty(obj.userId))
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));
            var resultList = _resultListDI.SelectResult("masterms.fnphotogallerymastercrud", param);
            return resultList;
        }
        public Result<DataTable> AddPhotoGalleryMasterData(PhotoGalleryMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_img", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.galleryImage));
            param.Add(_baseRepository.PrepareCommand("@p_imglocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.galleryImagelocal));
            param.Add(_baseRepository.PrepareCommand("@p_sectiontitle", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.sectionTitle));
            param.Add(_baseRepository.PrepareCommand("@p_sectiontitlelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.sectionTitleLocal));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));
            if (obj.sequence != null)
                param.Add(_baseRepository.PrepareCommand("@p_sequence", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.sequence));
            var resultList = _resultListDI.InsertUpdateResult("masterms.fnphotogallerymastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdatePhotoGalleryMasterData(PhotoGalleryMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_img", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.galleryImage));
            param.Add(_baseRepository.PrepareCommand("@p_imglocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.galleryImagelocal));
            param.Add(_baseRepository.PrepareCommand("@p_sectiontitle", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.sectionTitle));
            param.Add(_baseRepository.PrepareCommand("@p_sectiontitlelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.sectionTitleLocal));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));
            if (obj.sequence != null)
                param.Add(_baseRepository.PrepareCommand("@p_sequence", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.sequence));
            param.Add(_baseRepository.PrepareCommand("@p_isenable", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isenable));
            var resultList = _resultListDI.InsertUpdateResult("masterms.fnphotogallerymastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeletePhotoGalleryMasterData(PhotoGalleryMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnphotogallerymastercrud", param);
            return resultList;
        }
        #endregion

        #region Video Gallary Master
        public Result<string> FetchVideoGalleryMasterData(VideoGalleryMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            if(!string.IsNullOrEmpty(obj.userId))
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));

            var resultList = _resultListDI.SelectResult("masterms.fnvideogallerymasterrcrud", param);
            return resultList;
        }
        public Result<DataTable> AddVideoGalleryMasterData(VideoGalleryMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_video", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.galleryVideo));
            param.Add(_baseRepository.PrepareCommand("@p_videolocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.galleryVideolocal));
            param.Add(_baseRepository.PrepareCommand("@p_sectiontitle", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.sectionTitle));
            param.Add(_baseRepository.PrepareCommand("@p_sectiontitlelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.sectionTitleLocal));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));
            if (obj.sequence != null)
                param.Add(_baseRepository.PrepareCommand("@p_sequence", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.sequence));
            var resultList = _resultListDI.InsertUpdateResult("masterms.fnvideogallerymasterrcrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateVideoGalleryMasterData(VideoGalleryMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_video", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.galleryVideo));
            param.Add(_baseRepository.PrepareCommand("@p_videolocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.galleryVideolocal));
            param.Add(_baseRepository.PrepareCommand("@p_sectiontitle", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.sectionTitle));
            param.Add(_baseRepository.PrepareCommand("@p_sectiontitlelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.sectionTitleLocal));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));
            if (obj.sequence != null)
                param.Add(_baseRepository.PrepareCommand("@p_sequence", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.sequence));
            param.Add(_baseRepository.PrepareCommand("@p_isenable", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isenable));
            var resultList = _resultListDI.InsertUpdateResult("masterms.fnvideogallerymasterrcrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteVideoGalleryMasterData(VideoGalleryMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnvideogallerymasterrcrud", param);
            return resultList;
        }
        #endregion

        #region Footer Master Data for FooterLocationandFollowOnMaster, ContactDetailsMaster
        public Result<string> FetchMediaLinkDetails(MediaLinkModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            if (obj.lang != null)
                param.Add(_baseRepository.PrepareCommand("@p_lang", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.lang));

            var resultList = _resultListDI.SelectResult("masterms.fnfooterlocationandfollowonmastercrud", param);
            return resultList;
        }
        public Result<DataTable> AddMediaLinkDetails(MediaLinkModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_locationname", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.LocationName));
            param.Add(_baseRepository.PrepareCommand("@p_locationnamelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.LocationNameLocal));
            param.Add(_baseRepository.PrepareCommand("@p_socialmedianame", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.SocialMediaName));
            param.Add(_baseRepository.PrepareCommand("@p_socialmedianamelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.SocialMediaNameLocal));
            param.Add(_baseRepository.PrepareCommand("@p_url", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.Url));
            param.Add(_baseRepository.PrepareCommand("@p_tooltipname", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.ToolTipName));
            param.Add(_baseRepository.PrepareCommand("@p_tooltipnamelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.ToolTipNameLocal));
            param.Add(_baseRepository.PrepareCommand("@p_isenable", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isEnable));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));
            var resultList = _resultListDI.InsertUpdateResult("masterms.fnfooterlocationandfollowonmastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateMediaLinkDetails(MediaLinkModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_locationname", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.LocationName));
            param.Add(_baseRepository.PrepareCommand("@p_locationnamelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.LocationNameLocal));
            param.Add(_baseRepository.PrepareCommand("@p_socialmedianame", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.SocialMediaName));
            param.Add(_baseRepository.PrepareCommand("@p_socialmedianamelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.SocialMediaNameLocal));
            param.Add(_baseRepository.PrepareCommand("@p_url", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.Url));
            param.Add(_baseRepository.PrepareCommand("@p_tooltipname", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.ToolTipName));
            param.Add(_baseRepository.PrepareCommand("@p_tooltipnamelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.ToolTipNameLocal));
            param.Add(_baseRepository.PrepareCommand("@p_isenable", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isEnable));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnfooterlocationandfollowonmastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteMediaLinkDetails(MediaLinkModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnfooterlocationandfollowonmastercrud", param);
            return resultList;
        }

        public Result<string> FatchContactDetails(ContactDetailsModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            if (obj.lang != null)
                param.Add(_baseRepository.PrepareCommand("@p_lang", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.lang));

            var resultList = _resultListDI.SelectResult("masterms.fncontactdetailsmastercrud", param);
            return resultList;
        }
        public Result<DataTable> AddContactDetails(ContactDetailsModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_icon", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.icon));
            param.Add(_baseRepository.PrepareCommand("@p_fieldname", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.fieldname));
            param.Add(_baseRepository.PrepareCommand("@p_fieldnamelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.fieldnamelocal));
            param.Add(_baseRepository.PrepareCommand("@p_fielddetails", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.fielddetails));
            param.Add(_baseRepository.PrepareCommand("@p_fielddetailslocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.fielddetailslocal));
            param.Add(_baseRepository.PrepareCommand("@p_isenable", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isenable));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));
            var resultList = _resultListDI.InsertUpdateResult("masterms.fncontactdetailsmastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateContactDetails(ContactDetailsModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_icon", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.icon));
            param.Add(_baseRepository.PrepareCommand("@p_fieldname", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.fieldname));
            param.Add(_baseRepository.PrepareCommand("@p_fieldnamelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.fieldnamelocal));
            param.Add(_baseRepository.PrepareCommand("@p_fielddetails", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.fielddetails));
            param.Add(_baseRepository.PrepareCommand("@p_fielddetailslocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.fielddetailslocal));
            param.Add(_baseRepository.PrepareCommand("@p_isenable", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isenable));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fncontactdetailsmastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteContactDetails(ContactDetailsModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fncontactdetailsmastercrud", param);
            return resultList;
        }
        #endregion

        #region Event Master Data
        public Result<string> FetchEventDetails(EventMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.pcheck));
            if (obj.lang != null)
                param.Add(_baseRepository.PrepareCommand("@p_lang", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.lang));

            var resultList = _resultListDI.SelectResult("masterms.fneventmastercrud", param);
            return resultList;
        }
        public Result<DataTable> AddEventDetails(EventMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));

            param.Add(_baseRepository.PrepareCommand("@p_startdatetimeeng", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.StartDateTimeEng)));
            param.Add(_baseRepository.PrepareCommand("@p_enddatetimeeng", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.EndDateTimeEng)));
            if (obj.StartDateTimeLocal != null)
                param.Add(_baseRepository.PrepareCommand("@p_startdatetimelocal", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.StartDateTimeLocal)));
            if (obj.EndDateTimeLocal != null)
                param.Add(_baseRepository.PrepareCommand("@p_enddatetimelocal", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.EndDateTimeLocal)));

            param.Add(_baseRepository.PrepareCommand("@p_title", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.TitleEng));
            param.Add(_baseRepository.PrepareCommand("@p_titlelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.TitleLocal));
            param.Add(_baseRepository.PrepareCommand("@p_description", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.DescriptionEng));
            param.Add(_baseRepository.PrepareCommand("@p_descriptionlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.DescriptionLocal));

            if (obj.ImageEng != null)
                param.Add(_baseRepository.PrepareCommand("@p_imageeng", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.ImageEng));
            if (obj.ImageLocal != null)
                param.Add(_baseRepository.PrepareCommand("@p_imagelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.ImageLocal));
            if (obj.DocumentEng != null)
                param.Add(_baseRepository.PrepareCommand("@p_documenteng", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.DocumentEng));
            if (obj.DocumentLocal != null)
                param.Add(_baseRepository.PrepareCommand("@p_documentlocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.DocumentLocal));

            param.Add(_baseRepository.PrepareCommand("@p_venue", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.VenueEng));
            param.Add(_baseRepository.PrepareCommand("@p_venuelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.VenueLocal));

            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fneventmastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateEventDetails(EventMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));

            param.Add(_baseRepository.PrepareCommand("@p_startdatetimeeng", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.StartDateTimeEng)));
            param.Add(_baseRepository.PrepareCommand("@p_enddatetimeeng", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.EndDateTimeEng)));
            if (obj.StartDateTimeLocal != null)
                param.Add(_baseRepository.PrepareCommand("@p_startdatetimelocal", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.StartDateTimeLocal)));
            if (obj.EndDateTimeLocal != null)
                param.Add(_baseRepository.PrepareCommand("@p_enddatetimelocal", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.EndDateTimeLocal)));

            param.Add(_baseRepository.PrepareCommand("@p_title", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.TitleEng));
            param.Add(_baseRepository.PrepareCommand("@p_titlelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.TitleLocal));
            param.Add(_baseRepository.PrepareCommand("@p_description", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.DescriptionEng));
            param.Add(_baseRepository.PrepareCommand("@p_descriptionlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.DescriptionLocal));

            if (obj.ImageEng != null)
                param.Add(_baseRepository.PrepareCommand("@p_imageeng", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.ImageEng));
            if (obj.ImageLocal != null)
                param.Add(_baseRepository.PrepareCommand("@p_imagelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.ImageLocal));
            if (obj.DocumentEng != null)
                param.Add(_baseRepository.PrepareCommand("@p_documenteng", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.DocumentEng));
            if (obj.DocumentLocal != null)
                param.Add(_baseRepository.PrepareCommand("@p_documentlocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.DocumentLocal));

            param.Add(_baseRepository.PrepareCommand("@p_venue", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.VenueEng));
            param.Add(_baseRepository.PrepareCommand("@p_venuelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.VenueLocal));

            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));
            param.Add(_baseRepository.PrepareCommand("@p_isenable", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isenable));


            var resultList = _resultListDI.InsertUpdateResult("masterms.fneventmastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteEventDetails(EventMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fneventmastercrud", param);
            return resultList;
        }
        #endregion

        #region Tender Master Data

        public Result<string> FatchTenderAgenciesMaster(TenderMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 5));
            if (obj.lang != null)
                param.Add(_baseRepository.PrepareCommand("@p_lang", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.lang));
            if (obj.tenderStatusId != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_tenderstatusid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tenderStatusId));
            }
            if (obj.tenderTypeId != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_tendertypeid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tenderTypeId));
            }
            if (obj.tenderCategoryId != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_tendercategoryid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tenderCategoryId));
            }
            if (obj.tenderFormOfContractId != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_tenderformofcontractid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tenderFormOfContractId));
            }
            if (obj.tenderagenciesid != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_tenderagenciesid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tenderagenciesid));
            }
            var resultList = _resultListDI.SelectResult("masterms.fntendermastercrud", param);
            return resultList;
        }
        public Result<string> FetchTenderCBODistrictMaster(TenderMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 8));
            if(!string.IsNullOrEmpty(obj.loginUserId))
                param.Add(_baseRepository.PrepareCommand("@p_loginuserid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.loginUserId));

            var resultList = _resultListDI.SelectResult("masterms.fntendermastercrud", param);
            return resultList;
        }
        public Result<string> FetchTenderImplementingUnitMaster()
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 9));

            var resultList = _resultListDI.SelectResult("masterms.fntendermastercrud", param);
            return resultList;
        }
        public Result<string> FetchTenderDetails(TenderMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            if (obj.lang != null)
                param.Add(_baseRepository.PrepareCommand("@p_lang", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.lang));
            if (obj.tenderStatusId != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_tenderstatusid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tenderStatusId));
            }
            if (obj.tenderTypeId != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_tendertypeid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tenderTypeId));
            }
            if (obj.tenderCategoryId != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_tendercategoryid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tenderCategoryId));
            }
            if (obj.tenderFormOfContractId != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_tenderformofcontractid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tenderFormOfContractId));
            }
            if (obj.tenderagenciesid != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_tenderagenciesid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tenderagenciesid));
            }
            if (!string.IsNullOrEmpty(obj.loginUserId))
            {
                param.Add(_baseRepository.PrepareCommand("@p_loginuserid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.loginUserId));
            }
            if (!string.IsNullOrEmpty(obj.loginUserRole))
            {
                param.Add(_baseRepository.PrepareCommand("@p_loginuserrole", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.loginUserRole));
            }
            if (obj.cbodistrict != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_cbodistrictid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.cbodistrict));
            }
            if (obj.implementingunit != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_implementingunit", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.implementingunit));
            }
            var resultList = _resultListDI.SelectResult("masterms.fntendermastercrud", param);
            return resultList;
        }

        public Result<DataTable> AddTenderDetails(TenderMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_datetime", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, obj.datetime));
            //if (obj.datetimelocal != null)
            //    param.Add(_baseRepository.PrepareCommand("@p_datetimelocal", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, obj.datetimelocal));
            param.Add(_baseRepository.PrepareCommand("@p_title", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.title));
            param.Add(_baseRepository.PrepareCommand("@p_titlelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.titleLocal));
            param.Add(_baseRepository.PrepareCommand("@p_description", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.tenderDesc));
            param.Add(_baseRepository.PrepareCommand("@p_descriptionlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.tenderDescLocal));
            param.Add(_baseRepository.PrepareCommand("@p_doc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.docupload));
            param.Add(_baseRepository.PrepareCommand("@p_doclocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.docuploadlocal));
            if(obj.estimatedCost != null)
                param.Add(_baseRepository.PrepareCommand("@p_estimatedcost", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.estimatedCost));
            if(obj.estimatedCostLocal != null)
                param.Add(_baseRepository.PrepareCommand("@p_estimatedcostlocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.estimatedCostLocal));
            param.Add(_baseRepository.PrepareCommand("@p_closedatetime", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, obj.closingDateTime));
            //if (obj.closingDateTimeLocal != null)
            //    param.Add(_baseRepository.PrepareCommand("@p_closedatetimelocal", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, obj.closingDateTimeLocal));
            if (obj.bidopeningdate != null)
                param.Add(_baseRepository.PrepareCommand("@p_bidopeningdate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, obj.bidopeningdate));
            //param.Add(_baseRepository.PrepareCommand("@p_linktext", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.linktext));
            //param.Add(_baseRepository.PrepareCommand("@p_linktextlocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.linktextlocal));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));

            if (obj.tenderStatusId != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_tenderstatusid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tenderStatusId));
            }
            if (obj.tenderTypeId != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_tendertypeid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tenderTypeId));
            }
            if (obj.tenderCategoryId != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_tendercategoryid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tenderCategoryId));
            }
            if (obj.tenderFormOfContractId != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_tenderformofcontractid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tenderFormOfContractId));
            }
            param.Add(_baseRepository.PrepareCommand("@p_tenderagenciesid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tenderagenciesid));
            if (obj.cbodistrict != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_cbodistrictid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.cbodistrict));
            }
            if (obj.implementingunit != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_implementingunit", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.implementingunit));
            }
            if (obj.cboproposalsaction != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_proposalsactioncboid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.cboproposalsaction));
            }
            if(obj.machine != null)
                param.Add(_baseRepository.PrepareCommand("@p_machine", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.machine));
            if(obj.othermachine != null)
                param.Add(_baseRepository.PrepareCommand("@p_othermachine", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.othermachine));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fntendermastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateTenderDetails(TenderMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_datetime", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.datetime)));
            if (obj.datetimelocal != null)
                param.Add(_baseRepository.PrepareCommand("@p_datetimelocal", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.datetimelocal)));
            param.Add(_baseRepository.PrepareCommand("@p_title", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.title));
            param.Add(_baseRepository.PrepareCommand("@p_titlelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.titleLocal));
            param.Add(_baseRepository.PrepareCommand("@p_description", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.tenderDesc));
            param.Add(_baseRepository.PrepareCommand("@p_descriptionlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.tenderDescLocal));
            if (obj.docupload != null)
                param.Add(_baseRepository.PrepareCommand("@p_doc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.docupload));
            if (obj.docuploadlocal != null)
                param.Add(_baseRepository.PrepareCommand("@p_doclocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.docuploadlocal));
            if(obj.estimatedCost != null)
                param.Add(_baseRepository.PrepareCommand("@p_estimatedcost", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.estimatedCost));
            if(obj.estimatedCostLocal != null)
                param.Add(_baseRepository.PrepareCommand("@p_estimatedcostlocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.estimatedCostLocal));
            param.Add(_baseRepository.PrepareCommand("@p_closedatetime", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.closingDateTime)));
            if (obj.closingDateTimeLocal != null)
                param.Add(_baseRepository.PrepareCommand("@p_closedatetimelocal", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.closingDateTimeLocal)));
            if (obj.bidopeningdate != null)
                param.Add(_baseRepository.PrepareCommand("@p_bidopeningdate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.bidopeningdate)));
            //param.Add(_baseRepository.PrepareCommand("@p_linktext", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.linktext));
            //param.Add(_baseRepository.PrepareCommand("@p_linktextlocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.linktextlocal));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));

            if (obj.tenderStatusId != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_tenderstatusid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tenderStatusId));
            }
            if (obj.tenderTypeId != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_tendertypeid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tenderTypeId));
            }
            if (obj.tenderCategoryId != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_tendercategoryid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tenderCategoryId));
            }
            if (obj.tenderFormOfContractId != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_tenderformofcontractid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tenderFormOfContractId));
            }
            param.Add(_baseRepository.PrepareCommand("@p_tenderagenciesid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tenderagenciesid));
            if (obj.cbodistrict != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_cbodistrictid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.cbodistrict));
            }
            if (obj.implementingunit != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_implementingunit", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.implementingunit));
            }
            if (obj.cboproposalsaction != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_proposalsactioncboid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.cboproposalsaction));
            }
            if(obj.machine != null)
                param.Add(_baseRepository.PrepareCommand("@p_machine", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.machine));
            if(obj.othermachine != null)
                param.Add(_baseRepository.PrepareCommand("@p_othermachine", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.othermachine));
            param.Add(_baseRepository.PrepareCommand("@p_isenable", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isenable));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fntendermastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteTenderDetails(TenderMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fntendermastercrud", param);
            return resultList;
        }
        public Result<DataTable> AddTenderDocumentValidateDetails(TenderDocumentValidateModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.tenderid));
            if (!string.IsNullOrEmpty(obj.fullname))
                param.Add(_baseRepository.PrepareCommand("@p_fullname", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.fullname));
            param.Add(_baseRepository.PrepareCommand("@p_email", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.email));
            if (!string.IsNullOrEmpty(obj.gender))
                param.Add(_baseRepository.PrepareCommand("@p_gender", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.gender));
            param.Add(_baseRepository.PrepareCommand("@p_mobileno", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.mobileno));
            if (!string.IsNullOrEmpty(obj.message))
                param.Add(_baseRepository.PrepareCommand("@p_message", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.message));
            param.Add(_baseRepository.PrepareCommand("@p_otpcode", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.otpcode));


            var resultList = _resultListDI.InsertUpdateResult("masterms.fntendermastercrud", param);

            // OTP send through SMS is stop due to requirement on 14th May 2025 now only save details and show document

            //if (obj.check == 6)
            //{
            //    string strMessage = "Dear Candidate, the one time password " + resultList.Data.Rows[0]["v_OTPCode"].ToString() + " to reset your password, This OTP will be expired in 5 minutes. SMART_AMNEX";
            //    // string strMessage = resultList.Data.Rows[0]["p_mobileno"].ToString() + " to complete your registration process. Please DO NOT Share this OTP with anyone. " + name;
            //    var d = Constant.smsSettings.SendSMS(strMessage, resultList.Data.Rows[0]["p_mobileno"].ToString());
            //    //var d = Constant.smsSettings.SendSMS(strMessage, resultList.Data.Rows[0]["p_mobileno"].ToString());
            //    //var isSent = SendEmailNotification(resultList.Data);
            //}
            return resultList;
        }
        #endregion
        #region News letter Master Data
        public Result<string> FetchNewsletterDetails(NewsletterMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            if (obj.lang != null)
                param.Add(_baseRepository.PrepareCommand("@p_lang", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.lang));
            if (obj.monthName != 0)
                param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(obj.monthName)));
            if (obj.yearName != null)
                param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, Convert.ToInt32(obj.yearName)));

            var resultList = _resultListDI.SelectResult("masterms.fnnewslettermastercrud", param);
            return resultList;
        }
        public Result<DataTable> AddNewsletterDetails(NewsletterMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_sectiontitle", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.sectiontitle));
            param.Add(_baseRepository.PrepareCommand("@p_sectiontitlelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.sectiontitlelocal));
            if (obj.img != null)
                param.Add(_baseRepository.PrepareCommand("@p_img", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.img));
            if (obj.imglocal != null)
                param.Add(_baseRepository.PrepareCommand("@p_imglocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.imglocal));
            param.Add(_baseRepository.PrepareCommand("@p_datetime", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.datetime)));
            if (obj.datetimelocal != null)
                param.Add(_baseRepository.PrepareCommand("@p_datetimelocal", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.datetimelocal)));
            param.Add(_baseRepository.PrepareCommand("@p_title", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.title));
            param.Add(_baseRepository.PrepareCommand("@p_titlelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.titlelocal));
            param.Add(_baseRepository.PrepareCommand("@p_description", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.description));
            param.Add(_baseRepository.PrepareCommand("@p_descriptionlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.descriptionlocal));
            if (obj.docupload != null)
                param.Add(_baseRepository.PrepareCommand("@p_docupload", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.docupload));
            if (obj.docuploadlocal != null)
                param.Add(_baseRepository.PrepareCommand("@p_docuploadlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.docuploadlocal));
            if (obj.linktext != null)
                param.Add(_baseRepository.PrepareCommand("@p_linktext", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.linktext));
            if (obj.linktextlocal != null)
                param.Add(_baseRepository.PrepareCommand("@p_linktextlocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.linktextlocal));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnnewslettermastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateNewsletterDetails(NewsletterMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_sectiontitle", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.sectiontitle));
            param.Add(_baseRepository.PrepareCommand("@p_sectiontitlelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.sectiontitlelocal));
            if (obj.img != null)
                param.Add(_baseRepository.PrepareCommand("@p_img", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.img));
            if (obj.imglocal != null)
                param.Add(_baseRepository.PrepareCommand("@p_imglocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.imglocal));
            param.Add(_baseRepository.PrepareCommand("@p_datetime", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.datetime)));
            if (obj.datetimelocal != null)
                param.Add(_baseRepository.PrepareCommand("@p_datetimelocal", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.datetimelocal)));
            param.Add(_baseRepository.PrepareCommand("@p_title", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.title));
            param.Add(_baseRepository.PrepareCommand("@p_titlelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.titlelocal));
            param.Add(_baseRepository.PrepareCommand("@p_description", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.description));
            param.Add(_baseRepository.PrepareCommand("@p_descriptionlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.descriptionlocal));
            if (obj.docupload != null)
                param.Add(_baseRepository.PrepareCommand("@p_docupload", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.docupload));
            if (obj.docuploadlocal != null)
                param.Add(_baseRepository.PrepareCommand("@p_docuploadlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.docuploadlocal));
            if (obj.linktext != null)
                param.Add(_baseRepository.PrepareCommand("@p_linktext", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.linktext));
            if (obj.linktextlocal != null)
                param.Add(_baseRepository.PrepareCommand("@p_linktextlocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.linktextlocal));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));
            param.Add(_baseRepository.PrepareCommand("@p_isenable", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isenable));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnnewslettermastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteNewsletterDetails(NewsletterMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnnewslettermastercrud", param);
            return resultList;
        }
        #endregion

        #region Menu Master
        public Result<string> FetchMenuMasterData(MenuMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            if (obj.lang != null)
                param.Add(_baseRepository.PrepareCommand("@p_lang", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.lang));

            var resultList = _resultListDI.SelectResult("masterms.fnlandingpagemenumastercrud", param);
            return resultList;
        }
        public Result<string> FetchSiteMapMasterData(MenuMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            if (obj.lang != null)
                param.Add(_baseRepository.PrepareCommand("@p_lang", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.lang));
            param.Add(_baseRepository.PrepareCommand("@p_issitemap", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, true));

            var resultList = _resultListDI.SelectResult("masterms.fnlandingpagemenumastercrud", param);
            return resultList;
        }
        public Result<DataTable> AddMenuMasterData(MenuMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_name", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.menuname));
            param.Add(_baseRepository.PrepareCommand("@p_namelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.menunameLocal));
            param.Add(_baseRepository.PrepareCommand("@p_url", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.menuUrl));
            param.Add(_baseRepository.PrepareCommand("@p_urllocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.menuUrllocal));
            param.Add(_baseRepository.PrepareCommand("@p_tooltipname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.tooltipName));
            param.Add(_baseRepository.PrepareCommand("@p_localtooltipname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.tooltipNameLocal));
            param.Add(_baseRepository.PrepareCommand("@p_isparent", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isParent));
            param.Add(_baseRepository.PrepareCommand("@p_isenable", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isEnable));
            if (obj.parentMenuId != null)
                param.Add(_baseRepository.PrepareCommand("@p_parentid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.parentMenuId));

            if (!string.IsNullOrEmpty(obj.description))
                param.Add(_baseRepository.PrepareCommand("@p_description", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.description));

            if (!string.IsNullOrEmpty(obj.descriptionlocal))
                param.Add(_baseRepository.PrepareCommand("@p_descriptionlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.descriptionlocal));

            param.Add(_baseRepository.PrepareCommand("@p_sequencenumber", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.sequenceNumber));
            param.Add(_baseRepository.PrepareCommand("@p_parentsequencenumber", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.parentSequenceNumber));
            param.Add(_baseRepository.PrepareCommand("@p_issitemap", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.issitemapmenu));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnlandingpagemenumastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateMenuMasterData(MenuMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_menuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.menuId));
            param.Add(_baseRepository.PrepareCommand("@p_name", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.menuname));
            param.Add(_baseRepository.PrepareCommand("@p_namelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.menunameLocal));
            param.Add(_baseRepository.PrepareCommand("@p_url", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.menuUrl));
            param.Add(_baseRepository.PrepareCommand("@p_urllocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.menuUrllocal));
            param.Add(_baseRepository.PrepareCommand("@p_tooltipname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.tooltipName));
            param.Add(_baseRepository.PrepareCommand("@p_localtooltipname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.tooltipNameLocal));
            param.Add(_baseRepository.PrepareCommand("@p_isparent", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isParent));
            param.Add(_baseRepository.PrepareCommand("@p_isenable", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isEnable));
            if (obj.parentMenuId != null)
                param.Add(_baseRepository.PrepareCommand("@p_parentid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.parentMenuId));

            if (!string.IsNullOrEmpty(obj.description))
                param.Add(_baseRepository.PrepareCommand("@p_description", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.description));

            if (!string.IsNullOrEmpty(obj.descriptionlocal))
                param.Add(_baseRepository.PrepareCommand("@p_descriptionlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.descriptionlocal));

            param.Add(_baseRepository.PrepareCommand("@p_sequencenumber", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.sequenceNumber));
            param.Add(_baseRepository.PrepareCommand("@p_parentsequencenumber", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.parentSequenceNumber));
            param.Add(_baseRepository.PrepareCommand("@p_issitemap", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.issitemapmenu));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnlandingpagemenumastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteMenuMasterData(MenuMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_menuid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.menuId));
            param.Add(_baseRepository.PrepareCommand("@p_isparent", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isParent));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnlandingpagemenumastercrud", param);
            return resultList;
        }
        public Result<string> GetMenuMasterData(MenuMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 5));
            if (obj.lang != null)
                param.Add(_baseRepository.PrepareCommand("@p_lang", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.lang));
            var resultList = _resultListDI.SelectResult("masterms.fnlandingpagemenumastercrud", param);
            return resultList;
        }
        #endregion

        #region Follow On Master
        public Result<string> FetchFollowOnMasterData(FollowOnMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            if (obj.lang != null)
                param.Add(_baseRepository.PrepareCommand("@p_lang", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.lang));

            var resultList = _resultListDI.SelectResult("masterms.fnfollowonmastercrud", param);
            return resultList;
        }
        public Result<DataTable> AddFollowOnMasterData(FollowOnMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_socialmedianame", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.socialmedianame));
            param.Add(_baseRepository.PrepareCommand("@p_socialmedianamelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.socialmedianamelocal));
            param.Add(_baseRepository.PrepareCommand("@p_icon", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.icon));
            param.Add(_baseRepository.PrepareCommand("@p_url", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.url));
            param.Add(_baseRepository.PrepareCommand("@p_tooltipname", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.tooltipname));
            param.Add(_baseRepository.PrepareCommand("@p_tooltipnamelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.tooltipnamelocal));
            param.Add(_baseRepository.PrepareCommand("@p_isenable", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isenable));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnfollowonmastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateFollowOnMasterData(FollowOnMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_socialmedianame", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.socialmedianame));
            param.Add(_baseRepository.PrepareCommand("@p_socialmedianamelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.socialmedianamelocal));
            param.Add(_baseRepository.PrepareCommand("@p_icon", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.icon));
            param.Add(_baseRepository.PrepareCommand("@p_url", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.url));
            param.Add(_baseRepository.PrepareCommand("@p_tooltipname", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.tooltipname));
            param.Add(_baseRepository.PrepareCommand("@p_tooltipnamelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.tooltipnamelocal));
            param.Add(_baseRepository.PrepareCommand("@p_isenable", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isenable));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));


            var resultList = _resultListDI.InsertUpdateResult("masterms.fnfollowonmastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteFollowOnMasterData(FollowOnMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnfollowonmastercrud", param);
            return resultList;
        }
        #endregion

        #region Location Master
        public Result<string> FetchLocationMasterData(LocationMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            if (obj.lang != null)
                param.Add(_baseRepository.PrepareCommand("@p_lang", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.lang));

            var resultList = _resultListDI.SelectResult("masterms.fnlocationmastercrud", param);
            return resultList;
        }
        public Result<DataTable> AddLocationMasterData(LocationMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_locationame", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.locationame));
            param.Add(_baseRepository.PrepareCommand("@p_locationnamelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.locationnamelocal));
            param.Add(_baseRepository.PrepareCommand("@p_latitude", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.latitude));
            param.Add(_baseRepository.PrepareCommand("@p_longitude", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.longitude));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnlocationmastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateLocationMasterData(LocationMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_locationame", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.locationame));
            param.Add(_baseRepository.PrepareCommand("@p_locationnamelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.locationnamelocal));
            param.Add(_baseRepository.PrepareCommand("@p_latitude", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.latitude));
            param.Add(_baseRepository.PrepareCommand("@p_longitude", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.longitude));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));


            var resultList = _resultListDI.InsertUpdateResult("masterms.fnlocationmastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteLocationMasterData(LocationMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnlocationmastercrud", param);
            return resultList;
        }
        #endregion

        #region Section Data
        public Result<string> FetchSectionMasterData(SectionDataModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            if (obj.lang != null)
                param.Add(_baseRepository.PrepareCommand("@p_lang", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.lang));

            var resultList = _resultListDI.SelectResult("masterms.fnsectionmastercrud", param);
            return resultList;
        }
        public Result<DataTable> AddSectionMasterData(SectionDataModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_name", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.name));
            param.Add(_baseRepository.PrepareCommand("@p_namelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.namelocal));
            param.Add(_baseRepository.PrepareCommand("@p_isenable", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isenable));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnsectionmastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateSectionMasterData(SectionDataModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_name", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.name));
            param.Add(_baseRepository.PrepareCommand("@p_namelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.namelocal));
            param.Add(_baseRepository.PrepareCommand("@p_isenable", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isenable));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnsectionmastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteSectionMasterData(SectionDataModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnsectionmastercrud", param);
            return resultList;
        }

        #endregion


        #region About Smart Master
        public Result<string> FetchAboutSmartMaster(AboutSmartModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            if (obj.lang != null)
                param.Add(_baseRepository.PrepareCommand("@p_lang", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.lang));

            var resultList = _resultListDI.SelectResult("masterms.fnaboutsmartmastercrud", param);
            return resultList;
        }
        public Result<DataTable> AddAboutSmartMaster(AboutSmartModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_category", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.category));
            param.Add(_baseRepository.PrepareCommand("@p_categorylocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.categorylocal));
            param.Add(_baseRepository.PrepareCommand("@p_description", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.description));
            param.Add(_baseRepository.PrepareCommand("@p_descriptionlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.descriptionlocal));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnaboutsmartmastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateAboutSmartMaster(AboutSmartModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_category", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.category));
            param.Add(_baseRepository.PrepareCommand("@p_categorylocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.categorylocal));
            param.Add(_baseRepository.PrepareCommand("@p_description", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.description));
            param.Add(_baseRepository.PrepareCommand("@p_descriptionlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.descriptionlocal));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));
            param.Add(_baseRepository.PrepareCommand("@p_isenable", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isenable));


            var resultList = _resultListDI.InsertUpdateResult("masterms.fnaboutsmartmastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteAboutSmartMaster(AboutSmartModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnaboutsmartmastercrud", param);
            return resultList;
        }
        #endregion

        #region Project Structure Master
        public Result<string> FetchProjectStructureMaster(ProjectStructureModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            if (obj.lang != null)
                param.Add(_baseRepository.PrepareCommand("@p_lang", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.lang));

            var resultList = _resultListDI.SelectResult("masterms.fnprojectstructuremastercrud", param);
            return resultList;
        }
        public Result<DataTable> AddProjectStructureMaster(ProjectStructureModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_category", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.category));
            param.Add(_baseRepository.PrepareCommand("@p_categorylocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.categorylocal));
            param.Add(_baseRepository.PrepareCommand("@p_description", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.description));
            param.Add(_baseRepository.PrepareCommand("@p_descriptionlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.descriptionlocal));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnprojectstructuremastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateProjectStructureMaster(ProjectStructureModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_category", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.category));
            param.Add(_baseRepository.PrepareCommand("@p_categorylocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.categorylocal));
            param.Add(_baseRepository.PrepareCommand("@p_description", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.description));
            param.Add(_baseRepository.PrepareCommand("@p_descriptionlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.descriptionlocal));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));
            param.Add(_baseRepository.PrepareCommand("@p_isenable", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isenable));


            var resultList = _resultListDI.InsertUpdateResult("masterms.fnprojectstructuremastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteProjectStructureMaster(ProjectStructureModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnprojectstructuremastercrud", param);
            return resultList;
        }
        #endregion

        #region Project Steering Committee Master
        public Result<string> FetchProjectSteeringCommitteeMaster(ProjectSteeringCommitteeMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            if (obj.lang != null)
                param.Add(_baseRepository.PrepareCommand("@p_lang", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.lang));

            var resultList = _resultListDI.SelectResult("masterms.fnprojectsteeringcommitteemastercrud", param);
            return resultList;
        }
        public Result<DataTable> AddProjectSteeringCommitteeMaster(ProjectSteeringCommitteeMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_name", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.name));
            param.Add(_baseRepository.PrepareCommand("@p_namelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.namelocal));
            param.Add(_baseRepository.PrepareCommand("@p_designation", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.designation));
            param.Add(_baseRepository.PrepareCommand("@p_designationlocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.designationlocal));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnprojectsteeringcommitteemastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateProjectSteeringCommitteeMaster(ProjectSteeringCommitteeMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_name", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.name));
            param.Add(_baseRepository.PrepareCommand("@p_namelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.namelocal));
            param.Add(_baseRepository.PrepareCommand("@p_designation", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.designation));
            param.Add(_baseRepository.PrepareCommand("@p_designationlocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.designationlocal));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));


            var resultList = _resultListDI.InsertUpdateResult("masterms.fnprojectsteeringcommitteemastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteProjectSteeringCommitteeMaster(ProjectSteeringCommitteeMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnprojectsteeringcommitteemastercrud", param);
            return resultList;
        }
        #endregion

        #region PCMU Team Master

        public Result<string> FetchWhosWhoPagelist(PCMUTeamMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 5));

            var resultList = _resultListDI.SelectResult("masterms.fnpcmuteammastercrud", param);
            return resultList;
        }
        public Result<string> FetchPCMUTeamMaster(PCMUTeamMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            if (obj.whoswhopageid != null)
                param.Add(_baseRepository.PrepareCommand("@p_whoswhopageid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.whoswhopageid));

            if (obj.ispcmuteam != null)
                param.Add(_baseRepository.PrepareCommand("@p_ispcmuteam", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.ispcmuteam));
            if (obj.lang != null)
                param.Add(_baseRepository.PrepareCommand("@p_lang", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.lang));

            var resultList = _resultListDI.SelectResult("masterms.fnpcmuteammastercrud", param);
            return resultList;
        }
        public Result<DataTable> AddPCMUTeamMaster(PCMUTeamMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            if (obj.whoswhopageid != null)
                param.Add(_baseRepository.PrepareCommand("@p_whoswhopageid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.whoswhopageid));
            param.Add(_baseRepository.PrepareCommand("@p_name", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.name));
            param.Add(_baseRepository.PrepareCommand("@p_namelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.namelocal));
            param.Add(_baseRepository.PrepareCommand("@p_designation", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.designation));
            param.Add(_baseRepository.PrepareCommand("@p_designationlocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.designationlocal));
            param.Add(_baseRepository.PrepareCommand("@p_ispcmuteam", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.ispcmuteam));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));
            if (obj.sequence != null)
                param.Add(_baseRepository.PrepareCommand("@p_sequence", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.sequence));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnpcmuteammastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdatePCMUTeamMaster(PCMUTeamMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            if (obj.whoswhopageid != null)
                param.Add(_baseRepository.PrepareCommand("@p_whoswhopageid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.whoswhopageid));
            param.Add(_baseRepository.PrepareCommand("@p_name", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.name));
            param.Add(_baseRepository.PrepareCommand("@p_namelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.namelocal));
            param.Add(_baseRepository.PrepareCommand("@p_designation", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.designation));
            param.Add(_baseRepository.PrepareCommand("@p_designationlocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.designationlocal));
            param.Add(_baseRepository.PrepareCommand("@p_ispcmuteam", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.ispcmuteam));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));
            param.Add(_baseRepository.PrepareCommand("@p_isenable", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isenable));
            if (obj.sequence != null)
                param.Add(_baseRepository.PrepareCommand("@p_sequence", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.sequence));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnpcmuteammastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeletePCMUTeamMaster(PCMUTeamMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            if (obj.whoswhopageid != null)
                param.Add(_baseRepository.PrepareCommand("@p_whoswhopageid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.whoswhopageid));
            param.Add(_baseRepository.PrepareCommand("@p_ispcmuteam", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.ispcmuteam));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnpcmuteammastercrud", param);
            return resultList;
        }
        #endregion

        #region Press Release Master
        public Result<string> FetchPressReleaseMaster(PressReleaseMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            if (obj.lang != null)
                param.Add(_baseRepository.PrepareCommand("@p_lang", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.lang));
            if (obj.userId != null)
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));
            var resultList = _resultListDI.SelectResult("masterms.fnpressreleasemastercrud", param);
            return resultList;
        }
        public Result<DataTable> AddPressReleaseMaster(PressReleaseMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_headlineofthenews", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.headlineofthenews));
            param.Add(_baseRepository.PrepareCommand("@p_headlineofthenewslocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.headlineofthenewslocal));
            param.Add(_baseRepository.PrepareCommand("@p_date", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.date)));
            if (obj.datelocal != null)
                param.Add(_baseRepository.PrepareCommand("@p_datelocal", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.datelocal)));
            param.Add(_baseRepository.PrepareCommand("@p_keyword", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.keyword));
            param.Add(_baseRepository.PrepareCommand("@p_keywordlocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.keywordlocal));
            param.Add(_baseRepository.PrepareCommand("@p_content", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.content));
            param.Add(_baseRepository.PrepareCommand("@p_contentlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.contentlocal));
            param.Add(_baseRepository.PrepareCommand("@p_biddoc", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.biddoc));
            param.Add(_baseRepository.PrepareCommand("@p_biddoclocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.biddoclocal));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnpressreleasemastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdatePressReleaseMaster(PressReleaseMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_headlineofthenews", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.headlineofthenews));
            param.Add(_baseRepository.PrepareCommand("@p_headlineofthenewslocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.headlineofthenewslocal));
            param.Add(_baseRepository.PrepareCommand("@p_date", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.date)));
            if (obj.datelocal != null)
                param.Add(_baseRepository.PrepareCommand("@p_datelocal", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.datelocal)));
            param.Add(_baseRepository.PrepareCommand("@p_keyword", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.keyword));
            param.Add(_baseRepository.PrepareCommand("@p_keywordlocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.keywordlocal));
            param.Add(_baseRepository.PrepareCommand("@p_content", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.content));
            param.Add(_baseRepository.PrepareCommand("@p_contentlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.contentlocal));
            param.Add(_baseRepository.PrepareCommand("@p_biddoc", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.biddoc));
            param.Add(_baseRepository.PrepareCommand("@p_biddoclocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.biddoclocal));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));
            param.Add(_baseRepository.PrepareCommand("@p_isenable", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isenable));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnpressreleasemastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeletePressReleaseMaster(PressReleaseMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnpressreleasemastercrud", param);
            return resultList;
        }
        #endregion

        #region Tender Masters         
        public Result<string> GetTenderStatusMaster()
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));

            var resultList = _resultListDI.SelectResult("masterms.fngettenderstatusmaster", param);
            return resultList;
        }

        public Result<string> GetTenderFormOfContractMaster()
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));

            var resultList = _resultListDI.SelectResult("masterms.fngettenderformofcontractmaster", param);
            return resultList;
        }


        public Result<string> GetTenderCategoryMaster()
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));

            var resultList = _resultListDI.SelectResult("masterms.fngettendercategorymaster", param);
            return resultList;
        }

        public Result<string> GetTenderTypeMaster()
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));

            var resultList = _resultListDI.SelectResult("masterms.fngettendertypemaster", param);
            return resultList;
        }

        #endregion 

        #region News Article Master
        public Result<string> FetchNewsArticleMaster(NewsArticleModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            if (obj.lang != null)
                param.Add(_baseRepository.PrepareCommand("@p_lang", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.lang));
            if(!string.IsNullOrEmpty(obj.userId))
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));

            var resultList = _resultListDI.SelectResult("masterms.fnnewsarticlemastercrud", param);
            return resultList;
        }
        public Result<DataTable> AddNewsArticleMaster(NewsArticleModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_headlineofthenews", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.headlineofthenews));
            param.Add(_baseRepository.PrepareCommand("@p_headlineofthenewslocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.headlineofthenewslocal));
            param.Add(_baseRepository.PrepareCommand("@p_date", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.date)));
            if (obj.datelocal != null)
                param.Add(_baseRepository.PrepareCommand("@p_datelocal", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.datelocal)));
            param.Add(_baseRepository.PrepareCommand("@p_keyword", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.keyword));
            param.Add(_baseRepository.PrepareCommand("@p_keywordlocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.keywordlocal));
            param.Add(_baseRepository.PrepareCommand("@p_biddoc", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.biddoc));
            param.Add(_baseRepository.PrepareCommand("@p_biddoclocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.biddoclocal));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnnewsarticlemastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateNewsArticleMaster(NewsArticleModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_headlineofthenews", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.headlineofthenews));
            param.Add(_baseRepository.PrepareCommand("@p_headlineofthenewslocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.headlineofthenewslocal));
            param.Add(_baseRepository.PrepareCommand("@p_date", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.date)));
            param.Add(_baseRepository.PrepareCommand("@p_datelocal", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.datelocal)));
            param.Add(_baseRepository.PrepareCommand("@p_keyword", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.keyword));
            param.Add(_baseRepository.PrepareCommand("@p_keywordlocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.keywordlocal));
            param.Add(_baseRepository.PrepareCommand("@p_biddoc", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.biddoc));
            param.Add(_baseRepository.PrepareCommand("@p_biddoclocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.biddoclocal));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));
            param.Add(_baseRepository.PrepareCommand("@p_isenable", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isenable));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnnewsarticlemastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteNewsArticleMaster(NewsArticleModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnnewsarticlemastercrud", param);
            return resultList;
        }
        #endregion


        #region Guide Line Master
        public Result<string> FetchGuideLineMaster(GuideLineModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            if (obj.lang != null)
                param.Add(_baseRepository.PrepareCommand("@p_lang", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.lang));
            if (obj.userId != null)
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));
            var resultList = _resultListDI.SelectResult("masterms.fnguidelinemastercrud", param);
            return resultList;
        }

        public Result<DataTable> AddGuideLineMaster(GuideLineModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_coverphoto", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.coverphoto));
            param.Add(_baseRepository.PrepareCommand("@p_coverphotolocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.coverphotolocal));
            param.Add(_baseRepository.PrepareCommand("@p_title", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.title));
            param.Add(_baseRepository.PrepareCommand("@p_titlelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.titlelocal));
            param.Add(_baseRepository.PrepareCommand("@p_publicationcode", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.publicationcode));
            param.Add(_baseRepository.PrepareCommand("@p_publicationcodelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.publicationcodelocal));
            param.Add(_baseRepository.PrepareCommand("@p_publicationdate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(Convert.ToDateTime(obj.publicationdate))));
            if (obj.publicationdatelocal != null)
                param.Add(_baseRepository.PrepareCommand("@p_publicationdatelocal", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(Convert.ToDateTime(obj.publicationdatelocal))));
            param.Add(_baseRepository.PrepareCommand("@p_biddoc", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.biddoc));
            param.Add(_baseRepository.PrepareCommand("@p_biddoclocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.biddoclocal));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));
            if (obj.sequence != null)
                param.Add(_baseRepository.PrepareCommand("@p_sequence", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.sequence));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnguidelinemastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateGuideLineMaster(GuideLineModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_coverphoto", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.coverphoto));
            param.Add(_baseRepository.PrepareCommand("@p_coverphotolocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.coverphotolocal));
            param.Add(_baseRepository.PrepareCommand("@p_title", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.title));
            param.Add(_baseRepository.PrepareCommand("@p_titlelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.titlelocal));
            param.Add(_baseRepository.PrepareCommand("@p_publicationcode", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.publicationcode));
            param.Add(_baseRepository.PrepareCommand("@p_publicationcodelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.publicationcodelocal));
            param.Add(_baseRepository.PrepareCommand("@p_publicationdate", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.publicationdate)));
            if (obj.publicationdatelocal != null)
                param.Add(_baseRepository.PrepareCommand("@p_publicationdatelocal", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.publicationdatelocal)));
            param.Add(_baseRepository.PrepareCommand("@p_biddoc", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.biddoc));
            param.Add(_baseRepository.PrepareCommand("@p_biddoclocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.biddoclocal));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));
            if (obj.sequence != null)
                param.Add(_baseRepository.PrepareCommand("@p_sequence", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.sequence));
            param.Add(_baseRepository.PrepareCommand("@p_isenable", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isenable));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnguidelinemastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteGuideLineMaster(GuideLineModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnguidelinemastercrud", param);
            return resultList;
        }
        #endregion

        #region Feedback Form Data
        public Result<DataTable> AddFeedbackFormData(FeedbackModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
            if (!string.IsNullOrEmpty(obj.fullName))
                param.Add(_baseRepository.PrepareCommand("@p_fullname", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.fullName));
            param.Add(_baseRepository.PrepareCommand("@p_emailaddress", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.emailAddress));
            param.Add(_baseRepository.PrepareCommand("@p_mobileno", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.mobileNo));
            if (!string.IsNullOrEmpty(obj.gender))
                param.Add(_baseRepository.PrepareCommand("@p_gender", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.gender));
            if (!string.IsNullOrEmpty(obj.message))
                param.Add(_baseRepository.PrepareCommand("@p_message", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.message));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));
            param.Add(_baseRepository.PrepareCommand("@p_smssent", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, true));
            param.Add(_baseRepository.PrepareCommand("@p_otpcode", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.otpcode));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnfeedbackformdata", param);
            if (obj.check == 3)
            {
                string strMessage = "Dear Candidate, the one time password " + resultList.Data.Rows[0]["v_otpcode"].ToString() + " to reset your password, This OTP will be expired in 5 minutes. SMART_AMNEX";
                // string strMessage = resultList.Data.Rows[0]["p_mobileno"].ToString() + " to complete your registration process. Please DO NOT Share this OTP with anyone. " + name;
                var d = Constant.smsSettings.SendSMS(strMessage, resultList.Data.Rows[0]["p_mobileno"].ToString());
                //var d = Constant.smsSettings.SendSMS(strMessage, resultList.Data.Rows[0]["p_mobileno"].ToString());
                //var isSent = SendEmailNotification(resultList.Data);
            }
            return resultList;
        }

        public Result<string> FetchFeedbackDetails(FeedbackModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            //if (obj.lang != null)
            //    param.Add(_baseRepository.PrepareCommand("@p_lang", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.lang));

            var resultList = _resultListDI.SelectResult("masterms.fnfeedbackformdata", param);
            return resultList;
        }
        #endregion

        #region Common Document Master
        public Result<string> FetchMenuDetailsPageList(CommonDocumentModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 5));
            param.Add(_baseRepository.PrepareCommand("@p_isallowedmultipalattachment", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isallowedmultipalattachment));

            var resultList = _resultListDI.SelectResult("masterms.fncommondocumentmastercrud", param);
            return resultList;
        }
        public Result<string> FetchCommonDocumentMaster(CommonDocumentModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_menudetailspageid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.menudetailspageid));
            param.Add(_baseRepository.PrepareCommand("@p_isallowedmultipalattachment", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isallowedmultipalattachment));
            if (obj.lang != null)
                param.Add(_baseRepository.PrepareCommand("@p_lang", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.lang));
            if (!string.IsNullOrEmpty(obj.userId))
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));
            var resultList = _resultListDI.SelectResult("masterms.fncommondocumentmastercrud", param);
            return resultList;
        }
        public Result<DataTable> AddCommonDocumentMaster(CommonDocumentModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_menudetailspageid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.menudetailspageid));
            param.Add(_baseRepository.PrepareCommand("@p_documentname", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.documentname));
            param.Add(_baseRepository.PrepareCommand("@p_documentnamelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.documentnamelocal));
            param.Add(_baseRepository.PrepareCommand("@p_filename", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.filename));
            param.Add(_baseRepository.PrepareCommand("@p_filenamelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.filenamelocal));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));
            if (obj.sequence != null)
                param.Add(_baseRepository.PrepareCommand("@p_sequence", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.sequence));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fncommondocumentmastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateCommonDocumentMaster(CommonDocumentModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_menudetailspageid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.menudetailspageid));
            param.Add(_baseRepository.PrepareCommand("@p_documentname", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.documentname));
            param.Add(_baseRepository.PrepareCommand("@p_documentnamelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.documentnamelocal));
            param.Add(_baseRepository.PrepareCommand("@p_filename", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.filename));
            param.Add(_baseRepository.PrepareCommand("@p_filenamelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.filenamelocal));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));
            if (obj.sequence != null)
                param.Add(_baseRepository.PrepareCommand("@p_sequence", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.sequence));
            param.Add(_baseRepository.PrepareCommand("@p_isenable", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isenable));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fncommondocumentmastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteCommonDocumentMaster(CommonDocumentModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_menudetailspageid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.menudetailspageid));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fncommondocumentmastercrud", param);
            return resultList;
        }
        #endregion

        #region Common Project Component Master
        public Result<string> FetchProjectComponentPageList(CommonProjectComponentModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 5));

            var resultList = _resultListDI.SelectResult("masterms.fncommonprojectcomponentmastercrud", param);
            return resultList;
        }
        public Result<string> FetchCommonProjectComponentMaster(CommonProjectComponentModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_projectcomponentpageid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.projectcomponentpageid));
            if (obj.lang != null)
                param.Add(_baseRepository.PrepareCommand("@p_lang", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.lang));

            var resultList = _resultListDI.SelectResult("masterms.fncommonprojectcomponentmastercrud", param);
            return resultList;
        }
        public Result<DataTable> AddCommonProjectComponentMaster(CommonProjectComponentModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_projectcomponentpageid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.projectcomponentpageid));
            param.Add(_baseRepository.PrepareCommand("@p_documentcontent", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.documentcontent));
            param.Add(_baseRepository.PrepareCommand("@p_documentcontentlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.documentcontentlocal));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fncommonprojectcomponentmastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateCommonProjectComponentMaster(CommonProjectComponentModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_projectcomponentpageid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.projectcomponentpageid));
            param.Add(_baseRepository.PrepareCommand("@p_documentcontent", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.documentcontent));
            param.Add(_baseRepository.PrepareCommand("@p_documentcontentlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.documentcontentlocal));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));
            param.Add(_baseRepository.PrepareCommand("@p_isenable", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isenable));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fncommonprojectcomponentmastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteCommonProjectComponentMaster(CommonProjectComponentModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_projectcomponentpageid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.projectcomponentpageid));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fncommonprojectcomponentmastercrud", param);
            return resultList;
        }
        #endregion

        public Result<string> FetchSiteVisitCountData(SiteVisitModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));

            var resultList = _resultListDI.SelectResult("masterms.fnsitevisitcount", param);
            return resultList;
        }

        public Result<DataTable> AddSiteVisitCountData(SiteVisitModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_sitecount", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.visitorCount));
            //param.Add(_baseRepository.PrepareCommand("@p_loggedinusercount", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.loggedInUserCount));
            //param.Add(_baseRepository.PrepareCommand("@p_activeusercount", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.activeUserCount));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnsitevisitcount", param);
            return resultList;
        }

        public Result<DataTable> AddLoggedInUserCountData(SiteVisitModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_loggedinusercount", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.loggedInUserCount));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnsitevisitcount", param);
            return resultList;
        }

        #region Infomative Master Data
        public Result<string> FetchInfomativeMasterData(InfomativeMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            if (obj.lang != null)
                param.Add(_baseRepository.PrepareCommand("@p_lang", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.lang));

            var resultList = _resultListDI.SelectResult("masterms.fninfomativemastercrud", param);
            return resultList;
        }
        public Result<DataTable> AddInfomativeMasterData(InfomativeMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_infotitle", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.infotitle));
            param.Add(_baseRepository.PrepareCommand("@p_infotitlelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.infotitlelocal));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fninfomativemastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateInfomativeMasterData(InfomativeMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.infoId));
            param.Add(_baseRepository.PrepareCommand("@p_infotitle", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.infotitle));
            param.Add(_baseRepository.PrepareCommand("@p_infotitlelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.infotitlelocal));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_isenable", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isenable));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fninfomativemastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteInfomativeMasterData(InfomativeMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.infoId));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fninfomativemastercrud", param);
            return resultList;
        }
        #endregion

        #region Tender Master CBO Proposal Saction CBO Name Data
        public Result<string> FetchTenderCBOProposalSaction(TenderMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 10));
            if (obj.cbodistrict != null)
                param.Add(_baseRepository.PrepareCommand("@p_cbodistrictid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.cbodistrict));

            var resultList = _resultListDI.SelectResult("masterms.fntendermastercrud", param);
            return resultList;
        }
        #endregion

        #region Market Reports Master
        public Result<string> GetMarketReportsDetails(MarketReportModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));

            var resultList = _resultListDI.SelectResult("masterms.fnmarketreportsmastercrud", param);

            if (resultList.RowCount > 0)
            {
                resultList.Message = "Success";
                resultList.ResponseCode = 200;
                resultList.ResponseCode = 200;
               
            }
            return resultList;
        }
        public Result<DataTable> AddMarketReportsMaster(MarketReportModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_reportname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.reportname));
            param.Add(_baseRepository.PrepareCommand("@p_reportnamelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.reportnamelocal));
            param.Add(_baseRepository.PrepareCommand("@p_reporttype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.reporttype));
            param.Add(_baseRepository.PrepareCommand("@p_reportdoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.reportdocument));
            param.Add(_baseRepository.PrepareCommand("@p_reportdoclocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.reportdocumentlocal));
            param.Add(_baseRepository.PrepareCommand("@p_reportdatetime", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(Convert.ToDateTime(obj.datetime))));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnmarketreportsmastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateMarketReportsMaster(MarketReportModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
            param.Add(_baseRepository.PrepareCommand("@p_reportname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.reportname));
            param.Add(_baseRepository.PrepareCommand("@p_reportnamelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.reportnamelocal));
            param.Add(_baseRepository.PrepareCommand("@p_reporttype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.reporttype));
            param.Add(_baseRepository.PrepareCommand("@p_reportdoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.reportdocument));
            param.Add(_baseRepository.PrepareCommand("@p_reportdoclocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.reportdocumentlocal));
            param.Add(_baseRepository.PrepareCommand("@p_reportdatetime", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(Convert.ToDateTime(obj.datetime))));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));
            param.Add(_baseRepository.PrepareCommand("@p_isenable", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isenable));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnmarketreportsmastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteMarketReportsMaster(MarketReportModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnmarketreportsmastercrud", param);
            return resultList;
        }
        #endregion

        #region Commodity Market
        public Result<string> FetchcommoditymarketMaster(CommodityMarketModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));

            var resultList = _resultListDI.SelectResult("masterms.fncommoditymarketmastercrud", param);
            return resultList;
        }
        public Result<DataTable> AddcommoditymarketMaster(CommodityMarketModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_commodityname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.commodityname));
            param.Add(_baseRepository.PrepareCommand("@p_commoditynamelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.commoditynamelocal));
            param.Add(_baseRepository.PrepareCommand("@p_document", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.document));
            param.Add(_baseRepository.PrepareCommand("@p_documentlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.documentlocal));
            param.Add(_baseRepository.PrepareCommand("@p_newsupdate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.newsupdate));
            param.Add(_baseRepository.PrepareCommand("@p_newsupdatelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.newsupdatelocal));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fncommoditymarketmastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdatecommoditymarketMaster(CommodityMarketModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
            param.Add(_baseRepository.PrepareCommand("@p_commodityname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.commodityname));
            param.Add(_baseRepository.PrepareCommand("@p_commoditynamelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.commoditynamelocal));
            param.Add(_baseRepository.PrepareCommand("@p_document", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.document));
            param.Add(_baseRepository.PrepareCommand("@p_documentlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.documentlocal));
            param.Add(_baseRepository.PrepareCommand("@p_newsupdate", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.newsupdate));
            param.Add(_baseRepository.PrepareCommand("@p_newsupdatelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.newsupdatelocal));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.UserId));
            param.Add(_baseRepository.PrepareCommand("@p_isenable", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isenable));


            var resultList = _resultListDI.InsertUpdateResult("masterms.fncommoditymarketmastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeletecommoditymarketMaster(CommodityMarketModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fncommoditymarketmastercrud", param);
            return resultList;
        }
        #endregion

        #region Early Warning
        public Result<string> FetchEarlyWarningSignalMaster(EarlyWarningSignals obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.year));
            param.Add(_baseRepository.PrepareCommand("@p_month", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.month));

            var resultList = _resultListDI.SelectResult("masterms.fnearlywarningsignalmastercrud", param);
            return resultList;
        }
        public Result<DataTable> AddEarlyWarningSignalMaster(EarlyWarningSignals obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_commodityid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.commodityid));
            //param.Add(_baseRepository.PrepareCommand("@p_commoditynamelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.commoditynamelocal));
            param.Add(_baseRepository.PrepareCommand("@p_price", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.price));
            param.Add(_baseRepository.PrepareCommand("@p_datetime", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(Convert.ToDateTime(obj.datetime))));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnearlywarningsignalmastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateEarlyWarningSignalMaster(EarlyWarningSignals obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
            param.Add(_baseRepository.PrepareCommand("@p_commodityid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.commodityid));
            //param.Add(_baseRepository.PrepareCommand("@p_commoditynamelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.commoditynamelocal));
            param.Add(_baseRepository.PrepareCommand("@p_price", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.price));
            param.Add(_baseRepository.PrepareCommand("@p_datetime", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(Convert.ToDateTime(obj.datetime))));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.UserId));
            param.Add(_baseRepository.PrepareCommand("@p_isenable", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isenable));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnearlywarningsignalmastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteEarlyWarningSignalMaster(EarlyWarningSignals obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnearlywarningsignalmastercrud", param);
            return resultList;
        }
        #endregion

        #region Crisis Management Plan
        public Result<string> FetchCrisisMangementPlanMaster(CrisisManagementPlanModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));

            var resultList = _resultListDI.SelectResult("masterms.fncrisismanagementplanmastercrud", param);
            return resultList;
        }
        public Result<DataTable> AddCrisisMangementPlanMaster(CrisisManagementPlanModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_documentname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.documentname));
            param.Add(_baseRepository.PrepareCommand("@p_documentnamelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.documentnamelocal));
            param.Add(_baseRepository.PrepareCommand("@p_status", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.status));
            param.Add(_baseRepository.PrepareCommand("@p_document", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.plandocument));
            param.Add(_baseRepository.PrepareCommand("@p_documentlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.plandocumentlocal));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fncrisismanagementplanmastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateCrisisMangementPlanMaster(CrisisManagementPlanModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
            param.Add(_baseRepository.PrepareCommand("@p_documentname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.documentname));
            param.Add(_baseRepository.PrepareCommand("@p_documentnamelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.documentnamelocal));
            param.Add(_baseRepository.PrepareCommand("@p_status", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.status));
            param.Add(_baseRepository.PrepareCommand("@p_document", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.plandocument));
            param.Add(_baseRepository.PrepareCommand("@p_documentlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.plandocumentlocal));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
            param.Add(_baseRepository.PrepareCommand("@p_isenable", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isenable));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fncrisismanagementplanmastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteCrisisMangementPlanMaster(CrisisManagementPlanModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fncrisismanagementplanmastercrud", param);
            return resultList;
        }
        #endregion

        #region Knowledge Repository
        public Result<string> FetchKnowledgeRepositoryDetails(KnowledgeRepositoryModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));

            var resultList = _resultListDI.SelectResult("masterms.fnknowledgerepositorymastercrud", param);

            if (resultList.RowCount > 0)
            {
                resultList.Message = "Success";
                resultList.ResponseCode = 200;
            }
            return resultList;
        }
        public Result<DataTable> AddKnowledgeRepositoryMaster(KnowledgeRepositoryModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_reportname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.reportname));
            param.Add(_baseRepository.PrepareCommand("@p_reportnamelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.reportnamelocal));
            param.Add(_baseRepository.PrepareCommand("@p_reporttype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.reporttype));
            param.Add(_baseRepository.PrepareCommand("@p_reportdoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.reportdocument));
            param.Add(_baseRepository.PrepareCommand("@p_reportdoclocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.reportdocumentlocal));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnknowledgerepositorymastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateKnowledgeRepositoryMaster(KnowledgeRepositoryModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
            param.Add(_baseRepository.PrepareCommand("@p_reportname", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.reportname));
            param.Add(_baseRepository.PrepareCommand("@p_reportnamelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.reportnamelocal));
            param.Add(_baseRepository.PrepareCommand("@p_reporttype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.reporttype));
            param.Add(_baseRepository.PrepareCommand("@p_reportdoc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.reportdocument));
            param.Add(_baseRepository.PrepareCommand("@p_reportdoclocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.reportdocumentlocal));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
            param.Add(_baseRepository.PrepareCommand("@p_isenable", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isenable));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnknowledgerepositorymastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteKnowledgeRepositoryMaster(KnowledgeRepositoryModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnknowledgerepositorymastercrud", param);
            return resultList;
        }
        #endregion

        #region Workshop Training Master
        public Result<string> GetWorkshopTrainingDetails(WorkshopTrainingModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));

            var resultList = _resultListDI.SelectResult("masterms.fnworkshoptrainingmastercrud", param);

            if (resultList.RowCount > 0)
            {
                resultList.Message = "Success";
                resultList.ResponseCode = 200;
                resultList.ResponseCode = 200;

            }
            return resultList;
        }
        public Result<DataTable> AddWorkshopTrainingMaster(WorkshopTrainingModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_workshoptrainingid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.workshoptraining));
            param.Add(_baseRepository.PrepareCommand("@p_subject", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.subject));
            param.Add(_baseRepository.PrepareCommand("@p_subjectlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.subjectlocal));
            param.Add(_baseRepository.PrepareCommand("@p_photo", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.photo));
            param.Add(_baseRepository.PrepareCommand("@p_datetime", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(Convert.ToDateTime(obj.datetime))));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnworkshoptrainingmastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateWorkshopTrainingMaster(WorkshopTrainingModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
            param.Add(_baseRepository.PrepareCommand("@p_workshoptrainingid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.workshoptraining));
            param.Add(_baseRepository.PrepareCommand("@p_subject", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.subject));
            param.Add(_baseRepository.PrepareCommand("@p_subjectlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.subjectlocal));
            param.Add(_baseRepository.PrepareCommand("@p_photo", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.photo));
            param.Add(_baseRepository.PrepareCommand("@p_datetime", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(Convert.ToDateTime(obj.datetime))));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
            param.Add(_baseRepository.PrepareCommand("@p_isenable", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isenable));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnworkshoptrainingmastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteWorkshopTrainingMaster(WorkshopTrainingModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnworkshoptrainingmastercrud", param);
            return resultList;
        }
        public Result<string> GetWorkshopTrainingDataMaster()
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));

            var resultList = _resultListDI.SelectResult("masterms.fnworkshoptrainingmastercrud", param);

            return resultList;
        }
        #endregion

        #region Feedback Master
        public Result<string> GetFeedbackDetails(FeedbackMasterDetailModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_feedbacktype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.feedbacktype));

            var resultList = _resultListDI.SelectResult("masterms.fnfeedbackmastermarketintelligencecrud", param);

            if (resultList.RowCount > 0)
            {
                resultList.Message = "Success";
                resultList.ResponseCode = 200;
                resultList.ResponseCode = 200;

            }
            return resultList;
        }
        public Result<DataTable> AddFeedbackMaster(FeedbackMasterDetailModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_name", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.name));
            param.Add(_baseRepository.PrepareCommand("@p_district", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.district));
            param.Add(_baseRepository.PrepareCommand("@p_taluka", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.taluka));
            param.Add(_baseRepository.PrepareCommand("@p_feedback", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.feedback));
            param.Add(_baseRepository.PrepareCommand("@p_feedbacktype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.feedbacktype));
            param.Add(_baseRepository.PrepareCommand("@p_filename", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.filename));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnfeedbackmastermarketintelligencecrud", param);
            return resultList;
        }
        //public Result<DataTable> UpdateFeedbackMaster(FeedbackMasterDetailModel obj)
        //{
        //    var param = new List<NpgsqlParameter>();

        //    param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
        //    param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
        //    param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
        //    param.Add(_baseRepository.PrepareCommand("@p_name", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.name));
        //    param.Add(_baseRepository.PrepareCommand("@p_district", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.district));
        //    param.Add(_baseRepository.PrepareCommand("@p_taluka", NpgsqlTypes.NpgsqlDbType.Numeric, ParameterDirection.Input, obj.taluka));
        //    param.Add(_baseRepository.PrepareCommand("@p_feedback", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.feedback));
        //    param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

        //    var resultList = _resultListDI.InsertUpdateResult("masterms.fnfeedbackmastercrud", param);
        //    return resultList;
        //}
        public Result<DataTable> DeleteFeedbackMaster(FeedbackMasterDetailModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnfeedbackmastermarketintelligencecrud", param);
            return resultList;
        }
        #endregion

        #region News Master
        public Result<string> GetNewsDetails(NewsDetailModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));

            var resultList = _resultListDI.SelectResult("masterms.fnnewsdetailmastercrud", param);

            if (resultList.RowCount > 0)
            {
                resultList.Message = "Success";
                resultList.ResponseCode = 200;
                resultList.ResponseCode = 200;

            }
            return resultList;
        }
        public Result<DataTable> AddNewsMaster(NewsDetailModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_title", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.title));
            param.Add(_baseRepository.PrepareCommand("@p_titlelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.titlelocal));
            param.Add(_baseRepository.PrepareCommand("@p_description", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.description));
            param.Add(_baseRepository.PrepareCommand("@p_descriptionlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.descriptionlocal));
            param.Add(_baseRepository.PrepareCommand("@p_location", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.location));
            param.Add(_baseRepository.PrepareCommand("@p_locationlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.locationlocal));
            param.Add(_baseRepository.PrepareCommand("@p_document", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.document));
            param.Add(_baseRepository.PrepareCommand("@p_url", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.url));
            param.Add(_baseRepository.PrepareCommand("@p_datetime", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(Convert.ToDateTime(obj.datetime))));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnnewsdetailmastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateNewsMaster(NewsDetailModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
            param.Add(_baseRepository.PrepareCommand("@p_title", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.title));
            param.Add(_baseRepository.PrepareCommand("@p_titlelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.titlelocal));
            param.Add(_baseRepository.PrepareCommand("@p_description", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.description));
            param.Add(_baseRepository.PrepareCommand("@p_descriptionlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.descriptionlocal));
            param.Add(_baseRepository.PrepareCommand("@p_location", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.location));
            param.Add(_baseRepository.PrepareCommand("@p_locationlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.locationlocal));
            param.Add(_baseRepository.PrepareCommand("@p_document", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.document));
            param.Add(_baseRepository.PrepareCommand("@p_url", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.url));
            param.Add(_baseRepository.PrepareCommand("@p_datetime", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(Convert.ToDateTime(obj.datetime))));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
            param.Add(_baseRepository.PrepareCommand("@p_isenable", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isenable));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnnewsdetailmastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteNewsMaster(NewsDetailModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnnewsdetailmastercrud", param);
            return resultList;
        }
        #endregion

        #region Event Detail Master
        public Result<string> GetEventDetails(EventDetailModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));

            var resultList = _resultListDI.SelectResult("masterms.fneventdetailmastercrud", param);

            if (resultList.RowCount > 0)
            {
                resultList.Message = "Success";
                resultList.ResponseCode = 200;
                resultList.ResponseCode = 200;

            }
            return resultList;
        }
        public Result<DataTable> AddEventDetailMaster(EventDetailModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_title", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.title));
            param.Add(_baseRepository.PrepareCommand("@p_titlelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.titlelocal));
            param.Add(_baseRepository.PrepareCommand("@p_description", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.description));
            param.Add(_baseRepository.PrepareCommand("@p_descriptionlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.descriptionlocal));
            param.Add(_baseRepository.PrepareCommand("@p_location", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.location));
            param.Add(_baseRepository.PrepareCommand("@p_locationlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.locationlocal));
            param.Add(_baseRepository.PrepareCommand("@p_url", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.url));
            param.Add(_baseRepository.PrepareCommand("@p_datetime", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(Convert.ToDateTime(obj.datetime))));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fneventdetailmastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateEventDetailMaster(EventDetailModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
            param.Add(_baseRepository.PrepareCommand("@p_title", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.title));
            param.Add(_baseRepository.PrepareCommand("@p_titlelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.titlelocal));
            param.Add(_baseRepository.PrepareCommand("@p_description", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.description));
            param.Add(_baseRepository.PrepareCommand("@p_descriptionlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.descriptionlocal));
            param.Add(_baseRepository.PrepareCommand("@p_location", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.location));
            param.Add(_baseRepository.PrepareCommand("@p_locationlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.locationlocal));
            param.Add(_baseRepository.PrepareCommand("@p_url", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.url));
            param.Add(_baseRepository.PrepareCommand("@p_datetime", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(Convert.ToDateTime(obj.datetime))));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
            param.Add(_baseRepository.PrepareCommand("@p_isenable", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isenable));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fneventdetailmastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteEventDetailMaster(EventDetailModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fneventdetailmastercrud", param);
            return resultList;
        }
        #endregion

        #region Photo Gallery Master
        public List<PhotoGalleryModel> GetPhotoGalleryDetailMaster(PhotoGalleryModel obj, bool isworkshopandtraning = false)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));

            var resultList = _resultListDI.SelectResult("masterms.fnphotogallerydetailmastercrud", param);
            List<PhotoGalleryModel> photoGalleryList = new List<PhotoGalleryModel>();
            if (resultList.RowCount > 0)
            {
                photoGalleryList = JsonConvert.DeserializeObject<List<PhotoGalleryModel>>(resultList.Data);
                resultList.Message = "Success";
                resultList.ResponseCode = 200;
                resultList.ResponseCode = 200;
            }

            if (isworkshopandtraning)
            {
                var param1 = new List<NpgsqlParameter>();
                param1.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
                var resultList1 = _resultListDI.SelectResult("masterms.fnworkshoptrainingmastercrud", param1);
                List<WorkshopTrainingModel> WorkshopTrainingPhotosList = new List<WorkshopTrainingModel>();
                if (resultList1.RowCount > 0)
                {
                    WorkshopTrainingPhotosList = JsonConvert.DeserializeObject<List<WorkshopTrainingModel>>(resultList1.Data);
                }
                List<PhotoGalleryModel> workshoptraningphotslist = new List<PhotoGalleryModel>();
                for (int i = 0; i < WorkshopTrainingPhotosList.Count; i++)
                {
                    PhotoGalleryModel photoGalleryModel = new PhotoGalleryModel();
                    photoGalleryModel.Id = WorkshopTrainingPhotosList[i].Id;
                    photoGalleryModel.title = WorkshopTrainingPhotosList[i].subject;
                    photoGalleryModel.titlelocal = WorkshopTrainingPhotosList[i].subjectlocal;
                    photoGalleryModel.photo = WorkshopTrainingPhotosList[i].photo;
                    photoGalleryModel.photolocal = WorkshopTrainingPhotosList[i].photo;
                    photoGalleryModel.datetime = WorkshopTrainingPhotosList[i].datetime;
                    workshoptraningphotslist.Add(photoGalleryModel);
                }
                photoGalleryList.AddRange(workshoptraningphotslist);
            }
            return photoGalleryList;
        }
        public Result<DataTable> AddPhotoGalleryDetailMaster(PhotoGalleryModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_title", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.title));
            param.Add(_baseRepository.PrepareCommand("@p_titlelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.titlelocal));
            param.Add(_baseRepository.PrepareCommand("@p_photo", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.photo));
            param.Add(_baseRepository.PrepareCommand("@p_photolocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.photolocal));
            param.Add(_baseRepository.PrepareCommand("@p_datetime", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(Convert.ToDateTime(obj.datetime))));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnphotogallerydetailmastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdatePhotoGalleryDetailMaster(PhotoGalleryModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
            param.Add(_baseRepository.PrepareCommand("@p_title", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.title));
            param.Add(_baseRepository.PrepareCommand("@p_titlelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.titlelocal));
            param.Add(_baseRepository.PrepareCommand("@p_photo", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.photo));
            param.Add(_baseRepository.PrepareCommand("@p_photolocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.photolocal));
            param.Add(_baseRepository.PrepareCommand("@p_datetime", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(Convert.ToDateTime(obj.datetime))));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
            param.Add(_baseRepository.PrepareCommand("@p_isenable", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isenable));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnphotogallerydetailmastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeletePhotoGalleryDetailMaster(PhotoGalleryModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.Id));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnphotogallerydetailmastercrud", param);
            return resultList;
        }
        #endregion


        #region Mobile Application Get DropDownList data

        public List<DistrictListModel> GetDistrictList()
        {
            List<DistrictListModel> districtList = new List<DistrictListModel>();
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 7));
            var resultList = _resultListDI.SelectResult("CBO.FnGetAllDropdownList", param);
            if (resultList.IsSuccess && resultList.Data != null)
            {
                districtList = JsonConvert.DeserializeObject<List<DistrictListModel>>(resultList.Data);
            }
            return districtList;
        }

        public List<TalukaListModel> GetTalukaList(int districtId)
        {
            List<TalukaListModel> talukaList = new List<TalukaListModel>();
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 8));
            param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, districtId));
            var resultList = _resultListDI.SelectResult("CBO.FnGetAllDropdownList", param);
            if (resultList.IsSuccess && resultList.Data != null)
            {
                talukaList = JsonConvert.DeserializeObject<List<TalukaListModel>>(resultList.Data);
            }
            return talukaList;
        }

        public List<VillageListModel> GetVillageList(int talukaId)
        {
            List<VillageListModel> villageList = new List<VillageListModel>();
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 9));
            param.Add(_baseRepository.PrepareCommand("@p_talukaid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, talukaId));
            var resultList = _resultListDI.SelectResult("CBO.FnGetAllDropdownList", param);
            if (resultList.IsSuccess && resultList.Data != null)
            {
                villageList = JsonConvert.DeserializeObject<List<VillageListModel>>(resultList.Data);
            }
            return villageList;
        }

        public List<SocialcategoryListModel> GetSocialcategoryMaster()
        {
            List<SocialcategoryListModel> socialcategoryListModel = new List<SocialcategoryListModel>();
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
            var resultList = _resultListDI.SelectResult("cbo.fndetailsboardmemebersmastercrud", param);
            if (resultList.IsSuccess && resultList.Data != null)
            {
                socialcategoryListModel = JsonConvert.DeserializeObject<List<SocialcategoryListModel>>(resultList.Data);
            }
            return socialcategoryListModel;
        }

        public List<GenderListModel> GetGenderList()
        {
            List<GenderListModel> genderlist = new List<GenderListModel>();
            genderlist = ((Gender[])Enum.GetValues(typeof(Gender))).Select(c => new GenderListModel() { id = (int)c, gendertype = c.ToString() }).ToList();
            return genderlist;
       }

        public Result<DataTable> SaveMarketIntelligenceRegistrationDetails(MarketIntelligenceRegistrationModel marketIntelligenceRegistrationModel)
        {
            var param = new List<NpgsqlParameter>();
            Result<DataTable> resultList = new Result<DataTable>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.Input, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_check", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_name", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, marketIntelligenceRegistrationModel.name));
            param.Add(_baseRepository.PrepareCommand("@p_occupation", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, marketIntelligenceRegistrationModel.occupation));
            param.Add(_baseRepository.PrepareCommand("@p_state", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, marketIntelligenceRegistrationModel.state));
            param.Add(_baseRepository.PrepareCommand("@p_district", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, marketIntelligenceRegistrationModel.district));
            param.Add(_baseRepository.PrepareCommand("@p_taluka", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, marketIntelligenceRegistrationModel.taluka));
            param.Add(_baseRepository.PrepareCommand("@p_village", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, marketIntelligenceRegistrationModel.village));
            param.Add(_baseRepository.PrepareCommand("@p_mobilenumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, marketIntelligenceRegistrationModel.mobilenumber));
            param.Add(_baseRepository.PrepareCommand("@p_email", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, marketIntelligenceRegistrationModel.email));
            param.Add(_baseRepository.PrepareCommand("@p_gender", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, marketIntelligenceRegistrationModel.gender));
            param.Add(_baseRepository.PrepareCommand("@p_socialcategory", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, marketIntelligenceRegistrationModel.socialcategory));
            resultList = _resultListDI.InsertUpdateResult("masterms.marketintelligenceregistrationcrud", param);
            if (resultList.Data.Rows[0]["flag"] != null && (Convert.ToInt32(resultList.Data.Rows[0]["flag"])) == 2)
            {
                resultList.Message = "User already exists";
                return resultList;
            }

            Result<DataTable> resultList1 = new Result<DataTable>();
            var param1 = new List<NpgsqlParameter>();
            param1.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.Input, "ref1"));
            param1.Add(_baseRepository.PrepareCommand("@p_check", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param1.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, marketIntelligenceRegistrationModel.id));
            param1.Add(_baseRepository.PrepareCommand("@p_name", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, marketIntelligenceRegistrationModel.name));
            param1.Add(_baseRepository.PrepareCommand("@p_occupation", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, marketIntelligenceRegistrationModel.occupation));
            param1.Add(_baseRepository.PrepareCommand("@p_state", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, marketIntelligenceRegistrationModel.state));
            param1.Add(_baseRepository.PrepareCommand("@p_district", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, marketIntelligenceRegistrationModel.district));
            param1.Add(_baseRepository.PrepareCommand("@p_taluka", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, marketIntelligenceRegistrationModel.taluka));
            param1.Add(_baseRepository.PrepareCommand("@p_village", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, marketIntelligenceRegistrationModel.village));
            param1.Add(_baseRepository.PrepareCommand("@p_mobilenumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, marketIntelligenceRegistrationModel.mobilenumber));
            param1.Add(_baseRepository.PrepareCommand("@p_email", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, marketIntelligenceRegistrationModel.email));
            param1.Add(_baseRepository.PrepareCommand("@p_gender", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, marketIntelligenceRegistrationModel.gender));
            param1.Add(_baseRepository.PrepareCommand("@p_socialcategory", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, marketIntelligenceRegistrationModel.socialcategory));
            resultList1 = _resultListDI.InsertUpdateResult("masterms.marketintelligenceregistrationcrud", param1);
            return resultList1;
        }


        public Result<DataTable> MarketIntelligenceRegistrationCreateOTP(string mobileNumber)
        {
            var resultList = new Result<DataTable>();
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.Input, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_check", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_mobilenumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, Convert.ToString(mobileNumber)));
            resultList = _resultListDI.InsertUpdateResult("masterms.marketintelligenceregistrationcrud", param);
            
            if (resultList.Data.Rows[0]["flag"] != null && (Convert.ToInt32(resultList.Data.Rows[0]["flag"])) == 2)
            {
                resultList.Data.Rows[0]["flag"] = 3;
                resultList.Message = "user already register.";
                return resultList;
            }
            //Generate 6 Digit OTP for send on email.
            Random r = new Random();
            //int randNum = r.Next(1000000);
            string randNum = GenerateRandomPassword();
            //int sixDigitNumber = Convert.ToInt32(randNum.ToString("D6"));
            //string st = randNum.ToString();
            //var con = st.Replace('0', '9');
            int sixDigitNumber = Convert.ToInt32(randNum);
            int randNumlength = Convert.ToString(sixDigitNumber).Length;
            if (randNumlength == 1)
            {
                randNum = Convert.ToString(sixDigitNumber).Insert(1, "9");
                randNum = Convert.ToString(randNum).Insert(2, "9");
                randNum = Convert.ToString(randNum).Insert(3, "9");
                randNum = Convert.ToString(randNum).Insert(4, "9");
                randNum = Convert.ToString(randNum).Insert(5, "9");
                sixDigitNumber = Convert.ToInt32(randNum);
            }else if (randNumlength == 2)
            {
                randNum = Convert.ToString(sixDigitNumber).Insert(2, "9");
                randNum = Convert.ToString(randNum).Insert(3, "9");
                randNum = Convert.ToString(randNum).Insert(4, "9");
                randNum = Convert.ToString(randNum).Insert(5, "9");
                sixDigitNumber = Convert.ToInt32(randNum);
            }else if (randNumlength == 3)
            {
                randNum = Convert.ToString(sixDigitNumber).Insert(3, "9");
                randNum = Convert.ToString(randNum).Insert(4, "9");
                randNum = Convert.ToString(randNum).Insert(5, "9");
                sixDigitNumber = Convert.ToInt32(randNum);
            }else if (randNumlength == 4)
            {
                randNum = Convert.ToString(sixDigitNumber).Insert(4, "9");
                randNum = Convert.ToString(randNum).Insert(5, "9");
                sixDigitNumber = Convert.ToInt32(randNum);
            }
            else if(randNumlength == 5)
            {
                randNum = Convert.ToString(sixDigitNumber).Insert(5, "9");
                sixDigitNumber = Convert.ToInt32(randNum);
            } 
            var resultList1 = new Result<DataTable>();
            try
            {
                var param1 = new List<NpgsqlParameter>();
                param1.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param1.Add(_baseRepository.PrepareCommand("@p_emailid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, mobileNumber));
                param1.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, "noUserId"));
                param1.Add(_baseRepository.PrepareCommand("@p_otpcode", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, sixDigitNumber));
                param1.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(DateTime.Now)));
                resultList1 = _resultListDI.InsertUpdateResult("usermanagement.otpmastercrud", param1);
                resultList1.Message = resultList.Message;
            }
            catch (Exception ex)
            {
                resultList1.Message = ex.Message;
                return resultList1;
            }
            try
            {
                var smstemplatebody = "Dear Candidate, the one time password " + sixDigitNumber + " to reset your password, This OTP will be expired in 5 minutes. SMART_AMNEX";
                var getmobileresponse = Constant.smsSettings.SendSMS(smstemplatebody, mobileNumber);
            }
            catch (Exception ex)
            {
                resultList1.Message = ex.Message;
                resultList1.IsSuccess = false;
                return resultList1;
            }
            return resultList1;
        }
        public string GenerateRandomPassword()
        {
            var bytes = new byte[4];
            var rng = RandomNumberGenerator.Create();
            rng.GetBytes(bytes);
            uint random = BitConverter.ToUInt32(bytes, 0) % 1000000;
            return String.Format("{0:D6}", random);
        }

        public Result<DataTable> MarketIntelligenceRegistrationVerifiedotpDetails(MarketIntelligenceOTPModel marketIntelligenceOTPModel)
        {
            var resultList = new Result<DataTable>();
            var param = new List<NpgsqlParameter>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
                param.Add(_baseRepository.PrepareCommand("@p_emailid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, marketIntelligenceOTPModel.email));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, marketIntelligenceOTPModel.userid));
                param.Add(_baseRepository.PrepareCommand("@p_otpcode", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, marketIntelligenceOTPModel.otpcode));
                param.Add(_baseRepository.PrepareCommand("@p_isvarified", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, marketIntelligenceOTPModel.isvarified));
                param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(DateTime.Now)));///For check current date time
                param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(DateTime.Now)));
                resultList = _resultListDI.InsertUpdateResult("usermanagement.otpmastercrud", param);
            }
            catch (Exception ex)
            {
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public List<MarketlistModel> GetMarketList(string district)
        {
            var param = new List<NpgsqlParameter>();
            List<MarketlistModel> marketlistModels = new List<MarketlistModel>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_check", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_district", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, district));
            var resultList = _resultListDI.SelectResultCustom("agmarket.getmarketdata", param, agricoopConnectionString);

            if (resultList.IsSuccess && resultList.Data != null)
            {
                marketlistModels = JsonConvert.DeserializeObject<List<MarketlistModel>>(resultList.Data);
            }
            return marketlistModels;
        }

        public List<CommodityListModel> GetCommodityList(string market)
        {
            var param = new List<NpgsqlParameter>();
            List<CommodityListModel> commodityList = new List<CommodityListModel>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_check", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_market", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, market));
            var resultList = _resultListDI.SelectResultCustom("agmarket.getmarketdata", param, agricoopConnectionString);

            if (resultList.IsSuccess && resultList.Data != null)
            {
                commodityList = JsonConvert.DeserializeObject<List<CommodityListModel>>(resultList.Data);
            }
            return commodityList;
        }

        public List<MarketPriceListModel> GetMarketPriceList(MarketPriceInput marketPriceInput)
        {
            var param = new List<NpgsqlParameter>();
            List<MarketPriceListModel> commodityList = new List<MarketPriceListModel>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_check", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_state", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, marketPriceInput.state));
            param.Add(_baseRepository.PrepareCommand("@p_district", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, marketPriceInput.district));
            param.Add(_baseRepository.PrepareCommand("@p_market", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, marketPriceInput.market));
            param.Add(_baseRepository.PrepareCommand("@p_commodity", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, marketPriceInput.commodity));
            var resultList = _resultListDI.SelectResultCustom("agmarket.getmarketdata", param, agricoopConnectionString);

            if (resultList.IsSuccess && resultList.Data != null)
            {
                commodityList = JsonConvert.DeserializeObject<List<MarketPriceListModel>>(resultList.Data);
            }

            for(int i =0; i< commodityList.Count; i++)
            {
                commodityList[i].reported_date = Convert.ToDateTime(commodityList[i].reported_date).ToString("dd/MM/yyyy");
            }
            return commodityList;
        }

        public List<EventTraningDetails> GetEventDetailsUserwise(string mobileNumber)
        {
            var param = new List<NpgsqlParameter>();
            List<EventDetailsMobileModel> eventdetailList = new List<EventDetailsMobileModel>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_eventid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_mobilenumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, mobileNumber));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(DateTime.Now)));
            
            var resultList = _resultListDI.SelectResult("masterms.eventNotificationuserdetailscrud", param);

            if (resultList.IsSuccess && resultList.Data != null)
            {
                eventdetailList = JsonConvert.DeserializeObject<List<EventDetailsMobileModel>>(resultList.Data);
            }

            var param1 = new List<NpgsqlParameter>();
            List<WorkshopTrainingDetailsMobileModel> trainingdetailList = new List<WorkshopTrainingDetailsMobileModel>();
            param1.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param1.Add(_baseRepository.PrepareCommand("@p_mobilenumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, mobileNumber));
            param1.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(DateTime.Now)));

            var resultList1 = _resultListDI.SelectResult("masterms.eventNotificationuserdetailscrud", param1);

            if (resultList.IsSuccess && resultList.Data != null)
            {
                trainingdetailList = JsonConvert.DeserializeObject<List<WorkshopTrainingDetailsMobileModel>>(resultList1.Data);
            }

            List<EventTraningDetails> eventtraningdetailList = new List<EventTraningDetails>();
            for(int i=0; i< eventdetailList.Count; i++)
            {
                EventTraningDetails eventTraningDetails = new EventTraningDetails();
                eventTraningDetails.eventid = eventdetailList[i].id;
                eventTraningDetails.title = eventdetailList[i].title;
                eventTraningDetails.location = eventdetailList[i].location;
                eventTraningDetails.datetime = eventdetailList[i].datetime;
                eventtraningdetailList.Add(eventTraningDetails);
            }
            for (int i = 0; i < trainingdetailList.Count; i++)
            {
                EventTraningDetails eventTraningDetails = new EventTraningDetails();
                eventTraningDetails.trainingid = trainingdetailList[i].id;
                eventTraningDetails.title = trainingdetailList[i].subject;
                eventTraningDetails.datetime = trainingdetailList[i].datetime;
                eventtraningdetailList.Add(eventTraningDetails);
            }
            return eventtraningdetailList;
        }

        public Result<DataTable> SavedViewedNocification(List<EventTraningDetails> eventDetailsMobileModels,string mobileNumber)
        {
            var resultList = new Result<DataTable>();
            for (int i = 0; i < eventDetailsMobileModels.Count; i++)
            {
                var param1 = new List<NpgsqlParameter>();
                param1.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param1.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
                param1.Add(_baseRepository.PrepareCommand("@p_eventid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, eventDetailsMobileModels[i].eventid));
                param1.Add(_baseRepository.PrepareCommand("@p_trainingid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, eventDetailsMobileModels[i].trainingid));
                param1.Add(_baseRepository.PrepareCommand("@p_mobilenumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, mobileNumber));
                param1.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(DateTime.Now)));
                resultList = _resultListDI.InsertUpdateResult("masterms.eventNotificationuserdetailscrud", param1);
            }

            return resultList;
        }

        public Result<DataTable> checkuserExists(string mobileNumber)
        {
            var resultList = new Result<DataTable>();
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.Input, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_check", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_mobilenumber", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, Convert.ToString(mobileNumber)));
            resultList = _resultListDI.InsertUpdateResult("masterms.marketintelligenceregistrationcrud", param);
            
            return resultList;
        }

        public List<versionDetails> GetversionDetail()
        {

            var param = new List<NpgsqlParameter>();
            List<versionDetails> versionDetails = new List<versionDetails>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            
            var resultList = _resultListDI.SelectResult("masterms.fngetversion", param);
            if (resultList.IsSuccess && resultList.Data != null)
            {
                versionDetails = JsonConvert.DeserializeObject<List<versionDetails>>(resultList.Data);
            }
            return versionDetails;
        }
        #endregion

        public Result<string> GetOrganizationTypeList()
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.Input, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            var resultList = ResultList.SelectResult("masterms.fnvendordatacrud", param);

            return resultList;
        }
        public Result<string> GetNatureOfBusinessList()
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.Input, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            var resultList = ResultList.SelectResult("masterms.fnvendordatacrud", param);

            return resultList;
        }

        public Result<string> GetMachineList()
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.Input, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
            var resultList = ResultList.SelectResult("masterms.fnvendordatacrud", param);

            return resultList;
        }

        public Result<string> GetMachineTypeList(BidderRegistrationModel bidderRegistrationModel)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.Input, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_machineid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, bidderRegistrationModel.machineid));
            var resultList = ResultList.SelectResult("masterms.fnvendordatacrud", param);

            return resultList;
        }

        public Result<string> GetCapacityList(BidderRegistrationModel bidderRegistrationModel)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.Input, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 5));
            param.Add(_baseRepository.PrepareCommand("@p_machineid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, bidderRegistrationModel.machineid));
            param.Add(_baseRepository.PrepareCommand("@p_machinetypeid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, bidderRegistrationModel.machinetypeid));
            var resultList = ResultList.SelectResult("masterms.fnvendordatacrud", param);

            return resultList;
        }

        public Result<DataTable> SaveVendorRegisterDetails(BidderRegistrationDetails bidderRegistrationDetails)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.Input, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 6));
            param.Add(_baseRepository.PrepareCommand("@datajson_vendorregdetailsdetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(bidderRegistrationDetails.vendorRegistrationDetailsModel)));
            param.Add(_baseRepository.PrepareCommand("@datajson_technichalmachinedetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(bidderRegistrationDetails.technichalMachinedetailModel)));

            var resultList = ResultList.InsertUpdateResult("masterms.fnvendordatacrud", param);

            return resultList;
        }

        public Result<string> GetMarketIntelligenceMobileAppData()
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_check", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
           
            var resultList = _resultListDI.SelectResult("masterms.marketintelligenceregistrationcrud", param);
            return resultList;
        }

        public Result<string> FetchFAQDepartmentListData(FaqMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));

            var resultList = _resultListDI.SelectResult("masterms.fnfaqmastercrud", param);
            return resultList;
        }

        public Result<DataTable> AddFaqMasterData(FaqMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@datajson_faqdetail", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(obj)));
            
            var resultList = _resultListDI.InsertUpdateResult("masterms.fnfaqmastercrud", param);
            return resultList;
        }

        public Result<DataTable> UpdateFaqMasterData(FaqMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@datajson_faqdetail", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(obj)));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnfaqmastercrud", param);
            return resultList;
        }

        public Result<DataTable> DeleteFaqMasterData(FaqMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@datajson_faqdetail", NpgsqlTypes.NpgsqlDbType.Json, ParameterDirection.Input, JsonConvert.SerializeObject(obj)));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnfaqmastercrud", param);
            return resultList;
        }

        public Result<string> FetchFAQMasterData(FaqMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

            var resultList = _resultListDI.SelectResult("masterms.fnfaqmastercrud", param);
            return resultList;
        }

        public Result<string> GetFAQList(FaqMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 5));

            var resultList = _resultListDI.SelectResult("masterms.fnfaqmastercrud", param);
            return resultList;
        }

    }
}
