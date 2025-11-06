using Lab2.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab2
{
    public class AppDbContext : DbContext
    {
        public DbSet<Arrow> Arrows { get; set; }
        public DbSet<Figure> Figures { get; set; }
        public DbSet<TextBlock> TextBlocks { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options): base(options) { }
        public AppDbContext()
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=Lab2Db;Trusted_Connection=True;");
            }
        }
    }
}