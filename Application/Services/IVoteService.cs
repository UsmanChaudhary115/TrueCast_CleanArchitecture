using Core.Entities;

namespace Application.Services
{
    public interface IVoteService
    {
        VoteHistory CastVote(VoteHistory voteHistory);
        IEnumerable<VoteHistory> GetUserVoteHistoryAsync(string userId);
        bool HasUserVotedAsync(string userId, int electionId);
        Task UpdateElectionCandidateVoteCountAsync(int electionId, int candidateId);
    }
}