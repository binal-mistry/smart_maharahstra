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
        Result<string> GetSchemetemplteDesignmasterDetails(SchemeDesignModel obj);
        Result<DataTable> DeleteSchemetemplteDesignmasterDetails(SchemeDesignModel obj);
        Result<string> GetSchemetemDistrictList(SchemeDesignModel obj);
        Result<DataTable> AddUpdateSchemeDesign(SchemeDesignModel obj);
        Result<DataTable> DeleteSchemeDesign(SchemeDesignModel obj);

        Result<string> GetSchemeDesignedTemplateDetails(SchemeDesignModel obj);

        Result<string> GetSchemeDesignedTemplateData(SchemeDesignModel obj);

        Result<DataTable> AddUpdateSchemeTemplatedata(SchemeTemplatedataModel obj);

        Result<string> GetSchemeMasterDetails(SchemeModel obj);

        Result<string> GetSchemeDesignMasterList(SchemeModel obj);
        Result<DataTable> AddUpdateSchemeMasterDetails(SchemeModel obj);
        Result<DataTable> DeleteSchemeMasterDetails(SchemeModel obj);
    }
}
