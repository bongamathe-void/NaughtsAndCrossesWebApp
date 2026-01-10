using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace NaughtsCrossesBackend.Data
{
    public record class gameDto(
        int gameId,
        string board,
        string currentMove,
        bool singlePlayer,
        bool gameFinished,
        string winner
    );
}