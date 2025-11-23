using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace Infrastructure.Hubs
{
    public class VoteHub : Hub
    {
        public async Task UpdateVotes(int candidateId, int voteCount)
        {
            await Clients.All.SendAsync("ReceiveVoteUpdate", candidateId, voteCount);
        }
    }
}
