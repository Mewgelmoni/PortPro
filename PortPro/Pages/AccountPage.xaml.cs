using PortPro.Models;
using System.Data.SQLite;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Navigation;

namespace PortPro.Pages
{
    public partial class AccountPage : Page
    {
        private Database.User currentUser;

        public AccountPage()
        {
            InitializeComponent();
            this.Loaded += (s, e) => AccountPage_Loaded(s, e);
        }

        private void AccountPage_Loaded(object sender, RoutedEventArgs e)
        {
            currentUser = MainWindow.CurrentUser;
            if (currentUser == null)
            {
                this.NavigationService?.Navigate(new LoginPage());
                return;
            }

            UsernameTextBlock.Text = currentUser.Username;
            FullNameTextBlock.Text = $"{currentUser.FirstName} {currentUser.LastName}";
            PhoneTextBlock.Text = currentUser.Phone ?? "Не указано";
            SpecializationTextBlock.Text = currentUser.Specialization ?? "Не указано";
            ExperienceTextBlock.Text = currentUser.Experience ?? "Не указано";
            LoadWorks();
        }

        private void LoadWorks()
        {
            WorksList.Items.Clear();
            using (var connection = Database.GetConnection())
            {
                connection.Open();
                string query = "SELECT Title, ImagePath, Likes, Comments, Views FROM Works WHERE UserId = @userId";
                var command = new SQLiteCommand(query, connection);
                command.Parameters.AddWithValue("@userId", currentUser.Id);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        WorksList.Items.Add(new
                        {
                            Title = reader.GetString(0),
                            ImagePath = reader.IsDBNull(1) ? "No Image" : reader.GetString(1),
                            Likes = reader.GetInt32(2),
                            Comments = reader.GetInt32(3),
                            Views = reader.GetInt32(4)
                        });
                    }
                }
            }
        }

        private void NavigateBack(object sender, RoutedEventArgs e)
        {
            if (this.NavigationService != null && this.NavigationService.CanGoBack)
                this.NavigationService.GoBack();
        }

        private void Gallery_Click(object sender, RoutedEventArgs e)
        {
            this.NavigationService?.Navigate(new GalleryPage());
        }

        private void Popular_Click(object sender, RoutedEventArgs e)
        {
            this.NavigationService?.Navigate(new PopularPage());
        }

        private void AddWork_Click(object sender, RoutedEventArgs e) => this.NavigationService?.Navigate(new AddWorkPage());
        private void Settings_Click(object sender, RoutedEventArgs e) => this.NavigationService?.Navigate(new SettingsPage());
        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.CurrentUser = null;
            this.NavigationService?.Navigate(new LoginPage());
        }
        private void Analytics_Click(object sender, RoutedEventArgs e) => this.NavigationService?.Navigate(new AnalyticsPage());
        private void Chat_Click(object sender, RoutedEventArgs e) => this.NavigationService?.Navigate(new ChatPage());
        private void Education_Click(object sender, RoutedEventArgs e) => this.NavigationService?.Navigate(new EducationPage());

        private void Work_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border border && border.DataContext != null)
            {
                dynamic work = border.DataContext;
                MessageBox.Show($"Вы выбрали работу: {work.Title}");
            }
        }
    }
}
