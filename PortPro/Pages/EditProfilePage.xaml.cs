using PortPro.Models;
using System.Data.SQLite;
using System.Windows;
using System.Windows.Controls;


namespace PortPro.Pages
{
    public partial class EditProfilePage : Page
    {
        private Database.User currentUser;

        public EditProfilePage()
        {
            InitializeComponent();
            Loaded += EditProfilePage_Loaded;
        }

        private void EditProfilePage_Loaded(object sender, RoutedEventArgs e)
        {
            currentUser = MainWindow.CurrentUser;
            if (currentUser == null)
            {
                NavigationService?.Navigate(new LoginPage());
                return;
            }

            UsernameTextBox.Text = currentUser.Username;
            FirstNameTextBox.Text = currentUser.FirstName ?? "";
            LastNameTextBox.Text = currentUser.LastName ?? "";
            PhoneTextBox.Text = currentUser.Phone ?? "";
            SpecializationTextBox.Text = currentUser.Specialization ?? "";
            ExperienceTextBox.Text = currentUser.Experience ?? "";
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            using (var connection = Database.GetConnection())
            {
                connection.Open();
                string query = @"
                    UPDATE Users
                    SET FirstName = @firstName,
                        LastName = @lastName,
                        Phone = @phone,
                        Specialization = @specialization,
                        Experience = @experience
                    WHERE Id = @id";
                var command = new SQLiteCommand(query, connection);
                command.Parameters.AddWithValue("@firstName", FirstNameTextBox.Text);
                command.Parameters.AddWithValue("@lastName", LastNameTextBox.Text);
                command.Parameters.AddWithValue("@phone", PhoneTextBox.Text);
                command.Parameters.AddWithValue("@specialization", SpecializationTextBox.Text);
                command.Parameters.AddWithValue("@experience", ExperienceTextBox.Text);
                command.Parameters.AddWithValue("@id", currentUser.Id);

                try
                {
                    command.ExecuteNonQuery();
                    currentUser.FirstName = FirstNameTextBox.Text;
                    currentUser.LastName = LastNameTextBox.Text;
                    currentUser.Phone = PhoneTextBox.Text;
                    currentUser.Specialization = SpecializationTextBox.Text;
                    currentUser.Experience = ExperienceTextBox.Text;
                    MessageBox.Show("Профиль успешно обновлен!");
                    NavigationService?.Navigate(new AccountPage());
                }
                catch (SQLiteException ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}");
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