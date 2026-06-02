using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SmakLivery
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private MainViewModel viewModel = new MainViewModel();

        public MainWindow()
        {
            InitializeComponent();
            DataContext = viewModel;
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            await viewModel.LoadGamesAsync();
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private async void ResetSearch_Click(object sender, RoutedEventArgs e)
        {
            viewModel.SearchText = string.Empty;
            viewModel.CurrentPage = 1;
            await viewModel.LoadGamesAsync();
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Игровая платформа v1.0\n\nУправление играми и игроками.\n\n© 2026",
                "О программе",
                MessageBoxButton.OK,
                MessageBoxImage.Information
            );
        }
        private async void Players_Click(object sender, RoutedEventArgs e)
        {
            var playersWindow = new PlayersWindow();

            playersWindow.ShowDialog();

            if (playersWindow.HasChanges)
            {
                viewModel.CurrentPage = 1;
                await viewModel.LoadGamesAsync();
            }
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}