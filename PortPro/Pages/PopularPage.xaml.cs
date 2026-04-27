using PortPro.Models;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Collections.ObjectModel;
using System.Data.SQLite;
using System.Collections.Generic;

namespace PortPro.Pages
{
    public partial class PopularPage : Page
    {
        public ObservableCollection<Work> Works { get; } = new ObservableCollection<Work>();

        public PopularPage()
        {
            InitializeComponent();
            Loaded += PopularPage_Loaded;
        }

        private void PopularPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadPopularWorks();
        }

        private void LoadPopularWorks(string category = null, string sort = null)
        {
            Works.Clear();

            string query = @"
            SELECT w.Id, w.Title, w.ImagePath, w.Likes, w.Comments, u.Username 
            FROM Works w
            JOIN Users u ON w.UserId = u.Id";

            var parameters = new List<SQLiteParameter>();
            if (!string.IsNullOrEmpty(category) && category != "Все категории")
            {
                query += " WHERE w.Category = @category";
                parameters.Add(new SQLiteParameter("@category", category));
            }

            if (!string.IsNullOrEmpty(sort))
            {
                if (sort == "По популярности") query += " ORDER BY w.Likes DESC";
                else if (sort == "По дате") query += " ORDER BY w.CreatedAt DESC";
                else if (sort == "По рейтингу") query += " ORDER BY w.Likes DESC";
            }
            else
            {
                query += " ORDER BY w.Likes DESC LIMIT 10";
            }

            using (var connection = Database.GetConnection())
            {
                connection.Open();
                var command = new SQLiteCommand(query, connection);
                command.Parameters.AddRange(parameters.ToArray());
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Works.Add(new Work
                        {
                            Id = reader.GetInt32(0),
                            Title = reader.GetString(1),
                            ImagePath = reader.GetString(2),
                            Likes = reader.GetInt32(3),
                            Comments = reader.GetInt32(4),
                        });
                    }
                }
            }
            WorksItems.ItemsSource = Works;
        }

        private void Work_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (sender is Image image && image.DataContext is Work work)
            {
                using (var connection = Database.GetConnection())
                {
                    connection.Open();
                    string query = "UPDATE Works SET Views = Views + 1 WHERE Id = @workId";
                    var command = new SQLiteCommand(query, connection);
                    command.Parameters.AddWithValue("@workId", work.Id);
                    command.ExecuteNonQuery();
                }
                NavigationService?.Navigate(new WorkDetailsPage(work.Id));
            }
        }

        private void CategoryComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded)
            {
                string category = (CategoryComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
                string sort = (SortComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
                LoadPopularWorks(category, sort);
            }
        }

        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded)
            {
                string category = (CategoryComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
                string sort = (SortComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
                LoadPopularWorks(category, sort);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }
    }
}
