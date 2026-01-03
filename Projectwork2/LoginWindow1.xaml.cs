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

namespace Projectwork2
{
    /// <summary>
    /// Interaction logic for LoginWindow1.xaml
    /// </summary>
    public partial class LoginWindow1 : Window
    {
        public LoginWindow1()
        {
            InitializeComponent();
            LoginBtn.Click += LoginButton_Click; // Attach event handler for the LoginButton
                                                 // Add any other initialization code here if needed
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string user = username.Text;
            string pass = password.Password;

            if (user == "mohammed" && pass == "12345") // Ensure these values are correct
            {
                Main mainWindow = new Main(); // Instantiate Main window
                mainWindow.Show(); // This should display the Main window
                this.Close(); // Closes the LoginWindow1
            }
            else
            {
                MessageBox.Show("Invalid username or password.");
            }
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Add any necessary logic for text changes in the text boxes
        }
    }

}
