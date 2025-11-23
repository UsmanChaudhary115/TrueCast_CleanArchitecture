using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Core.Entities;
using Application.Services;
using Infrastructure;
using static System.Collections.Specialized.BitVector32;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace OVS.Controllers
{
    public class VoteController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IVoteService _voteRepository;
        private readonly IElectionService _electionRepository;
        private readonly ICandidateRepository _candidateRepository;
        public VoteController( IVoteService voteRepository, AppDbContext con, IElectionService electionRepository, ICandidateRepository candidateRepository)
        {
            _voteRepository = voteRepository;
            _context = con;
            _electionRepository = electionRepository;
            _candidateRepository = candidateRepository;
        }

        public async Task<IActionResult> VoteHistory()
        {
            var userDetails = JsonSerializer.Deserialize<User>(HttpContext.Request.Cookies["UserDetails"]);
            var votes = _voteRepository.GetUserVoteHistoryAsync(userDetails.Id);
            return View(votes);
        }

        public ActionResult CastVote(int electionId)
        {
            var candidates = _context.Candidates
                                     .Where(c => _context.ElectionCandidates
                                     .Any(e => e.ElectionId == electionId && e.CandidateId == c.CandidateId))
                                     .Select(c => new
                                     {
                                         c.CandidateId,
                                         c.Name,
                                         c.PartyAffiliation,
                                         c.Manifesto,
                                         VoteCount = _context.ElectionCandidates
                                                             .Where(ec => ec.ElectionId == electionId && ec.CandidateId == c.CandidateId)
                                                             .Select(ec => ec.VoteCount)
                                                             .FirstOrDefault()
                                     })
                                     .ToList();

            ViewBag.ElectionId = electionId;
            ViewBag.ElectionTitle = _context.Elections
                                            .Where(e => e.ElectionId == electionId)
                                            .Select(s => s.Title)
                                            .FirstOrDefault();

            return View(candidates);
        }
        [HttpPost]
        public async Task<ActionResult> CastVote(int electionId, int candidateId)
        {
            var userCookie = HttpContext.Request.Cookies["UserDetails"];
            if (string.IsNullOrEmpty(userCookie))
                return RedirectToAction("Login", "User");

            var userDetails = JsonSerializer.Deserialize<User>(userCookie);


            Election election = _electionRepository.GetElectionById(electionId);
            Candidate candidate = _candidateRepository.GetCandidateById(candidateId);

            var electionCandidate = _context.ElectionCandidates.FirstOrDefault(e => e.ElectionId == electionId && e.CandidateId == candidateId);
            if (electionCandidate == null)
            {
                TempData["ErrorMessage"] = "Invalid candidate or election.";
                return RedirectToAction("LiveElections", "Elections");
            }

            if (candidate != null && election != null)
            {
                // Check if the user has already voted in this election
                bool hasVoted = _voteRepository.HasUserVotedAsync(userDetails.Id, electionId);
                if (hasVoted)
                {
                    TempData["Error"] = "You have already voted in this election!";
                    return RedirectToAction("LiveElections", "Elections");
                }
                VoteHistory voteHistory = new VoteHistory
                {
                    CandidateID = candidateId,
                    ElectionID = electionId,
                    CandidateName = candidate.Name,
                    ElectionTitle = election.Title,
                    UserID = userDetails.Id,
                    VoteDateTime = DateTime.Now,
                    Status = election.IsLive ? "Valid" : "Invalid"
                };
                _voteRepository.CastVote(voteHistory);
                await _voteRepository.UpdateElectionCandidateVoteCountAsync(electionId, candidateId);

                // Set the previous winner to not winning
                var data = _context.ElectionCandidates.Where(ec => ec.isWinning == true).FirstOrDefault();

                if (data != null)
                {
                    data.isWinning = false;
                    await _context.SaveChangesAsync();
                }

                // Find the candidate with the most votes and set as the winner
                var maxVoteCandidate = _context.ElectionCandidates
                                               .Where(ec => ec.ElectionId == electionId)
                                               .OrderByDescending(ec => ec.VoteCount)
                                               .FirstOrDefault();

                if (maxVoteCandidate != null)
                {
                    maxVoteCandidate.isWinning = true;
                    await _context.SaveChangesAsync();
                }
                
                TempData["Message"] = "Your vote has been successfully cast!";
            }
            else
            {
                TempData["Message"] = "Error while Casting your Vote!";
            }
            return RedirectToAction("LiveElections", "Elections");
        }
    }
}
