using MasterMS.Areas.Master.Models;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Interface
{
    public interface ICMSMenuContent
    {
        Result<DataTable> AddMouDetails(MouMasterModel obj);
        Result<string> GetMouMasterDetails();
        Result<string> getAllMouType();


        #region Work With US
        Result<string> FetchWorkWithUsCategory();
        Result<string> FetchWorkWithUsDetails(WorkWithUsMasterModel obj);
        Result<DataTable> AddWorkWithUsDetails(WorkWithUsMasterModel obj);
        Result<DataTable> UpdateWorkWithUsDetails(WorkWithUsMasterModel obj);
        Result<DataTable> DeleteWorkWithUsDetails(WorkWithUsMasterModel obj);

        #endregion
    }
}
