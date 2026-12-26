using System;
using System.Text.Json.Serialization;

namespace Chat_WPF
{
    public class ChatMessage
    {
        public string Text { get; set; }
        public DateTime Time { get; set; } = DateTime.Now;
        public bool IsMine { get; set; }

        [JsonIgnore]
        public string TimeText => Time.ToString("HH:mm");
    }
}
