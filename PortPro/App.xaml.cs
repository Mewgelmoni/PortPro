using PortPro.Models;
using System.Windows;

namespace PortPro
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Инициализация базы данных
            Database.InitializeDatabase();
            Database.EnsureTestUserCreated();

            // НЕ создаём окно вручную, т.к. оно создается по StartupUri
        }
    }
}
