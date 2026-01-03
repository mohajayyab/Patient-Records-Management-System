using System.Configuration;
using System.Data;
using System.Windows;

namespace Projectwork2
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            LoginWindow1 loginWindow = new LoginWindow1();
            loginWindow.Show();
        }
    }

}
