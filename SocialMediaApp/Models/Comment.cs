using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialMediaApp.Models
{
    public class Comment
    {
        public string UserName { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public DateTime Time { get; set; }

        public Comment() { }

        public Comment(string userName, string text)
        {
            UserName = userName ?? string.Empty;
            Text = text ?? string.Empty;
            Time = DateTime.Now;
        }

        public string ToFileString()
        {
            string textEsc = (Text ?? string.Empty).Replace("|", "¦").Replace(";;", "¤¤");
            return $"{UserName}|{textEsc}|{Time.Ticks}";
        }

        public static Comment? FromFileString(string line)
        {
            if (string.IsNullOrWhiteSpace(line)) return null;

            var parts = line.Split('|');
            if (parts.Length < 3) return null;

            string userName = parts[0];
            string text = (parts[1] ?? string.Empty).Replace("¦", "|").Replace("¤¤", ";;");

            if (!long.TryParse(parts[2], out long ticks)) return null;

            return new Comment(userName, text) { Time = new DateTime(ticks) };
        }
    }
}
