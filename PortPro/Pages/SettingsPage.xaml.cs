using PortPro.Models;
using System.Data.SQLite;
using System.Windows;
using System.Windows.Controls;
using BCrypt.Net;

namespace PortPro.Pages
{
    public partial class SettingsPage : Page
    {
        private bool notifyComments;
        private bool notifyReplies;
        private bool notifyMessages;
        private bool showProfile;
        private bool allowMessages;

        public SettingsPage()
        {
            InitializeComponent();
            Loaded += SettingsPage_Loaded;
        }

        private void SettingsPage_Loaded(object sender, RoutedEventArgs e)
        {
            var currentUser = MainWindow.CurrentUser;
            if (currentUser == null)
            {
                NavigationService?.Navigate(new LoginPage());
                return;
            }

            using (var connection = Database.GetConnection())
            {
                connection.Open();
                string query = @"
                    SELECT NotifyComments, NotifyReplies, NotifyMessages, ShowProfile, AllowMessages
                    FROM Settings
                    WHERE UserId = @userId";

                var command = new SQLiteCommand(query, connection);
                command.Parameters.AddWithValue("@userId", currentUser.Id);

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        notifyComments = reader.GetBoolean(0);
                        notifyReplies = reader.GetBoolean(1);
                        notifyMessages = reader.GetBoolean(2);
                        showProfile = reader.GetBoolean(3);
                        allowMessages = reader.GetBoolean(4);
                    }
                    else
                    {
                        string insertQuery = @"
                            INSERT INTO Settings (UserId, NotifyComments, NotifyReplies, NotifyMessages, ShowProfile, AllowMessages)
                            VALUES (@userId, 1, 1, 1, 1, 1)";
                        var insertCommand = new SQLiteCommand(insertQuery, connection);
                        insertCommand.Parameters.AddWithValue("@userId", currentUser.Id);
                        insertCommand.ExecuteNonQuery();

                        notifyComments = true;
                        notifyReplies = true;
                        notifyMessages = true;
                        showProfile = true;
                        allowMessages = true;
                    }
                }
            }

            NotifyCommentsCheckBox.IsChecked = notifyComments;
            NotifyRepliesCheckBox.IsChecked = notifyReplies;
            NotifyMessagesCheckBox.IsChecked = notifyMessages;
            ShowProfileCheckBox.IsChecked = showProfile;
            AllowMessagesCheckBox.IsChecked = allowMessages;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            var currentUser = MainWindow.CurrentUser;
            if (currentUser == null)
            {
                NavigationService?.Navigate(new LoginPage());
                return;
            }

            if (!string.IsNullOrEmpty(CurrentPasswordBox.Password))
            {
                if (string.IsNullOrEmpty(NewPasswordBox.Password) || string.IsNullOrEmpty(ConfirmNewPasswordBox.Password))
                {
                    MessageBox.Show("Заполните все поля для смены пароля!");
                    return;
                }

                if (NewPasswordBox.Password != ConfirmNewPasswordBox.Password)
                {
                    MessageBox.Show("Новый пароль и подтверждение не совпадают!");
                    return;
                }

                if (NewPasswordBox.Password.Length < 6)
                {
                    MessageBox.Show("Новый пароль должен содержать минимум 6 символов!");
                    return;
                }

                using (var connection = Database.GetConnection())
                {
                    connection.Open();
                    string query = "SELECT Password FROM Users WHERE Id = @userId";
                    var command = new SQLiteCommand(query, connection);
                    command.Parameters.AddWithValue("@userId", currentUser.Id);

                    string storedPassword = (string)command.ExecuteScalar();
                    if (!BCrypt.Net.BCrypt.Verify(CurrentPasswordBox.Password, storedPassword))
                    {
                        MessageBox.Show("Неверный текущий пароль!");
                        return;
                    }

                    string updatePasswordQuery = "UPDATE Users SET Password = @password WHERE Id = @userId";
                    var updateCommand = new SQLiteCommand(updatePasswordQuery, connection);
                    updateCommand.Parameters.AddWithValue("@password", BCrypt.Net.BCrypt.HashPassword(NewPasswordBox.Password));
                }

                notifyComments = NotifyCommentsCheckBox.IsChecked ?? true;
                notifyReplies = NotifyRepliesCheckBox.IsChecked ?? true;
                notifyMessages = NotifyMessagesCheckBox.IsChecked ?? true;
                showProfile = ShowProfileCheckBox.IsChecked ?? true;
                allowMessages = AllowMessagesCheckBox.IsChecked ?? true;

                using (var connection = Database.GetConnection())
                {
                    connection.Open();
                    string query = @"
                    INSERT OR REPLACE INTO Settings (
                        UserId, NotifyComments, NotifyReplies, NotifyMessages, ShowProfile, AllowMessages
                    ) VALUES (
                        @userId, @notifyComments, @notifyReplies, @notifyMessages, @showProfile, @allowMessages
                    )";

                    var command = new SQLiteCommand(query, connection);
                    command.Parameters.AddWithValue("@userId", currentUser.Id);
                    command.Parameters.AddWithValue("@notifyComments", notifyComments);
                    command.Parameters.AddWithValue("@notifyReplies", notifyReplies);
                    command.Parameters.AddWithValue("@notifyMessages", notifyMessages);
                    command.Parameters.AddWithValue("@showProfile", showProfile);
                    command.Parameters.AddWithValue("@allowMessages", allowMessages);

                    try
                    {
                        command.ExecuteNonQuery();
                        MessageBox.Show("Настройки успешно сохранены!");
                        NavigationService?.Navigate(new AccountPage());
                    }
                    catch (SQLiteException ex)
                    {
                        MessageBox.Show($"Ошибка: {ex.Message}");
                    }
                }
            }
        }
        

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new AccountPage());
        }
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }
    }
}
