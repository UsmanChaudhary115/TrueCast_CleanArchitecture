using Core.Entities;

namespace Application.Services
{
    public interface ICandidateService
    {
        void AddCandidate(Candidate candidate);
        void AddCandidateToElection(int electionId, int candidateId);
        List<Candidate> GetAllCandidates();
        Candidate GetCandidateById(int id);
        List<Candidate> GetCandidatesByElectionId(int electionId);
        void RemoveCandidate(int id);
        void RemoveCandidateFromElection(int electionId, int candidateId);
        List<Candidate> SearchCandidates(string searchQuery);
        void UpdateCandidate(Candidate candidate);
    }
}