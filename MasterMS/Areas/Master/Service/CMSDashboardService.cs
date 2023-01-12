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
            param.Add(_baseRepository.PrepareCommand("@p_img", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.banneimage));
            param.Add(_baseRepository.PrepareCommand("@p_imglocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.bannerimagelocal));
            param.Add(_baseRepository.PrepareCommand("@p_imgtitle", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.imagetitle));
            param.Add(_baseRepository.PrepareCommand("@p_imgtitlelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.imagetitlelocal));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.userId));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnbannermastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateBannerMasterData(BannerMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.banneId));
            param.Add(_baseRepository.PrepareCommand("@p_img", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.banneimage));
            param.Add(_baseRepository.PrepareCommand("@p_imglocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.bannerimagelocal));
            param.Add(_baseRepository.PrepareCommand("@p_imgtitle", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.imagetitle));
            param.Add(_baseRepository.PrepareCommand("@p_imgtitlelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.imagetitlelocal));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.userId));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnbannermastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteBannerMasterData(BannerMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.banneId));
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
            param.Add(_baseRepository.PrepareCommand("@p_Img", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.valueChainImage));
            param.Add(_baseRepository.PrepareCommand("@p_ImgLocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.valueChainImageLocal));
            param.Add(_baseRepository.PrepareCommand("@p_Title", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.title));
            param.Add(_baseRepository.PrepareCommand("@p_TitleLocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.titleLocal));
            param.Add(_baseRepository.PrepareCommand("@p_Description", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.description));
            param.Add(_baseRepository.PrepareCommand("@p_DescriptionLocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.descriptionLocal));
            param.Add(_baseRepository.PrepareCommand("@p_CreatedBy", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.userId));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnvaluechainmastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateValueChainMasterData(ValueChainMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.valuechainId));
            param.Add(_baseRepository.PrepareCommand("@p_Img", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.valueChainImage));
            param.Add(_baseRepository.PrepareCommand("@p_ImgLocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.valueChainImageLocal));
            param.Add(_baseRepository.PrepareCommand("@p_Title", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.title));
            param.Add(_baseRepository.PrepareCommand("@p_TitleLocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.titleLocal));
            param.Add(_baseRepository.PrepareCommand("@p_Description", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.description));
            param.Add(_baseRepository.PrepareCommand("@p_DescriptionLocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.descriptionLocal));
            param.Add(_baseRepository.PrepareCommand("@p_ModifiedBy", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.userId));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnvaluechainmastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteValueChainMasterData(ValueChainMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_Id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.valuechainId));
            param.Add(_baseRepository.PrepareCommand("@p_isActive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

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
            param.Add(_baseRepository.PrepareCommand("@p_CreatedBy", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.userId));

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
            param.Add(_baseRepository.PrepareCommand("@p_ModifiedBy", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.userId));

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
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.userId));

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

        #region Footer Master Data for FooterLocationandFollowOnMaster, ContactDetailsMaster
        public Result<string> FetchMediaLinkDetails(MediaLinkModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));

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
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));

            var resultList = _resultListDI.SelectResult("masterms.fneventmastercrud", param);
            return resultList;
        }
        public Result<DataTable> AddEventDetails(EventMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_datetime", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, obj.datetime));
            param.Add(_baseRepository.PrepareCommand("@p_datetimelocal", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, obj.datetimelocal));
            param.Add(_baseRepository.PrepareCommand("@p_title", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.title));
            param.Add(_baseRepository.PrepareCommand("@p_titlelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.titlelocal));
            param.Add(_baseRepository.PrepareCommand("@p_venue", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.venue));
            param.Add(_baseRepository.PrepareCommand("@p_venuelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.venuelocal));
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
            param.Add(_baseRepository.PrepareCommand("@p_datetime", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, obj.datetime));
            param.Add(_baseRepository.PrepareCommand("@p_datetimelocal", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, obj.datetimelocal));
            param.Add(_baseRepository.PrepareCommand("@p_title", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.title));
            param.Add(_baseRepository.PrepareCommand("@p_titlelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.titlelocal));
            param.Add(_baseRepository.PrepareCommand("@p_venue", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.venue));
            param.Add(_baseRepository.PrepareCommand("@p_venuelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.venuelocal));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));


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
        public Result<string> FetchTenderDetails(TenderMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));

            var resultList = _resultListDI.SelectResult("masterms.fntendermastercrud", param);
            return resultList;
        }
        public Result<DataTable> AddTenderDetails(TenderMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_datetime", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.datetime)));
            param.Add(_baseRepository.PrepareCommand("@p_datetimelocal", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.datetimelocal)));
            param.Add(_baseRepository.PrepareCommand("@p_title", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.title));
            param.Add(_baseRepository.PrepareCommand("@p_titlelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.titlelocal));
            param.Add(_baseRepository.PrepareCommand("@p_description", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.description));
            param.Add(_baseRepository.PrepareCommand("@p_descriptionlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.descriptionlocal));
            param.Add(_baseRepository.PrepareCommand("@p_doc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.doc));
            param.Add(_baseRepository.PrepareCommand("@p_doclocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.doclocal));
            param.Add(_baseRepository.PrepareCommand("@p_estimatedcost", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.estimatedcost));
            param.Add(_baseRepository.PrepareCommand("@p_estimatedcostlocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.estimatedcostlocal));
            param.Add(_baseRepository.PrepareCommand("@p_closedatetime", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.closedatetime)));
            param.Add(_baseRepository.PrepareCommand("@p_closedatetimelocal", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.closedatetimelocal)));
            param.Add(_baseRepository.PrepareCommand("@p_linktext", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.linktext));
            param.Add(_baseRepository.PrepareCommand("@p_linktextlocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.linktextlocal));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));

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
            param.Add(_baseRepository.PrepareCommand("@p_datetimelocal", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.datetimelocal)));
            param.Add(_baseRepository.PrepareCommand("@p_title", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.title));
            param.Add(_baseRepository.PrepareCommand("@p_titlelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.titlelocal));
            param.Add(_baseRepository.PrepareCommand("@p_description", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.description));
            param.Add(_baseRepository.PrepareCommand("@p_descriptionlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.descriptionlocal));
            param.Add(_baseRepository.PrepareCommand("@p_doc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.doc));
            param.Add(_baseRepository.PrepareCommand("@p_doclocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.doclocal));
            param.Add(_baseRepository.PrepareCommand("@p_estimatedcost", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.estimatedcost));
            param.Add(_baseRepository.PrepareCommand("@p_estimatedcostlocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.estimatedcostlocal));
            param.Add(_baseRepository.PrepareCommand("@p_closedatetime", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.closedatetime)));
            param.Add(_baseRepository.PrepareCommand("@p_closedatetimelocal", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.closedatetimelocal)));
            param.Add(_baseRepository.PrepareCommand("@p_linktext", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.linktext));
            param.Add(_baseRepository.PrepareCommand("@p_linktextlocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.linktextlocal));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));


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
        #endregion

        #region News letter Master Data
        public Result<string> FetchNewsletterDetails(NewsletterMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));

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
            param.Add(_baseRepository.PrepareCommand("@p_img", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.img));
            param.Add(_baseRepository.PrepareCommand("@p_imglocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.imglocal));
            param.Add(_baseRepository.PrepareCommand("@p_datetime", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.datetime)));
            param.Add(_baseRepository.PrepareCommand("@p_datetimelocal", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.datetimelocal)));
            param.Add(_baseRepository.PrepareCommand("@p_title", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.title));
            param.Add(_baseRepository.PrepareCommand("@p_titlelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.titlelocal));
            param.Add(_baseRepository.PrepareCommand("@p_description", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.description));
            param.Add(_baseRepository.PrepareCommand("@p_descriptionlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.descriptionlocal));
            param.Add(_baseRepository.PrepareCommand("@p_docupload", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.docupload));
            param.Add(_baseRepository.PrepareCommand("@p_docuploadlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.docuploadlocal));
            param.Add(_baseRepository.PrepareCommand("@p_linktext", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.title));
            param.Add(_baseRepository.PrepareCommand("@p_linktextlocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.titlelocal));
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
            param.Add(_baseRepository.PrepareCommand("@p_img", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.img));
            param.Add(_baseRepository.PrepareCommand("@p_imglocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.imglocal));
            param.Add(_baseRepository.PrepareCommand("@p_datetime", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.datetime)));
            param.Add(_baseRepository.PrepareCommand("@p_datetimelocal", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, Convert.ToDateTime(obj.datetimelocal)));
            param.Add(_baseRepository.PrepareCommand("@p_title", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.title));
            param.Add(_baseRepository.PrepareCommand("@p_titlelocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.titlelocal));
            param.Add(_baseRepository.PrepareCommand("@p_description", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.description));
            param.Add(_baseRepository.PrepareCommand("@p_descriptionlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.descriptionlocal));
            param.Add(_baseRepository.PrepareCommand("@p_docupload", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.docupload));
            param.Add(_baseRepository.PrepareCommand("@p_docuploadlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.docuploadlocal));
            param.Add(_baseRepository.PrepareCommand("@p_linktext", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.title));
            param.Add(_baseRepository.PrepareCommand("@p_linktextlocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.titlelocal));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));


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


    }
}
