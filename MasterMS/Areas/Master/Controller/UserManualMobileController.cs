using MasterMS.Areas.Classes;
using MasterMS.Areas.Master.Interface;
using MasterMS.Areas.Master.Models;
using MasterMS.Areas.Master.Service;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using SmartMaharashtra.Business.Logger.ELK;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserManualMobileController : ControllerBase
    {
        ICustomLogger _customLogger;
        private readonly IUserManualMaster _IUserManualMaster;
        private IHostingEnvironment _hostingEnvironment;
        string page = "User Manual Dashboard API";
        private LlamaService _llamaService;
        private GeminiService _geminiService;
        private readonly IMemoryCache _cache;
        public UserManualMobileController(ICustomLogger customLogger, IUserManualMaster iUserManualMaster, IHostingEnvironment environment, IConfiguration Configuration, LlamaService llamaService, GeminiService geminiService, IMemoryCache memoryCache)
        {
            _customLogger = customLogger;
            _IUserManualMaster = iUserManualMaster;
            _hostingEnvironment = environment;
            _llamaService = llamaService;
            _geminiService = geminiService;
            _cache = memoryCache;
        }
        [HttpPost, Route("GetModuleWiseUserManualDocument")]
        public IActionResult GetModuleWiseUserManualDocument(UserManualModel model)
        {
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            List<UserManualDocument> UserManualDocumentObj = new List<UserManualDocument>();
            var jString = JsonConvert.SerializeObject(model);
            string operation = System.Reflection.MethodBase.GetCurrentMethod().Name;
            try
            {
                var resultList = _IUserManualMaster.GetModuleWiseUserManualDocument(model);
                if (resultList.Data.Length > 0)
                {
                    UserManualDocumentObj = JsonConvert.DeserializeObject<List<UserManualDocument>>(resultList.Data);

                }
                if (resultList.IsSuccess && resultList.Data != null)
                {
                    result1.data = UserManualDocumentObj;
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)System.Net.HttpStatusCode.OK;
                    return Ok(result1);
                }
                result1.data = UserManualDocumentObj;
                result1.ReturnStatus = false;
                result1.ReturnMessage = "Record Not Found!";
                result1.ResponseCode = (int)System.Net.HttpStatusCode.NotFound;
                return NotFound(result1);
               
             //   return BadRequest(JsonConvert.SerializeObject(resultList));
            }
            catch (Exception ex)
            {
                _customLogger.Errorlog(page, ex.StackTrace.ToString(), ex.Message.ToString(), operation, jString.ToString());
                return BadRequest(new { message = ex.Message, isException = true });
            }
        }

        [HttpPost, Route("sendChatMessage")]
        public async Task<ActionResult<ChatResponse>> Chat([FromBody] ChatRequest request)
        {
            TransactionStatusforalldata result1 = new TransactionStatusforalldata();
            ChatResponse ChatResponseObj = new ChatResponse();

            if (string.IsNullOrEmpty(request.ModuleName))
            {
                return BadRequest("Module name is required.");
            }

            if (string.IsNullOrEmpty(request.UserMessage))
            {
                return BadRequest("User message is required.");
            }

            // Find configured module
            var model = new UserManualModel();
            model.lang = "en";
            model.module = "cbo";
            var response = _IUserManualMaster.GetModuleWiseUserManualDocument(model);

            var documents = JsonConvert.DeserializeObject<List<UserManualDocument>>(response.Data);
            var moduleConfig = documents.FirstOrDefault(m => string.Equals(m.document, request.ModuleName, StringComparison.OrdinalIgnoreCase));
            //var moduleConfig = _IUserManualMaster.GetModuleWiseUserManualDocument(model).Data.filter(m => m.document.Equals(request.ModuleName, StringComparison.OrdinalIgnoreCase));
            if (moduleConfig == null)
            {
                //return BadRequest($"Module '{request.ModuleName}' is not configured.");
                result1.data = moduleConfig;
                result1.ReturnStatus = false;
                result1.ReturnMessage = $"Module '{request.ModuleName}' is not configured.";
                result1.ResponseCode = (int)System.Net.HttpStatusCode.NotFound;
                return NotFound(result1);
            }

            // Verify file exists
            if (!System.IO.File.Exists(_hostingEnvironment.WebRootPath + "/UserManualAI/" + moduleConfig.document))
            {
               // return BadRequest($"The manual document for '{moduleConfig.document}' was not found at path: {_hostingEnvironment.WebRootPath + "/UserManualAI" + moduleConfig.document}. Please check backend configuration.");
                result1.data = moduleConfig;
                result1.ReturnStatus = false;
                result1.ReturnMessage = $"The manual document for '{moduleConfig.document}' was not found at path: {_hostingEnvironment.WebRootPath + "/UserManualAI" + moduleConfig.document}. Please check backend configuration.";
                result1.ResponseCode = (int)System.Net.HttpStatusCode.NotFound;
                return NotFound(result1);
            }

            // Extract manual content (with cache verification)
            string manualContent;
            try
            {
                var fileWriteTime = System.IO.File.GetLastWriteTime(_hostingEnvironment.WebRootPath + "/UserManualAI/" + moduleConfig.document);
                var cacheKey = $"ManualContent_{moduleConfig.document}";

                if (!_cache.TryGetValue(cacheKey, out (string Content, DateTime WriteTime) cached) || cached.WriteTime != fileWriteTime)
                {
                    var extractedText = DocxExtractor.ExtractText(_hostingEnvironment.WebRootPath + "/UserManualAI/" + moduleConfig.document);
                    if (extractedText == null)
                    {
                        //return BadRequest($"Failed to extract content from manual file at: {_hostingEnvironment.WebRootPath + "/UserManualAI/" + moduleConfig.document}");
                        result1.data = moduleConfig;
                        result1.ReturnStatus = false;
                        result1.ReturnMessage = $"Failed to extract content from manual file at: {_hostingEnvironment.WebRootPath + "/UserManualAI/" + moduleConfig.document}";
                        result1.ResponseCode = (int)System.Net.HttpStatusCode.NotFound;
                        return NotFound(result1);
                    }

                    cached = (extractedText, fileWriteTime);
                    _cache.Set(cacheKey, cached, TimeSpan.FromDays(30)); // Cache indefinitely unless file is modified
                }

                manualContent = cached.Content;
            }
            catch (Exception ex)
            {
               // return StatusCode(500, $"Error reading manual file: {ex.Message}");
                result1.data = moduleConfig;
                result1.ReturnStatus = false;
                result1.ReturnMessage = $"Error reading manual file: {ex.Message}";
                result1.ResponseCode = (int)System.Net.HttpStatusCode.InternalServerError;
                return NotFound(result1);
            }

            // Send query to Llama-3.2-1B model via LlamaService
            try
            {
                string reply;
                try
                {
                    reply = await _llamaService.AskLlamaAsync(
                        request.ApiKey,
                        moduleConfig.document,
                        manualContent,
                        request.UserMessage,
                        request.History,
                        request.Language ?? "en"
                    );
                }
                catch (Exception llamaEx)
                {
                    // Fallback to Gemini if Llama API token is not configured or fails
                    reply = await _geminiService.AskGeminiAsync(
                        request.ApiKey,
                        moduleConfig.document,
                        manualContent,
                        request.UserMessage,
                        request.History,
                        request.Language ?? "en"
                    );
                }

                string? audioBase64 = null;
                if (request.VoiceToVoice && !string.IsNullOrEmpty(reply))
                {
                    string tempFile = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.mp3");
                    try
                    {
                        string textToSpeak = StripMarkdown(reply);
                        var _baseGenerateTTSURL = "https://smart-mh.org/dashboard-api/smart/";
                        // Dynamically resolve generate_tts.py path
                        string scriptPath = Path.Combine(Directory.GetCurrentDirectory(), "generate_tts.py");
                        if (!System.IO.File.Exists(scriptPath))
                        {
                            scriptPath = Path.Combine(AppContext.BaseDirectory, "generate_tts.py");
                        }
                        if (!System.IO.File.Exists(scriptPath))
                        {
                            string upPath = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "generate_tts.py");
                            if (System.IO.File.Exists(upPath))
                            {
                                scriptPath = Path.GetFullPath(upPath);
                            }
                        }
                        scriptPath = Path.GetFullPath(scriptPath);

                        var startInfo = new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = "python",
                            Arguments = $"\"{scriptPath}\" --text \"{textToSpeak.Replace("\"", "\\\"")}\" --output \"{tempFile}\" --lang \"{request.Language ?? "en"}\"",
                            RedirectStandardOutput = true,
                            RedirectStandardError = true,
                            UseShellExecute = false,
                            CreateNoWindow = true
                        };

                        using (var process = System.Diagnostics.Process.Start(startInfo))
                        {
                            if (process != null)
                            {
                                process.WaitForExit();
                                if (process.ExitCode == 0 && System.IO.File.Exists(tempFile))
                                {
                                    byte[] audioBytes = await System.IO.File.ReadAllBytesAsync(tempFile);
                                    audioBase64 = Convert.ToBase64String(audioBytes);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"TTS Exception: {ex.Message}");
                    }
                    finally
                    {
                        if (System.IO.File.Exists(tempFile))
                        {
                            try { System.IO.File.Delete(tempFile); } catch { }
                        }
                    }
                }

                //return Ok(new ChatResponse { Reply = reply, AudioBase64 = audioBase64 });
                    result1.data = new ChatResponse { Reply = reply, AudioBase64 = audioBase64 };
                    result1.ReturnStatus = true;
                    result1.ReturnMessage = "Success";
                    result1.ResponseCode = (int)System.Net.HttpStatusCode.OK;
                    return Ok(result1);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
        private string StripMarkdown(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            text = text.Replace("**", "").Replace("*", "").Replace("`", "");
            text = text.Replace("- ", "").Replace("* ", "");
            return text;
        }
    }
}
