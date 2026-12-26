using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;

namespace Chat_WPF
{
    /// <summary>Yazışmaları istifadəçinin öz kompüterində saxlayır.</summary>
    public class ChatStorage
    {
        private readonly string _path;

        public ChatStorage(string path)
        {
            _path = path;
        }

        public static string DefaultPath => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Chat-WPF", "chats.json");

        public List<ChatContact> Load()
        {
            try
            {
                if (File.Exists(_path))
                {
                    var saved = JsonSerializer.Deserialize<List<ChatContact>>(File.ReadAllText(_path));
                    if (saved != null && saved.Count > 0)
                        return saved;
                }
            }
            catch (Exception ex) when (ex is IOException || ex is JsonException || ex is UnauthorizedAccessException)
            {
                // Fayl oxunmursa, nümunə yazışmalarla başlayırıq
            }
            return CreateSample();
        }

        public void Save(IEnumerable<ChatContact> contacts)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_path));
            File.WriteAllText(_path, JsonSerializer.Serialize(contacts.ToList()));
        }

        /// <summary>Bir yazışmanı adi mətn kimi qaytarır (faylda saxlamaq üçün).</summary>
        public static string ToText(ChatContact contact)
        {
            var text = new StringBuilder();
            foreach (var message in contact.Messages)
                text.AppendLine($"[{message.Time:dd.MM.yyyy HH:mm}] {(message.IsMine ? "Mən" : contact.Name)}: {message.Text}");
            return text.ToString();
        }

        private static List<ChatContact> CreateSample()
        {
            var gary = new ChatContact { Name = "Gary Ishden tanis", Image = "/Resource/man_1.jpg" };
            gary.Add("Salam Ayqa Veziyyet", false);
            gary.Add("Saqol de gorey yene ne ishin duhsub?))", true);
            gary.Add("Hec ayqam dedim halini sorushum ureym qurvan)))", false);
            gary.Add("Yaxshi. Oldu.", true);

            var hemid = new ChatContact { Name = "Hemid 2018 universitet kruqu", Image = "/Resource/man_1.jpg" };
            hemid.Add("Dermanin ola belke basim pis agriyir", false);

            var farid = new ChatContact { Name = "Farid Qurbanov", Image = "/Resource/Man_2.jpg" };
            farid.Add("VAR GENCEDE BIDENE...", false);

            var lara = new ChatContact { Name = "Lara Croft", Image = "/Resource/Women_1.jpg" };
            lara.Add("BAGCADA ISHIM CIXDI BU...", false);

            var csharp = new ChatContact { Name = "C#", Image = "/Resource/download.png" };
            csharp.Add("C# NEDI????????????????????", false);

            return new List<ChatContact> { gary, hemid, farid, lara, csharp };
        }
    }
}
