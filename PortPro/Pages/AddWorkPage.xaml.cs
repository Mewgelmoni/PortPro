using PortPro.Models;
using System.Data.SQLite;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using Microsoft.Win32;

namespace PortPro.Pages
{
    public partial class AddWorkPage : Page
    {
        private Database.User currentUser;

        public AddWorkPage()
        {
            InitializeComponent();
            this.Loaded += AddWorkPage_Loaded;
        }

        private void AddWorkPage_Loaded(object sender, RoutedEventArgs e)
        {
            currentUser = MainWindow.CurrentUser;
            if (currentUser == null)
                this.NavigationService?.Navigate(new LoginPage());
        }

        private void NavigateBack(object sender, RoutedEventArgs e)
        {
            this.NavigationService?.Navigate(new AccountPage());
        }

        private void SelectImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image files (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp|All files (*.*)|*.*";
            if (openFileDialog.ShowDialog() == true)
            {
                ImagePathTextBox.Text = openFileDialog.FileName;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleTextBox.Text))
            {
                MessageBox.Show("Введите название работы!");
                return;
            }

            using (var connection = Database.GetConnection())
            {
                connection.Open();

                string query = @"
                    INSERT INTO Works (UserId, Title, ImagePath, Description) 
                    VALUES (@userId, @title, @imagePath, @description)";

                var command = new SQLiteCommand(query, connection);
                command.Parameters.AddWithValue("@userId", currentUser.Id);
                command.Parameters.AddWithValue("@title", TitleTextBox.Text);
                command.Parameters.AddWithValue("@imagePath", ImagePathTextBox.Text ?? "");
                command.Parameters.AddWithValue("@description", DescriptionTextBox.Text ?? "");

                try
                {
                    command.ExecuteNonQuery();
                    MessageBox.Show("Работа успешно добавлена!");
                    this.NavigationService?.Navigate(new AccountPage());
                }
                catch (SQLiteException ex)
                {
                    MessageBox.Show($"Ошибка при добавлении работы: {ex.Message}");
                }
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.NavigationService?.Navigate(new AccountPage());
        }
    }
}
