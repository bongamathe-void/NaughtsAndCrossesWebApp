
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NaughtsCrossesBackend.Controllers;
using NaughtsCrossesBackend.Data;
using NaughtsCrossesBackend.Entities;

namespace GamesController.UnitTests;
    public class GamesControllerTests
    {
    private readonly GameContext mockDbContext;
    private readonly GameController mockController;

    public GamesControllerTests()
    {
        var options = new DbContextOptionsBuilder<GameContext>().UseInMemoryDatabase(databaseName: "GamesTestDb").Options;
        mockDbContext = new GameContext(options);
        mockController = new GameController(mockDbContext);
    }

    //Inserts data samples into inMemory database, to emulate calls to the real database in the controller tests
    private void SeedDatabase()
    {
        mockDbContext.Database.EnsureCreated();

        int id = 1;
        bool single_player = true;
        bool game_finished = false;
        string winner = "x";

        for (int i = 0; i < 10; i++)
        {
            mockDbContext.Games.Add(new Game
            {
                Id = id++,
                board = ",,,,,,,,",
                currentMove = "X",
                singlePlayer = single_player,
                gameFinished = game_finished,
                winner = winner,
            });
        }

        mockDbContext.SaveChanges();
    }

    //clears data samples from inMemory database
    private void clearDatabase()
    {
        mockDbContext.Games.RemoveRange(mockDbContext.Games);
        mockDbContext.SaveChanges();
    }

     ~GamesControllerTests()
    {
        //Tests deconstructor deallocates resources for mock Db context before destructing 
        mockDbContext.Database.EnsureDeleted();
        mockDbContext.Dispose();
    }

    [Fact]
    public async Task createGame_modeDoesNotEqual1or2_ReturnsBadRequest()
    {
        //Arrange 
        var mode1 = 3;
        var mode2 = 0;

        //Act
        var result1 = await mockController.createGame(mode1);
        var result2 = await mockController.createGame(mode2);

        //Assert
        // var badRequestResult1 = Assert.IsType<BadRequestObjectResult>(result1);
        var badRequestResult1 = Assert.IsType<BadRequestObjectResult>(result1);
        Assert.Equal("Mode value must be 1 or 2", badRequestResult1.Value);

        var badRequestResult2 = Assert.IsType<BadRequestObjectResult>(result2);
        Assert.Equal("Mode value must be 1 or 2", badRequestResult2.Value);
    }

    [Fact]
    public async Task createGame_modeEquals1or2_ReturnsOk()
    {
        //Arrange
        clearDatabase();
        var mode1 = 1;
        var mode2 = 2;

        //Act 
        var result1 = await mockController.createGame(mode1);
        var result2 = await mockController.createGame(mode2);

        //Assert 
        var okResult1 = Assert.IsType<OkObjectResult>(result1);
        Assert.IsType<gameDto>(okResult1.Value);

        var okResult2 = Assert.IsType<OkObjectResult>(result2);
        Assert.IsType<gameDto>(okResult2.Value);

    }

    [Fact]
    public async Task getGames_SeededDatabase_ReturnsOk()
    {
        //Arrange
        SeedDatabase(); // Seeds inMemory database with 10 Games table entries
        int pageSize = 5;
        //Act 
        var result = await mockController.getGames(pageSize);

        //Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var gameDtos = Assert.IsAssignableFrom<IEnumerable<gameDto>>(okResult.Value).ToList();
        Assert.Equal(pageSize, gameDtos.Count);
    }

    }