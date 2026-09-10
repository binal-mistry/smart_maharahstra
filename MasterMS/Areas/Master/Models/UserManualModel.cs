using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Models
{
    public class UserManualModel
    {
        public string lang { get; set; }
        public string module { get; set; }
    }
    public class ModuleConfig
    {
        public string Name { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public string Path { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<string> Suggestions { get; set; } = new List<string>();
        public bool IsLoaded { get; set; }
    }

    public class ChatRequest
    {
        public string ModuleName { get; set; } = string.Empty;
        public string UserMessage { get; set; } = string.Empty;
        public List<ChatMessage> History { get; set; } = new List<ChatMessage>();
        public string ApiKey { get; set; }
        public bool VoiceToVoice { get; set; }
        public string Language { get; set; } = "en"; // "en", "mr", "hi"
    }

    public class ChatResponse
    {
        public string Reply { get; set; } = string.Empty;
        public string AudioBase64 { get; set; }
    }

    public class ChatMessage
    {
        public string Role { get; set; } = string.Empty; // "user" or "assistant"
        public string Content { get; set; } = string.Empty;
    }
    public class UserManualDocument
    {
        public string document { get; set; }
        public string module { get; set; }
        public string language { get; set; }
    }
}
