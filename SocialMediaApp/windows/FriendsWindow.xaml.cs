using SocialMediaApp.Models;
using SocialMediaApp.Services;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace SocialMediaApp.windows
{
    public partial class FriendsWindow : Window
    {
        private readonly FriendService friendService;

        public FriendsWindow(FriendService service)
        {
            InitializeComponent();
            friendService = service ?? new FriendService(); 
            LoadAllUsers();
        }

      


        private void LoadAllUsers()
        {
            if (FriendStack == null || friendService == null)
                return; // prevent NullReferenceException

            FriendStack.Children.Clear();

            string usersFile = "data/users.txt";
            if (!File.Exists(usersFile)) return;

            var lines = File.ReadAllLines(usersFile);
            foreach (var line in lines)
            {
                var user = User.FromFileString(line);
                if (user == null) continue;

                Border card = new() { Style = (Style)FindResource("FriendCardStyle") };
                StackPanel panel = new() { Orientation = Orientation.Horizontal };
                TextBlock name = new() { Text = $"{user.FullName} ({user.UserName})", VerticalAlignment = VerticalAlignment.Center };

                bool isFriend = friendService.Friends?.Head != null && friendService.Friends.Search(user.UserName) != null;

                Button addBtn = new()
                {
                    Content = isFriend ? "Remove" : "Add",
                    Tag = user.Id,
                    Style = (Style)FindResource("ActionButtonStyle")
                };
                addBtn.Click += AddRemoveBtn_Click;

                panel.Children.Add(name);
                panel.Children.Add(addBtn);
                card.Child = panel;
                FriendStack.Children.Add(card);
            }
        }

       

        private void AddRemoveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int id)
            {
                var lines = File.ReadAllLines("data/users.txt");
                User user = null;
                foreach (var line in lines)
                {
                    var u = User.FromFileString(line);
                    if (u != null && u.Id == id) { user = u; break; }
                }
                if (user == null) return;

                if (friendService.Friends.Search(user.UserName) == null)
                    friendService.AddFriend(user);
                else
                    friendService.RemoveFriend(id);

                LoadAllUsers();
            }
        }

        private void SearchBtn_Click(object sender, RoutedEventArgs e)
        {
            string query = SearchBox.Text.Trim();
            if (string.IsNullOrEmpty(query)) { LoadAllUsers(); return; }

            FriendStack.Children.Clear();

            var lines = File.ReadAllLines("data/users.txt");
            foreach (var line in lines)
            {
                var user = User.FromFileString(line);
                if (user == null) continue;

                if (!user.FullName.Contains(query, System.StringComparison.OrdinalIgnoreCase) &&
                    !user.UserName.Contains(query, System.StringComparison.OrdinalIgnoreCase))
                    continue;

                Border card = new() { Style = (Style)FindResource("FriendCardStyle") };
                StackPanel panel = new() { Orientation = Orientation.Horizontal };
                TextBlock name = new() { Text = $"{user.FullName} ({user.UserName})", VerticalAlignment = VerticalAlignment.Center };

                Button addBtn = new()
                {
                    Content = friendService.Friends.Search(user.UserName) == null ? "Add" : "Remove",
                    Tag = user.Id,
                    Style = (Style)FindResource("ActionButtonStyle")
                };
                addBtn.Click += AddRemoveBtn_Click;

                panel.Children.Add(name);
                panel.Children.Add(addBtn);
                card.Child = panel;
                FriendStack.Children.Add(card);
            }
        }

        private List<User> CustomMergeSortUsers(List<User> users)
        {
            if (users.Count <= 1)
                return users;

            int mid = users.Count / 2;
            var left = CustomMergeSortUsers(users.GetRange(0, mid));
            var right = CustomMergeSortUsers(users.GetRange(mid, users.Count - mid));

            return Merge(left, right);
        }

        private List<User> Merge(List<User> left, List<User> right)
        {
            List<User> result = new List<User>();
            int i = 0, j = 0;

            while (i < left.Count && j < right.Count)
            {
                if (string.Compare(left[i].UserName, right[j].UserName, true) <= 0)
                {
                    result.Add(left[i]);
                    i++;
                }
                else
                {
                    result.Add(right[j]);
                    j++;
                }
            }

            while (i < left.Count)
            {
                result.Add(left[i]);
                i++;
            }

            while (j < right.Count)
            {
                result.Add(right[j]);
                j++;
            }

            return result;
        }


        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string query = SearchBox.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(query))
            {
                LoadAllUsers();
                return;
            }

            FriendStack.Children.Clear();

            var users = GetAllUsers();
            
            users = CustomSortUsers(users);

            int left = 0, right = users.Count - 1;
            int firstMatchIndex = -1;

           
            while (left <= right)
            {
                int mid = (left + right) / 2;
                string uname = users[mid].UserName.ToLower();
                if (uname.StartsWith(query))
                {
                    firstMatchIndex = mid;
                    right = mid - 1; 
                }
                else if (string.Compare(uname, query) < 0)
                {
                    left = mid + 1;
                }
                else
                {
                    right = mid - 1;
                }
            }

            if (firstMatchIndex == -1) return; // no matches

          
            for (int i = firstMatchIndex; i < users.Count; i++)
            {
                if (!users[i].UserName.ToLower().StartsWith(query) &&
                    !users[i].FullName.ToLower().StartsWith(query))
                    break;

                var user = users[i];
                bool isFriend = friendService.Friends?.Search(user.UserName) != null;

                Border card = new() { Style = (Style)FindResource("FriendCardStyle") };
                StackPanel panel = new() { Orientation = Orientation.Horizontal };
                TextBlock name = new() { Text = $"{user.FullName} ({user.UserName})", VerticalAlignment = VerticalAlignment.Center };

                Button addBtn = new()
                {
                    Content = isFriend ? "Remove" : "Add",
                    Tag = user.Id,
                    Style = (Style)FindResource("ActionButtonStyle")
                };
                addBtn.Click += AddRemoveBtn_Click;

                panel.Children.Add(name);
                panel.Children.Add(addBtn);
                card.Child = panel;
                FriendStack.Children.Add(card);
            }
        }



        public List<User> CustomSortUsers(List<User> users)
        {

            List<User>[] buckets = new List<User>[26];
            for (int i = 0; i < 26; i++)
                buckets[i] = new List<User>();

            foreach (var user in users)
            {
                if (string.IsNullOrEmpty(user.UserName))
                    continue;

                char first = char.ToLower(user.UserName[0]);

                if (first < 'a' || first > 'z')
                    buckets[0].Add(user);     
                else
                    buckets[first - 'a'].Add(user);
            }

            
            List<User> sorted = new List<User>();
            for (int i = 0; i < 26; i++)
                sorted.AddRange(buckets[i]);

            return sorted;
        }


        private List<User> GetAllUsers()
        {
            List<User> users = new List<User>();

            string usersFile = "data/users.txt";
            if (!File.Exists(usersFile))
                return users;

            var lines = File.ReadAllLines(usersFile);

            foreach (var line in lines)
            {
                var user = User.FromFileString(line);
                if (user == null) continue;

                users.Add(user);
            }

            return users;
        }


        private void SortBtn_Click(object sender, RoutedEventArgs e)
        {

            var users = GetAllUsers();   
            var sorted = CustomSortUsers(users);



            FriendStack.Children.Clear();

            foreach (var user in sorted)
            {
                bool isFriend = friendService.Friends?.Search(user.UserName) != null;

                Border card = new() { Style = (Style)FindResource("FriendCardStyle") };
                StackPanel panel = new() { Orientation = Orientation.Horizontal };
                TextBlock name = new() { Text = $"{user.FullName} ({user.UserName})", VerticalAlignment = VerticalAlignment.Center };

                Button addBtn = new()
                {
                    Content = isFriend ? "Remove" : "Add",
                    Tag = user.Id,
                    Style = (Style)FindResource("ActionButtonStyle")
                };
                addBtn.Click += AddRemoveBtn_Click;

                panel.Children.Add(name);
                panel.Children.Add(addBtn);
                card.Child = panel;
                FriendStack.Children.Add(card);
            }
        }

    }
}
