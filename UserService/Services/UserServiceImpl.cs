
using System.Collections.Generic;
using System.Linq;
using UserService.Data;
using UserService.Models;

public class UserServiceImpl : IUserService
{
    private readonly UserDbContext _db = new();

    public void AddUser(User user) { _db.Users.Add(user); _db.SaveChanges(); }
    public User? GetUser(int id) => _db.Users.Find(id);
    public List<User> GetAllUsers() => _db.Users.ToList();
    public void UpdateUser(User user) { _db.Users.Update(user); _db.SaveChanges(); }
    public void DeleteUser(int id)
    {
        var u = _db.Users.Find(id);
        if (u != null) { _db.Users.Remove(u); _db.SaveChanges(); }
    }
}
