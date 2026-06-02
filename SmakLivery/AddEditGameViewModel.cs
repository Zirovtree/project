using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace SmakLivery
{
    public class AddEditGameViewModel : INotifyPropertyChanged
    {
        public Game Game { get; init; }
        public ObservableCollection<Player> Players { get; init; } = new ObservableCollection<Player>();
        public RelayCommand CancelCommand { get; init; }
        public RelayCommand SaveCommand { get; init; }
        public RelayCommand AddPlayerCommand { get; init; }

        private string saveButtonText = string.Empty;
        public string SaveButtonText
        {
            get => saveButtonText;
            set
            {
                saveButtonText = value;
                OnPropertyChanged();
            }
        }

        private string newPlayerNick = string.Empty;
        public string NewPlayerNick
        {
            get => newPlayerNick;
            set
            {
                if (newPlayerNick != value)
                {
                    newPlayerNick = value;
                    OnPropertyChanged();
                    System.Windows.Input.CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        private int newPlayerLevel = 1;
        public int NewPlayerLevel
        {
            get => newPlayerLevel;
            set
            {
                if (newPlayerLevel != value)
                {
                    newPlayerLevel = value;
                    OnPropertyChanged();
                }
            }
        }

        public AddEditGameViewModel(Game game)
        {
            Game = new Game()
            {
                Id = game.Id,
                Name = game.Name,
                Genre = game.Genre,
                PlayerId = game.PlayerId,
            };

            SaveButtonText = (Game.Id == 0) ? "Создать игру" : "Изменить игру";

            Debug.WriteLine($"[VM] Окно открыто. Game.Id={Game.Id}, Name='{Game.Name}', Genre={Game.Genre}");

            _ = LoadPlayersAsync();

            CancelCommand = new RelayCommand((o) => { });

            SaveCommand = new RelayCommand(
                async (o) =>
                {
                    try
                    {
                        Debug.WriteLine($"[VM] >>> НАЧАЛО СОХРАНЕНИЯ <<<");
                        Debug.WriteLine($"[VM] Game.Name='{Game.Name}', Game.Genre={Game.Genre}");
                        Debug.WriteLine($"[VM] NewPlayerNick='{NewPlayerNick}', Level={NewPlayerLevel}");

                        if (!string.IsNullOrEmpty(NewPlayerNick))
                        {
                            var existing = await DbHelper.FindPlayerByNickAsync(NewPlayerNick);
                            if (existing != null)
                            {
                                Game.PlayerId = existing.Id;
                                Debug.WriteLine($"[VM] Найден существующий игрок ID: {existing.Id}");
                            }
                            else
                            {
                                var newPlayer = new Player { Nickname = NewPlayerNick, Level = NewPlayerLevel };
                                var pid = await DbHelper.AddPlayerAsync(newPlayer);
                                newPlayer.Id = pid;
                                Players.Add(newPlayer);
                                Game.PlayerId = pid;
                                Debug.WriteLine($"[VM] Создан новый игрок ID: {pid}");
                            }
                            NewPlayerNick = string.Empty;
                            NewPlayerLevel = 1;
                        }

                        if (Game.Id == 0)
                            await DbHelper.AddGameAsync(Game);
                        else
                            await DbHelper.EditGameAsync(Game);

                        Debug.WriteLine($"[VM] >>> СОХРАНЕНИЕ УСПЕШНО <<<");
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"[VM ERROR] {ex.Message}\n{ex.StackTrace}");
                        MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            );

            AddPlayerCommand = new RelayCommand(
                async (o) =>
                {
                    try
                    {
                        System.Diagnostics.Debug.WriteLine($"\n[ADD_PLAYER] НАЧАЛО");
                        System.Diagnostics.Debug.WriteLine($"[ADD_PLAYER] NewPlayerNick: '{NewPlayerNick}'");
                        System.Diagnostics.Debug.WriteLine($"[ADD_PLAYER] NewPlayerLevel: {NewPlayerLevel}");

                        if (string.IsNullOrWhiteSpace(NewPlayerNick))
                        {
                            System.Diagnostics.Debug.WriteLine("[ADD_PLAYER] ОШИБКА: Никнейм пустой!");
                            MessageBox.Show("Введите никнейм игрока!", "Внимание",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }

                        var player = new Player
                        {
                            Nickname = NewPlayerNick.Trim(),
                            Level = NewPlayerLevel
                        };

                        System.Diagnostics.Debug.WriteLine($"[ADD_PLAYER] Добавляю в БД: {player.Nickname} (уровень {player.Level})");

                        var id = await DbHelper.AddPlayerAsync(player);
                        player.Id = id;

                        Players.Add(player);

                        Game.PlayerId = id;

                        System.Diagnostics.Debug.WriteLine($"[ADD_PLAYER] УСПЕХ! Игрок ID={id} добавлен");
                        System.Diagnostics.Debug.WriteLine($"[ADD_PLAYER] Всего игроков в списке: {Players.Count}");

                        NewPlayerNick = string.Empty;
                        NewPlayerLevel = 1;

                        System.Diagnostics.Debug.WriteLine($"[ADD_PLAYER] КОНЕЦ\n");

                        MessageBox.Show($"Игрок '{player.Nickname}' успешно добавлен!", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"[ADD_PLAYER ERROR] {ex.Message}");
                        MessageBox.Show($"Ошибка добавления игрока:\n{ex.Message}", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                },
                (o) => true 
            );
        }

        private async Task LoadPlayersAsync()
        {
            try
            {
                Debug.WriteLine("[VM] Загрузка списка игроков...");
                var players = await DbHelper.GetPlayersAsync();
                Players.Clear();
                foreach (var p in players)
                {
                    Players.Add(p);
                }
                Debug.WriteLine($"[VM] Загружено {Players.Count} игроков.");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[VM ERROR LoadPlayers] {ex.Message}");
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
