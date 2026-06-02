using System;
using System.Collections.Generic;
using System.Text;

namespace SmakLivery
{
    public class GameWithPlayer
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public Genre Genre { get; set; } = Genre.Action;
        public long? PlayerId { get; set; } = null;
        public string PlayerNick { get; set; } = string.Empty;
        public int PlayerLevel { get; set; } = 1;

        public string PlayerInfo => PlayerNick != string.Empty ? $"{PlayerNick} (Ур. {PlayerLevel})" : "Нет игрока";

        public Game ToGame()
        {
            return new Game { Id = Id, Name = Name, Genre = Genre, PlayerId = PlayerId };
        }
    }
}