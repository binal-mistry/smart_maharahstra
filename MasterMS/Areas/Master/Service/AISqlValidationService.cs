using MasterMS.Areas.Master.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace MasterMS.Areas.Master.Service
{
    public class AISqlValidationService
    {
        private readonly AIDatabaseSchemaService _schema;

        public AISqlValidationService(AIDatabaseSchemaService schema)
        {
            _schema = schema;
        }

        public AIReportDefinition Validate(AIReportDefinition definition)
        {
            if (definition == null)
                throw new InvalidOperationException(
                    "The AI did not return a report definition.");

            if (!string.Equals(
                definition.ReportType,
                "dynamic",
                StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException(
                    "Unsupported report type: " + definition.ReportType);

            //if (definition.Tables == null ||
            //    definition.Tables.Count == 0 ||
            //    definition.Tables.Count > 5)
            //    throw new InvalidOperationException(
            //        "Select between 1 and 5 approved tables.");

            if (definition.Tables.Any(string.IsNullOrWhiteSpace))
                throw new InvalidOperationException(
                    "Table names cannot be empty.");

            if (definition.Tables.Distinct(
                StringComparer.OrdinalIgnoreCase).Count()
                != definition.Tables.Count)
                throw new InvalidOperationException(
                    "Duplicate tables are not allowed.");

            foreach (var table in definition.Tables)
            {
                if (!_schema.IsAllowedTable(table))
                    throw new InvalidOperationException(
                        "Table is not approved: " + table);
            }

            if (definition.Columns == null)
                definition.Columns = new List<string>();

            if (definition.Aggregates == null)
                definition.Aggregates = new List<AIReportAggregate>();

            if (definition.Filters == null)
                definition.Filters = new Dictionary<string, string>();

            if (definition.GroupBy == null)
                definition.GroupBy = new List<string>();

            if (definition.OrderBy == null)
                definition.OrderBy = new List<AIReportOrderBy>();

            if (definition.Joins == null)
                definition.Joins = new List<AIReportJoin>();

            if (definition.Columns.Count +
                definition.Aggregates.Count == 0)
                throw new InvalidOperationException(
                    "No report columns were selected.");

            if (definition.Columns.Count +
                definition.Aggregates.Count > 30)
                throw new InvalidOperationException(
                    "Too many output columns.");

            // Validate selected columns.
            foreach (var column in definition.Columns)
                ValidateColumn(definition, column);

            // Validate GROUP BY columns.
            foreach (var column in definition.GroupBy)
                ValidateColumn(definition, column);

            // Validate filters.
            foreach (var filter in definition.Filters)
            {
                ValidateColumn(definition, filter.Key);

                if (filter.Value != null &&
                    filter.Value.Length > 500)
                    throw new InvalidOperationException(
                        "Filter value is too long.");
            }

            // Validate aggregate functions and aliases.
            var aliases = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

            foreach (var aggregate in definition.Aggregates)
            {
                if (aggregate == null)
                    throw new InvalidOperationException(
                        "Invalid aggregate.");

                string function =
                    aggregate.Function?.ToUpperInvariant();

                if (!new[] { "COUNT", "SUM", "AVG", "MIN", "MAX" }
                    .Contains(function))
                    throw new InvalidOperationException(
                        "Unsupported aggregate function.");

                if (aggregate.Column == "*")
                {
                    if (function != "COUNT" || aggregate.Distinct)
                        throw new InvalidOperationException(
                            "Only COUNT(*) is allowed for wildcard aggregates.");
                }
                else
                {
                    ValidateColumn(definition, aggregate.Column);
                }

                if (string.IsNullOrWhiteSpace(aggregate.Alias) ||
                    !Regex.IsMatch(
                        aggregate.Alias,
                        @"^[A-Za-z_][A-Za-z0-9_]{0,62}$"))
                    throw new InvalidOperationException(
                        "Invalid aggregate alias.");

                if (!aliases.Add(aggregate.Alias))
                    throw new InvalidOperationException(
                        "Duplicate aggregate alias.");
            }

            // Prevent duplicate output column names.
            var outputNames = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

            foreach (var column in definition.Columns)
            {
                string outputName = column.Split('.').Last();

                if (!outputNames.Add(outputName))
                    throw new InvalidOperationException(
                        "Duplicate output column: " + outputName);
            }

            foreach (var aggregate in definition.Aggregates)
            {
                if (!outputNames.Add(aggregate.Alias))
                    throw new InvalidOperationException(
                        "Duplicate output column: " + aggregate.Alias);
            }

            // Every selected non-aggregate column must be grouped
            // when the report uses aggregate functions.
            bool hasAggregates = definition.Aggregates.Count > 0;

            if (hasAggregates)
            {
                foreach (var column in definition.Columns)
                {
                    if (!definition.GroupBy.Contains(
                        column,
                        StringComparer.OrdinalIgnoreCase))
                        throw new InvalidOperationException(
                            "Every selected non-aggregate column must be in GROUP BY.");
                }
            }

            // Validate sorting.
            foreach (var order in definition.OrderBy)
            {
                if (order == null)
                    throw new InvalidOperationException(
                        "Invalid sorting definition.");

                string direction = order.Direction?.ToUpperInvariant();

                if (direction != "ASC" && direction != "DESC")
                    throw new InvalidOperationException(
                        "Sort direction must be ASC or DESC.");

                bool isAggregateAlias = definition.Aggregates.Any(a =>
                    string.Equals(
                        a.Alias,
                        order.Column,
                        StringComparison.OrdinalIgnoreCase));

                if (!isAggregateAlias)
                    ValidateColumn(definition, order.Column);
            }

            // Each additional table must be connected by one approved join.
            if (definition.Joins.Count !=
                definition.Tables.Count - 1)
                throw new InvalidOperationException(
                    "Each additional table requires an approved join.");

            // Validate all joins before attempting to order them.
            foreach (var join in definition.Joins)
            {
                if (join == null)
                    throw new InvalidOperationException(
                        "Invalid join definition.");

                if (string.IsNullOrWhiteSpace(join.LeftTable) ||
                    string.IsNullOrWhiteSpace(join.RightTable) ||
                    string.IsNullOrWhiteSpace(join.LeftColumn) ||
                    string.IsNullOrWhiteSpace(join.RightColumn))
                    throw new InvalidOperationException(
                        "Join table and column names are required.");

                if (!definition.Tables.Contains(
                        join.LeftTable,
                        StringComparer.OrdinalIgnoreCase) ||
                    !definition.Tables.Contains(
                        join.RightTable,
                        StringComparer.OrdinalIgnoreCase))
                    throw new InvalidOperationException(
                        "Join references an unselected table.");

                if (string.Equals(
                    join.LeftTable,
                    join.RightTable,
                    StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException(
                        "Self-joins are not supported.");

                ValidateColumn(
                    definition,
                    join.LeftTable + "." + join.LeftColumn);

                ValidateColumn(
                    definition,
                    join.RightTable + "." + join.RightColumn);

                System.Diagnostics.Debug.WriteLine(
                   $"Join received: " +
                   $"{join.LeftTable}.{join.LeftColumn} -> " +
                   $"{join.RightTable}.{join.RightColumn}");

                // Only relationships discovered and approved by
                // AIDatabaseSchemaService are allowed.
                if (!_schema.IsAllowedRelationship(
                    join.LeftTable,
                    join.LeftColumn,
                    join.RightTable,
                    join.RightColumn))
                    throw new InvalidOperationException(
                        "Join relationship is not approved." +
                         $"{join.LeftTable}.{join.LeftColumn} -> " +
                         $"{join.RightTable}.{join.RightColumn}");


                string joinType = join.JoinType?.ToUpperInvariant();

                if (joinType != "INNER" && joinType != "LEFT")
                    throw new InvalidOperationException(
                        "Only INNER and LEFT joins are allowed.");
            }

            // Order joins starting from the first selected table.
            // This uses a fresh connected set, avoiding the previous
            // connectivity/reordering issue.
            if (definition.Tables.Count > 1)
            {
                var connected = new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase)
                {
                    definition.Tables[0]
                };

                var pendingJoins = definition.Joins.ToList();
                var orderedJoins = new List<AIReportJoin>();

                while (pendingJoins.Count > 0)
                {
                    int joinIndex = pendingJoins.FindIndex(join =>
                        connected.Contains(join.LeftTable) !=
                        connected.Contains(join.RightTable));

                    if (joinIndex < 0)
                        throw new InvalidOperationException(
                            "The report tables cannot be connected using the approved joins.");

                    var selectedJoin = pendingJoins[joinIndex];

                    orderedJoins.Add(selectedJoin);

                    if (connected.Contains(selectedJoin.LeftTable))
                    {
                        connected.Add(selectedJoin.RightTable);
                    }
                    else
                    {
                        connected.Add(selectedJoin.LeftTable);
                    }

                    pendingJoins.RemoveAt(joinIndex);
                }

                if (connected.Count != definition.Tables.Count)
                    throw new InvalidOperationException(
                        "Not all report tables are connected.");

                definition.Joins = orderedJoins;
            }

            return definition;
        }

        private void ValidateColumn(
            AIReportDefinition definition,
            string reference)
        {
            if (string.IsNullOrWhiteSpace(reference))
                throw new InvalidOperationException(
                    "Empty column reference.");

            string[] parts = reference.Split('.');

            if (parts.Length != 3)
                throw new InvalidOperationException(
                    "Use schema.table.column: " + reference);

            string table = parts[0] + "." + parts[1];
            string column = parts[2];

            if (!definition.Tables.Contains(
                table,
                StringComparer.OrdinalIgnoreCase))
                throw new InvalidOperationException(
                    "Column belongs to an unselected table: " + reference);

            if (!_schema.IsAllowedColumn(table, column))
                throw new InvalidOperationException(
                    "Column is not approved: " + reference);
        }
    }
}
