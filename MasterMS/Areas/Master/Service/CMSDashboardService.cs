using MasterMS.Areas.Master.Interface;
using MasterMS.Areas.Master.Models;
using MasterMS.Areas.Shared.Services;
using Npgsql;
using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Service
{
    public class CMSDashboardService : ICMSDashboard
    {
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;

        public CMSDashboardService(IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList)
        {
            _baseRepository = baseRepository.ElementAt(0); 
            _resultListDI = resultList.ElementAt(0); 
        }
        #region Banner Master Data
        public Result<string> FetchBannerMasterData(BannerMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));

            var resultList = _resultListDI.SelectResult("masterms.fnbannermastercrud", param);
            return resultList;
        }
        public Result<DataTable> AddBannerMasterData(BannerMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            //param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.orgid));
            param.Add(_baseRepository.PrepareCommand("@p_img", NpgsqlTypes.NpgsqlDbType.Bytea, ParameterDirection.Input, obj.banneimage));
            param.Add(_baseRepository.PrepareCommand("@p_imglocal", NpgsqlTypes.NpgsqlDbType.Bytea, ParameterDirection.Input, obj.bannerimagelocal));
            param.Add(_baseRepository.PrepareCommand("@p_imgtitle", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.imagetitle));
            param.Add(_baseRepository.PrepareCommand("@p_imgtitlelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.imagetitlelocal));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnbannermastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateBannerMasterData(BannerMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.bannerId));
            param.Add(_baseRepository.PrepareCommand("@p_img", NpgsqlTypes.NpgsqlDbType.Bytea, ParameterDirection.Input, obj.banneimage));
            param.Add(_baseRepository.PrepareCommand("@p_imglocal", NpgsqlTypes.NpgsqlDbType.Bytea, ParameterDirection.Input, obj.bannerimagelocal));
            param.Add(_baseRepository.PrepareCommand("@p_imgtitle", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.imagetitle));
            param.Add(_baseRepository.PrepareCommand("@p_imgtitlelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.imagetitlelocal));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));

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

            var resultList = _resultListDI.SelectResult("masterms.fnvaluechainmastercrud", param);
            return resultList;
        }
        public Result<DataTable> AddValueChainMasterData(ValueChainMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            //param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.valuechainId));
            param.Add(_baseRepository.PrepareCommand("@p_Img", NpgsqlTypes.NpgsqlDbType.Bytea, ParameterDirection.Input, obj.valueChainImage));
            param.Add(_baseRepository.PrepareCommand("@p_ImgLocal", NpgsqlTypes.NpgsqlDbType.Bytea, ParameterDirection.Input, obj.valueChainImageLocal));
            param.Add(_baseRepository.PrepareCommand("@p_Title", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.title));
            param.Add(_baseRepository.PrepareCommand("@p_TitleLocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.titleLocal));
            param.Add(_baseRepository.PrepareCommand("@p_Description", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.description));
            param.Add(_baseRepository.PrepareCommand("@p_DescriptionLocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.descriptionLocal));
            param.Add(_baseRepository.PrepareCommand("@p_CreatedBy", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnvaluechainmastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateValueChainMasterData(ValueChainMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.valuechainId));
            param.Add(_baseRepository.PrepareCommand("@p_Img", NpgsqlTypes.NpgsqlDbType.Bytea, ParameterDirection.Input, obj.valueChainImage));
            param.Add(_baseRepository.PrepareCommand("@p_ImgLocal", NpgsqlTypes.NpgsqlDbType.Bytea, ParameterDirection.Input, obj.valueChainImageLocal));
            param.Add(_baseRepository.PrepareCommand("@p_Title", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.title));
            param.Add(_baseRepository.PrepareCommand("@p_TitleLocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.titleLocal));
            param.Add(_baseRepository.PrepareCommand("@p_Description", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.description));
            param.Add(_baseRepository.PrepareCommand("@p_DescriptionLocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.descriptionLocal));
            param.Add(_baseRepository.PrepareCommand("@p_ModifiedBy", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));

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
            param.Add(_baseRepository.PrepareCommand("@p_Logo", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.agencyLogo));
            param.Add(_baseRepository.PrepareCommand("@p_AgenciesUrl", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.agencyUrl));
            param.Add(_baseRepository.PrepareCommand("@p_CreatedBy", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnagenciesmastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateAgencyMasterData(AgencyMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.agencyId));
            param.Add(_baseRepository.PrepareCommand("@p_Logo", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.agencyLogo));
            param.Add(_baseRepository.PrepareCommand("@p_AgenciesUrl", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.agencyUrl));
            param.Add(_baseRepository.PrepareCommand("@p_ModifiedBy", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnagenciesmastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteAgencyMasterData(AgencyMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_Id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.agencyId));
            param.Add(_baseRepository.PrepareCommand("@p_isActive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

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

            var resultList = _resultListDI.SelectResult("masterms.fnfeedbackmastercrud", param);
            return resultList;
        }
        public Result<DataTable> AddFeedbackMasterData(FeedbackMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_FieldName", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.feedbackName));
            param.Add(_baseRepository.PrepareCommand("@p_FieldNameLocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.feedbackNameLocal));
            param.Add(_baseRepository.PrepareCommand("@p_FieldTypeId", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.feedbackTypeId));
            param.Add(_baseRepository.PrepareCommand("@p_CreatedBy", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnfeedbackmastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateFeedbackMasterData(FeedbackMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_Id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.feedBackId));
            param.Add(_baseRepository.PrepareCommand("@p_FieldName", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.feedbackName));
            param.Add(_baseRepository.PrepareCommand("@p_FieldNameLocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.feedbackNameLocal));
            param.Add(_baseRepository.PrepareCommand("@p_FieldTypeId", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.feedbackTypeId));
            param.Add(_baseRepository.PrepareCommand("@p_ModifiedBy", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnfeedbackmastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteFeedbackMasterData(FeedbackMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_Id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.feedBackId));
            param.Add(_baseRepository.PrepareCommand("@p_isActive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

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

            var resultList = _resultListDI.SelectResult("masterms.fndignitariesmastercrud", param);
            return resultList;
        }
        public Result<DataTable> AddDignitaryMasterData(DignitaryMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_Name", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.dignitaryName));
            param.Add(_baseRepository.PrepareCommand("@p_NameLocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.dignitaryNameLocal));
            param.Add(_baseRepository.PrepareCommand("@p_Designation", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.designation));
            param.Add(_baseRepository.PrepareCommand("@p_DesignationLocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.designationLocal));
            param.Add(_baseRepository.PrepareCommand("@p_Photo", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.dignitaryImage));
            param.Add(_baseRepository.PrepareCommand("@p_Title", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.dignitaryTitle));
            param.Add(_baseRepository.PrepareCommand("@p_TitleLocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.dignitaryTitleLocal));
            param.Add(_baseRepository.PrepareCommand("@p_CloseTootltip", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.closedTooltip));
            param.Add(_baseRepository.PrepareCommand("@p_CloseTootltipLocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.closedTooltipLocal));
            param.Add(_baseRepository.PrepareCommand("@p_CreatedBy", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fndignitariesmastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateDignitaryMasterData(DignitaryMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_Id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.dignitaryId));
            param.Add(_baseRepository.PrepareCommand("@p_Name", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.dignitaryName));
            param.Add(_baseRepository.PrepareCommand("@p_NameLocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.dignitaryNameLocal));
            param.Add(_baseRepository.PrepareCommand("@p_Designation", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.designation));
            param.Add(_baseRepository.PrepareCommand("@p_DesignationLocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.designationLocal));
            param.Add(_baseRepository.PrepareCommand("@p_Photo", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.dignitaryImage));
            param.Add(_baseRepository.PrepareCommand("@p_Title", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.dignitaryTitle));
            param.Add(_baseRepository.PrepareCommand("@p_TitleLocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.dignitaryTitleLocal));
            param.Add(_baseRepository.PrepareCommand("@p_CloseTootltip", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.closedTooltip));
            param.Add(_baseRepository.PrepareCommand("@p_CloseTootltipLocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.closedTooltipLocal));
            param.Add(_baseRepository.PrepareCommand("@p_ModifiedBy", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fndignitariesmastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteDignitaryMasterData(DignitaryMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_Id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.dignitaryId));
            param.Add(_baseRepository.PrepareCommand("@p_isActive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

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

            var resultList = _resultListDI.SelectResult("masterms.fnsuccessstoriesmastercrud", param);
            return resultList;
        }
        public Result<DataTable> AddSuccessStoryMasterData(SuccessStoryMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_SectionTitle", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.sectionTitle));
            param.Add(_baseRepository.PrepareCommand("@p_SectionTitleLocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.sectionTitleLocal));
            param.Add(_baseRepository.PrepareCommand("@p_Img", NpgsqlTypes.NpgsqlDbType.Bytea, ParameterDirection.Input, obj.storyImage));
            param.Add(_baseRepository.PrepareCommand("@p_ImgLocal", NpgsqlTypes.NpgsqlDbType.Bytea, ParameterDirection.Input, obj.storyImageLocal));
            param.Add(_baseRepository.PrepareCommand("@p_StoryTitle", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.storyTitle));
            param.Add(_baseRepository.PrepareCommand("@p_StoryTitleLocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.storyTitleLocal));
            param.Add(_baseRepository.PrepareCommand("@p_StoryDescription", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.storyDesc));
            param.Add(_baseRepository.PrepareCommand("@p_StoryDescriptionLocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.storyDescLocal));
            param.Add(_baseRepository.PrepareCommand("@p_Doc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.storyDoc));
            param.Add(_baseRepository.PrepareCommand("@p_DocLocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.storyDocLocal));
            param.Add(_baseRepository.PrepareCommand("@p_CreatedBy", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnsuccessstoriesmastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateSuccessStoryMasterData(SuccessStoryMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_Id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.successStoryId));
            param.Add(_baseRepository.PrepareCommand("@p_SectionTitle", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.sectionTitle));
            param.Add(_baseRepository.PrepareCommand("@p_SectionTitleLocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.sectionTitleLocal));
            param.Add(_baseRepository.PrepareCommand("@p_Img", NpgsqlTypes.NpgsqlDbType.Bytea, ParameterDirection.Input, obj.storyImage));
            param.Add(_baseRepository.PrepareCommand("@p_ImgLocal", NpgsqlTypes.NpgsqlDbType.Bytea, ParameterDirection.Input, obj.storyImageLocal));
            param.Add(_baseRepository.PrepareCommand("@p_StoryTitle", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.storyTitle));
            param.Add(_baseRepository.PrepareCommand("@p_StoryTitleLocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.storyTitleLocal));
            param.Add(_baseRepository.PrepareCommand("@p_StoryDescription", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.storyDesc));
            param.Add(_baseRepository.PrepareCommand("@p_StoryDescriptionLocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.storyDescLocal));
            param.Add(_baseRepository.PrepareCommand("@p_Doc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.storyDoc));
            param.Add(_baseRepository.PrepareCommand("@p_DocLocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.storyDocLocal));
            param.Add(_baseRepository.PrepareCommand("@p_ModifiedBy", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnsuccessstoriesmastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteSuccessStoryMasterData(SuccessStoryMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_Id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.successStoryId));
            param.Add(_baseRepository.PrepareCommand("@p_isActive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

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
            param.Add(_baseRepository.PrepareCommand("@p_imgicon", NpgsqlTypes.NpgsqlDbType.Bytea, ParameterDirection.Input, obj.imageIcon));
            param.Add(_baseRepository.PrepareCommand("@p_description", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.description));
            param.Add(_baseRepository.PrepareCommand("@p_descriptionlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.descriptionLocal));
            param.Add(_baseRepository.PrepareCommand("@p_doc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.document));
            param.Add(_baseRepository.PrepareCommand("@p_doclocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.documentLocal));
            param.Add(_baseRepository.PrepareCommand("@p_linktext", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.linkText));
            param.Add(_baseRepository.PrepareCommand("@p_linktextlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.linkTextLocal));
            param.Add(_baseRepository.PrepareCommand("@p_CreatedBy", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));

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
            param.Add(_baseRepository.PrepareCommand("@p_imgicon", NpgsqlTypes.NpgsqlDbType.Bytea, ParameterDirection.Input, obj.imageIcon));
            param.Add(_baseRepository.PrepareCommand("@p_description", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.description));
            param.Add(_baseRepository.PrepareCommand("@p_descriptionlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.descriptionLocal));
            param.Add(_baseRepository.PrepareCommand("@p_doc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.document));
            param.Add(_baseRepository.PrepareCommand("@p_doclocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.documentLocal));
            param.Add(_baseRepository.PrepareCommand("@p_linktext", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.linkText));
            param.Add(_baseRepository.PrepareCommand("@p_linktextlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.linkTextLocal));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));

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
    }
}
