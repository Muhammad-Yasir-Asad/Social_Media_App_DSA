using Microsoft.Win32;
using SocialMediaApp.Models;
using SocialMediaApp.Services;
using System.IO;
using System.Windows;

namespace SocialMediaApp.windows
{
    public partial class CreatePostDialog : Window
    {
        private string[] selectedFiles = new string[0];
        private readonly User currentUser;
        private readonly PostService postService = new PostService();

        public CreatePostDialog(User user)
        {
            InitializeComponent();
            currentUser = user;
        }

        private void ChooseFiles_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog { Multiselect = true, Filter = "Media|*.png;*.jpg;*.jpeg;*.mp4;*.mov" };
            if (dlg.ShowDialog() == true)
            {
                selectedFiles = dlg.FileNames;
                FilesLabel.Text = $"{selectedFiles.Length} file(s) selected";
            }
        }

        private void Post_Click(object sender, RoutedEventArgs e)
        {
            string caption = CaptionBox.Text?.Trim() ?? "";
            // Add post via PostService
            var post = postService.AddPost(currentUser.UserName, caption, selectedFiles);
            if (post != null) { MessageBox.Show("Posted!"); this.DialogResult = true; this.Close(); }
            else { MessageBox.Show("Error posting."); }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) { this.DialogResult = false; this.Close(); }
    }
}
