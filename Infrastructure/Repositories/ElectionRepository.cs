using Infrastructure.Interfaces;
using Core.Entities;
namespace Infrastructure.Repositories
{
    public class ElectionRepository : IElectionRepository
    {
        private readonly AppDbContext _context;

        public ElectionRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Election> GetAllElections()
        {
            return _context.Elections.ToList();
        }

        public Election GetElectionById(int id)
        {
            return _context.Elections.Find(id);
        }
        public void AddElection(Election election)
        {
            _context.Elections.Add(election);
            _context.SaveChanges();
        }
        public void DeleteElection(int id)
        {
            var election = _context.Elections.Find(id);
            if (election != null)
            {
                _context.Elections.Remove(election);
                _context.SaveChanges();
            }
        }
        public void UpdateElection(Election updatedElection)
        {
            var election = _context.Elections.FirstOrDefault(e => e.ElectionId == updatedElection.ElectionId);
            if (election != null)
            {
                election.Title = updatedElection.Title;
                election.Description = updatedElection.Description;
                election.Summary = updatedElection.Summary;
                election.StartDate = updatedElection.StartDate;
                election.EndDate = updatedElection.EndDate;
                election.IsLive = DateTime.Now >= updatedElection.StartDate && DateTime.Now <= updatedElection.EndDate;

                _context.SaveChanges();
            }
        }
        public DateTime GetClosestElection()
        {
            return _context.Elections.Where(e => e.StartDate >= DateTime.Now)
                               .OrderBy(e => e.StartDate)
                               .Select(e => e.StartDate)
                               .FirstOrDefault();
        }
        public List<Election> GetLiveElections()
        {
            return _context.Elections
                .Where(e => e.StartDate <= DateTime.Now && e.EndDate >= DateTime.Now)
                .ToList();
        }

        public List<Election> GetUpcomingElections()
        {
            return _context.Elections
                .Where(e => e.StartDate > DateTime.Now)
                .ToList();
        }

        public List<Election> GetPreviousElections()
        {
            return _context.Elections
                .Where(e => e.EndDate < DateTime.Now)
                .ToList();
        }
        public ElectionResult GetElectionResult(int electionId)
        {
            var election = _context.Elections.FirstOrDefault(e => e.ElectionId == electionId);
            if (election == null)
            {
                return null;
            }

            // Check if result already exists
            ElectionResult existingResult = _context.ElectionResults.FirstOrDefault(e => e.ElectionTitle == election.Title);

            if (existingResult != null)
            {
                return existingResult;
            }

            // Get candidate with the highest votes
            var maxVoteCandidateId = _context.ElectionCandidates
                .Where(ec => ec.ElectionId == electionId)
                .OrderByDescending(ec => ec.VoteCount)
                .Select(ec => ec.CandidateId)
                .FirstOrDefault();

            var maxVoteCandidate = _context.Candidates
                .FirstOrDefault(c => c.CandidateId == maxVoteCandidateId);

            if (maxVoteCandidate == null)
            {
                return null;
            }

            // Create election result
            ElectionResult result = new ElectionResult
            {
                CandidateName = maxVoteCandidate.Name,
                CandidatePartyAffiliation = maxVoteCandidate.PartyAffiliation,
                ElectionTitle = election.Title,
                ElectionStartDate = election.StartDate,
                ElectionEndDate = election.EndDate,
                VotesReceived = _context.ElectionCandidates
                    .Where(ec => ec.ElectionId == electionId)
                    .OrderByDescending(ec => ec.VoteCount)
                    .Select(ec => ec.VoteCount)
                    .FirstOrDefault(),
                TotalVotes = _context.ElectionCandidates
                    .Where(ec => ec.ElectionId == electionId)
                    .Sum(ec => ec.VoteCount)
            };

            // Save the result in the database
            _context.ElectionResults.Add(result);
            _context.SaveChanges();

            return result;
        }
    }
}

