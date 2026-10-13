using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Service
{
    public class AIDatabaseSchemaService
    {
        public string GetAllowedSchema()
        {
            return @"
Approved report:
- Report type: cbo_registration_summary
- Table: cbo.cboregistrationusermaster
- Known columns:
  - cbocode
  - district
  - village
  - taluka
  - userid
  - username
  - contactno

Allowed report:
- Count distinct CBO codes grouped by district.
- Optionally filter by district.

Rules:
- Return only JSON.
- Do not return SQL.
- Do not invent report types or columns.
- Do not perform INSERT, UPDATE, DELETE, or DDL operations.

Expected JSON format:
{
  ""reportType"": ""cbo_registration_summary"",
  ""filters"": {
    ""district"": """"
  }
}
";
        }
    }
}

