using MasterMS.Areas.Master.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Service
{
    public class AISqlValidationService
    {
        public AIReportDefinition Validate(AIReportDefinition definition)
        {
            if (definition == null)
            {
                throw new InvalidOperationException(
                    "The AI did not return a valid report definition.");
            }

            if (!string.Equals(
                definition.ReportType,
                "cbo_registration_summary",
                StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "This report type is not supported.");
            }

            var validated = new AIReportDefinition
            {
                ReportType = "cbo_registration_summary",
                Filters = new Dictionary<string, string>(
                    StringComparer.OrdinalIgnoreCase)
            };

            if (definition.Filters != null)
            {
                foreach (var filter in definition.Filters)
                {
                    if (!string.Equals(
                        filter.Key, "district",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        throw new InvalidOperationException(
                            "Unsupported report filter: " + filter.Key);
                    }

                    if (filter.Value != null &&
                        filter.Value.Length > 100)
                    {
                        throw new InvalidOperationException(
                            "District filter is too long.");
                    }

                    validated.Filters["district"] =
                        filter.Value == null
                            ? string.Empty
                            : filter.Value.Trim();
                }
            }

            return validated;
        }
    }
}
