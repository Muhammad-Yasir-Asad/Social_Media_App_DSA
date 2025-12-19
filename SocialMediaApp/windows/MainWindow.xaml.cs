using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SocialMediaApp.Models;
using SocialMediaApp.Services;

namespace SocialMediaApp.windows
{
    public partial class MainWindow : Window
    {
        private UserService userService;

        public MainWindow()
        {
            InitializeComponent();
            userService = new UserService(); 
        }

        // Email placeholder logic
        private void Email_GotFocus(object sender, RoutedEventArgs e)
        {
            TextBox tb = sender as TextBox;
            if (tb.Text == "Email")
            {
                tb.Text = "";
                tb.Foreground = Brushes.Black;
            }
        }

        private void Email_LostFocus(object sender, RoutedEventArgs e)
        {
            TextBox tb = sender as TextBox;
            if (string.IsNullOrWhiteSpace(tb.Text))
            {
                tb.Text = "Email";
                tb.Foreground = Brushes.Gray;
            }
        }

        // Password placeholder logic
        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            PasswordPlaceholder.Visibility =
                string.IsNullOrEmpty(PasswordBox.Password)
                ? Visibility.Visible
                : Visibility.Hidden;
        }

        // Open Signup window
        private void OpenSignupPage(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            Signup signupWindow = new Signup();
            signupWindow.Show();
            this.Hide();
        }

        // Login button click
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string emailInput = EmailBox.Text.Trim();
            string passwordInput = PasswordBox.Password;

            // Validation
            if (string.IsNullOrWhiteSpace(emailInput) || emailInput == "Email" ||
                string.IsNullOrWhiteSpace(passwordInput))
            {
                MessageBox.Show("Please enter both email and password.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Check login
            if (userService.ValidateLogin(emailInput, passwordInput, out User loggedInUser))
            {
                MessageBox.Show($"Welcome {loggedInUser.FullName}!", "Login Successful", MessageBoxButton.OK, MessageBoxImage.Information);

                FeedWindow feed = new FeedWindow(loggedInUser);
                feed.Show();
                this.Close();
                
            }
            else
            {
                MessageBox.Show("Invalid email or password.", "Login Failed", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
