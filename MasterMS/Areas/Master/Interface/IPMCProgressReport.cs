using MasterMS.Areas.Master.Models;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Interface
{
    public interface IPMCProgressReport
    {
        Result<string> GetPMCActvityList();
        Result<string> GetPMCWorkTypeList();
        Result<string> GetPMCActvityWiseWorkCompletionDetail(PMCProgressReportModel obj);
        Result<DataTable> SavePMCActvityWiseWorkCompletionDetail(PMCProgressReportModel obj);
        Result<string> GetPMCProgressReportList(PMCProgressReportModel obj);
        Result<DataTable> DeletePMCProgressReport(PMCProgressReportModel obj);
        Result<string> GetPMCWeeklyMarketList();
        Result<string> GetWeeklyMarketWorkCompletionDetails();
        Result<DataTable> SavePMCWeeklyMarketDetails(PMCWeeklyMarketModel obj);
        Result<string> GetPMCWeeklyMarketReportList(PMCWeeklyMarketModel obj);
        Result<DataTable> DeletePMCWeeklyMarketDetail(PMCWeeklyMarketModel obj);
        Result<string> GetCBOList();
        Result<DataTable> SaveCBoWiseWeeklyMarketDetails(PMCWeeklyMarketModel obj);
        Result<string> GetCBOWiseWeeklyMarketReportData(PMCWeeklyMarketModel obj);
        Result<DataTable> DeleteCBOWiseWeeklyMarketDetail(PMCWeeklyMarketModel obj);

        Result<string> GetMRLTestingCBOList();
        Result<DataTable> SaveMRLTestingData(MRLTestingModel obj);
        Result<string> GetMRLTestingData(MRLTestingModel obj);
        Result<DataTable> DeleteMRLTestingData(MRLTestingModel obj);
        Result<string> GetMRLTestingReportData(MRLTestingModel obj);
    }
}
