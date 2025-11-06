// Data/ApiDbContext.cs
using JarkomApiNetSqlServer.Models;
using Microsoft.EntityFrameworkCore;

namespace JarkomApiNetSqlServer.Data
{
    public class ApiDbContext : DbContext
    {
        public ApiDbContext(DbContextOptions<ApiDbContext> options) : base(options)
        {
        }

        // Ini akan menjadi tabel bernama "Highscores" di database
        public DbSet<Highscore> Highscores { get; set; }
    }
}