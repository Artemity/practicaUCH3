using System.Windows;
using OOO_Posuda.Services;
using OOO_Posuda.Views;

namespace OOO_Posuda
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var dbService = new DatabaseService();
            if (!dbService.TestConnection())
            {
                MessageBox.Show(
                    "Не удалось подключиться к базе данных. Проверьте подключение и перезапустите приложение.",
                    "Ошибка подключения",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}