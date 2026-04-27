using PortPro.Models;
using System.Collections.ObjectModel;
using System.Data.SQLite;
using System.Windows;
using System.Windows.Controls;

namespace PortPro.Pages
{
    public partial class EducationPage : Page
    {
        public ObservableCollection<EducationMaterial> Materials { get; } = new ObservableCollection<EducationMaterial>();

        public EducationPage()
        {
            InitializeComponent();
            DataContext = this;
            Loaded += EducationPage_Loaded;
        }

        private void EducationPage_Loaded(object sender, RoutedEventArgs e)
        {
            using (var connection = Database.GetConnection())
            {
                connection.Open();
                string query = "SELECT Title, Description, Author, Duration FROM EducationMaterials";
                var command = new SQLiteCommand(query, connection);

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Materials.Add(new EducationMaterial
                        {
                            Title = reader.GetString(0),
                            Description = reader.GetString(1),
                            Author = reader.GetString(2),
                            Duration = reader.GetString(3)
                        });
                    }
                }
            }
            MaterialsList.ItemsSource = Materials;
        }

        public class EducationMaterial
        {
            public string Title { get; set; }
            public string Description { get; set; }
            public string Author { get; set; }
            public string Duration { get; set; }
        }
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }
    }
}