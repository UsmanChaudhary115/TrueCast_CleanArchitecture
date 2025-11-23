using Core.Entities;
using Infrastructure.Interfaces;
using Infrastructure;
public class CandidateRepository : ICandidateRepository
{
    private readonly AppDbContext _context;

    public CandidateRepository(AppDbContext context)
    {
        _context = context;
    }

    public void AddCandidate(Candidate candidate)
    {
        _context.Candidates.Add(candidate);
        _context.SaveChanges();
    }

    public Candidate GetCandidateById(int id)
    {
        return _context.Candidates.FirstOrDefault(c => c.CandidateId == id);
    }

    public void UpdateCandidate(Candidate candidate)
    {
        var existingCandidate = _context.Candidates.FirstOrDefault(c => c.CandidateId == candidate.CandidateId);
        if (existingCandidate != null)
        {
            existingCandidate.Name = candidate.Name;
            existingCandidate.PartyAffiliation = candidate.PartyAffiliation;
            existingCandidate.CNIC = candidate.CNIC;
            existingCandidate.ContactInfo = candidate.ContactInfo;
            existingCandidate.Manifesto = candidate.Manifesto;
            _context.SaveChanges();
        }
    }

    public void RemoveCandidate(int id)
    {

        var candidate = _context.Candidates.FirstOrDefault(c => c.CandidateId == id);
        if (candidate != null)
        {
            _context.Candidates.Remove(candidate);
            _context.SaveChanges();
        }
    }

    public List<Candidate> GetAllCandidates()
    {
        return _context.Candidates.ToList();
    }

    public List<Candidate> GetCandidatesByElectionId(int electionId)
    {
        var candidateIDs = _context.ElectionCandidates
            .Where(e => e.ElectionId == electionId)
            .Select(c => c.CandidateId)
            .ToList();

        return _context.Candidates.Where(c => candidateIDs.Contains(c.CandidateId)).ToList();
    }

    public void AddCandidateToElection(int electionId, int candidateId)
    {
        var existingEntry = _context.ElectionCandidates
            .FirstOrDefault(ec => ec.ElectionId == electionId && ec.CandidateId == candidateId);

        if (existingEntry == null)
        {
            _context.ElectionCandidates.Add(new ElectionCandidate
            {
                ElectionId = electionId,
                CandidateId = candidateId,
                VoteCount = 0
            });
            _context.SaveChanges();
        }
    }

    public void RemoveCandidateFromElection(int electionId, int candidateId)
    {
        var electionCandidate = _context.ElectionCandidates
            .FirstOrDefault(ec => ec.ElectionId == electionId && ec.CandidateId == candidateId);

        if (electionCandidate != null)
        {
            _context.ElectionCandidates.Remove(electionCandidate);
            _context.SaveChanges();
        }
    }

    public List<Candidate> SearchCandidates(string searchQuery)
    {
        var candidates = _context.Candidates.AsQueryable();

        if (!string.IsNullOrEmpty(searchQuery))
        {
            candidates = candidates.Where(c =>
                c.Name.Contains(searchQuery) ||
                c.PartyAffiliation.Contains(searchQuery));
        }

        return candidates.ToList();
    }
}
