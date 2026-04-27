using PortPro.Models;
using System.Collections.ObjectModel;
using System.Data.SQLite;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Linq;
using System;


namespace PortPro.Pages
{
    public partial class ChatPage : Page
    {
        private Database.User currentUser;
        public ObservableCollection<Message> Messages { get; } = new ObservableCollection<Message>();
        public ObservableCollection<Dialog> Dialogs { get; } = new ObservableCollection<Dialog>();
        private string selectedUser;

        public ChatPage()
        {
            InitializeComponent();
            DataContext = this;
            Loaded += ChatPage_Loaded;
        }

        private void ChatPage_Loaded(object sender, RoutedEventArgs e)
        {
            currentUser = MainWindow.CurrentUser;
            if (currentUser == null)
            {
                NavigationService?.Navigate(new LoginPage());
                return;
            }
            LoadDialogs();
            MessagesList.ItemsSource = Messages;
            DialogsList.ItemsSource = Dialogs;
        }

        private void LoadDialogs()
        {
            Dialogs.Clear();
            using (var connection = Database.GetConnection())
            {
                connection.Open();
                string query = @"
                    SELECT DISTINCT u.Id, u.Username, m.Text, m.CreatedAt
                    FROM Messages m
                    JOIN Users u ON (m.SenderId = u.Id OR m.ReceiverId = u.Id)
                    WHERE (m.SenderId = @userId OR m.ReceiverId = @userId) AND u.Id != @userId
                    ORDER BY m.CreatedAt DESC";

                var command = new SQLiteCommand(query, connection);
                command.Parameters.AddWithValue("@userId", currentUser.Id);

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Dialogs.Add(new Dialog
                        {
                            UserName = reader.GetString(1),
                            LastMessage = reader.GetString(2),
                            LastMessageTime = reader.GetString(3)
                        });
                    }
                }
            }
        }

        private void Dialog_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border border && border.DataContext is Dialog dialog)
            {
                selectedUser = dialog.UserName;
                Messages.Clear();

                using (var connection = Database.GetConnection())
                {
                    connection.Open();
                    string query = @"
                        SELECT m.Text, m.CreatedAt, u.Username, m.SenderId = @currentUserId
                        FROM Messages m
                        JOIN Users u ON m.SenderId = u.Id
                        WHERE (m.SenderId = (SELECT Id FROM Users WHERE Username = @username) AND m.ReceiverId = @currentUserId)
                           OR (m.ReceiverId = (SELECT Id FROM Users WHERE Username = @username) AND m.SenderId = @currentUserId)
                        ORDER BY m.CreatedAt";

                    var command = new SQLiteCommand(query, connection);
                    command.Parameters.AddWithValue("@username", dialog.UserName);
                    command.Parameters.AddWithValue("@currentUserId", currentUser.Id);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Messages.Add(new Message
                            {
                                Text = reader.GetString(0),
                                Time = reader.GetString(1),
                                Sender = reader.GetString(2),
                                IsOwn = reader.GetBoolean(3)
                            });
                        }
                    }
                }
            }
        }

        private void SendMessage_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(MessageTextBox.Text) || string.IsNullOrEmpty(selectedUser))
            {
                MessageBox.Show("Выберите собеседника и введите сообщение!");
                return;
            }

            using (var connection = Database.GetConnection())
            {
                connection.Open();
                string query = @"
                    INSERT INTO Messages (SenderId, ReceiverId, Text)
                    VALUES (@senderId, (SELECT Id FROM Users WHERE Username = @username), @text)";

                var command = new SQLiteCommand(query, connection);
                command.Parameters.AddWithValue("@senderId", currentUser.Id);
                command.Parameters.AddWithValue("@username", selectedUser);
                command.Parameters.AddWithValue("@text", MessageTextBox.Text);

                try
                {
                    command.ExecuteNonQuery();

                    Messages.Add(new Message
                    {
                        Sender = currentUser.Username,
                        Text = MessageTextBox.Text,
                        Time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        IsOwn = true
                    });

                    UpdateDialog(selectedUser, MessageTextBox.Text);
                    MessageTextBox.Text = "";
                }
                catch (SQLiteException ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}");
                }
            }
        }

        private void UpdateDialog(string username, string lastMessage)
        {
            var dialog = Dialogs.FirstOrDefault(d => d.UserName == username);
            if (dialog != null)
            {
                Dialogs.Remove(dialog);
            }
            Dialogs.Insert(0, new Dialog
            {
                UserName = username,
                LastMessage = lastMessage,
                LastMessageTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            });
        }

        public class Dialog
        {
            public string UserName { get; set; }
            public string LastMessage { get; set; }
            public string LastMessageTime { get; set; }
        }

        public class Message
        {
            public string Sender { get; set; }
            public string Text { get; set; }
            public string Time { get; set; }
            public bool IsOwn { get; set; }
        }
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }
    }
}