using System.Windows;
using System.Collections.Specialized;
using System.Diagnostics;

namespace SmakLivery
{
    public partial class AddEditGameWindow : Window
    {
        private readonly AddEditGameViewModel viewModel;
        public bool ResultOk { get; private set; } = false;

        public AddEditGameWindow(Game game)
        {
            InitializeComponent();

            viewModel = new AddEditGameViewModel(game);

            DataContext = viewModel;

            Form.DataContext = viewModel.Game;

            viewModel.Players.CollectionChanged += (s, e) =>
            {
                Debug.WriteLine($"[UI] CollectionChanged: Players.Count = {viewModel.Players.Count}");

                if (PlayerComboBox != null)
                {
                    Debug.WriteLine("[UI] Принудительное обновление PlayerComboBox.ItemsSource");
                    var currentSelection = PlayerComboBox.SelectedValue;
                    PlayerComboBox.ItemsSource = null;
                    PlayerComboBox.ItemsSource = viewModel.Players;
                    PlayerComboBox.SelectedValue = currentSelection;
                }
            };

            Debug.WriteLine("[UI] AddEditGameWindow создан");
            Debug.WriteLine($"[UI] DataContext.Players.Count = {viewModel.Players.Count}");
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            Debug.WriteLine("[UI] Save_Click вызван");
            viewModel.SaveCommand.Execute(null);
            ResultOk = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Debug.WriteLine("[UI] Cancel_Click вызван");
            Close();
        }
    }
}


