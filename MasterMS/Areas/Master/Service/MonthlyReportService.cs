using MasterMS.Areas.Master.Interface;
using MasterMS.Areas.Master.Models;
using MasterMS.Areas.Shared.Services;
using Npgsql;
using SmartMaharashtra.Business.Services.Repository;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Service
{
    public class MonthlyReportService : IMonthlyReport
    {
        private readonly INpgRepository _baseRepository;
        private readonly IResultListDI _resultListDI;

        public MonthlyReportService(IEnumerable<INpgRepository> baseRepository, IEnumerable<IResultListDI> resultList)
        {
            _baseRepository = baseRepository.ElementAt(0); // 0 for Report Database
            _resultListDI = resultList.ElementAt(0); // 0 for Report Database
        }

        public Result<DataTable> SaveMonthlyReport(MonthlyReportModel monthlyReportModel)
        {
            var resultList = new Result<DataTable>();
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.Input, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 1));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, monthlyReportModel.userid));
            param.Add(_baseRepository.PrepareCommand("@p_monthlytype", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, monthlyReportModel.monthlytype));
            param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, monthlyReportModel.year.ToString()));
            param.Add(_baseRepository.PrepareCommand("@p_role", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, monthlyReportModel.role));
            param.Add(_baseRepository.PrepareCommand("@p_district", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, monthlyReportModel.district));
            if(monthlyReportModel.districtid > 0)
                param.Add(_baseRepository.PrepareCommand("@p_districtid", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, monthlyReportModel.districtid));
            if (monthlyReportModel.april != null)
                param.Add(_baseRepository.PrepareCommand("@p_april", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, monthlyReportModel.april));
            if (monthlyReportModel.may != null)
                param.Add(_baseRepository.PrepareCommand("@p_may", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, monthlyReportModel.may));
            if (monthlyReportModel.june != null)
                param.Add(_baseRepository.PrepareCommand("@p_june", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, monthlyReportModel.june));
            if (monthlyReportModel.july != null)
                param.Add(_baseRepository.PrepareCommand("@p_july", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, monthlyReportModel.july));
            if (monthlyReportModel.august != null)
                param.Add(_baseRepository.PrepareCommand("@p_august", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, monthlyReportModel.august));
            if (monthlyReportModel.september != null)
                param.Add(_baseRepository.PrepareCommand("@p_september", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, monthlyReportModel.september));
            if (monthlyReportModel.october != null)
                param.Add(_baseRepository.PrepareCommand("@p_october", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, monthlyReportModel.october));
            if (monthlyReportModel.november != null)
                param.Add(_baseRepository.PrepareCommand("@p_november", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, monthlyReportModel.november));
            if (monthlyReportModel.december != null)
                param.Add(_baseRepository.PrepareCommand("@p_december", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, monthlyReportModel.december));
            if (monthlyReportModel.january != null)
                param.Add(_baseRepository.PrepareCommand("@p_january", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, monthlyReportModel.january));
            if (monthlyReportModel.february != null)
                param.Add(_baseRepository.PrepareCommand("@p_february", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, monthlyReportModel.february));
            if (monthlyReportModel.march != null)
                param.Add(_baseRepository.PrepareCommand("@p_march", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, monthlyReportModel.march));

            resultList = _resultListDI.InsertUpdateResult("masterms.fnmonthlyreportdetails", param);

            return resultList;
        }

        public Result<string> GetMonthlyReportData(MonthlyReportModel monthlyReportModel)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, 2));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, monthlyReportModel.userid));
            param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, monthlyReportModel.year.ToString()));
            var resultList = _resultListDI.SelectResult("masterms.fnmonthlyreportdetails", param);
            return resultList;
        }
        
        public Result<string> GetMonthlyTimeSheetData(MonthlyReportModel monthlyReportModel)
        {
            var param = new List<NpgsqlParameter>();
            param.Add(_baseRepository.PrepareCommand("@ref1", NpgsqlTypes.NpgsqlDbType.Refcursor, ParameterDirection.InputOutput, "ref1"));
            param.Add(_baseRepository.PrepareCommand("@p_chk", NpgsqlTypes.NpgsqlDbType.Integer, ParameterDirection.Input, monthlyReportModel.check ));
            param.Add(_baseRepository.PrepareCommand("@p_userid", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, monthlyReportModel.userid));
            param.Add(_baseRepository.PrepareCommand("@p_year", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, monthlyReportModel.year.ToString()));
            param.Add(_baseRepository.PrepareCommand("@p_loginuserdistrictlist", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, monthlyReportModel.loginuserdistrictlist));
            param.Add(_baseRepository.PrepareCommand("@p_role", NpgsqlTypes.NpgsqlDbType.Text, ParameterDirection.Input, monthlyReportModel.role));
            var resultList = _resultListDI.SelectResult("masterms.fnmonthlyreportdetails", param);
            return resultList;
        }
    }
}
