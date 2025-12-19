using Microsoft.Win32;
using SocialMediaApp.Models;
using SocialMediaApp.Services;
using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace SocialMediaApp.windows
{
    public partial class EditPostWindow : Window
    {
        private readonly Post post;
        private readonly PostService postService;

        private string? newMediaPath = null; // If user chooses new media

        public EditPostWindow(Post p, PostService ps)
        {
            InitializeComponent();
            post = p;
            postService = ps;

            // Load old caption
            CaptionBox.Text = post.Caption;

            // Load media preview
            LoadMediaPreview();
        }

        private void LoadMediaPreview()
        {
            if (post.MediaFiles == null || post.MediaFiles.Length == 0)
                return;

            string mediaPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                                            "data", "posts", post.PostId.ToString(),
                                            post.MediaFiles[0]);

            string ext = System.IO.Path.GetExtension(mediaPath).ToLower();

            MediaPreview.Child = null;

            if (ext == ".jpg" || ext == ".jpeg" || ext == ".png")
            {
                MediaPreview.Child = new Image
                {
                    Source = new BitmapImage(new Uri(mediaPath)),
                    Stretch = System.Windows.Media.Stretch.UniformToFill
                };
            }
            else
            {
                var media = new MediaElement
                {
                    Source = new Uri(mediaPath),
                    LoadedBehavior = MediaState.Manual,
                    UnloadedBehavior = MediaState.Manual
                };

                media.Loaded += (s, e) => media.Play();

                media.MediaEnded += (s, e) =>
                {
                    media.Position = TimeSpan.Zero;
                    media.Play();
                };

                MediaPreview.Child = media;
            }
        }

        private void ReplaceMedia_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog
            {
                Filter = "Media Files|*.jpg;*.jpeg;*.png;*.mp4;*.mov"
            };

            if (dlg.ShowDialog() == true)
            {
                newMediaPath = dlg.FileName;

                string ext = System.IO.Path.GetExtension(newMediaPath).ToLower();

                MediaPreview.Child = null;

                if (ext.Contains("jpg") || ext.Contains("png"))
                {
                    MediaPreview.Child = new Image
                    {
                        Source = new BitmapImage(new Uri(newMediaPath)),
                        Stretch = System.Windows.Media.Stretch.UniformToFill
                    };
                }
                else
                {
                    var media = new MediaElement
                    {
                        Source = new Uri(newMediaPath),
                        LoadedBehavior = MediaState.Manual
                    };

                    media.Loaded += (s, e2) => media.Play();
                    media.MediaEnded += (s, e2) =>
                    {
                        media.Position = TimeSpan.Zero;
                        media.Play();
                    };

                    MediaPreview.Child = media;
                }
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            post.Caption = CaptionBox.Text;

            // Replace media if chosen
            if (!string.IsNullOrEmpty(newMediaPath))
            {
                postService.ReplaceMedia(post, newMediaPath);
            }

            postService.UpdatePost(post);

            MessageBox.Show("Post updated successfully!");

            DialogResult = true;
            Close();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
