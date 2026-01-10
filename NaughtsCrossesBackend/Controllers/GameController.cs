using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NaughtsCrossesBackend.Data;
using NaughtsCrossesBackend.Entities;
using NaughtsCrossesBackend.Services;

namespace NaughtsCrossesBackend.Controllers
{
    // [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class GameController : ControllerBase
    {
        private readonly GameContext gameDbContext;

        public GameController(GameContext gameDbConext)
        {
            this.gameDbContext = gameDbConext;
        }

        [HttpPost("{mode:int}")]
        public async Task<IActionResult> createGame(int mode) // creates either a 2 player or single palyer game 
        {
            if (mode != 1 && mode != 2)
            {
                return BadRequest("Mode value must be 1 or 2");
            }
            bool single_player = mode == 1 ? true : false;
            Game newGame = new Game
            {
                board = ",,,,,,,,",
                currentMove = "X",
                singlePlayer = single_player,
                gameFinished = false,
            };

            await gameDbContext.Games.AddAsync(newGame);
            await gameDbContext.SaveChangesAsync();

            return Ok(newGame.toDTO());
        }

        [HttpGet("{pageSize:int}")]
        public async Task<IActionResult> getGames(int pageSize)
        {
            List<Game> foundGames = await gameDbContext.Games.OrderByDescending(p => p.Id).Take(pageSize).ToListAsync();


            return Ok(foundGames.Select(game => game.toDTO()));
        }

        [HttpPut("games/{id:int}/{row:int}/{col:int}")]
        public async Task<IActionResult> makeMove(int id, int row, int col)
        {
            Game? foundGame = await gameDbContext.Games.FirstOrDefaultAsync(game => game.Id == id);

            if (foundGame == null)
            {
                return NotFound();
            }

            if (foundGame.gameFinished)
                return BadRequest("Game is finished");

            string[] gameBoard = foundGame.board.Split(',');
            if (row > 2 || row < 0 || col > 2 || col < 0){
                return BadRequest("Invalid Index");
            }
            else if (gameBoard[3 * row + col] != ""){
                return BadRequest("Invalid Move");
            } else{
                gameBoard[3 * row + col] = foundGame.currentMove;
                if (foundGame.currentMove == "X")
                    foundGame.currentMove = "O";
                else
                    foundGame.currentMove = "X";


                string winner = gameBoard.evaluateGame();

                if (foundGame.singlePlayer && (winner == ""))
                {
                    gameBoard.runAgent();
                    if (foundGame.currentMove == "X")
                        foundGame.currentMove = "O";
                    else
                        foundGame.currentMove = "X";
                }

                // call business logic to evaluate current gamestate and update gameFinished and winner 
                string newWinner = gameBoard.evaluateGame();
                if (newWinner != ""){ // X or O or D
                    foundGame.winner = newWinner;
                    foundGame.gameFinished = true;
                }
                string updatedBoard = string.Join(",", gameBoard);
                foundGame.board = updatedBoard;
            }

            await gameDbContext.SaveChangesAsync();

            return Ok(foundGame.toDTO());
        }
    }
}