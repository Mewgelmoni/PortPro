using System.Data.SQLite;
using BCrypt.Net;
using System.Windows;

namespace PortPro.Models
{
    public class Database
    {
        private static readonly string DbPath = "PortPro.db";

        public static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection($"Data Source={DbPath};Version=3;");
        }

        public static void InitializeDatabase()
        {
            using (var connection = GetConnection())
            {
                connection.Open();

                CreateUsersTable(connection);
                CreateWorksTable(connection);
                CreateMessagesTable(connection);
                CreateSettingsTable(connection);
                CreateEducationMaterialsTable(connection);
            }
        }

        public static void EnsureTestUserCreated()
        {
            using (var connection = GetConnection())
            {
                connection.Open();

                string checkUser = "SELECT COUNT(*) FROM Users";
                var checkCommand = new SQLiteCommand(checkUser, connection);

                try
                {
                    long userCount = (long)checkCommand.ExecuteScalar();
                    if (userCount == 0)
                    {
                        CreateTestUser(connection);
                    }
                }
                catch (SQLiteException ex)
                {
                    MessageBox.Show($"Ошибка при проверке пользователей: {ex.Message}");
                    CreateUsersTable(connection);
                    CreateTestUser(connection);
                }
            }
        }

        private static void CreateUsersTable(SQLiteConnection connection)
        {
            string createUsersTable = @"
                CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Username TEXT NOT NULL UNIQUE,
                    FirstName TEXT,
                    LastName TEXT,
                    Phone TEXT,
                    Specialization TEXT,
                    Experience TEXT,
                    Password TEXT NOT NULL
                )";

            new SQLiteCommand(createUsersTable, connection).ExecuteNonQuery();
        }

        private static void CreateWorksTable(SQLiteConnection connection)
        {
            string createWorksTable = @"
        CREATE TABLE IF NOT EXISTS Works (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            UserId INTEGER,
            Title TEXT NOT NULL,
            ImagePath TEXT,
            Description TEXT,
            Category TEXT, -- Добавлено поле Category
            Likes INTEGER DEFAULT 0,
            Comments INTEGER DEFAULT 0,
            Views INTEGER DEFAULT 0,
            CreatedAt TEXT,
            FOREIGN KEY (UserId) REFERENCES Users(Id)
        )";

            new SQLiteCommand(createWorksTable, connection).ExecuteNonQuery();
        }


        private static void CreateMessagesTable(SQLiteConnection connection)
        {
            string createMessagesTable = @"
                CREATE TABLE IF NOT EXISTS Messages (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    SenderId INTEGER,
                    ReceiverId INTEGER,
                    Text TEXT NOT NULL,
                    CreatedAt TEXT DEFAULT CURRENT_TIMESTAMP,
                    FOREIGN KEY (SenderId) REFERENCES Users(Id),
                    FOREIGN KEY (ReceiverId) REFERENCES Users(Id)
                )";

            new SQLiteCommand(createMessagesTable, connection).ExecuteNonQuery();
        }

        private static void CreateSettingsTable(SQLiteConnection connection)
        {
            string createSettingsTable = @"
                CREATE TABLE IF NOT EXISTS Settings (
                    UserId INTEGER PRIMARY KEY,
                    NotifyComments INTEGER DEFAULT 1,
                    NotifyReplies INTEGER DEFAULT 1,
                    NotifyMessages INTEGER DEFAULT 1,
                    ShowProfile INTEGER DEFAULT 1,
                    AllowMessages INTEGER DEFAULT 1,
                    FOREIGN KEY (UserId) REFERENCES Users(Id)
                )";

            new SQLiteCommand(createSettingsTable, connection).ExecuteNonQuery();
        }

        private static void CreateEducationMaterialsTable(SQLiteConnection connection)
        {
            string createEducationMaterialsTable = @"
                CREATE TABLE IF NOT EXISTS EducationMaterials (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title TEXT NOT NULL,
                    Description TEXT,
                    Author TEXT,
                    Duration TEXT
                )";

            new SQLiteCommand(createEducationMaterialsTable, connection).ExecuteNonQuery();
        }

        private static void CreateTestUser(SQLiteConnection connection)
        {
            string insertUser = @"
                INSERT INTO Users (Username, FirstName, LastName, Phone, Specialization, Experience, Password)
                VALUES (@username, @firstName, @lastName, @phone, @specialization, @experience, @password)";

            var command = new SQLiteCommand(insertUser, connection);
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword("password123");

            command.Parameters.AddWithValue("@username", "user1");
            command.Parameters.AddWithValue("@firstName", "Иван");
            command.Parameters.AddWithValue("@lastName", "Петров");
            command.Parameters.AddWithValue("@phone", "+1234567890");
            command.Parameters.AddWithValue("@specialization", "Разработчик");
            command.Parameters.AddWithValue("@experience", "3 года");
            command.Parameters.AddWithValue("@password", hashedPassword);

            command.ExecuteNonQuery();
        }
        public class User
        {
            public int Id { get; set; }
            public string Username { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Phone { get; set; }
            public string Specialization { get; set; }
            public string Experience { get; set; }
        }

        public class Work
        {
            public int Id { get; set; }
            public int UserId { get; set; }
            public string Title { get; set; }
            public string ImagePath { get; set; }
            public int Likes { get; set; }
            public int Comments { get; set; }
            public int Views { get; set; }
        }
    }
}