using System;
using System.Collections.Generic;
using System.Linq;

namespace SocialMediaApp.Models
{
    public class Post
    {
        public int PostId { get; set; }
        public string AuthorUserName { get; set; } = string.Empty;
        public string Caption { get; set; } = string.Empty;
        public string[] MediaFiles { get; set; } = Array.Empty<string>();
        public int Likes { get; set; } = 0;
        public List<Comment> Comments { get; set; } = new List<Comment>();
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public Post()
        {
            Comments = new List<Comment>();
        }

        public Post(int postId, string authorUserName, string caption, string[] mediaFiles)
        {
            PostId = postId;
            AuthorUserName = authorUserName ?? string.Empty;
            Caption = caption ?? string.Empty;
            MediaFiles = mediaFiles ?? Array.Empty<string>();
            Likes = 0;
            Comments = new List<Comment>();
            CreatedAt = DateTime.Now;
        }

        // Like / Unlike helper methods
        public void Like() => Likes++;
        public void Unlike() { if (Likes > 0) Likes--; }

        // Serialize to string for saving in file
        public string ToFileString()
        {
            string captionEsc = (Caption ?? string.Empty).Replace("|", "¦");
            string mediaStr = MediaFiles == null ? "" : string.Join(",", MediaFiles);
            string commentsStr = Comments == null ? "" : string.Join(";;", Comments.Select(c => c.ToFileString()));
            return $"{PostId}|{AuthorUserName}|{captionEsc}|{mediaStr}|{Likes}|{commentsStr}|{CreatedAt.Ticks}";
        }

        // Deserialize from file string
        public static Post? FromFileString(string line)
        {
            if (string.IsNullOrWhiteSpace(line)) return null;

            var parts = line.Split('|');
            if (parts.Length < 7) return null;

            if (!int.TryParse(parts[0], out int postId)) return null;

            string author = parts[1];
            string caption = (parts[2] ?? string.Empty).Replace("¦", "|");

            string[] mediaFiles = string.IsNullOrEmpty(parts[3])
                ? Array.Empty<string>()
                : parts[3].Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

            int likes = 0;
            int.TryParse(parts[4], out likes);

            var comments = new List<Comment>();
            if (!string.IsNullOrEmpty(parts[5]))
            {
                var cParts = parts[5].Split(new[] { ";;" }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var cStr in cParts)
                {
                    var c = Comment.FromFileString(cStr);
                    if (c != null) comments.Add(c);
                }
            }

            long ticks = 0;
            long.TryParse(parts[6], out ticks);
            var createdAt = ticks > 0 ? new DateTime(ticks) : DateTime.Now;

            return new Post(postId, author, caption, mediaFiles)
            {
                Likes = likes,
                Comments = comments,
                CreatedAt = createdAt
            };
        }
    }
}
