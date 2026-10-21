using MasterMS.Areas.Master.Interface;
using MasterMS.Areas.Master.Models;
using MasterMS.Areas.Shared.Services;
using Microsoft.AspNetCore.Hosting;
using Newtonsoft.Json;
using Npgsql;
using NpgsqlTypes;
using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using SmartMaharashtra.Database.Domain;

namespace MasterMS.Areas.Master.Service
{
    public class CMSMenuContentService : ICMSMenuContent
    {
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;
        private IHostingEnvironment _hostingEnvironment;
        public CMSMenuContentService(IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList, IHostingEnvironment environment)
        {
            _baseRepository = baseRepository.ElementAt(0);
            _resultListDI = resultList.ElementAt(0);
            _hostingEnvironment = environment;
        }

        public Result<DataTable> AddMouDetails(MouMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@datajson_moudetails", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj)));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnmoumastercrud", param);
            return resultList;
        }

        public Result<string> GetMouMasterDetails()
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));

            var resultList = _resultListDI.SelectResult("masterms.fngetmoumasterdetails", param);
            return resultList;
        }

        public Result<string> getAllMouType()
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));

            var resultList = _resultListDI.SelectResult("masterms.fngetmoumasterdetails", param);
            return resultList;
        }

        public Result<DataTable> DeleteMouDetails(MouMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@datajson_moudetails", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj)));
            var resultList = _resultListDI.InsertUpdateResult("masterms.fnmoumastercrud", param);
            return resultList;
        }

        public Result<DataTable> UpdateMouDetails(MouMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@datajson_moudetails", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj)));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnmoumastercrud", param);
            return resultList;
        }

        public Result<string> GetMouMasterDetailById(int id)
        {
            var results = new Result<string>();
            var param = new List<NpgsqlParameter>();
            var modelData = new List<MouMasterModel>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, id));

            var resultList = _resultListDI.SelectResult("masterms.fngetmoumasterdetails", param);

            //foreach(var data in JsonConvert.DeserializeObject<List<MouMasterModel>>(resultList.Data))
            //{
            //   data.documenturl = Path.Combine(_hostingEnvironment.WebRootPath, "CMSAttachments",c);
            //    modelData.Add(data);
            //}
            results.Data = resultList.Data;
            results.Message = resultList.Message;
            results.Exception = resultList.Exception;
            results.IsSuccess = resultList.IsSuccess;
            return results;
        }




        #region Work With Us CMS Master
        public Result<string> FetchWorkWithUsCategory()
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));

            var resultList = _resultListDI.SelectResult("masterms.fngetworkwithuscategorymaster", param);
            return resultList;
        }

        public Result<string> FetchWorkWithUsDetails(WorkWithUsMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));

            var resultList = _resultListDI.SelectResult("masterms.fnworkwithuscmsmastercrud", param);
            return resultList;
        }

        public Result<DataTable> AddWorkWithUsDetails(WorkWithUsMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));

            param.Add(_baseRepository.PrepareCommand("@p_perticular", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.perticular));
            param.Add(_baseRepository.PrepareCommand("@p_perticularlocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.perticularLocal));

            param.Add(_baseRepository.PrepareCommand("@p_doc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.docupload));
            param.Add(_baseRepository.PrepareCommand("@p_doclocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.docuploadlocal));

            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));

            if (obj.categoryId != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_categoryid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.categoryId));
            }

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnworkwithuscmsmastercrud", param);
            return resultList;
        }

        public Result<DataTable> UpdateWorkWithUsDetails(WorkWithUsMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));

            param.Add(_baseRepository.PrepareCommand("@p_perticular", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.perticular));
            param.Add(_baseRepository.PrepareCommand("@p_perticularlocal", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.perticularLocal));

            if (obj.docupload != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_doc", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.docupload));
            }
            if (obj.docuploadlocal != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_doclocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.docuploadlocal));
            }

            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Varchar, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));
            param.Add(_baseRepository.PrepareCommand("@p_isenable", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isenable));

            if (obj.categoryId != null)
            {
                param.Add(_baseRepository.PrepareCommand("@p_categoryid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.categoryId));
            }

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnworkwithuscmsmastercrud", param);
            return resultList;
        }

        public Result<DataTable> DeleteWorkWithUsDetails(WorkWithUsMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnworkwithuscmsmastercrud", param);
            return resultList;
        }

        public Result<string> GetProjectDocumentDetails()
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));

            var resultList = _resultListDI.SelectResult("masterms.fngetprojectdocumentdetails", param);
            return resultList;
        }

        public Result<DataTable> AddProjectDocumentDetails(ProjectDocumentModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@datajson_projectdocumentdetails", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj)));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnprojectdocumentcrud", param);
            return resultList;
        }

        public Result<DataTable> UpdateProjectDocumentDetails(ProjectDocumentModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@datajson_projectdocumentdetails", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj)));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fnprojectdocumentcrud", param);
            return resultList;
        }

        public Result<DataTable> DeleteProjectDocumentDetails(ProjectDocumentModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@datajson_projectdocumentdetails", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj)));
            var resultList = _resultListDI.InsertUpdateResult("masterms.fnprojectdocumentcrud", param);
            return resultList;
        }

        public Result<string> GetGeneralPublicationDetails(GeneralPublicationMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            if(!string.IsNullOrEmpty(obj.userId))
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));

            var resultList = _resultListDI.SelectResult("masterms.fngetgeneralpublicationdetails", param);
            return resultList;
        }

        public Result<DataTable> AddGeneralPublicationDetails(GeneralPublicationMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@datajson_generalpublicationdetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj)));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fngeneralpublicationcrud", param);
            return resultList;
        }

        public Result<DataTable> UpdateGeneralPublicationDetails(GeneralPublicationMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@datajson_generalpublicationdetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj)));

            var resultList = _resultListDI.InsertUpdateResult("masterms.fngeneralpublicationcrud", param);
            return resultList;
        }

        public Result<DataTable> DeleteGeneralPublicationDetails(GeneralPublicationMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@datajson_generalpublicationdetail", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, JsonConvert.SerializeObject(obj)));
            var resultList = _resultListDI.InsertUpdateResult("masterms.fngeneralpublicationcrud", param);
            return resultList;
        }

        #endregion
       
    }
}
