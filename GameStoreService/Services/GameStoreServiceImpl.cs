
using System.Collections.Generic;
using System.Linq;
using GameStoreService.Data;
using GameStoreService.Models;

public class GameStoreServiceImpl : IGameStoreService
{
    private readonly GameStoreDbContext _db = new();

    public void AddCategory(Category c) { _db.Categories.Add(c); _db.SaveChanges(); }
    public void AddGame(Game g) { _db.Games.Add(g); _db.SaveChanges(); }
    public Game? GetGame(int id) => _db.Games.Find(id);
    public List<Game> GetGamesByCategory(int categoryId)
        => _db.Games.Where(g => g.CategoryId == categoryId).ToList();
}
