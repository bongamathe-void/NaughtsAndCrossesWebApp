using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NaughtsCrossesBackend.Entities;

namespace NaughtsCrossesBackend.Data
{
    public static class gameDtoEntityMapping
    {
        public static Game toEntity(this gameDto newGame)
        {
            return new Game
            {
                board = newGame.board,
                currentMove = newGame.currentMove,
                singlePlayer = newGame.singlePlayer,
                gameFinished = newGame.gameFinished,
                winner = newGame.winner
            };
        }
        
        public static gameDto toDTO(this Game newGame)
        {
            return new gameDto(
                newGame.Id,
                newGame.board,
                newGame.currentMove,
                newGame.singlePlayer,
                newGame.gameFinished,
                newGame.winner
            );
        }
    }
}