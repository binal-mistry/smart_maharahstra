using MasterMS.Areas.Master.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Service
{
    public class GeminiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _modelName;
        private readonly string _defaultApiKey;

        public GeminiService(
            HttpClient httpClient,
            IConfiguration configuration)
        {
            _httpClient = httpClient;

            _modelName =
                configuration["Gemini:Model"]
                ?? "gemini-2.5-flash";

            _defaultApiKey =
                configuration["Gemini:DefaultApiKey"]
                ?? string.Empty;
        }

        public async Task<string> AskGeminiAsync(
            string? clientApiKey,
            string moduleName,
            string manualContent,
            string userMsg,
            List<ChatMessage> history,
            string language = "en")
        {
            // -----------------------------------------
            // 1. Resolve API Key
            // -----------------------------------------

            var apiKey =
                !string.IsNullOrEmpty(clientApiKey)
                    ? clientApiKey
                    : (!string.IsNullOrEmpty(_defaultApiKey)
                        ? _defaultApiKey
                        : Environment.GetEnvironmentVariable("GEMINI_API_KEY"));

            if (string.IsNullOrEmpty(apiKey))
            {
                throw new InvalidOperationException(
                    "Gemini API key is not configured.");
            }

            // -----------------------------------------
            // 2. Language instruction
            // -----------------------------------------

            string langInstruction = language.ToLower() switch
            {
                "mr" =>
                    "CRITICAL REQUIREMENT: You MUST answer the question ENTIRELY in MARATHI (मराठी) language using Devanagari script. Do NOT respond in English.",

                "hi" =>
                    "CRITICAL REQUIREMENT: You MUST answer the question ENTIRELY in HINDI (हिंदी) language using Devanagari script. Do NOT respond in English.",

                _ =>
                    "CRITICAL REQUIREMENT: Answer strictly in English."
            };

            // -----------------------------------------
            // 3. System instruction
            // -----------------------------------------

            var systemInstruction = $@"{langInstruction}

You are a helpful assistant for the SMART Maharashtra Integrated MIS Platform, developed by Amnex Infotechnologies for the Department of Agriculture, Government of Maharashtra.

You specialize in answering questions about the ""{moduleName}"".

Here is the manual content:

---
{manualContent}
---

Instructions:
- Answer ONLY based on the manual content provided above.
- Be concise, clear, and practical.
- When explaining procedures, use numbered steps.
- Refer to UI elements exactly as mentioned in the manual.
- For navigation paths use: Menu → Submenu → Page format.
- Use markdown formatting: **bold** for UI elements, numbered lists for steps.
- Remember: {langInstruction}";

            // -----------------------------------------
            // 4. Construct Gemini contents
            // -----------------------------------------

            var contents = new List<GeminiContent>();

            // Keep recent history only
            var recentHistory = history.TakeLast(6);

            foreach (var msg in recentHistory)
            {
                var role =
                    msg.Role == "assistant"
                        ? "model"
                        : "user";

                contents.Add(new GeminiContent
                {
                    Role = role,
                    Parts = new List<GeminiPart>
                    {
                        new GeminiPart
                        {
                            Text = msg.Content
                        }
                    }
                });
            }

            // Latest user message
            contents.Add(new GeminiContent
            {
                Role = "user",
                Parts = new List<GeminiPart>
                {
                    new GeminiPart
                    {
                        Text = userMsg
                    }
                }
            });

            var payload = new GeminiRequest
            {
                Contents = contents,

                SystemInstruction =
                    new GeminiSystemInstruction
                    {
                        Parts = new List<GeminiPart>
                        {
                            new GeminiPart
                            {
                                Text = systemInstruction
                            }
                        }
                    }
            };

            // -----------------------------------------
            // 5. Serialize request
            // -----------------------------------------

            var jsonSerializerOptions =
                new JsonSerializerOptions
                {
                    PropertyNamingPolicy =
                        JsonNamingPolicy.CamelCase,

                    DefaultIgnoreCondition =
                        JsonIgnoreCondition.WhenWritingNull
                };

            var requestJson =
                JsonSerializer.Serialize(
                    payload,
                    jsonSerializerOptions);

            // -----------------------------------------
            // 6. Gemini URL
            // -----------------------------------------

            var url =
                $"https://generativelanguage.googleapis.com/v1beta/models/{_modelName}:generateContent?key={apiKey}";

            // -----------------------------------------
            // 7. Retry temporary errors
            // -----------------------------------------

            const int maxRetries = 2;

            for (int attempt = 0;
                 attempt <= maxRetries;
                 attempt++)
            {
                using var content =
                    new StringContent(
                        requestJson,
                        Encoding.UTF8,
                        "application/json");

                HttpResponseMessage response;

                try
                {
                    response =
                        await _httpClient.PostAsync(
                            url,
                            content);
                }
                catch (HttpRequestException ex)
                {
                    throw new Exception(
                        $"Unable to connect to Gemini API: {ex.Message}",
                        ex);
                }

                var responseString =
                    await response.Content.ReadAsStringAsync();

                // -----------------------------------------
                // SUCCESS
                // -----------------------------------------

                if (response.IsSuccessStatusCode)
                {
                    return ParseGeminiResponse(
                        responseString);
                }

                // -----------------------------------------
                // 503 - Temporary service unavailable
                // -----------------------------------------

                if (response.StatusCode ==
                    HttpStatusCode.ServiceUnavailable)
                {
                    if (attempt < maxRetries)
                    {
                        // 3 seconds, then 6 seconds
                        var delay =
                            (attempt + 1) * 3;

                        await Task.Delay(
                            TimeSpan.FromSeconds(delay));

                        continue;
                    }

                    throw new Exception(
                        $"Gemini API Error (503 ServiceUnavailable): {responseString}");
                }

                // -----------------------------------------
                // 429 - Quota / rate limit
                // -----------------------------------------

                if (response.StatusCode ==
                    HttpStatusCode.TooManyRequests)
                {
                    throw new Exception(
                        $"Gemini API Error (429 TooManyRequests): {responseString}");
                }

                // -----------------------------------------
                // Other errors
                // -----------------------------------------

                throw new Exception(
                    $"Gemini API Error ({response.StatusCode}): {responseString}");
            }

            throw new Exception(
                "Gemini API request failed after retries.");
        }

        // -----------------------------------------
        // Parse Gemini response
        // -----------------------------------------

        private string ParseGeminiResponse(
            string responseString)
        {
            try
            {
                using var doc =
                    JsonDocument.Parse(responseString);

                var root = doc.RootElement;

                if (root.TryGetProperty(
                    "candidates",
                    out var candidates) &&
                    candidates.GetArrayLength() > 0)
                {
                    var firstCandidate =
                        candidates[0];

                    if (firstCandidate.TryGetProperty(
                        "content",
                        out var resContent))
                    {
                        if (resContent.TryGetProperty(
                            "parts",
                            out var parts) &&
                            parts.GetArrayLength() > 0)
                        {
                            var text =
                                parts[0]
                                    .GetProperty("text")
                                    .GetString();

                            return text?.Trim()
                                ?? "No text returned from Gemini.";
                        }
                    }
                }

                throw new Exception(
                    "Unexpected response structure from Gemini API.");
            }
            catch (Exception ex)
            {
                throw new Exception(
                    $"Error parsing Gemini API response: {ex.Message}. Raw response: {responseString}");
            }
        }

        // -----------------------------------------
        // Gemini request models
        // -----------------------------------------

        private class GeminiRequest
        {
            [JsonPropertyName("contents")]
            public List<GeminiContent> Contents { get; set; }
                = new List<GeminiContent>();

            [JsonPropertyName("systemInstruction")]
            public GeminiSystemInstruction SystemInstruction { get; set; }
                = new GeminiSystemInstruction();
        }

        private class GeminiContent
        {
            [JsonPropertyName("role")]
            public string Role { get; set; }
                = string.Empty;

            [JsonPropertyName("parts")]
            public List<GeminiPart> Parts { get; set; }
                = new List<GeminiPart>();
        }

        private class GeminiPart
        {
            [JsonPropertyName("text")]
            public string Text { get; set; }
                = string.Empty;
        }

        private class GeminiSystemInstruction
        {
            [JsonPropertyName("parts")]
            public List<GeminiPart> Parts { get; set; }
                = new List<GeminiPart>();
        }
    }
}