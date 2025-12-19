using SocialMediaApp.Models;
using SocialMediaApp.Services;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace SocialMediaApp.windows
{
    public partial class CommentWindow : Window
    {
        private Post post;
        private User loggedUser;          // The currently logged-in user
        private PostService postService;
        public CommentWindow(Post post, User loggedUser, PostService postService)
        {
            InitializeComponent();
            this.post = post;
            this.loggedUser = loggedUser;
            this.postService = postService;
            LoadComments();
        }

        private void LoadComments()
        {
            CommentsStack.Children.Clear();
            string profilePicPath = @"C:\Users\User\Pictures\SocialMediaApp\SocialMediaApp\bin\Debug\net8.0-windows\data\users.txt";

            foreach (var c in post.Comments)
            {
                var commentRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 6, 0, 6) };

                // Load avatar
                string avatarPath = "";
                if (File.Exists(profilePicPath))
                {
                    foreach (var line in File.ReadAllLines(profilePicPath))
                    {
                        var parts = line.Split('|');
                        if (parts.Length >= 7 && parts[2] == c.UserName)
                        {
                            avatarPath = parts[6];
                            break;
                        }
                    }
                }
                var cAvatar = new Ellipse { Width = 30, Height = 30, Margin = new Thickness(0, 0, 6, 0) };
                cAvatar.Fill = !string.IsNullOrEmpty(avatarPath) && File.Exists(avatarPath)
                    ? new ImageBrush(new BitmapImage(new Uri(avatarPath, UriKind.Absolute)))
                    : new ImageBrush(new BitmapImage(new Uri("C:\\Users\\User\\Pictures\\SocialMediaApp\\SocialMediaApp\\Assests\\profile.png", UriKind.Relative)));
                commentRow.Children.Add(cAvatar);

                var textStack = new StackPanel();
                textStack.Children.Add(new TextBlock { Text = c.UserName, FontWeight = FontWeights.Bold, FontSize = 12 });
                textStack.Children.Add(new TextBlock { Text = c.Text, FontSize = 12, TextWrapping = TextWrapping.Wrap });
                textStack.Children.Add(new TextBlock { Text = GetTimeAgo(c.Time), FontSize = 10, Foreground = Brushes.Gray });

                commentRow.Children.Add(textStack);
                CommentsStack.Children.Add(commentRow);
            }
        }

        private string GetTimeAgo(System.DateTime dt)
        {
            var ts = System.DateTime.Now - dt;
            if (ts.TotalMinutes < 1) return "Just now";
            if (ts.TotalMinutes < 60) return $"{(int)ts.TotalMinutes}m ago";
            if (ts.TotalHours < 24) return $"{(int)ts.TotalHours}h ago";
            if (ts.TotalDays < 7) return $"{(int)ts.TotalDays}d ago";
            return dt.ToString("MMM dd");
        }

        private void PostComment_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(CommentBox.Text) || CommentBox.Text == "Add a comment...") return;
            var cm = new Comment(loggedUser.UserName, CommentBox.Text.Trim());
            postService.AddComment(post.PostId, cm);
            CommentBox.Text = "Add a comment...";
            LoadComments();
        }

        private void CommentBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (CommentBox.Text == "Add a comment...") CommentBox.Text = "";
            CommentBox.Foreground = Brushes.Black;
        }

        private void CommentBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(CommentBox.Text))
            {
                CommentBox.Text = "Add a comment...";
                CommentBox.Foreground = Brushes.Gray;
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
