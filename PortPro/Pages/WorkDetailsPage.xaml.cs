using PortPro.Models;
using System;
using System.Collections.ObjectModel;
using System.Data.SQLite;
using System.Windows;
using System.Windows.Controls;

namespace PortPro.Pages
{
    public partial class WorkDetailsPage : Page
    {
        public Work Work { get; set; }
        public User Author { get; set; }
        public ObservableCollection<Comment> Comments { get; } = new ObservableCollection<Comment>();
        private int workId;

        public WorkDetailsPage(int workId)
        {
            this.workId = workId;
            InitializeComponent();
            DataContext = this;
            Loaded += WorkDetailsPage_Loaded;
        }

        private void WorkDetailsPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadWorkDetails();
            LoadComments();
        }

        private void LoadWorkDetails()
        {
            using (var connection = Database.GetConnection())
            {
                connection.Open();
                string query = @"
                SELECT w.Id, w.Title, w.Description, w.Category, w.ImagePath, w.Likes, w.Comments, w.CreatedAt, w.Views,
                       u.Id, u.Username
                FROM Works w
                JOIN Users u ON w.UserId = u.Id
                WHERE w.Id = @workId";

                var command = new SQLiteCommand(query, connection);
                command.Parameters.AddWithValue("@workId", workId);

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        Work = new Work
                        {
                            Id = reader.GetInt32(0),
                            Title = reader.GetString(1),
                            Description = reader.GetString(2),
                            Category = reader.GetString(3),
                            ImagePath = reader.GetString(4),
                            Likes = reader.GetInt32(5),
                            Comments = reader.GetInt32(6),
                            CreatedAt = reader.GetString(7),
                            Views = reader.GetInt32(8)
                        };

                        Author = new User
                        {
                            Id = reader.GetInt32(9),
                            Username = reader.GetString(10)
                        };
                    }
                }
            }
        }

        private void LoadComments()
        {
            Comments.Clear();
            using (var connection = Database.GetConnection())
            {
                connection.Open();
                string query = @"
                SELECT c.Id, c.Text, c.CreatedAt, u.Username
                FROM Comments c
                JOIN Users u ON c.UserId = u.Id
                WHERE c.WorkId = @workId
                ORDER BY c.CreatedAt DESC";

                var command = new SQLiteCommand(query, connection);
                command.Parameters.AddWithValue("@workId", workId);

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Comments.Add(new Comment
                        {
                            Id = reader.GetInt32(0),
                            Text = reader.GetString(1),
                            CreatedAt = reader.GetString(2),
                            Username = reader.GetString(3)
                        });
                    }
                }
            }
        }

        private void LikeButton_Click(object sender, RoutedEventArgs e)
        {
            var currentUser = MainWindow.CurrentUser;
            if (currentUser == null)
            {
                MessageBox.Show("Для добавления лайка необходимо войти в систему!");
                NavigationService?.Navigate(new LoginPage());
                return;
            }

            using (var connection = Database.GetConnection())
            {
                connection.Open();
                string query = "UPDATE Works SET Likes = Likes + 1 WHERE Id = @workId";
                var command = new SQLiteCommand(query, connection);
                command.Parameters.AddWithValue("@workId", workId);
                command.ExecuteNonQuery();

                Work.Likes++;
            }
        }

        private void AddCommentButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(CommentTextBox.Text))
            {
                MessageBox.Show("Введите текст комментария!");
                return;
            }

            var currentUser = MainWindow.CurrentUser;
            if (currentUser == null)
            {
                MessageBox.Show("Для комментирования необходимо войти в систему!");
                NavigationService?.Navigate(new LoginPage());
                return;
            }

            using (var connection = Database.GetConnection())
            {
                connection.Open();
                string query = @"
                INSERT INTO Comments (WorkId, UserId, Text)
                VALUES (@workId, @userId, @text)";

                var command = new SQLiteCommand(query, connection);
                command.Parameters.AddWithValue("@workId", workId);
                command.Parameters.AddWithValue("@userId", currentUser.Id);
                command.Parameters.AddWithValue("@text", CommentTextBox.Text);

                try
                {
                    command.ExecuteNonQuery();

                    string updateQuery = "UPDATE Works SET Comments = Comments + 1 WHERE Id = @workId";
                    var updateCommand = new SQLiteCommand(updateQuery, connection);
                    updateCommand.Parameters.AddWithValue("@workId", workId);
                    updateCommand.ExecuteNonQuery();

                    Comments.Insert(0, new Comment
                    {
                        Text = CommentTextBox.Text,
                        Username = currentUser.Username,
                        CreatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                    });

                    Work.Comments++;
                    CommentTextBox.Text = "";
                }
                catch (SQLiteException ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}");
                }
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService?.CanGoBack == true)
            {
                NavigationService.GoBack();
            }
            else
            {
                NavigationService?.Navigate(new PopularPage());
            }
        }
    }
}
