using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Npgsql;
using SmartMaharashtra.Business.Common;

namespace MasterMS.Areas.Master.Service
{
    public class AIDatabaseSchemaService
    {
        private readonly Dictionary<string, HashSet<string>> _tables =
            new Dictionary<string, HashSet<string>>(
                StringComparer.OrdinalIgnoreCase);

        private readonly HashSet<string> _relationships =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        private readonly object _schemaLock = new object();
        private bool _schemaLoaded;

        private readonly string _connectionString;

        public AIDatabaseSchemaService()
        {
            _connectionString =
                Constant.siteConfiguration.ConnectionMaster;
        }

        private void EnsureSchemaLoaded()
        {
            if (_schemaLoaded)
                return;

            lock (_schemaLock)
            {
                if (_schemaLoaded)
                    return;

                LoadDatabaseSchema();

                _schemaLoaded = true;
            }
        }

        private void LoadDatabaseSchema()
        {
            var tables = new Dictionary<string, HashSet<string>>(
                StringComparer.OrdinalIgnoreCase);

            var relationships = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

            const string columnsSql = @"
                 SELECT table_schema, table_name, column_name, data_type
                    FROM information_schema.columns
                    WHERE table_schema IN ('masterms', 'cbo', 'usermanagement', 'training', 'grievance')
                      AND table_name IN (
                          SELECT table_name
                          FROM information_schema.tables
                          WHERE table_schema IN ('masterms', 'cbo', 'usermanagement', 'training', 'grievance')
                            AND table_type = 'BASE TABLE'
                      )
                    ORDER BY table_schema, table_name, ordinal_position;";

            const string relationshipsSql = @"
                SELECT
                    tc.table_schema,
                    tc.table_name,
                    kcu.column_name,
                    ccu.table_schema AS foreign_table_schema,
                    ccu.table_name AS foreign_table_name,
                    ccu.column_name AS foreign_column_name
                FROM information_schema.table_constraints tc
                INNER JOIN information_schema.key_column_usage kcu
                    ON tc.constraint_catalog = kcu.constraint_catalog
                   AND tc.constraint_schema = kcu.constraint_schema
                   AND tc.constraint_name = kcu.constraint_name
                   AND tc.table_schema = kcu.table_schema
                   AND tc.table_name = kcu.table_name
                INNER JOIN information_schema.constraint_column_usage ccu
                    ON tc.constraint_catalog = ccu.constraint_catalog
                   AND tc.constraint_schema = ccu.constraint_schema
                   AND tc.constraint_name = ccu.constraint_name
                WHERE tc.constraint_type = 'FOREIGN KEY'
                  AND tc.table_schema NOT IN
                    ('information_schema', 'pg_catalog')
                  AND tc.table_schema NOT LIKE 'pg_%';";

            using (var connection =
                new NpgsqlConnection(_connectionString))
            {
                connection.Open();

                using (var command =
                    new NpgsqlCommand(columnsSql, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string table =
                            reader.GetString(0) + "." +
                            reader.GetString(1);

                        string column = reader.GetString(2);

                        if (!tables.ContainsKey(table))
                        {
                            tables[table] = new HashSet<string>(
                                StringComparer.OrdinalIgnoreCase);
                        }

                        tables[table].Add(column);
                    }
                }

                using (var command = new NpgsqlCommand(relationshipsSql, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string leftTable =
                            reader.GetString(0) + "." +
                            reader.GetString(1);

                        string leftColumn = reader.GetString(2);

                        string rightTable =
                            reader.GetString(3) + "." +
                            reader.GetString(4);

                        string rightColumn = reader.GetString(5);

                        // Register only relationships whose tables
                        // and columns were discovered successfully.
                        if (tables.ContainsKey(leftTable) &&
                            tables.ContainsKey(rightTable) &&
                            tables[leftTable].Contains(leftColumn) &&
                            tables[rightTable].Contains(rightColumn))
                        {
                            relationships.Add(
                                MakeRelationship(
                                    leftTable, leftColumn,
                                    rightTable, rightColumn));
                        }
                    }
                }
            }
            AddVerifiedBusinessRelationships(tables, relationships);
            // Publish the discovered schema after loading completes.
            _tables.Clear();

            foreach (var table in tables)
                _tables[table.Key] = table.Value;

            _relationships.Clear();

            foreach (var relationship in relationships)
                _relationships.Add(relationship);
        }

