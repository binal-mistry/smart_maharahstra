using CBOModule.Areas.CBO.Models;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Interface
{
    public interface ICBOAPIList
    {
        Result<string> GenerateUniqueCBOCOde(CBOAPIModel obj);
        Result<DataTable> InsertCBOFormatOneDetails(CBOAPIModel obj);
    }
}
