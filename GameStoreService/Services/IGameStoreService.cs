
using System.Collections.Generic;
using CoreWCF;
using GameStoreService.Models;

[ServiceContract]
public interface IGameStoreService
{
    [OperationContract] void AddCategory(Category c);
    [OperationContract] void AddGame(Game g);
    [OperationContract] Game? GetGame(int id);
    [OperationContract] List<Game> GetGamesByCategory(int categoryId);
}
