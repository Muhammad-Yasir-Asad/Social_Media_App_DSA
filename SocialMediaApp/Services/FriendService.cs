using SocialMediaApp.Models;
using System;
using System.IO;

namespace SocialMediaApp.Services
{
    public class FriendService
    {
        public FriendLinkedList Friends { get; private set; } = new();
        private readonly string filePath = "data/friends.txt";

        public FriendService()
        {
            string folder = Path.GetDirectoryName(filePath);
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            if (!File.Exists(filePath))
                File.Create(filePath).Close();

            LoadFriends();
        }

        public void LoadFriends()
        {
            Friends = new FriendLinkedList();
            if (!File.Exists(filePath)) return;

            string[] lines = File.ReadAllLines(filePath);
            foreach (var line in lines)
            {
                var user = User.FromFileString(line);
                if (user != null)
                    Friends.Add(user);
            }
        }

        public void SaveFriends()
        {
            using StreamWriter sw = new(filePath, false);
            var node = Friends.Head;
            while (node != null)
            {
                sw.WriteLine(node.Friend.ToFileString());
                node = node.Next;
            }
        }

        public void AddFriend(User user)
        {
            Friends.Add(user);
            SaveFriends();
        }

        public void RemoveFriend(int id)
        {
            Friends.Remove(id);
            SaveFriends();
        }

        

      

        public User SearchUser(string query)
        {
            string usersFile = "data/users.txt";
            if (!File.Exists(usersFile)) return null;

            var lines = File.ReadAllLines(usersFile);
            foreach (var line in lines)
            {
                var user = User.FromFileString(line);

                if (user == null) continue;

                if (user.FullName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    user.UserName.Contains(query, StringComparison.OrdinalIgnoreCase))
                    return user;
            }
            return null;
        }

        public void SortFriends()
        {
            Friends.Sort();
            SaveFriends();
        }
    }
}
