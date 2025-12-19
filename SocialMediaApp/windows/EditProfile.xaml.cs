using Microsoft.Win32;
using SocialMediaApp.Models;
using SocialMediaApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;


namespace SocialMediaApp.windows
{
    
    public partial class EditProfile : Window
    {
        User currentUser;
        public EditProfile(User currentUser)
        {
            InitializeComponent();
            this.currentUser = currentUser;
            fillTextboxes();
        }
        
        private void fillTextboxes()
        {
            NameBox.Text = currentUser.FullName;
            UserNameBox.Text = currentUser.UserName;
            EmailBox.Text = currentUser.Email;
            PasswordBox.Password = currentUser.Password;
        }

        private void ChangePhoto_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Images|*.png;*.jpg;*.jpeg";

            if (dlg.ShowDialog() == true)
            {
                ProfileImage.Source = new BitmapImage(new System.Uri(dlg.FileName));
            }
        }

        private void SaveChanges_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text) ||
                string.IsNullOrWhiteSpace(UserNameBox.Text) ||
                string.IsNullOrWhiteSpace(EmailBox.Text))
            {
                MessageBox.Show("Fields cannot be empty!", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Update user object
            currentUser.FullName = NameBox.Text.Trim();
            currentUser.UserName = UserNameBox.Text.Trim();
            currentUser.Email = EmailBox.Text.Trim();

            
            currentUser.Password = PasswordBox.Password.Trim();

            
            UserService service = new UserService();
            bool result = service.UpdateUser(currentUser);

            if (result)
            {
                MessageBox.Show("Profile updated successfully!", "Saved",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Error: Could not update user!", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


    }
}
