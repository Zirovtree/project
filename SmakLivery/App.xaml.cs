using System.Configuration;
using System.Data;
using System.Windows;

namespace SmakLivery
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            try
            {
                await DbHelper.CreateDbAsync();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка инициализации БД: {ex.Message}");
            }
        }
    }
}
