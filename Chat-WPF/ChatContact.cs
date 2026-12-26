using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text.Json.Serialization;

namespace Chat_WPF
{
    public class ChatContact : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        public string Name { get; set; }
        public string Image { get; set; }
        public ObservableCollection<ChatMessage> Messages { get; set; } = new ObservableCollection<ChatMessage>();

        /// <summary>Kontaktlar siyahısında adın altında görünən son mesaj.</summary>
        [JsonIgnore]
        public string LastMessage
        {
            get
            {
                var last = Messages.LastOrDefault();
                if (last == null)
                    return "";
                return last.IsMine ? "Sən: " + last.Text : last.Text;
            }
        }

        public void Add(string text, bool isMine)
        {
            Messages.Add(new ChatMessage { Text = text, IsMine = isMine });
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(LastMessage)));
        }
    }
}
