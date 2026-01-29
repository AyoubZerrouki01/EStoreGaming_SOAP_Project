
using System.Collections.Generic;
using CoreWCF;
using UserService.Models;

[ServiceContract]
public interface IUserService
{
    [OperationContract] void AddUser(User user);
    [OperationContract] User? GetUser(int id);
    [OperationContract] List<User> GetAllUsers();
    [OperationContract] void UpdateUser(User user);
    [OperationContract] void DeleteUser(int id);
}
