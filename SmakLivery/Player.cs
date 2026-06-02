using System;
using System.Collections.Generic;
using System.Text;

namespace SmakLivery
{
    public class Player
    {
        public long Id { get; set; }
        public string Nickname { get; set; } = string.Empty;
        public int Level { get; set; } = 1;
    }
}
