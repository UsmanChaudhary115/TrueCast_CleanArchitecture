using Core.Entities;
namespace Infrastructure.Interfaces
{
    public interface IElectionRepository
    {
        void AddElection(Election election);
        void DeleteElection(int id);
        List<Election> GetAllElections();
        DateTime GetClosestElection();
        Election GetElectionById(int id);
        ElectionResult GetElectionResult(int electionId);
        List<Election> GetLiveElections();
        List<Election> GetPreviousElections();
        List<Election> GetUpcomingElections();
        void UpdateElection(Election updatedElection);
    }
}