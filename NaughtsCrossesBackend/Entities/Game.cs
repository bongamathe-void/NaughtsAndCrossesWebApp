using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace NaughtsCrossesBackend.Entities
{
    public class Game
    {
        public int Id { get; set; }
        public required string board { get; set; } // Board is a 2D array of strings 
        public required string currentMove { get; set; } // Whether its X or O that needs to play next
        public bool singlePlayer { get; set; }
        public bool gameFinished { get; set; }
        public string winner { get; set; } = "";

    }
}