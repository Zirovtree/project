using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;

namespace SmakLivery
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<GameWithPlayer> Games { get; } = new ObservableCollection<GameWithPlayer>();

        private GameWithPlayer? selectedGame;
        public GameWithPlayer? SelectedGame
        {
            get => selectedGame;
            set
            {
                selectedGame = value;
                OnPropertyChanged();
            }
        }

        public RelayCommand AddGame { get; init; }
        public RelayCommand EditGame { get; init; }
        public RelayCommand DeleteGame { get; init; }
        public RelayCommand SearchCommand { get; init; }
        public RelayCommand NextPageCommand { get; init; }
        public RelayCommand PrevPageCommand { get; init; }
        public RelayCommand SortCommand { get; init; }

        private string searchText = string.Empty;
        public string SearchText
        {
            get => searchText;
            set
            {
                searchText = value;
                OnPropertyChanged();
            }
        }

        private int currentPage = 1;
        public int CurrentPage
        {
            get => currentPage;
            set
            {
                currentPage = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(HasPrevPage));
                OnPropertyChanged(nameof(HasNextPage));
                OnPropertyChanged(nameof(CurrentPageInfo));
            }
        }

        public int PageSize { get; set; } = 10;

        private int totalCount;
        public int TotalCount
        {
            get => totalCount;
            set
            {
                totalCount = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(TotalPages));
            }
        }

        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasPrevPage => CurrentPage > 1;
        public bool HasNextPage => CurrentPage < TotalPages;

        public string CurrentPageInfo => $"Страница {CurrentPage} из {TotalPages} (Всего: {TotalCount})";

        private string sortBy = "name";
        public string SortBy
        {
            get => sortBy;
            set
            {
                sortBy = value;
                OnPropertyChanged();
            }
        }

        private bool sortAscending = true;
        public bool SortAscending
        {
            get => sortAscending;
            set
            {
                sortAscending = value;
                OnPropertyChanged();
            }
        }

        public MainViewModel()
        {
            AddGame = new RelayCommand(async (o) =>
            {
                System.Diagnostics.Debug.WriteLine("\n[MAIN] >>> Открытие окна добавления игры...");

                var game = new Game { Name = "Новая игра", Genre = Genre.Action };
                var window = new AddEditGameWindow(game);
                window.ShowDialog();

                System.Diagnostics.Debug.WriteLine($"[MAIN] Окно закрыто. ResultOk={window.ResultOk}");

                if (window.ResultOk)
                {
                    System.Diagnostics.Debug.WriteLine("[MAIN] Игра сохранена! Обновляем список...");

                    CurrentPage = 1;

                    await LoadGamesAsync();

                    System.Diagnostics.Debug.WriteLine("[MAIN] Список обновлен.");
                }
            });

            EditGame = new RelayCommand(async (o) =>
            {
                if (SelectedGame == null) return;
                var gameToEdit = SelectedGame.ToGame();
                var window = new AddEditGameWindow(gameToEdit);
                window.ShowDialog();
                if (window.ResultOk)
                {
                    await LoadGamesAsync();
                }
            }, (o) => SelectedGame != null);

            DeleteGame = new RelayCommand(async (o) =>
            {
                if (SelectedGame == null) return;
                var result = MessageBox.Show($"Удалить игру \"{SelectedGame.Name}\"?",
                                             "Подтверждение",
                                             MessageBoxButton.YesNo,
                                             MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        await DbHelper.DeleteGameByIdAsync(SelectedGame.Id);
                        await LoadGamesAsync();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка: {ex.Message}");
                    }
                }
            }, (o) => SelectedGame != null);

            SearchCommand = new RelayCommand(async (o) =>
            {
                CurrentPage = 1;
                await LoadGamesAsync();
            });

            NextPageCommand = new RelayCommand(async (o) =>
            {
                if (HasNextPage)
                {
                    CurrentPage++;
                    await LoadGamesAsync();
                }
            }, (o) => HasNextPage);

            PrevPageCommand = new RelayCommand(async (o) =>
            {
                if (HasPrevPage)
                {
                    CurrentPage--;
                    await LoadGamesAsync();
                }
            }, (o) => HasPrevPage);

            SortCommand = new RelayCommand(async (o) =>
            {
                if (o is string field)
                {
                    if (SortBy == field)
                        SortAscending = !SortAscending;
                    else
                    {
                        SortBy = field;
                        SortAscending = true;
                    }
                    CurrentPage = 1;
                    await LoadGamesAsync();
                }
            });

            _ = LoadGamesAsync();
        }

        public async Task LoadGamesAsync()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"\n[LOAD] ===== Загрузка страницы {CurrentPage} =====");
                System.Diagnostics.Debug.WriteLine($"[LOAD] Параметры: Search='{SearchText}', SortBy='{SortBy}', PageSize={PageSize}");

                var data = await DbHelper.GetGamesAsync(
                    searchTerm: SearchText,
                    sortBy: SortBy,
                    ascending: SortAscending,
                    pageSize: PageSize,
                    pageNumber: CurrentPage
                );

                System.Diagnostics.Debug.WriteLine($"[LOAD] Получено игр: {data.Count}");

                Games.Clear();
                foreach (var game in data)
                {
                    Games.Add(game);
                }

                TotalCount = await DbHelper.GetTotalGamesCountAsync(SearchText);

                System.Diagnostics.Debug.WriteLine($"[LOAD] TotalCount={TotalCount}, TotalPages={TotalPages}");
                System.Diagnostics.Debug.WriteLine($"[LOAD] ===== Конец загрузки =====\n");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[LOAD ERROR] {ex.Message}");
                MessageBox.Show($"Ошибка загрузки: {ex.Message}");
            }
        }

        public async Task LoadPlayersAsync()
        {
            await Task.CompletedTask;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
