using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Hubs;
using Core.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Infrastructure;
using Infrastructure.Interfaces;
namespace Infrastructure.Repositories
{

    public class VoteRepository : IVoteRepository
    {
        private readonly AppDbContext _context;

        private readonly IHubContext<VoteHub> _voteHub;

        public VoteRepository(IHubContext<VoteHub> voteHub, AppDbContext context)
        {
            _context = context;
            _voteHub = voteHub;
        }

        public IEnumerable<VoteHistory> GetUserVoteHistoryAsync(string userId)
        {
            return _context.VoteHistories.Where(v => v.UserID == userId).ToList();
        }

        public bool HasUserVoted(string userId, int electionId)
        {
            return _context.VoteHistories.Any(v => v.UserID == userId && v.ElectionID == electionId);
        }

        public VoteHistory CastVote(VoteHistory voteHistory)
        {
            _context.VoteHistories.Add(voteHistory);
            _context.SaveChanges();
            return voteHistory;
        }

        public async Task UpdateElectionCandidateVoteCountAsync(int electionId, int candidateId)
        {
            var electionCandidate = await _context.ElectionCandidates
                .FirstOrDefaultAsync(ec => ec.ElectionId == electionId && ec.CandidateId == candidateId);

            if (electionCandidate != null && _context.Elections.Where(e => e.ElectionId == electionId).FirstOrDefault().IsLive == true)
            {
                electionCandidate.VoteCount += 1;
                await _context.SaveChangesAsync();
                await _voteHub.Clients.All.SendAsync("ReceiveVoteUpdate", candidateId, electionCandidate.VoteCount);
            }
        }
    }
}   

