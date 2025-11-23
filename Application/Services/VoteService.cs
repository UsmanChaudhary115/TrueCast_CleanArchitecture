using Core.Entities;
using Infrastructure.Interfaces;
using Infrastructure.Repositories;

namespace Application.Services
{
    public class VoteService : IVoteService
    {
        private readonly IVoteRepository _voteRepository;

        public VoteService(IVoteRepository voteRepository)
        {
            _voteRepository = voteRepository;
        }

        public VoteHistory CastVote(VoteHistory voteHistory)
        {
            return _voteRepository.CastVote(voteHistory);
        }

        public IEnumerable<VoteHistory> GetUserVoteHistoryAsync(string userId)
        {
            return _voteRepository.GetUserVoteHistoryAsync(userId);
        }

        public bool HasUserVotedAsync(string userId, int electionId)
        {
            return _voteRepository.HasUserVoted(userId, electionId);
        }

        public async Task UpdateElectionCandidateVoteCountAsync(int electionId, int candidateId)
        {
            await _voteRepository.UpdateElectionCandidateVoteCountAsync(electionId, candidateId);
        }
    }
}
