    using Microsoft.Win32;
    using SocialMediaApp.Models;
    using SocialMediaApp.Services;
    using System;
    using System.IO;
    using System.Linq;
    using System.Windows;
    using System.Windows.Controls;
    using System.Windows.Controls.Primitives;
    using System.Windows.Documents;
    using System.Windows.Media;
    using System.Windows.Media.Imaging;
    using System.Windows.Shapes;
    using Path = System.IO.Path;

    namespace SocialMediaApp.windows
    {
        public partial class FeedWindow : Window
        {
            private readonly UserService userService;
            private HistoryService historyService;
            private readonly PostService postService;
            private User loggedUser;
            private FriendService friendService;
            private bool isSidebarExpanded = true;
            private string currentUserProfilePath = string.Empty;

            public FeedWindow(User user)
            {
                InitializeComponent();

                // Initialize services with proper null handling
                userService = new UserService();
                postService = new PostService();
                historyService = new HistoryService(postService);
                postService.SetHistory(historyService);

                
                friendService = new FriendService(); 

                // Set logged user
                loggedUser = user ?? throw new ArgumentNullException(nameof(user));

                LoadCurrentUserProfile();
                UpdateSidebarState();


                LoadFriends();
                LoadFeed();

                SearchBox.GotFocus += (s, e) =>
                {
                    if (SearchBox.Text == "" && SearchBox.Tag != null)
                    {
                        SearchBox.Foreground = Brushes.Black;
                    }
                };
            }

            private void LoadCurrentUserProfile()
            {
                try
                {
                    if (loggedUser == null) return;

                    // Use UserService to get the full user object
                    var currentUser = userService.GetUserByUsername(loggedUser.UserName);

                string profilePath = currentUser.ProfilePicturePath?.Trim();

                if (currentUser != null && !string.IsNullOrEmpty(currentUser.ProfilePicturePath) && File.Exists(currentUser.ProfilePicturePath))
                    {
                        currentUserProfilePath = currentUser.ProfilePicturePath;
                       

                        // Load profile picture
                        var bitmap = new BitmapImage();
                        bitmap.BeginInit();
                        bitmap.UriSource = new Uri(currentUserProfilePath, UriKind.Absolute);
                        bitmap.CacheOption = BitmapCacheOption.OnLoad;
                        bitmap.EndInit();

                        TopProfilePicture.Source = bitmap;
                        TopProfileUsername.Text = "@" + currentUser.UserName;
                    }
                    else
                    {
                        // Fallback if profile picture doesn't exist
                        TopProfilePicture.Source = new BitmapImage(new Uri("C:\\Users\\User\\Pictures\\SocialMediaApp\\SocialMediaApp\\Assests\\profile.png", UriKind.Relative));
                        TopProfileUsername.Text = "@" + loggedUser.UserName;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading user profile: {ex.Message}");
                }
            }


            private void Window_SizeChanged(object sender, SizeChangedEventArgs e)
            {
                UpdateSidebarState();
            }

            private void UpdateSidebarState()
            {
                // Auto-adjust sidebar based on window width
                if (this.ActualWidth < 1000)
                {
                    // Minimized state - icons only
                    CollapseSidebar();
                }
                else
                {
                    // Expanded state - icons with text
                    ExpandSidebar();
                }
            }

            private void ExpandSidebar()
            {
                if (!isSidebarExpanded)
                {
                    isSidebarExpanded = true;
                    LeftCol.MaxWidth = 240;
                    LeftCol.MinWidth = 200;

                    // Show all text labels
                    HomeText.Visibility = Visibility.Visible;
                    SearchText.Visibility = Visibility.Visible;
                    TrendingText.Visibility = Visibility.Visible;
                    CreateText.Visibility = Visibility.Visible;
                    
                }
            }

            private void CollapseSidebar()
            {
                if (isSidebarExpanded)
                {
                    isSidebarExpanded = false;
                    LeftCol.MaxWidth = 72;
                    LeftCol.MinWidth = 72;

                    // Hide all text labels
                    HomeText.Visibility = Visibility.Collapsed;
                    SearchText.Visibility = Visibility.Collapsed;
                    TrendingText.Visibility = Visibility.Collapsed;
                    CreateText.Visibility = Visibility.Collapsed;
                    
                }
            }

            private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
            {
                string kw = SearchBox.Text?.Trim();
                if (string.IsNullOrEmpty(kw))
                {
                    LoadFeed();
                    return;
                }

                var list = postService.SearchPosts(kw);
                FeedStack.Children.Clear();
                foreach (var p in list)
                    FeedStack.Children.Add(BuildPostCard(p));
            }

            private void SortCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
            {
                if (!IsLoaded) return;

                if (SortCombo?.SelectedItem is ComboBoxItem cbItem)
                {
                    string option = cbItem.Content?.ToString() ?? string.Empty;
                    if (string.IsNullOrEmpty(option)) return;

                    var list = postService.SortPosts(option.Replace(" ", ""));


                    FeedStack.Children.Clear();
                    foreach (var p in list)
                        FeedStack.Children.Add(BuildPostCard(p));
                }
            }

            private void LoadFriends()
            {
                var arr = userService.GetAllUsers();
                FriendsList.ItemsSource = arr;
            }

            private void LoadFeed()
            {
                FeedStack.Children.Clear();
                var queue = postService.LoadAllPostsQueue();
                foreach (var post in queue)
                {
                    FeedStack.Children.Add(BuildPostCard(post));
                }
            }

            // Build a UI card for a post
            private Border BuildPostCard(Post post)
            {
                var b = new Border
                {
                    Style = (Style)FindResource("PostCardStyle"),
                    Width = 500,
                    Background = Brushes.White,
                    Margin = new Thickness(0, 12, 0, 12)
                };

                var main = new StackPanel();

                // ------------------ HEADER ------------------
                var header = new DockPanel { Margin = new Thickness(6, 6, 6, 12) };

                // Profile avatar
                var avatar = new Ellipse { Width = 44, Height = 44 };
                string profilePicPath = @"C:\Users\User\Pictures\SocialMediaApp\SocialMediaApp\bin\Debug\net8.0-windows\data\users.txt";
                string avatarPath = "";
                if (File.Exists(profilePicPath))
                {
                    foreach (var line in File.ReadAllLines(profilePicPath))
                    {
                        var parts = line.Split('|');
                        if (parts.Length >= 7 && parts[2] == post.AuthorUserName)
                        {
                            avatarPath = parts[6];
                            break;
                        }
                    }
                }
                avatar.Fill = !string.IsNullOrEmpty(avatarPath) && File.Exists(avatarPath)
                              ? new ImageBrush(new BitmapImage(new Uri(avatarPath, UriKind.Absolute)))
                              : new ImageBrush(new BitmapImage(new Uri("C:\\Users\\User\\Pictures\\SocialMediaApp\\SocialMediaApp\\Assests\\profile.png", UriKind.Relative)));
                DockPanel.SetDock(avatar, Dock.Left);
                header.Children.Add(avatar);

                // Username + time
                var authorStack = new StackPanel { Margin = new Thickness(8, 0, 0, 0) };
                string timeAgo = GetTimeAgo(post.CreatedAt);
                var usernameText = new TextBlock
                {
                    FontWeight = FontWeights.Bold,
                    FontSize = 14
                };
                usernameText.Inlines.Add(new Run(post.AuthorUserName + " "));
                usernameText.Inlines.Add(new Run("• " + timeAgo) { Foreground = Brushes.Gray, FontWeight = FontWeights.Normal });
                authorStack.Children.Add(usernameText);

                authorStack.Children.Add(new TextBlock
                {
                    Text = "Suggested for you",
                    FontSize = 11,
                    Foreground = Brushes.Gray
                });

                DockPanel.SetDock(authorStack, Dock.Left);
                header.Children.Add(authorStack);

                // 3-dot menu
                var menuBtn = new Button
                {
                    Content = "⋮",
                    FontSize = 16,
                    Background = Brushes.Transparent,
                    BorderBrush = Brushes.Transparent,
                    Cursor = System.Windows.Input.Cursors.Hand,
                    HorizontalAlignment = HorizontalAlignment.Right
                };
                menuBtn.Click += (s, e) =>
                {
                    var menu = new ContextMenu();
                    if (loggedUser != null && post.AuthorUserName.Equals(loggedUser.UserName, StringComparison.OrdinalIgnoreCase))
                    {
                        var editItem = new MenuItem { Header = "Edit" };
                        editItem.Click += (_, __) => EditPost_Click(post);

                        var delItem = new MenuItem { Header = "Delete" };
                        delItem.Click += (_, __) =>
                        {
                            if (MessageBox.Show("Delete post?", "Confirm", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                            {
                                postService.DeletePostWithHistory(post.PostId);
                                LoadFeed();
                            }
                        };
                        menu.Items.Add(editItem);
                        menu.Items.Add(delItem);
                    }
                    menu.IsOpen = true;
                };
                DockPanel.SetDock(menuBtn, Dock.Right);
                header.Children.Add(menuBtn);

                main.Children.Add(header);

                // ------------------ MEDIA ------------------
                if (post.MediaFiles != null && post.MediaFiles.Length > 0)
                {
                    foreach (var mf in post.MediaFiles)
                    {
                        string mediaPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data", "posts", post.PostId.ToString(), mf);
                        if (!File.Exists(mediaPath)) continue;

                        string ext = Path.GetExtension(mf).ToLowerInvariant();
                        if (ext == ".png" || ext == ".jpg" || ext == ".jpeg" || ext == ".bmp")
                        {
                            var bmp = new BitmapImage();
                            bmp.BeginInit();
                            bmp.CacheOption = BitmapCacheOption.OnLoad;   // IMPORTANT
                            bmp.UriSource = new Uri(mediaPath, UriKind.Absolute);
                            bmp.EndInit();
                            bmp.Freeze(); // IMPORTANT

                            main.Children.Add(new Image
                            {
                                Source = bmp,
                                Width = 480,
                                Height = 480,
                                Stretch = Stretch.UniformToFill,
                                Margin = new Thickness(0, 6, 0, 6)
                            });

                        }
                        else
                        {
                            var grid = new Grid { Width = 500, Height = 888, Margin = new Thickness(0, 6, 0, 6) };

                            var media = new MediaElement
                            {
                                Source = new Uri(mediaPath, UriKind.Absolute),
                                LoadedBehavior = MediaState.Manual,
                                UnloadedBehavior = MediaState.Manual, // VERY IMPORTANT for looping
                                Stretch = Stretch.UniformToFill,
                                Volume = 0.5 // optional
                            };

                            grid.Children.Add(media);

                            // Auto-play when loaded
                            media.Loaded += (s, e) =>
                            {
                                try
                                {
                                    media.Play();
                                }
                                catch { }
                            };

                            // LOOP the video
                            media.MediaEnded += (s, e) =>
                            {
                                media.Position = TimeSpan.Zero;
                                media.Play();
                            };

                            main.Children.Add(grid);
                        }

                    }
                }

                // ------------------ CAPTION BELOW MEDIA ------------------
                if (!string.IsNullOrWhiteSpace(post.Caption))
                {
                    var captionStack = new StackPanel { Margin = new Thickness(6, 4, 6, 12) };
                    captionStack.Children.Add(new TextBlock
                    {
                        Text = post.Caption,
                        TextWrapping = TextWrapping.Wrap,
                        FontSize = 13
                    });
                    main.Children.Add(captionStack);
                }

                // ------------------ ACTIONS ------------------
                var actions = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(6, 6, 6, 6) };
                var likeBtn = new Button
                {
                    Content = $"❤️ {post.Likes}",
                    Background = Brushes.Transparent,
                    BorderBrush = Brushes.Transparent,
                    Cursor = System.Windows.Input.Cursors.Hand
                };
                likeBtn.Click += (s, e) =>
                {
                    postService.LikePostWithHistory(post.PostId);
                    var updated = postService.LoadPost(post.PostId);
                    likeBtn.Content = $"❤️ {updated?.Likes ?? post.Likes}";
                    likeBtn.Foreground = Brushes.Red;
                };
                actions.Children.Add(likeBtn);

                var commentBtn = new Button
                {
                    Content = $"💬 {post.Comments?.Count ?? 0}",
                    Background = Brushes.Transparent,
                    BorderBrush = Brushes.Transparent,
                    Cursor = System.Windows.Input.Cursors.Hand,
                    Margin = new Thickness(8, 0, 0, 0)
                };
                commentBtn.Click += (s, e) =>
                {
                    var commentWindow = new CommentWindow(post, loggedUser, postService);
                    commentWindow.Owner = Application.Current.MainWindow;
                    commentWindow.ShowDialog();
                };
                actions.Children.Add(commentBtn);
                main.Children.Add(actions);

                // ------------------ ADD COMMENT ------------------
                // ------------------ ADD COMMENT ------------------
                var commentRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(6, 12, 6, 12) };
                var commentBox = new TextBox
                {
                    Width = 400,
                    FontSize = 13,
                    BorderThickness = new Thickness(0, 0, 0, 1),
                    BorderBrush = Brushes.Gray,
                    Background = Brushes.Transparent,
                    Foreground = Brushes.Black,
                    Text = "Add a comment..."
                };
                commentBox.GotFocus += (s, e) =>
                {
                    if (commentBox.Text == "Add a comment...") commentBox.Text = "";
                };
                commentRow.Children.Add(commentBox);

                var postText = new TextBlock
                {
                    Text = "Post",
                    Foreground = Brushes.Blue,
                    FontWeight = FontWeights.SemiBold,
                    Margin = new Thickness(8, 0, 0, 0),
                    Cursor = System.Windows.Input.Cursors.Hand
                };
                postText.MouseLeftButtonUp += (s, e) =>
                {
                    if (string.IsNullOrWhiteSpace(commentBox.Text) || commentBox.Text == "Add a comment...") return;

                    var cm = new Comment(loggedUser.UserName, commentBox.Text.Trim());
                    postService.AddComment(post.PostId, cm);

                    // DYNAMICALLY add comment to UI without reloading all posts
                    var commentStack = new StackPanel { Margin = new Thickness(6, 4, 6, 6) };
                    commentStack.Children.Add(new TextBlock { Text = $"{cm.UserName}: {cm.Text}", FontSize = 12, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 2) });

                    main.Children.Insert(main.Children.IndexOf(commentRow), commentStack);

                    commentBox.Text = "Add a comment...";
                };
                commentRow.Children.Add(postText);
                main.Children.Add(commentRow);


                b.Child = main;
                return b;
            }


            private string GetTimeAgo(DateTime dt)
            {
                var ts = DateTime.Now - dt;
                if (ts.TotalMinutes < 1) return "Just now";
                if (ts.TotalMinutes < 60) return $"{(int)ts.TotalMinutes}m ago";
                if (ts.TotalHours < 24) return $"{(int)ts.TotalHours}h ago";
                if (ts.TotalDays < 7) return $"{(int)ts.TotalDays}d ago";
                return dt.ToString("MMM dd");
            }


            // Create new post
            private void CreatePost_Click(object sender, RoutedEventArgs e)
            {
                // simple dialog to input caption and pick media
                var dlg = new CreatePostDialog(loggedUser); // we'll use a simple WPF window (implement below)
                dlg.Owner = this;
                if (dlg.ShowDialog() == true)
                {
                    LoadFeed();
                }
            }

            private void EditPost_Click(Post post)
            {
                var edit = new EditPostWindow(post, postService);
                edit.Owner = this;

                if (edit.ShowDialog() == true)
                    LoadFeed();
            }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            var key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\SocialMediaApp", true);
            key?.SetValue("LoggedInUser", "");
            key?.Close();

            MessageBox.Show("Logged out successfully!");

           MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }


        private void HideSidebarText()
            {
                HomeText.Visibility = Visibility.Collapsed;
                SearchText.Visibility = Visibility.Collapsed;
                TrendingText.Visibility = Visibility.Collapsed;
              
            }

            private void ShowSidebarText()
            {
                HomeText.Visibility = Visibility.Visible;
                SearchText.Visibility = Visibility.Visible;
                TrendingText.Visibility = Visibility.Visible;
              
            }

            private void SidebarButton_Click(object sender, RoutedEventArgs e)
            {
                if (sender is ToggleButton btn && btn.Tag != null)
                {
                    string tag = btn.Tag.ToString() ?? string.Empty;

                    switch (tag)
                    {
                        case "Home":
                            LoadFeed();
                            break;
                        case "Search":
                            FriendsWindow friendsWindow = new FriendsWindow(friendService);
                            friendsWindow.Show();
                            break;
                        case "Trending":
                            HistoryWindow history = new HistoryWindow(historyService, postService);
                            history.Show();
                            break;
                        case "Create":
                            CreatePost_Click(sender, e);
                            break;
                        case "Profile":
                            EditProfile editProfile = new EditProfile(loggedUser);
                            editProfile.Show();
                            break;
                    }
                }
            }
        }
        }