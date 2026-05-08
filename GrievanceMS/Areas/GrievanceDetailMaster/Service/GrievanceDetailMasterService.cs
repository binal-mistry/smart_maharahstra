using GrievanceMS.Areas.GrievanceDetailMaster.Interface;
using GrievanceMS.Areas.GrievanceDetailMaster.Models;
using MasterMS.Areas.Shared.Services;
using Npgsql;
using SmartMaharashtra.Business.Logger.ELK;
using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace GrievanceMS.Areas.GrievanceDetailMaster.Service
{
    public class GrievanceDetailMasterService : IGrievanceDetailMaster
    {
        string page = "GrievanceAppealService";
        ICustomLogger _customLogger;
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;

        public GrievanceDetailMasterService(ICustomLogger customLogger, IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList)
        {
            _customLogger = customLogger;
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
        }

        #region Grievance Detail Master
        public Result<string> GetGrievanceDetailMaster()
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_lang", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, ""));

            var resultList = _resultListDI.SelectResult("grievance.grievancedetailmastercrud", param);
            return resultList;
        }
        public Result<DataTable> AddGrievanceDetailMaster(GrievanceDetailMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_grievanceid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.grievanceid));
            param.Add(_baseRepository.PrepareCommand("@p_grievancetype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.grievancetype));
            param.Add(_baseRepository.PrepareCommand("@p_employeename", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.employeename));
            param.Add(_baseRepository.PrepareCommand("@p_employeenamelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.employeenamelocal));
            param.Add(_baseRepository.PrepareCommand("@p_designation", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.designation));
            param.Add(_baseRepository.PrepareCommand("@p_designationlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.designationlocal));
            param.Add(_baseRepository.PrepareCommand("@p_officername", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.officer));
            param.Add(_baseRepository.PrepareCommand("@p_officernamelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.officerlocal));
            param.Add(_baseRepository.PrepareCommand("@p_officerdesignation", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.officerdesignation));
            param.Add(_baseRepository.PrepareCommand("@p_officerdesignationlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.officerdesignationlocal));
            param.Add(_baseRepository.PrepareCommand("@p_mobileno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.mobileno));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, true));
            param.Add(_baseRepository.PrepareCommand("@p_createdby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_createdon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));
            param.Add(_baseRepository.PrepareCommand("@p_sequence", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.sequence));

            var resultList = _resultListDI.InsertUpdateResult("grievance.grievancedetailmastercrud", param);
            return resultList;
        }
        public Result<DataTable> UpdateGrievanceDetailMaster(GrievanceDetailMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_grievanceid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.grievanceid));
            param.Add(_baseRepository.PrepareCommand("@p_grievancetype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.grievancetype));
            param.Add(_baseRepository.PrepareCommand("@p_employeename", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.employeename));
            param.Add(_baseRepository.PrepareCommand("@p_employeenamelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.employeenamelocal));
            param.Add(_baseRepository.PrepareCommand("@p_designation", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.designation));
            param.Add(_baseRepository.PrepareCommand("@p_designationlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.designationlocal));
            param.Add(_baseRepository.PrepareCommand("@p_officername", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.officer));
            param.Add(_baseRepository.PrepareCommand("@p_officernamelocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.officerlocal));
            param.Add(_baseRepository.PrepareCommand("@p_officerdesignation", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.officerdesignation));
            param.Add(_baseRepository.PrepareCommand("@p_officerdesignationlocal", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.officerdesignationlocal));
            param.Add(_baseRepository.PrepareCommand("@p_mobileno", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.mobileno));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isactive));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedby", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userId));
            param.Add(_baseRepository.PrepareCommand("@p_modifiedon", NpgsqlTypes.NpgsqlDbType.Timestamp, ParameterDirection.Input, DateTime.Now));
            param.Add(_baseRepository.PrepareCommand("@p_sequence", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.sequence));
            param.Add(_baseRepository.PrepareCommand("@p_isenable", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, obj.isenable));

            var resultList = _resultListDI.InsertUpdateResult("grievance.grievancedetailmastercrud", param);
            return resultList;
        }
        public Result<DataTable> DeleteGrievanceDetailMaster(GrievanceDetailMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 3));
            param.Add(_baseRepository.PrepareCommand("@p_id", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.id));
            param.Add(_baseRepository.PrepareCommand("@p_isactive", NpgsqlTypes.NpgsqlDbType.Boolean, ParameterDirection.Input, false));

            var resultList = _resultListDI.InsertUpdateResult("grievance.grievancedetailmastercrud", param);
            return resultList;
        }

        public Result<string> GetGrievanceTabDetailMaster(GrievanceDetailMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 0));
            param.Add(_baseRepository.PrepareCommand("@p_lang", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.lang));
            param.Add(_baseRepository.PrepareCommand("@p_grievancetype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.grievancetype));

            var resultList = _resultListDI.SelectResult("grievance.grievancedetailmastercrud", param);
            return resultList;
        }

        public Result<string> GetGrievanceOrgList(GrievanceDetailMasterModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 4));
            param.Add(_baseRepository.PrepareCommand("@p_grievancetype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.grievancetype));

            var resultList = _resultListDI.SelectResult("grievance.grievancedetailmastercrud", param);
            return resultList;
        }

        public Result<string> GetGrievanceDashboardData(GrievanceDashboardDataModel obj)
        {
            var param = new List<NpgsqlParameter>();

            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.chk));
            if(!string.IsNullOrEmpty(obj.processflow))
                param.Add(_baseRepository.PrepareCommand("@p_processflow", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.processflow));
            if(obj.level != null && obj.level > 0 )
                param.Add(_baseRepository.PrepareCommand("@p_level", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.level));
            if (obj.diu != null && obj.diu > 0)
                param.Add(_baseRepository.PrepareCommand("@p_diu", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.diu));
            if (obj.nature != null && obj.nature > 0)
                param.Add(_baseRepository.PrepareCommand("@p_nature", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.nature));
            if (!string.IsNullOrEmpty(obj.residense))
                param.Add(_baseRepository.PrepareCommand("@p_residense", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.residense));

            var resultList = _resultListDI.SelectResult("grievance.fngetgrievancedashboarddata", param);
            return resultList;
        }

        #endregion
    }
}
