using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using SocialMediaApp.Models;
using SocialMediaApp.Services;

namespace SocialMediaApp.windows
{
    public partial class Signup : Window
    {
        private UserService userService;
        private string selectedProfilePicturePath;

        public Signup()
        {
            InitializeComponent();
            userService = new UserService();
            selectedProfilePicturePath = "";
        }

        private void Input_GotFocus(object sender, RoutedEventArgs e)
        {
            TextBox tb = sender as TextBox;
            if (tb.Foreground == Brushes.Gray)
            {
                tb.Text = "";
                tb.Foreground = Brushes.Black;
            }
        }

        private void Input_LostFocus(object sender, RoutedEventArgs e)
        {
            TextBox tb = sender as TextBox;
            if (string.IsNullOrWhiteSpace(tb.Text))
            {
                tb.Foreground = Brushes.Gray;

                if (tb.Name == "fullName") tb.Text = "Name";
                if (tb.Name == "userName") tb.Text = "Username";
                if (tb.Name == "email") tb.Text = "Email";
                if (tb.Name == "bio") tb.Text = "Bio (Optional)";
            }
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            PasswordPlaceholder.Visibility =
                string.IsNullOrEmpty(password.Password)
                ? Visibility.Visible
                : Visibility.Hidden;
        }

        private void LoginRedirect(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            MainWindow login = new MainWindow();
            login.Show();
            this.Close();
        }

        private void BtnUploadPhoto_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image files (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp|All files (*.*)|*.*";
            openFileDialog.Title = "Select Profile Picture";

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    selectedProfilePicturePath = openFileDialog.FileName;

                    // Load and display the image
                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(selectedProfilePicturePath);
                    bitmap.EndInit();

                    profilePicture.Source = bitmap;
                    profilePicturePath.Text = Path.GetFileName(selectedProfilePicturePath);

                    MessageBox.Show("Profile picture selected successfully!", "Success",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading image: {ex.Message}", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    selectedProfilePicturePath = "";
                    ResetProfilePicture();
                }
            }
        }

        private void BtnRemovePhoto_Click(object sender, RoutedEventArgs e)
        {
            selectedProfilePicturePath = "";
            ResetProfilePicture();
            MessageBox.Show("Profile picture removed.", "Information",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ResetProfilePicture()
        {
            // Reset to default avatar
            profilePicture.Source = new BitmapImage(new Uri("pack://application:,,,/SocialMediaApp;component/Assets/default-avatar.png"));
            profilePicturePath.Text = "No photo selected";
        }

        private string CopyProfilePictureToAppData(string sourcePath)
        {
            if (string.IsNullOrEmpty(sourcePath))
                return "";

            try
            {
                // Create app data directory for profile pictures
                string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                string appFolder = Path.Combine(appDataPath, "SocialMediaApp", "ProfilePictures");

                if (!Directory.Exists(appFolder))
                {
                    Directory.CreateDirectory(appFolder);
                }

                // Generate unique filename
                string extension = Path.GetExtension(sourcePath);
                string fileName = $"profile_{Guid.NewGuid()}{extension}";
                string destinationPath = Path.Combine(appFolder, fileName);

                // Copy the file
                File.Copy(sourcePath, destinationPath, true);

                return destinationPath;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving profile picture: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return "";
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            // Basic validation
            if (string.IsNullOrWhiteSpace(fullName.Text) || fullName.Text == "Name" ||
                string.IsNullOrWhiteSpace(userName.Text) || userName.Text == "Username" ||
                string.IsNullOrWhiteSpace(email.Text) || email.Text == "Email" ||
                string.IsNullOrWhiteSpace(password.Password))
            {
                MessageBox.Show("Please fill in all required fields.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Email validation
            if (!IsValidEmail(email.Text))
            {
                MessageBox.Show("Please enter a valid email address.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Check if email already exists
            if (userService.GetUserByEmail(email.Text) != null)
            {
                MessageBox.Show("Email already registered. Please login.", "Duplicate Email",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Check if username already exists
            if (userService.GetUserByUsername(userName.Text) != null)
            {
                MessageBox.Show("Username already taken. Please choose another.", "Duplicate Username",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Password strength validation
            if (password.Password.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters long.", "Weak Password",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // Process profile picture
                string savedProfilePicturePath = "";
                if (!string.IsNullOrEmpty(selectedProfilePicturePath))
                {
                    savedProfilePicturePath = CopyProfilePictureToAppData(selectedProfilePicturePath);
                }

                // Get bio
                string userBio = (bio.Text == "Bio (Optional)" || string.IsNullOrWhiteSpace(bio.Text)) ? "" : bio.Text;

                // Create user object
                User newUser = new User(fullName.Text, userName.Text, email.Text, password.Password)
                {
                    Bio = userBio,
                    ProfilePicturePath = savedProfilePicturePath
                };

                // Add user using UserService
                userService.AddUser(newUser);

                MessageBox.Show("Account created successfully!", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                // Redirect to login
                MainWindow login = new MainWindow();
                login.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating account: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}