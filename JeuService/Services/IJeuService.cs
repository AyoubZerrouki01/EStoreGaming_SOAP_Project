using CoreWCF;

namespace JeuService.Services
{
    [ServiceContract]
    public interface IJeuService
    {
        [OperationContract]
        string RecordInjuryStatus(int gameId, int playerId, string status);
    }
}
