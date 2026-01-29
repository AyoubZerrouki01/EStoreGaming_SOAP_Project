
using Microsoft.EntityFrameworkCore;
using UserService.Models;

namespace UserService.Data;
public class UserDbContext : DbContext
{
    public DbSet<User> Users => Set<User>();
    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlServer("Server=.;Database=UserDB;Trusted_Connection=True;TrustServerCertificate=True");
}
