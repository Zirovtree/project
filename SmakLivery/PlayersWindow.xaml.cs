using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;

namespace SmakLivery
{
    public partial class PlayersWindow : Window
    {
        public ObservableCollection<Player> Players { get; set; }
        public Player? SelectedPlayer { get; set; }

        public bool HasChanges { get; private set; } = false;

        public PlayersWindow()
        {
            InitializeComponent();
            _ = LoadPlayersAsync();
            DataContext = this;
        }

        private async Task LoadPlayersAsync()
        {
            Players = new ObservableCollection<Player>(await DbHelper.GetPlayersAsync());
            DataContext = null;
            DataContext = this;
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private async void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedPlayer == null)
            {
                MessageBox.Show("Выберите игрока из списка для удаления!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Удалить игрока \"{SelectedPlayer.Nickname}\"?\n" +
                "Связанные игры останутся, но потеряют привязку к игроку.",
                "Удаление игрока",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    await DbHelper.DeletePlayerAsync(SelectedPlayer.Id);

                    HasChanges = true;

                    await LoadPlayersAsync();
                    MessageBox.Show("Игрок успешно удалён.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}