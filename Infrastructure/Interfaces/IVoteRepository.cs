using Core.Entities;

namespace Infrastructure.Repositories
{
    public interface IVoteRepository
    {
        VoteHistory CastVote(VoteHistory voteHistory);
        IEnumerable<VoteHistory> GetUserVoteHistoryAsync(string userId);
        bool HasUserVoted(string userId, int electionId);
        Task UpdateElectionCandidateVoteCountAsync(int electionId, int candidateId);
    }
}