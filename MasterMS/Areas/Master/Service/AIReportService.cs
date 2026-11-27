using MasterMS.Areas.Master.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Service
{
    public class AIReportService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly AIDatabaseSchemaService _schemaService;
        private readonly AISqlValidationService _validationService;
        private readonly AIReportQueryService _queryService;

        public AIReportService(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            AIDatabaseSchemaService schemaService,
            AISqlValidationService validationService,
            AIReportQueryService queryService)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _schemaService = schemaService;
            _validationService = validationService;
            _queryService = queryService;
        }

        public async Task<AIReportResponseModel> GenerateAsync(
            AIReportRequestModel request)
        {
            if (request == null ||
                string.IsNullOrWhiteSpace(request.Question))
            {
                throw new InvalidOperationException(
                    "Please enter a report question.");
            }

            if (request.Question.Length > 2000)
                throw new InvalidOperationException(
                    "The report question is too long.");

            AIReportDefinition definition =
                await InterpretQuestionAsync(request.Question, request.District);

            if (definition == null ||
                !string.Equals(
                    definition.ReportType, "dynamic",
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "The requested report cannot be generated from " +
                    "the currently approved database schema.");
            }

            // Explicit district from the request takes priority.
            if (!string.IsNullOrWhiteSpace(request.District))
            {
                if (definition.Filters == null)
                    definition.Filters = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

                //definition.Filters[
                //    "cbo.cboregistrationuserdetails.district"] =
                //    request.District.Trim();

                // Find the district column selected by Gemini.
                const string districtNameColumn = "usermanagement.organizationstructuremaster" + ".organizationstructurename";

                bool districtMasterIncluded =
                    definition.Tables != null &&
                    definition.Tables.Any(t =>
                        string.Equals(
                            t,
                            "usermanagement.organizationstructuremaster",
                            StringComparison.OrdinalIgnoreCase));

                if (!districtMasterIncluded)
                {
                    throw new InvalidOperationException("District filtering requires the approved district master table.");
                }

                bool districtJoinIncluded =
                    definition.Joins != null &&
                    definition.Joins.Any(j =>
                        (
                            string.Equals(
                                j.LeftTable,
                                "cbo.cboregistrationuserdetails",
                                StringComparison.OrdinalIgnoreCase) &&
                            string.Equals(
                                j.LeftColumn,
                                "district",
                                StringComparison.OrdinalIgnoreCase) &&
                            string.Equals(
                                j.RightTable,
                                "usermanagement.organizationstructuremaster",
                                StringComparison.OrdinalIgnoreCase) &&
                            string.Equals(
                                j.RightColumn,
                                "organizationstructureid",
                                StringComparison.OrdinalIgnoreCase)
                        )
                        ||
                        (
                            string.Equals(
                                j.RightTable,
                                "cbo.cboregistrationuserdetails",
                                StringComparison.OrdinalIgnoreCase) &&
                            string.Equals(
                                j.RightColumn,
                                "district",
                                StringComparison.OrdinalIgnoreCase) &&
                            string.Equals(
                                j.LeftTable,
                                "usermanagement.organizationstructuremaster",
                                StringComparison.OrdinalIgnoreCase) &&
                            string.Equals(
                                j.LeftColumn,
                                "organizationstructureid",
                                StringComparison.OrdinalIgnoreCase)
                        ));

                if (!districtJoinIncluded)
                {
                    throw new InvalidOperationException(
                        "The report definition is missing the approved district join.");
                }

                definition.Filters[districtNameColumn] =
                    request.District.Trim();
            }

            definition = _validationService.Validate(definition);

            Console.WriteLine("AI tables: " +
                string.Join(", ", definition.Tables ?? new List<string>()));

            Console.WriteLine("AI joins: " +
                System.Text.Json.JsonSerializer.Serialize(definition.Joins));

            Console.WriteLine("AI columns: " +
                System.Text.Json.JsonSerializer.Serialize(definition.Columns));

            Console.WriteLine("AI group by: " +
                System.Text.Json.JsonSerializer.Serialize(definition.GroupBy));

            var rows = await _queryService.ExecuteDynamicQueryAsync(definition);

            var columns = new List<AIReportColumn>();

            foreach (var column in definition.Columns)
            {
                string field = column.Split('.').Last();
                columns.Add(new AIReportColumn
                {
                    Field = field,
                    Title = ToTitle(field)
                });
            }

            foreach (var aggregate in definition.Aggregates)
            {
                columns.Add(new AIReportColumn
                {
                    Field = aggregate.Alias,
                    Title = ToTitle(aggregate.Alias)
                });
            }

            string title = request.Question.Trim();

            string summary = rows.Count == 0
                ? "The report query completed successfully but returned no rows."
                : "Report generated successfully. Rows returned: "
                    + rows.Count + ".";

            return new AIReportResponseModel
            {
                Success = true,
                Title = title,
                Summary = summary,
                Columns = columns,
                Rows = rows
            };
        }

        private async Task<AIReportDefinition> InterpretQuestionAsync(string question, string district)
        {
            string apiKey =
                _configuration["Gemini:DefaultApiKey"];

            string model =
                _configuration["Gemini:DefaultModel"];

            if (string.IsNullOrWhiteSpace(model))
                model = "gemini-2.5-flash";

            if (string.IsNullOrWhiteSpace(apiKey))
                throw new InvalidOperationException(
                    "Gemini API key is not configured.");

            string districtInstruction = string.Empty;

            if (!string.IsNullOrWhiteSpace(district))
            {
                districtInstruction =
                    "\nAPPLICATION DISTRICT FILTER:\n" +
                    "The application supplied district: " +
                    JsonSerializer.Serialize(district.Trim()) + "\n" +
                    "Use usermanagement.organizationstructuremaster as " +
                    "the source of the district name.\n" +
                    "Include the district master in tables.\n" +
                    "Use organizationstructurename as the filter key.\n" +
                    "Include the verified relationship connecting the district " +
                    "master to the selected business table.\n" +
                    "Do not filter an unrelated district column or integer ID " +
                    "using a district name.\n";
            }

            string prompt = @"
                You are a dynamic database report-definition generator.

                APPROVED DATABASE SCHEMA AND RULES:
                " + _schemaService.GetAllowedSchema() + @"

                USER QUESTION:
                " + question + districtInstruction + @"

                Analyze the question and generate a report definition based
                only on the approved database schema and relationships.

                Determine dynamically:
                - The business entities and tables needed.
                - The columns to display.
                - The requested metrics and aggregate functions.
                - The filters specified in the question.
                - The grouping required by the question.
                - The requested sorting.
                - The approved joins required to connect the selected tables.

                Return exactly one JSON object using this structure:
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

                RULES:
                DISTRICT REPORT RULES:

                1. DISTRICT-WISE means grouping results by district.
                   Include the district name in columns and groupBy.

                2. FOR A SPECIFIC DISTRICT means filtering results.
                   Apply the district name filter using:
                   usermanagement.organizationstructuremaster.organizationstructurename

                3. For district reports, use the verified relationship between
                   the selected business table and the district master.
                   Do not assume every business table has the same district key.

                4. When the application supplies a district filter, preserve
                   that exact district filter in the generated definition.

                5. For district-wise counts, count the correct business entity.
                   Use COUNT DISTINCT where required to avoid duplicate counts
                   introduced by joins.

                6. For reports grouped by CBO and district, include both
                   the verified CBO identifier and district name as grouping
                   fields when requested.

                7. Do not return unsupported merely because a business table
                   lacks a direct district-name column. Check whether a verified
                   relationship connects it to the district master.

                8. If no valid relationship path exists, return unsupported.

                ";

            var payload = new
            {
                contents = new[]
                {
                    new
                    {
                        role = "user",
                        parts = new[]
                        {
                            new { text = prompt }
                        }
                    }
                },
                generationConfig = new
                {
                    responseMimeType = "application/json",
                    temperature = 0
                }
            };

            string url =
                "https://generativelanguage.googleapis.com/v1beta/models/"
                + Uri.EscapeDataString(model)
                + ":generateContent";

            var client = _httpClientFactory.CreateClient();

            using (var requestMessage =
                new HttpRequestMessage(HttpMethod.Post, url))
            {
                requestMessage.Headers.Add(
                    "x-goog-api-key", apiKey);

                requestMessage.Content = new StringContent(
                    JsonSerializer.Serialize(payload),
                    Encoding.UTF8,
                    "application/json");

                using (var response =
                    await client.SendAsync(requestMessage))
                {
                    string responseText =
                        await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                    {
                        // Do not return the provider response or API key
                        // directly to the client.
                        throw new InvalidOperationException(
                            "Gemini report generation failed with HTTP status "
                            + (int)response.StatusCode + ".");
                    }

                    using (var document =
                        JsonDocument.Parse(responseText))
                    {
                        var root = document.RootElement;

                        if (!root.TryGetProperty(
                            "candidates", out var candidates) ||
                            candidates.GetArrayLength() == 0)
                        {
                            throw new InvalidOperationException(
                                "Gemini returned no report definition.");
                        }

                        var candidate = candidates[0];

                        if (candidate.TryGetProperty(
                            "finishReason", out var finishReason) &&
                            string.Equals(
                                finishReason.GetString(), "SAFETY",
                                StringComparison.OrdinalIgnoreCase))
                        {
                            throw new InvalidOperationException(
                                "Gemini could not generate this report.");
                        }

                        if (!candidate.TryGetProperty(
                            "content", out var content) ||
                            !content.TryGetProperty(
                                "parts", out var parts))
                        {
                            throw new InvalidOperationException(
                                "Gemini response has no report content.");
                        }

                        var resultText = new StringBuilder();

                        foreach (var part in parts.EnumerateArray())
                        {
                            if (part.TryGetProperty(
                                "text", out var textElement))
                            {
                                resultText.Append(
                                    textElement.GetString());
                            }
                        }

                        string json = resultText.ToString().Trim();

                        if (string.IsNullOrWhiteSpace(json))
                            throw new InvalidOperationException(
                                "Gemini returned an empty definition.");

                        int start = json.IndexOf('{');
                        int end = json.LastIndexOf('}');

                        if (start < 0 || end < start)
                            throw new InvalidOperationException(
                                "Gemini did not return valid JSON.");

                        json = json.Substring(
                            start, end - start + 1);

                        var options = new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        };

                        var definition =
                            JsonSerializer.Deserialize<AIReportDefinition>(
                                json, options);

                        if (definition == null)
                            throw new InvalidOperationException(
                                "Could not parse the report definition.");

                        return definition;
                    }
                }
            }
        }

        private static string ToTitle(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return value;

            var result = new StringBuilder();

            for (int i = 0; i < value.Length; i++)
            {
                if (i > 0 &&
                    char.IsUpper(value[i]) &&
                    char.IsLower(value[i - 1]))
                {
                    result.Append(' ');
                }

                result.Append(value[i]);
            }

            return char.ToUpperInvariant(result[0])
                + result.ToString().Substring(1);
        }
    }

}
