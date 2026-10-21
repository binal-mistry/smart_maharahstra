using MasterMS.Areas.Master.Interface;
using MasterMS.Areas.Master.Models;
using Microsoft.Extensions.Configuration;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Service
{
    public class AIReportService //: IGenerateAIReport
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

            var definition = await InterpretQuestionAsync(
                request.Question);

            // An explicitly supplied district filter takes priority.
            if (!string.IsNullOrWhiteSpace(request.District))
            {
                if (definition.Filters == null)
                {
                    definition.Filters =
                        new System.Collections.Generic.Dictionary
                            <string, string>(
                                StringComparer.OrdinalIgnoreCase);
                }

                definition.Filters["district"] =
                    request.District.Trim();
            }

            definition = _validationService.Validate(definition);

            string district = string.Empty;

            if (definition.Filters.ContainsKey("district"))
            {
                district = definition.Filters["district"] ?? "";
            }

            var rows =
                await _queryService.GetCboRegistrationSummaryAsync(
                    district);
            
            return new AIReportResponseModel
            {
                Success = true,
                Title = "District-wise CBO Registration",
                Summary = string.IsNullOrEmpty(district)
                    ? "Registered CBO count grouped by district."
                    : "Registered CBO count for the selected district.",
                Columns = new System.Collections.Generic.List
                    <AIReportColumn>
                {
                    new AIReportColumn
                    {
                        Field = "district",
                        Title = "District"
                    },
                    new AIReportColumn
                    {
                        Field = "registeredCount",
                        Title = "Registered CBOs"
                    }
                },
                Rows = rows ?? new List<Dictionary<string, object>>()

            };

        }


        private async Task<AIReportDefinition> InterpretQuestionAsync(
            string question)
        {
            string apiKey =
                _configuration["Gemini:DefaultApiKey"];

            string model =
                _configuration["Gemini:DefaultModel"];

            if (string.IsNullOrWhiteSpace(model))
            {
                model = "gemini-2.5-flash";
            }

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new InvalidOperationException(
                    "Gemini API key is not configured.");
            }

            string prompt = @"
You convert user questions into approved report definitions.

Available schema:
" + _schemaService.GetAllowedSchema() + @"

User question:
" + question + @"

Return one JSON object only, using this format:
{
  ""reportType"": ""cbo_registration_summary"",
  ""filters"": {
    ""district"": """"
  }
}

Rules:
- Use cbo_registration_summary only if the question asks for CBO registration counts.
- Put a district value in filters only if the user explicitly specifies one.
- If the user requests another kind of report, return:
  { ""reportType"": ""unsupported"", ""filters"": {} }
- Do not return SQL or Markdown.";

            var payload = new
            {
                contents = new[]
                {
                    new
                    {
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
                + model + ":generateContent?key=" + apiKey;

            var client = _httpClientFactory.CreateClient();

            using (var content = new StringContent(
                JsonSerializer.Serialize(payload),
                Encoding.UTF8,
                "application/json"))
            using (var response = await client.PostAsync(url, content))
            {
                string responseText =
                    await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    throw new InvalidOperationException(
                        "Gemini request failed with HTTP status "
                        + (int)response.StatusCode
                        + ". Check the server-side Gemini quota, API key, "
                        + "and provider response.");
                }

                using (var document =
                    JsonDocument.Parse(responseText))
                {
                    var text = document.RootElement
                        .GetProperty("candidates")[0]
                        .GetProperty("content")
                        .GetProperty("parts")[0]
                        .GetProperty("text")
                        .GetString();

                    if (string.IsNullOrWhiteSpace(text))
                    {
                        throw new InvalidOperationException(
                            "Gemini returned an empty report definition.");
                    }

                    // Tolerate JSON wrapped in Markdown fences.
                    int start = text.IndexOf('{');
                    int end = text.LastIndexOf('}');

                    if (start < 0 || end < start)
                    {
                        throw new InvalidOperationException(
                            "Gemini did not return valid JSON.");
                    }

                    string json = text.Substring(
                        start, end - start + 1);

                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };

                    var definition =
                        JsonSerializer.Deserialize<AIReportDefinition>(
                            json, options);

                    if (definition == null)
                    {
                        throw new InvalidOperationException(
                            "Could not parse the report definition.");
                    }

                    return definition;
                }
            }
        }
    }
}


