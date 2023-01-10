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
    }
}
