using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SmakLivery
{
    public enum Genre
    {
        [Display(Name = "Экшен")]
        Action,
        [Display(Name = "РПГ")]
        RPG,
        [Display(Name = "Стратегия")]
        Strategy,
        [Display(Name = "Гонки")]
        Racing,
        [Display(Name = "Спорт")]
        Sports,
        [Display(Name = "Приключение")]
        Adventure
    }

    public class Game
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public Genre Genre { get; set; } = Genre.Action;
        public long? PlayerId { get; set; } = null;
    }
}
