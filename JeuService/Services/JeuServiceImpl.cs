using GameStoreProxy;
using JeuService.Services;

namespace JeuService.Services
{
    public class JeuServiceImpl : IJeuService
    {
        public string RecordInjuryStatus(int gameId, int playerId, string status)
        {
            var client = new GameStoreServiceClient(
                GameStoreServiceClient.EndpointConfiguration.BasicHttpBinding_IGameStoreService);

            var game = client.GetGameAsync(gameId).Result;

            if (game == null)
                return "Game not found";

            return $"Player {playerId} in game '{game.Title}' is {status}";
        }
    }
}
