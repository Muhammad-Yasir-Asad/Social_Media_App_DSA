using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace SocialMediaApp.Models
{
    public class User
    {
        // Properties
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Bio { get; set; } = string.Empty;
        public string ProfilePicturePath { get; set; } = string.Empty;
        public LinkedList<int> Friends { get; set; }

        public User()
        {
            Friends = new LinkedList<int>();
        }

        public User(string fullName, string userName, string email, string password)
        {
            FullName = fullName ?? string.Empty;
            UserName = userName ?? string.Empty;
            Email = email ?? string.Empty;
            Password = password ?? string.Empty;
            Bio = string.Empty;
            ProfilePicturePath = string.Empty;
            Friends = new LinkedList<int>();
        }

        public User(int id, string fullName, string userName, string email, string password, string bio, string profilePicturePath)
        {
            Id = id;
            FullName = fullName ?? string.Empty;
            UserName = userName ?? string.Empty;
            Email = email ?? string.Empty;
            Password = password ?? string.Empty;
            Bio = bio ?? string.Empty;
            ProfilePicturePath = profilePicturePath ?? string.Empty;
            Friends = new LinkedList<int>();
        }

        public string ToFileString()
        {
            string friendsString = string.Join(",", Friends);
            return $"{Id}|{FullName}|{UserName}|{Email}|{Password}|{Bio}|{ProfilePicturePath}|{friendsString}";
        }

        public static User? FromFileString(string line)
        {
            if (string.IsNullOrWhiteSpace(line)) return null;

            string[] parts = line.Split('|');
            if (parts.Length < 7) return null;

            if (!int.TryParse(parts[0], out int id)) return null;

            string fullName = parts[1];
            string userName = parts[2];
            string email = parts[3];
            string password = parts[4];
            string bio = parts[5];
            string profilePicture = parts[6];

            User user = new User(id, fullName, userName, email, password, bio, profilePicture);

            if (parts.Length > 7 && !string.IsNullOrEmpty(parts[7]))
            {
                string[] friendIds = parts[7].Split(',');
                foreach (string friendId in friendIds)
                {
                    if (int.TryParse(friendId, out int fid))
                    {
                        user.Friends.AddLast(fid);
                    }
                }
            }

            return user;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Full Name: {FullName}");
            Console.WriteLine($"Username: {UserName}");
            Console.WriteLine($"Email: {Email}");
            Console.WriteLine($"Bio: {Bio}");
        }
    }
}