        public bool IsAllowedTable(string table)
        {
            EnsureSchemaLoaded();

            return !string.IsNullOrWhiteSpace(table)
                && _tables.ContainsKey(table);
        }

        public bool IsAllowedColumn(string table, string column)
        {
            EnsureSchemaLoaded();

            return !string.IsNullOrWhiteSpace(table)
                && !string.IsNullOrWhiteSpace(column)
                && _tables.ContainsKey(table)
                && _tables[table].Contains(column);
        }

        public bool IsAllowedRelationship(
            string leftTable, string leftColumn,
            string rightTable, string rightColumn)
        {
            EnsureSchemaLoaded();

            //return _relationships.Contains(
            //    MakeRelationship(
            //        leftTable, leftColumn, rightTable, rightColumn))
            //    || _relationships.Contains(
            //        MakeRelationship(
            //            rightTable, rightColumn, leftTable, leftColumn));

            string forward = MakeRelationship(
        leftTable, leftColumn, rightTable, rightColumn);

            string reverse = MakeRelationship(
                rightTable, rightColumn, leftTable, leftColumn);

            return _relationships.Contains(forward) ||
                   _relationships.Contains(reverse);
        }

        private string MakeRelationship(
            string leftTable, string leftColumn,
            string rightTable, string rightColumn)
        {
            return leftTable + "|" + leftColumn + "|"
                + rightTable + "|" + rightColumn;
        }

        // Optional manual registration, retained for compatibility.
        // Use only when the relationship has been verified.
        public void AddApprovedTable(
            string table, IEnumerable<string> columns)
        {
            if (string.IsNullOrWhiteSpace(table) ||
                table.Split('.').Length != 2 ||
                columns == null)
            {
                throw new ArgumentException(
                    "A schema-qualified table and its columns are required.");
            }

            var columnSet = new HashSet<string>(
                columns, StringComparer.OrdinalIgnoreCase);

            if (columnSet.Count == 0 ||
                columnSet.Any(c =>
                    string.IsNullOrWhiteSpace(c) ||
                    !Regex.IsMatch(
                        c, @"^[A-Za-z_][A-Za-z0-9_]*$")))
            {
                throw new ArgumentException(
                    "The approved column list is invalid.");
            }

            EnsureSchemaLoaded();

            lock (_schemaLock)
            {
                _tables[table] = columnSet;
            }
        }

        public void AddApprovedRelationship(
            string leftTable, string leftColumn,
            string rightTable, string rightColumn)
        {
            EnsureSchemaLoaded();

            if (!IsAllowedColumn(leftTable, leftColumn) ||
                !IsAllowedColumn(rightTable, rightColumn))
            {
                throw new InvalidOperationException(
                    "Both tables and join columns must exist in the schema.");
            }

            lock (_schemaLock)
            {
                _relationships.Add(
                    MakeRelationship(
                        leftTable, leftColumn,
                        rightTable, rightColumn));
            }
        }

