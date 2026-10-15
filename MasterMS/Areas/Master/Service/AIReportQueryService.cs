using Microsoft.Extensions.Configuration;
using Npgsql;
using SmartMaharashtra.Business.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Service
{
    public class AIReportQueryService
    {
        private readonly string _connectionString;

        public AIReportQueryService(IConfiguration configuration)
        {
            _connectionString = Constant.siteConfiguration.ConnectionMaster;
              

            if (string.IsNullOrWhiteSpace(_connectionString))
            {
                throw new InvalidOperationException(
                    "ReportingDatabase connection string is missing.");
            }
        }

        public async Task<List<Dictionary<string, object>>>
            GetCboRegistrationSummaryAsync(string district)
        {
            var rows = new List<Dictionary<string, object>>();

            const string sql = @"
                SELECT
                    COALESCE(district::text, 'Unknown') AS district,
                    COUNT(DISTINCT cbocode)::int AS registeredcount
                FROM cbo.cboregistrationuserdetails
                WHERE (
                    @district = ''
                    OR district::text = @district
                )
                GROUP BY district
                ORDER BY district
                LIMIT 500;";

            using (var connection =
                new NpgsqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                using (var command =
                    new NpgsqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue(
                        "district",
                        district ?? string.Empty);

                    command.CommandTimeout = 30;

                    using (var reader =
                        await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var row =
                                new Dictionary<string, object>(
                                    StringComparer.OrdinalIgnoreCase);

                            row["district"] =
                                reader.IsDBNull(0)
                                    ? "Unknown"
                                    : reader.GetValue(0);

                            row["registeredCount"] =
                                reader.IsDBNull(1)
                                    ? 0
                                    : reader.GetValue(1);

                            rows.Add(row);
                        }
                    }
                }
            }

            return rows;
        }
    }
}
