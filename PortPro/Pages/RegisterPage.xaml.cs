using PortPro.Models;
using System.Data.SQLite;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using BCrypt.Net;
using System;


namespace PortPro.Pages
{
    public partial class RegisterPage : Page
    {
        public RegisterPage()
        {
            InitializeComponent();
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(UsernameTextBox.Text) || string.IsNullOrWhiteSpace(PasswordBox.Password) ||
                string.IsNullOrWhiteSpace(FirstNameTextBox.Text) || string.IsNullOrWhiteSpace(LastNameTextBox.Text))
            {
                MessageBox.Show("Заполните все обязательные поля!");
                return;
            }

            if (!Regex.IsMatch(UsernameTextBox.Text, @"^[a-zA-Z0-9_]{4,20}$"))
            {
                MessageBox.Show("Имя пользователя должно содержать от 4 до 20 символов (буквы, цифры, подчеркивание).");
                return;
            }

            if (!string.IsNullOrEmpty(PhoneTextBox.Text) && !Regex.IsMatch(PhoneTextBox.Text, @"^\+?\d{10,15}$"))
            {
                MessageBox.Show("Неверный формат номера телефона.");
                return;
            }
            using (var connection = Database.GetConnection())
            {
                connection.Open();

                string query = @"
                    INSERT INTO Users 
                        (Username, FirstName, LastName, Phone, Specialization, Experience, Password) 
                    VALUES 
                        (@username, @firstName, @lastName, @phone, @specialization, @experience, @password)";

                var command = new SQLiteCommand(query, connection);
                string hashedPassword = BCrypt.Net.BCrypt.HashPassword(PasswordBox.Password);

                command.Parameters.AddWithValue("@username", UsernameTextBox.Text);
                command.Parameters.AddWithValue("@firstName", FirstNameTextBox.Text);
                command.Parameters.AddWithValue("@lastName", LastNameTextBox.Text);
                command.Parameters.AddWithValue("@phone",
                    string.IsNullOrEmpty(PhoneTextBox.Text) ? DBNull.Value : (object)PhoneTextBox.Text);

                command.Parameters.AddWithValue("@specialization",
                    string.IsNullOrEmpty(SpecializationTextBox.Text) ? DBNull.Value : (object)SpecializationTextBox.Text);

                command.Parameters.AddWithValue("@experience",
                    string.IsNullOrEmpty(ExperienceTextBox.Text) ? DBNull.Value : (object)ExperienceTextBox.Text);

                command.Parameters.AddWithValue("@password", hashedPassword);

                try
                {
                    command.ExecuteNonQuery();
                    MessageBox.Show("Регистрация успешна! Теперь войдите.");
                    NavigationService?.Navigate(new LoginPage());
                }
                catch (SQLiteException ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}\n\nЗапрос: {query}\n\nПараметры:\n" +
                                    $"Username: {UsernameTextBox.Text}\n" +
                                    $"FirstName: {FirstNameTextBox.Text}\n" +
                                    $"LastName: {LastNameTextBox.Text}\n" +
                                    $"Phone: {PhoneTextBox.Text}\n" +
                                    $"Specialization: {SpecializationTextBox.Text}\n" +
                                    $"Experience: {ExperienceTextBox.Text}");
                }
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new LoginPage());
        }
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }
    }
}