        public string GetAllowedSchema()
        {
            EnsureSchemaLoaded();

            var sb = new StringBuilder();

            sb.AppendLine(
                "Create a JSON report definition. Never generate SQL.");
            sb.AppendLine(
                "Use only the tables and columns listed below.");
            sb.AppendLine(
                "Use schema.table.column for column references.");
            sb.AppendLine(
                "Choose columns and aggregates based on the user's question.");
            sb.AppendLine(
                "Supported aggregates: COUNT, SUM, AVG, MIN, MAX.");
            sb.AppendLine(
                "Use DISTINCT when the question requires unique records.");
            sb.AppendLine(
                "Use groupBy only when grouping is required.");
            sb.AppendLine(
                "Use only listed relationships for joins.");
            sb.AppendLine();

            foreach (var table in _tables.OrderBy(
                t => t.Key, StringComparer.OrdinalIgnoreCase))
            {
                sb.AppendLine("Table: " + table.Key);
                sb.AppendLine("Columns:");

                foreach (var column in table.Value.OrderBy(
                    c => c, StringComparer.OrdinalIgnoreCase))
                {
                    sb.AppendLine(" - " + column);
                }

                sb.AppendLine();
            }

            sb.AppendLine("Approved relationships:");

            if (_relationships.Count == 0)
            {
                sb.AppendLine(" - No foreign-key relationships found.");
            }
            else
            {
                foreach (var relationship in _relationships.OrderBy(
                    r => r, StringComparer.OrdinalIgnoreCase))
                {
                    sb.AppendLine(" - " + relationship);
                }
            }

            sb.AppendLine(@"
                Return valid JSON only, using this structure:
                {
                  ""reportType"": ""dynamic"",
                  ""tables"": [],
                  ""columns"": [],
                  ""aggregates"": [],
                  ""filters"": {},
                  ""groupBy"": [],
                  ""orderBy"": [],
                  ""joins"": []
                }

                Aggregate format:
                {
                  ""function"": ""COUNT"",
                  ""column"": ""schema.table.column"",
                  ""distinct"": true,
                  ""alias"": ""totalCount""
                }

                Join format:
                {
                  ""leftTable"": ""schema.table"",
                  ""leftColumn"": ""id"",
                  ""rightTable"": ""schema.table"",
                  ""rightColumn"": ""id"",
                  ""joinType"": ""INNER""
                }
                Common business join keys:
                - cbocode
                - cbonumber

                These are candidate join keys only.
                Use them only when both tables contain the same key
                and the relationship has been approved.
                Do not assume every table containing the same key
                can be joined safely.
                Prefer approved foreign-key or explicitly approved
                business-key relationships.

                BUSINESS TABLE SELECTION RULES:

                1.DISTRICT - WISE REPORTS:
                  - When the user asks for district - wise, district - wise counts,
                    district - level reports, or reports grouped by district,
                    use usermanagement.organizationstructuremaster
                    as the source of district organization names.
                  - Use organizationstructurename as the district display name
                    only when the record is verified to represent a district.
                  - Use organizationstructureid only when the actual schema
                    confirms that it is the correct district organization key.
                  - Do not filter by or compare district names against unrelated
                    columns in business tables.
                  - If the required district mapping cannot be verified,
                     return { ""reportType"": ""unsupported"" }.

                2.ACCOUNT - CENTER - WISE REPORTS:
                   - When the user asks for account - center - wise, account center,
                     or reports grouped by account center, use the verified
                     account - center master table as the source of account - center
                     names and identifiers.
                   - Use Id only if the discovered schema confirms that it is
                     the correct account - center identifier.
                   - Join the account-center master to business tables only
                     through a verified and approved relationship.
                   - Do not use the district master as a substitute for the
                     account - center master.
                   - If the account - center master table or required relationship
                     cannot be verified, return { ""reportType"": ""unsupported"" }.

                3.CBO - RELATED REPORTS:
                   - Use cbocode or cbonumber to join CBO-related tables only
                     when the relationship between the specific tables has
                     been explicitly verified and approved.
                   - The presence of cbocode or cbonumber in two tables does
                     not, by itself, prove that the tables can be joined.
                   - Do not invent join conditions or combine unrelated records.

                4.ALL REPORTS:
                    -Use only discovered tables and columns.
                    - Use only approved relationships for joins.
                    - Use schema - qualified table and column names.
                    - Do not invent tables, columns, identifiers, or relationships.
                    - If the question cannot be answered safely from the available
                    schema and approved relationships, return:
                     { ""reportType"": ""unsupported"" }.

                - For a district specified by name, use the verified district
                  master table and its organizationstructurename column.
                - Never compare a district name to an integer district ID.
                - Include the district master table and its approved join path
                  whenever a district-name filter is required.
                - For CBO-wise reports, group by the verified CBO identifier
                  and optionally the CBO name when available.
                - For count reports, select the appropriate entity to count.
                - Do not count joined rows as unique entities unless that is
                  what the user requested.
                - For reports requiring multiple tables, use only approved
                  relationships connecting the selected tables.

                Do not invent tables, columns or relationships.
                If the report cannot be answered from the available schema,
                return { ""reportType"": ""unsupported"" }.");

            return sb.ToString();
        }
        private readonly HashSet<string> _commonJoinKeys =
        new HashSet<string>(
        new[] { "cbocode", "cbonumber" },
        StringComparer.OrdinalIgnoreCase);

        public List<string> GetCommonJoinKeyCandidates()
        {
            EnsureSchemaLoaded();

            var candidates = new List<string>();

            foreach (var table in _tables)
            {
                foreach (var column in table.Value)
                {
                    if (_commonJoinKeys.Contains(column))
                    {
                        candidates.Add(table.Key + "." + column);
                    }
                }
            }

            return candidates;
        }
        private void AddVerifiedBusinessRelationships(Dictionary<string, HashSet<string>> tables, HashSet<string> relationships)
        {
            // District organization mapping.
            // Use only after verifying this relationship in your database.
            //AddRelationshipIfExists(
            //    tables,
            //    relationships,
            //    "cbo.eslipmaster",
            //    "cbonumber",
            //    "cbo.cboregistrationuserdetails",
            //    "cbocode");
            //AddRelationshipIfExists(
            //   tables,
            //   relationships,
            //   "cbo.eslipmaster",
            //   "districtid",
            //   "usermanagement.organizationstructuremaster",
            //   "organizationstructureid");

            // Business-key equivalence groups.
            // Columns in the same group represent the same business identifier.
            string PlanEventMasterTable = "training.planeventmaster";
            string InstituteMasterTable = "training.institutemaster";
            string eventTypeTable = "training.eventtypemaster";
            string designationMasterTable = "usermanagement.designationmaster";

            if (!tables.TryGetValue(PlanEventMasterTable, out var planEventColumns))
                return;

            string registrationTable = "cbo.cboregistrationuserdetails";

            string organizationTable = "usermanagement.organizationstructuremaster";
            string talukaMasterTable = "masterms.talukamaster";
            string villageMasterTable = "masterms.villagemaster";
            string grievancemasterTable = "grievance.grievancemaster";
            string statusmasterTable = "grievance.statusmaster";

            if (!tables.TryGetValue(registrationTable, out var registrationColumns))
                return;

            // 1. Connect CBO tables only to CBO registration.
            foreach (var table in tables)
            {
                if (!table.Key.StartsWith(
                    "cbo.", StringComparison.OrdinalIgnoreCase))
                    continue;

                if (table.Key.Equals(
                    registrationTable,
                    StringComparison.OrdinalIgnoreCase))
                    continue;

                if (table.Value.Contains("cbocode") &&
                    registrationColumns.Contains("cbocode"))
                {
                    AddRelationshipIfExists(
                        tables, relationships,
                        table.Key, "cbocode",
                        registrationTable, "cbocode");
                }

                if (table.Value.Contains("cbonumber") &&
                    registrationColumns.Contains("cbocode"))
                {
                    AddRelationshipIfExists(
                        tables, relationships,
                        table.Key, "cbonumber",
                        registrationTable, "cbocode");
                }

                if (table.Key.Equals(
                    PlanEventMasterTable,
                    StringComparison.OrdinalIgnoreCase))
                    continue;

                if (table.Value.Contains("instituteid") &&
                    planEventColumns.Contains("instituteid"))
                {
                    AddRelationshipIfExists(
                        tables, relationships,
                        table.Key, "instituteid",
                        PlanEventMasterTable, "instituteid");
                }

                
            }

            // 2. Connect CBO registration directly to organization master.
            if (!tables.TryGetValue(organizationTable, out var organizationColumns))
                return;

            if (registrationColumns.Contains("districtid") &&
                organizationColumns.Contains("organizationstructureid"))
            {
                AddRelationshipIfExists(
                    tables, relationships,
                    registrationTable, "districtid",
                    organizationTable, "organizationstructureid");
            }
            else if (registrationColumns.Contains("district") &&
                     organizationColumns.Contains("organizationstructureid"))
            {
                AddRelationshipIfExists(
                    tables, relationships,
                    registrationTable, "district",
                    organizationTable, "organizationstructureid");
            }
            // 2. Connect CBO registration directly to taluka master.
            if (!tables.TryGetValue(talukaMasterTable, out var talukaMasterTableColumns))
                return;

            if (talukaMasterTableColumns.Contains("talukaid"))
            {
                AddRelationshipIfExists(
                    tables, relationships,
                    registrationTable, "taluka",
                    talukaMasterTable, "talukaid");
            }

            // 2. Connect CBO registration directly to taluka master.
            if (!tables.TryGetValue(villageMasterTable, out var villageMasterTableColumns))
                return;

            if (villageMasterTableColumns.Contains("villageid"))
            {
                AddRelationshipIfExists(
                    tables, relationships,
                    registrationTable, "village",
                    villageMasterTable, "villageid");
            }


            if (!tables.TryGetValue(InstituteMasterTable, out var InstituteMasterColumns))
                return;

            if (InstituteMasterColumns.Contains("id"))
            {
                AddRelationshipIfExists(
                    tables, relationships,
                    PlanEventMasterTable, "instituteid",
                    InstituteMasterTable, "id");
            }

            if (!tables.TryGetValue(eventTypeTable, out var eventTypeColumns))
                return;

            if (eventTypeColumns.Contains("id"))
            {
                AddRelationshipIfExists(
                    tables, relationships,
                    PlanEventMasterTable, "eventtype",
                    InstituteMasterTable, "id");
            }

            if (!tables.TryGetValue(designationMasterTable, out var designationMasterColumns))
                return;

            if (designationMasterColumns.Contains("designationmasterid"))
            {
                AddRelationshipIfExists(
                    tables, relationships,
                    PlanEventMasterTable, "participantdesignationids",
                    designationMasterTable, "designationmasterid");
            }

            if (!tables.TryGetValue(grievancemasterTable, out var grievanceMasterColumns))
                return;

            if (grievanceMasterColumns.Contains("districtid"))
            {
                AddRelationshipIfExists(
                    tables, relationships,
                    grievancemasterTable, "districtid",
                    organizationTable, "organizationstructureid");
            }
            if (grievanceMasterColumns.Contains("talukaid"))
            {
                AddRelationshipIfExists(
                    tables, relationships,
                    grievancemasterTable, "talukaid",
                    talukaMasterTable, "talukaid");
            }
            if (grievanceMasterColumns.Contains("villageid"))
            {
                AddRelationshipIfExists(
                    tables, relationships,
                    grievancemasterTable, "villageid",
                    villageMasterTable, "villageid");
            }
            if (grievanceMasterColumns.Contains("villageid"))
            {
                AddRelationshipIfExists(
                    tables, relationships,
                    grievancemasterTable, "statusid",
                    statusmasterTable, "statusid");
            }
            
        }

        private void AddRelationshipIfExists(
            Dictionary<string, HashSet<string>> tables,
            HashSet<string> relationships,
            string leftTable,
            string leftColumn,
            string rightTable,
            string rightColumn)
        {
            if (!tables.TryGetValue(leftTable, out var leftColumns) ||
                !tables.TryGetValue(rightTable, out var rightColumns))
            {
                return;
            }

            if (!leftColumns.Contains(leftColumn) ||
                !rightColumns.Contains(rightColumn))
            {
                return;
            }

            relationships.Add(
                MakeRelationship(
                    leftTable,
                    leftColumn,
                    rightTable,
                    rightColumn));

            relationships.Add(
                MakeRelationship(
                    rightTable,
                    rightColumn,
                    leftTable,
                    leftColumn));
        }
    }
}
