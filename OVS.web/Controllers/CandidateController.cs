using Microsoft.AspNetCore.Mvc;
using Core.Entities;
using Application.Services;
namespace OVS.Controllers
{
    public class CandidateController : Controller
    {
        private readonly ICandidateService _candidateRepository;

        public CandidateController(ICandidateService candidateRepository)
        {
            _candidateRepository = candidateRepository;
        }

        public IActionResult AddCandidate()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddCandidate(Candidate candidate)
        {
            _candidateRepository.AddCandidate(candidate);
            return RedirectToAction("CandidateList");
        }

        // GET: Candidate/UpdateCandidate/{id}
        public IActionResult UpdateCandidate(int id)
        {
            var candidate = _candidateRepository.GetCandidateById(id);
            if (candidate == null) return NotFound();
            return View(candidate);
        }

        // POST: Candidate/UpdateCandidate/{id}
        [HttpPost]
        public IActionResult UpdateCandidate(int id, Candidate updatedCandidate)
        {
            updatedCandidate.CandidateId = id;
            _candidateRepository.UpdateCandidate(updatedCandidate);

            return RedirectToAction("CandidateList");
        }

        // GET: Candidate/RemoveCandidate/{id}
        public IActionResult RemoveCandidate(int id)
        {
            var candidate = _candidateRepository.GetCandidateById(id);
            if (candidate == null) return NotFound();
            return View(candidate);
        }
        public IActionResult RemoveCandidateConfirmed(int id)
        {
            _candidateRepository.RemoveCandidate(id);
            return RedirectToAction("CandidateList");
        }

        public IActionResult CandidateList()
        {
            var candidates = _candidateRepository.GetAllCandidates();
            return View(candidates);
        }

        // AJAX Endpoint to Fetch Filtered Results
        public IActionResult GetFilteredCandidates(string searchQuery)
        {
        var candidates = _candidateRepository.SearchCandidates(searchQuery);
        return PartialView("_CandidateTablePartial", candidates);
        }

        // GET: Candidate/CandidateDetails/{id}
        public IActionResult CandidateDetails(int id)
        {
            var candidate = _candidateRepository.GetCandidateById(id);
            if (candidate == null) return NotFound();
            return View(candidate);
        }

        //remove form election
        [HttpPost]
        public IActionResult Remove(int electionId, int candidateId)
        {
            _candidateRepository.RemoveCandidateFromElection(electionId, candidateId);
            return RedirectToAction("GetCandidates", new { electionId });
        }
        public IActionResult GetCandidates(int electionId)
        {
        var candidates = _candidateRepository.GetCandidatesByElectionId(electionId);
        ViewBag.ElectionId = electionId;
        return View("CandidateListForElection", candidates);
        }
        // GET: AddCandidateToElection
        [HttpGet]
        public IActionResult AddCandidateToElection(int electionId)
        {
            var candidates = _candidateRepository.GetAllCandidates();
            var election = _candidateRepository.GetCandidateById(electionId); // Fetch election title

            if (election == null) return NotFound("Election not found.");

            ViewBag.ElectionTitle = election.Name;
            ViewBag.ElectionId = electionId;

            return View(candidates);
        }

        [HttpPost]
        public IActionResult AddCandidateToElection(int electionId, int candidateId)
        {
            _candidateRepository.AddCandidateToElection(electionId, candidateId);
            TempData["Message"] = "Candidate successfully added to the election.";
            return RedirectToAction("AddCandidateToElection", new { electionId });
        }
    }
}


