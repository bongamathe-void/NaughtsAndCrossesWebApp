using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NaughtsCrossesBackend.Entities;

namespace NaughtsCrossesBackend.Data
{
    public class GameContext(DbContextOptions<GameContext> options) : DbContext(options)
    {
        public DbSet<Game> Games => Set<Game>(); // Maps to a database table 
    }
}