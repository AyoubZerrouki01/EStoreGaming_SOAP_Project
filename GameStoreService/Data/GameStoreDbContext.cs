
using Microsoft.EntityFrameworkCore;
using GameStoreService.Models;

namespace GameStoreService.Data;
public class GameStoreDbContext : DbContext
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Game> Games => Set<Game>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlServer("Server=.;Database=GameStoreDB;Trusted_Connection=True;TrustServerCertificate=True");
}
