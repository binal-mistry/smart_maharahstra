using GrievanceMS.Areas.AdminGrievance.Interface;
using GrievanceMS.Areas.AdminGrievance.Models;
using MasterMS.Areas.Shared.Services;
using Npgsql;
using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using static GrievanceMS.Areas.Classes.CommonModels;

namespace GrievanceMS.Areas.AdminGrievance.Service
{
    public class GrievanceAdminPanelService : IGrievanceAdminPanel
    {
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;

        public GrievanceAdminPanelService(IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList)
        {
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
        }

        public Result<string> GetUserwiseGrievanceList(CommonGetListModel obj)
        {
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

                resultList = _resultListDI.SelectResult("Grievance.FnGetGrievanceDetailList", param);
            }
            catch (Exception ex)
            {
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }
        
        public Result<string> GetAssignedGrievanceCount(CommonGetListModel obj)
        {
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));

                resultList = _resultListDI.SelectResult("Grievance.FnGetGrievanceDetailCount", param);
            }
            catch (Exception ex)
            {
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<string> GetGrievanceHistoryLog(CommonGetListModel obj)
        {
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<string>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.userid));
                param.Add(_baseRepository.PrepareCommand("@p_grievanceid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.grievanceid));

                resultList = _resultListDI.SelectResult("Grievance.FnGetGrievanceHistoryLog", param);
            }
            catch (Exception ex)
            {
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }

        public Result<DataTable> UpdateGrievanceStatus(UpdateGrievanceStatusModel obj)
        {
            var param = new List<NpgsqlParameter>();
            var resultList = new Result<DataTable>();
            try
            {
                param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
                param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.check));
                param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.UserId));
                param.Add(_baseRepository.PrepareCommand("@p_grievanceid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.GrievanceID));
                param.Add(_baseRepository.PrepareCommand("@p_statusid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.StatusId));
                param.Add(_baseRepository.PrepareCommand("@p_remarks", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Remarks));
                if(obj.DistrictId != 0)
                    param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, obj.DistrictId));

                if (!string.IsNullOrEmpty(obj.ExpertUserId))
                    param.Add(_baseRepository.PrepareCommand("@p_expertuserid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.ExpertUserId));

                if (!string.IsNullOrEmpty(obj.Attachment))
                    param.Add(_baseRepository.PrepareCommand("@p_attachments", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, obj.Attachment));

                resultList = _resultListDI.InsertUpdateResult("Grievance.FnUpdateGrievanceStatus", param);
            }
            catch (Exception ex)
            {
                resultList.Message = ex.Message;
                return resultList;
            }
            return resultList;
        }
    }
}
