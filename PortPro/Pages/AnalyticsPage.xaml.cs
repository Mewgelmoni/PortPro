using PortPro.Models;
using System.Collections.ObjectModel;
using System.Data.SQLite;
using System.Windows;
using System.Windows.Controls;

namespace PortPro.Pages
{
    public partial class AnalyticsPage : Page
    {
        public ObservableCollection<WorkStats> WorksStats { get; } = new ObservableCollection<WorkStats>();

        public AnalyticsPage()
        {
            InitializeComponent();
            DataContext = this;
            Loaded += AnalyticsPage_Loaded;
        }

        private void AnalyticsPage_Loaded(object sender, RoutedEventArgs e)
        {
            var currentUser = MainWindow.CurrentUser;
            if (currentUser == null)
            {
                NavigationService?.Navigate(new LoginPage());
                return;
            }

            WorksStats.Clear();
            using (var connection = Database.GetConnection())
            {
                connection.Open();
                string query = @"
                SELECT Title, Views, Likes, Comments
                FROM Works
                WHERE UserId = @userId";

                var command = new SQLiteCommand(query, connection);
                command.Parameters.AddWithValue("@userId", currentUser.Id);

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        WorksStats.Add(new WorkStats
                        {
                            Title = reader.GetString(0),
                            Views = reader.GetInt32(1),
                            Likes = reader.GetInt32(2),
                            Comments = reader.GetInt32(3)
                        });
                    }
                }
            }
        }

        public class WorkStats
        {
            public string Title { get; set; }
            public int Views { get; set; }
            public int Likes { get; set; }
            public int Comments { get; set; }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }
    }
}
