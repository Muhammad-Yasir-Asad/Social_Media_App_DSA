using System;

namespace SocialMediaApp.Models
{
    public class HistoryAction
    {
        public string ActionType { get; set; }
        public int? PostId { get; set; }
        public Post DeletedPostBackup { get; set; }
        public DateTime Time { get; set; } = DateTime.Now;

        public HistoryAction(string actionType, int? postId = null, Post deletedPostBackup = null)
        {
            ActionType = actionType;
            PostId = postId;
            DeletedPostBackup = deletedPostBackup;
        }

        public string ToFileString()
        {
            return $"{ActionType}|{PostId}|{DeletedPostBackup?.ToFileString() ?? ""}";
        }

        public static HistoryAction FromFileString(string line)
        {
            if (string.IsNullOrWhiteSpace(line)) return null;

            var parts = line.Split('|');
            if (parts.Length < 2) return null;

            string type = parts[0];
            int? postId = string.IsNullOrEmpty(parts[1]) ? null : int.Parse(parts[1]);

            return new HistoryAction(type, postId, null);
        }
    }
}
