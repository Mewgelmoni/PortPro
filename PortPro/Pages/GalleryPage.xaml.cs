using PortPro.Models;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Data.SQLite;

namespace PortPro.Pages
{
    public partial class GalleryPage : Page
    {
        private List<Work> allWorks = new List<Work>();
        public ObservableCollection<Work> FilteredWorks { get; } = new ObservableCollection<Work>();

        public GalleryPage()
        {
            InitializeComponent();
            DataContext = this;
            Loaded += GalleryPage_Loaded;
        }

        private void GalleryPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadWorks();
        }

        private void LoadWorks()
        {
            allWorks.Clear();

            try
            {
                using (var connection = Database.GetConnection())
                {
                    connection.Open();
                    string query = @"
                        SELECT Id, Title, ImagePath, Likes, Comments, CreatedAt
                        FROM Works";

                    var command = new SQLiteCommand(query, connection);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            allWorks.Add(new Work
                            {
                                Id = reader.GetInt32(0),
                                Title = reader.GetString(1),
                                ImagePath = reader.IsDBNull(2) ? "" : reader.GetString(2),
                                Likes = reader.GetInt32(3),
                                Comments = reader.GetInt32(4),
                                CreatedAt = reader.IsDBNull(5) ? "" : reader.GetString(5)
                            });
                        }
                    }
                }

                ApplyFilter();
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ApplyFilter()
        {
            string sortFilter = (SortComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString();

            var filtered = allWorks.AsEnumerable();

            if (!string.IsNullOrEmpty(sortFilter))
            {
                switch (sortFilter)
                {
                    case "По популярности":
                        filtered = filtered.OrderByDescending(w => w.Likes);
                        break;
                    case "По дате":
                        filtered = filtered.OrderByDescending(w => w.CreatedAt);
                        break;
                    case "По рейтингу":
                        filtered = filtered.OrderByDescending(w => w.Likes); 
                        break;
                }
            }

            FilteredWorks.Clear();
            foreach (var work in filtered)
            {
                FilteredWorks.Add(work);
            }
        }

        private void Filter_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded) return;
            ApplyFilter();
        }

        private void Work_MouseLeftButtonUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (sender is Image image && image.DataContext is Work work)
            {
                NavigationService?.Navigate(new WorkDetailsPage(work.Id));
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }
    }
}
