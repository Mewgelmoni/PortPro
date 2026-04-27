using PortPro.Models;
using System.Windows;
using System.Windows.Input;

namespace PortPro.Pages
{
    public partial class MainWindow : Window
    {
        public static Database.User CurrentUser { get; set; }

        public MainWindow()
        {
            InitializeComponent();
            this.Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            CheckLoginStatus();
        }

        public void CheckLoginStatus()
        {
            if (CurrentUser == null)
            {
                MainFrame.Navigate(new LoginPage());
            }
            else
            {
                MainFrame.Navigate(new AccountPage());
            }
        }

        private void Gallery_Click(object sender, MouseButtonEventArgs e)
        {
            if (CurrentUser != null)
            {
                MainFrame.Navigate(new GalleryPage());
            }
            else
            {
                MainFrame.Navigate(new LoginPage());
            }
        }

        private void Popular_Click(object sender, MouseButtonEventArgs e)
        {
            if (CurrentUser != null)
            {
                MainFrame.Navigate(new PopularPage());
            }
            else
            {
                MainFrame.Navigate(new LoginPage());
            }
        }
    }
}