using System;
using System.IO;
using System.Linq;
using SocialMediaApp.Models;

namespace SocialMediaApp.Services
{
    public class UserService
    {
        private readonly string filePath = "data/users.txt";
        private User[] users = new User[100];
        private int userCount = 0;

        public UserService()
        {
            string folder = Path.GetDirectoryName(filePath);
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            if (!File.Exists(filePath))
            {
                File.Create(filePath).Close();
            }

            LoadUsers();
        }

        public void LoadUsers()
        {
            if (!File.Exists(filePath)) return;

            string[] lines = File.ReadAllLines(filePath);
            userCount = 0;

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                User u = User.FromFileString(line);
                if (u != null && userCount < users.Length)
                {
                    users[userCount++] = u;
                }
            }
        }

        public void SaveUsers()
        {
            using (StreamWriter sw = new StreamWriter(filePath, false))
            {
                for (int i = 0; i < userCount; i++)
                {
                    sw.WriteLine(users[i].ToFileString());
                }
            }
        }

        public void AddUser(User user)
        {
            if (userCount >= users.Length)
            {
                throw new Exception("User array is full!");
            }

            user.Id = userCount == 0 ? 1 : users[userCount - 1].Id + 1;
            users[userCount++] = user;
            SaveUsers();
        }

        public User GetUserByEmail(string email)
        {
            for (int i = 0; i < userCount; i++)
            {
                if (users[i].Email.Equals(email, StringComparison.OrdinalIgnoreCase))
                    return users[i];
            }
            return null;
        }

        public User GetUserById(int id)
        {
            for (int i = 0; i < userCount; i++)
            {
                if (users[i].Id == id)
                    return users[i];
            }
            return null;
        }

        public User GetUserByUsername(string username)
        {
            for (int i = 0; i < userCount; i++)
            {
                if (users[i].UserName.Equals(username, StringComparison.OrdinalIgnoreCase))
                    return users[i];
            }
            return null;
        }

        public bool ValidateLogin(string email, string password, out User user)
        {
            user = GetUserByEmail(email);
            return user != null && user.Password == password;
        }

        public User[] GetAllUsers()
        {
            User[] result = new User[userCount];
            Array.Copy(users, result, userCount);
            return result;
        }

        public bool UpdateUser(User updatedUser)
        {
            for (int i = 0; i < userCount; i++)
            {
                if (users[i].Id == updatedUser.Id)
                {
                    users[i].FullName = updatedUser.FullName;
                    users[i].UserName = updatedUser.UserName;
                    users[i].Email = updatedUser.Email;
                    users[i].Password = updatedUser.Password;
                    users[i].Bio = updatedUser.Bio;
                    users[i].ProfilePicturePath = updatedUser.ProfilePicturePath;

                    SaveUsers();
                    return true;
                }
            }
            return false;
        }

        public bool AddFriend(int userId, int friendId)
        {
            User user = GetUserById(userId);
            User friend = GetUserById(friendId);

            if (user == null || friend == null) return false;

            if (!user.Friends.Contains(friendId))
            {
                user.Friends.AddLast(friendId);
            }

            if (!friend.Friends.Contains(userId))
            {
                friend.Friends.AddLast(userId);
            }

            SaveUsers();
            return true;
        }

        public bool RemoveFriend(int userId, int friendId)
        {
            User user = GetUserById(userId);
            User friend = GetUserById(friendId);

            if (user == null || friend == null) return false;

            user.Friends.Remove(friendId);
            friend.Friends.Remove(userId);

            SaveUsers();
            return true;
        }

        public User[] GetFriends(int userId)
        {
            User user = GetUserById(userId);
            if (user == null) return new User[0];

            return user.Friends
                .Select(friendId => GetUserById(friendId))
                .Where(friend => friend != null)
                .ToArray();
        }

        public User[] SearchUsers(string searchTerm)
        {
            return GetAllUsers()
                .Where(user => user.UserName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                              user.FullName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                .ToArray();
        }

        public User[] GetSortedFriends(int userId)
        {
            return GetFriends(userId)
                .OrderBy(friend => friend.UserName)
                .ToArray();
        }

        public bool IsFriend(int userId, int friendId)
        {
            User user = GetUserById(userId);
            return user?.Friends.Contains(friendId) ?? false;
        }
    }
}