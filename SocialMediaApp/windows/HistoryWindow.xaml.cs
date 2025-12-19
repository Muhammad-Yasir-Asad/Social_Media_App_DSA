using SocialMediaApp.Models;
using SocialMediaApp.Services;
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace SocialMediaApp.windows
{
    public partial class HistoryWindow : Window
    {
        private readonly HistoryService historyService;
        private readonly PostService postService;

        public HistoryWindow(HistoryService historyService, PostService postService)
        {
            InitializeComponent();

            this.historyService = historyService ?? throw new ArgumentNullException(nameof(historyService));
            this.postService = postService ?? throw new ArgumentNullException(nameof(postService));

            // Call LoadHistory after ComboBox is ready
            Loaded += (_, __) => LoadHistory();
        }

        private void LoadHistory(string filter = "All")
        {
            if (HistoryStack == null) return; // Safe check
            HistoryStack.Children.Clear();

            var actions = historyService?.GetAllHistory() ?? new List<HistoryAction>();

            if (!string.IsNullOrEmpty(filter) && filter != "All")
            {
                actions = filter switch
                {
                    "View" => actions.Where(a => a?.ActionType == "ViewPost").ToList(),
                    "Like" => actions.Where(a => a?.ActionType == "LikePost").ToList(),
                    "Delete" => actions.Where(a => a?.ActionType == "DeletePost").ToList(),
                    _ => actions
                };
            }

            foreach (var action in actions)
            {
                if (action == null) continue;

                Border card = new() { Style = (Style)FindResource("HistoryCardStyle") };
                StackPanel main = new() { Orientation = Orientation.Vertical };

                Grid topGrid = new();
                topGrid.ColumnDefinitions.Add(new ColumnDefinition());
                topGrid.ColumnDefinitions.Add(new ColumnDefinition() { Width = GridLength.Auto });
                topGrid.ColumnDefinitions.Add(new ColumnDefinition() { Width = GridLength.Auto });

                // Icon + Description
                StackPanel iconDescStack = new() { Orientation = Orientation.Horizontal };
                TextBlock iconText = new()
                {
                    Text = GetActionIcon(action),
                    FontSize = 16,
                    Margin = new Thickness(0, 0, 6, 0),
                    VerticalAlignment = VerticalAlignment.Center
                };
                TextBlock descText = new()
                {
                    Text = GetActionDescription(action),
                    FontSize = 14,
                    VerticalAlignment = VerticalAlignment.Center,
                    Foreground = Brushes.Black
                };
                iconDescStack.Children.Add(iconText);
                iconDescStack.Children.Add(descText);
                Grid.SetColumn(iconDescStack, 0);

                // Timestamp
                TextBlock timeText = new()
                {
                    Text = action.Time.ToString("g"),
                    FontSize = 11,
                    Foreground = Brushes.Gray,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(10, 0, 10, 0)
                };
                Grid.SetColumn(timeText, 1);

                // Undo Button
                Button undoBtn = new() { Style = (Style)FindResource("UndoButtonStyle"), Tag = action, Content = "Undo" };
                undoBtn.Click += UndoBtn_Click;
                Grid.SetColumn(undoBtn, 2);

                topGrid.Children.Add(iconDescStack);
                topGrid.Children.Add(timeText);
                topGrid.Children.Add(undoBtn);
                main.Children.Add(topGrid);

                // Post preview
                Post post = null;
                if (action.ActionType == "DeletePost")
                    post = action.DeletedPostBackup;
                else if (action.PostId.HasValue)
                    post = postService?.LoadPost(action.PostId.Value);

                if (post?.MediaFiles?.Length > 0)
                {
                    string mediaFile = post.MediaFiles[0];
                    string mediaPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data", "posts", post.PostId.ToString(), mediaFile);
                    string backupPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data", "posts", "deleted_backup", post.PostId.ToString(), mediaFile);
                    string finalPath = File.Exists(mediaPath) ? mediaPath : File.Exists(backupPath) ? backupPath : null;

                    //if (!string.IsNullOrEmpty(finalPath))
                    //{
                    //    Image img = new()
                    //    {
                    //        Source = new BitmapImage(new Uri(finalPath)),
                    //        Height = 200,
                    //        Stretch = Stretch.UniformToFill,
                    //        Margin = new Thickness(0, 10, 0, 5),
                    //        Clip = new RectangleGeometry(new Rect(0, 0, 400, 200), 14, 14)
                    //    };
                    //    main.Children.Add(img);
                    //}
                }

                card.Child = main;
                HistoryStack.Children.Add(card);
            }
        }


        private string GetActionIcon(HistoryAction action)
        {
            return action.ActionType switch
            {
                "ViewPost" => "👁️",
                "LikePost" => "❤️",
                "DeletePost" => "🗑️",
                _ => "ℹ️"
            };
        }

        private string GetActionDescription(HistoryAction action)
        {
            if (action == null) return string.Empty;

            return action.ActionType switch
            {
                
                "LikePost" => action.PostId.HasValue ? $"Liked Post {action.PostId}" : "Liked Post",
                "DeletePost" => action.DeletedPostBackup != null ? $"Deleted Post {action.DeletedPostBackup.PostId}" : "Deleted Post",
                _ => action.ActionType
            };
        }


        private void UndoBtn_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn || btn.Tag is not HistoryAction action) return;

            switch (action.ActionType)
            {
                case "LikePost":
                    if (action.PostId.HasValue)
                        postService.UnlikePost(action.PostId.Value);
                    break;
                case "DeletePost":
                    if (action.DeletedPostBackup != null)
                        postService.RestorePost(action.DeletedPostBackup);
                    break;
            }

            historyService.UndoLastAction();
            LoadHistory(FilterComboBox?.SelectedItem is ComboBoxItem ci ? ci.Content.ToString() : "All");

        }

        private void FilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (FilterComboBox.SelectedItem is ComboBoxItem ci)
                LoadHistory(ci.Content.ToString());
        }
    } }