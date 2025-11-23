using Core.Entities;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Identity;
namespace Application.Services
{
    public class CandidateService : ICandidateService
    {
        private readonly ICandidateRepository _candidateRepository;

        public CandidateService(ICandidateRepository candidateRepository)
        {
            _candidateRepository = candidateRepository;
        }

        public void AddCandidate(Candidate candidate)
        {
            _candidateRepository.AddCandidate(candidate);
        }

        public void AddCandidateToElection(int electionId, int candidateId)
        {
            _candidateRepository.AddCandidateToElection(electionId, candidateId);
        }

        public List<Candidate> GetAllCandidates()
        {
            return _candidateRepository.GetAllCandidates();
        }

        public Candidate GetCandidateById(int id)
        {
            return _candidateRepository.GetCandidateById(id);
        }

        public List<Candidate> GetCandidatesByElectionId(int electionId)
        {
            return _candidateRepository.GetCandidatesByElectionId(electionId);
        }

        public void RemoveCandidate(int id)
        {
            _candidateRepository.RemoveCandidate(id);
        }

        public void RemoveCandidateFromElection(int electionId, int candidateId)
        {
            _candidateRepository.RemoveCandidateFromElection(electionId, candidateId);
        }

        public List<Candidate> SearchCandidates(string searchQuery)
        {
            return _candidateRepository.SearchCandidates(searchQuery);
        }

        public void UpdateCandidate(Candidate candidate)
        {
            _candidateRepository.UpdateCandidate(candidate);
        }
    }
}
