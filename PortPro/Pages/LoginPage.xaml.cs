using PortPro.Models;
using System.Data.SQLite;
using System.Windows;
using System.Windows.Controls;
using BCrypt.Net;

namespace PortPro.Pages
{
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(UsernameTextBox.Text) || string.IsNullOrWhiteSpace(PasswordBox.Password))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            using (var connection = Database.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM Users WHERE Username = @username";
                var command = new SQLiteCommand(query, connection);
                command.Parameters.AddWithValue("@username", UsernameTextBox.Text);

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string storedPassword = reader.GetString(7);
                        if (BCrypt.Net.BCrypt.Verify(PasswordBox.Password, storedPassword))
                        {
                            MainWindow.CurrentUser = new Database.User
                            {
                                Id = reader.GetInt32(0),
                                Username = reader.GetString(1),
                                FirstName = reader.GetString(2),
                                LastName = reader.GetString(3),
                                Phone = reader.IsDBNull(4) ? null : reader.GetString(4),
                                Specialization = reader.IsDBNull(5) ? null : reader.GetString(5),
                                Experience = reader.IsDBNull(6) ? null : reader.GetString(6)
                            };
                            MessageBox.Show("Успешный вход!");
                            NavigationService?.Navigate(new AccountPage());
                        }
                        else
                        {
                            MessageBox.Show("Неверное имя пользователя или пароль!");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Пользователь не найден!");
                    }
                }
            }
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new RegisterPage());
        }
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }
    }
}