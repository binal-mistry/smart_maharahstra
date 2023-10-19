using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace AgriDataConnectModuleAPI.Interface
{
    public interface IAgriDataConnectModule
    {
        Result<string> GetInputtypeDetails(SchemeDesignModel obj);
        Result<string> GetSchemeDesignmasterDetails(SchemeDesignModel obj);
        Result<DataTable> AddUpdateSchemeDesign(SchemeDesignModel obj);
    }
}
