using MasterMS.Areas.Master.Models;
using Npgsql;
using SmartMaharashtra.Business.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Service
{
    public class AIReportQueryService
    {
        private readonly string _connectionString;
        private readonly AISqlValidationService _validator;

        public AIReportQueryService(AISqlValidationService validator)
        {
            _connectionString =
                Constant.siteConfiguration.ConnectionMaster;

            _validator = validator;

            if (string.IsNullOrWhiteSpace(_connectionString))
                throw new InvalidOperationException("Reporting database connection is missing.");
        }

        public async Task<List<Dictionary<string, object>>>
            ExecuteDynamicQueryAsync(AIReportDefinition definition)
        {
            _validator.Validate(definition);

            var aliases = new Dictionary<string, string>(
                StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < definition.Tables.Count; i++)
                aliases.Add(definition.Tables[i], "t" + i);

            Func<string, string> quoteColumn = reference =>
            {
                string[] parts = reference.Split('.');
                string table = parts[0] + "." + parts[1];

                return aliases[table] + ".\"" + parts[2] + "\"";
            };

            var selectParts = new List<string>();

            foreach (var column in definition.Columns)
            {
                string outputName = column.Split('.').Last();

                selectParts.Add(
                    quoteColumn(column) + " AS \"" + outputName + "\"");
            }

            foreach (var aggregate in definition.Aggregates)
            {
                string expression = aggregate.Column == "*"
                    ? "*"
                    : quoteColumn(aggregate.Column);

                if (aggregate.Distinct)
                    expression = "DISTINCT " + expression;

                selectParts.Add(
                    aggregate.Function.ToUpperInvariant() +
                    "(" + expression + ") AS \"" +
                    aggregate.Alias + "\"");
            }

            var sql = new StringBuilder();

            sql.Append("SELECT ");
            sql.Append(string.Join(", ", selectParts));

            string firstTable = definition.Tables[0];
            string[] firstParts = firstTable.Split('.');

            sql.Append(
                " FROM \"" + firstParts[0] + "\".\"" +
                firstParts[1] + "\" AS " + aliases[firstTable]);

            var connected = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase)
            {
                firstTable
            };

            foreach (var join in definition.Joins)
            {
                string newTable;

                if (connected.Contains(join.LeftTable) &&
                    !connected.Contains(join.RightTable))
                    newTable = join.RightTable;
                else if (connected.Contains(join.RightTable) &&
                         !connected.Contains(join.LeftTable))
                    newTable = join.LeftTable;
                else
                    throw new InvalidOperationException(
                        "Invalid join order.");

                string[] tableParts = newTable.Split('.');

                sql.Append(
                    " " + join.JoinType.ToUpperInvariant() +
                    " JOIN \"" + tableParts[0] + "\".\"" +
                    tableParts[1] + "\" AS " + aliases[newTable]);

                sql.Append(
                    " ON " +
                    quoteColumn(join.LeftTable + "." + join.LeftColumn) +
                    " = " +
                    quoteColumn(join.RightTable + "." + join.RightColumn));

                connected.Add(newTable);
            }

            using (var connection = new NpgsqlConnection(_connectionString))
            using (var command = new NpgsqlCommand())
            {
                command.Connection = connection;
                command.CommandTimeout = 30;

                var conditions = new List<string>();
                int index = 0;

                foreach (var filter in definition.Filters)
                {
                    string columnExpression = quoteColumn(filter.Key);

                    if (filter.Value == null)                    {
                        conditions.Add(columnExpression + " IS NULL");
                        continue;
                    }

                    string parameterName = "@p" + index++;

                    conditions.Add(
                        columnExpression + "::text = " + parameterName);

                    command.Parameters.AddWithValue(
                        parameterName,
                        filter.Value);
                }

                if (conditions.Count > 0)
                    sql.Append(" WHERE " + string.Join(" AND ", conditions));

                if (definition.GroupBy.Count > 0)
                {
                    sql.Append(" GROUP BY ");
                    sql.Append(string.Join(", ",
                        definition.GroupBy.Select(quoteColumn)));
                }

                if (definition.OrderBy.Count > 0)
                {
                    var orderParts = new List<string>();

                    foreach (var order in definition.OrderBy)
                    {
                        bool isAggregate = definition.Aggregates.Any(a =>
                            string.Equals(
                                a.Alias, order.Column,
                                StringComparison.OrdinalIgnoreCase));

                        string expression = isAggregate
                            ? "\"" + order.Column + "\""
                            : quoteColumn(order.Column);

                        orderParts.Add(
                            expression + " " +
                            order.Direction.ToUpperInvariant());
                    }

                    sql.Append(" ORDER BY ");
                    sql.Append(string.Join(", ", orderParts));
                }

                //sql.Append(" LIMIT 1000");
                command.CommandText = sql.ToString();

                await connection.OpenAsync();

                var rows = new List<Dictionary<string, object>>();

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var row = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);

                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            row[reader.GetName(i)] =
                                reader.IsDBNull(i)
                                    ? null
                                    : reader.GetValue(i);
                        }

                        rows.Add(row);
                    }
                }

                return rows;
            }
        }
    }
}
