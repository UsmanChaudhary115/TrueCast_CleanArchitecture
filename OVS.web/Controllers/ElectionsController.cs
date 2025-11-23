using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Core.Entities;
using Application.Services;
using Infrastructure;

public class ElectionsController : Controller
{
    private readonly AppDbContext _context;
    private readonly IElectionService _electionRepository;
    public ElectionsController(AppDbContext con, IElectionService electionRepository)
    {
        _context = con;
        _electionRepository = electionRepository;
    }

    // Election Dashboard for Admin
    public IActionResult ElectionDashboardForAdmin()
    {
        var elections = _electionRepository.GetAllElections();
        return View(elections);
    }

    public IActionResult GetFilteredElections(string searchQuery)
    {
        var elections = _context.Elections.AsQueryable();

        if (!string.IsNullOrEmpty(searchQuery))
        {
            elections = elections.Where(e =>
                e.Title.Contains(searchQuery) ||
                e.Summary.Contains(searchQuery));
        }

        return PartialView("_ElectionTablePartial", elections.ToList());
    }
    // Create Election
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Election election)
    {
        if (ModelState.IsValid)
        {
            election.IsLive = DateTime.Now >= election.StartDate && DateTime.Now <= election.EndDate;
            _electionRepository.AddElection(election);
            return RedirectToAction("ElectionDashboardForAdmin");
        }
        return View(election);
    }

    // Election Details for User
    public IActionResult ElectionDetailsForUser(int id)
    {
        var election = _electionRepository.GetElectionById(id);
        if (election == null)
            return NotFound();

        return View(election);
    }

    // Election Details for Admin
    public IActionResult ElectionDetailsForAdmin(int id)
    {
        var election = _electionRepository.GetElectionById(id);
        if (election == null)
            return NotFound();
        return View(election);
    }

    // Edit Election
    public IActionResult Edit(int id)
    {
        var election = _electionRepository.GetElectionById(id);
        if (election == null)
            return NotFound();

        return View(election);
    }

    [HttpPost]
    public IActionResult Edit(Election updatedElection)
    {
        if (ModelState.IsValid)
        {
            _electionRepository.UpdateElection(updatedElection);
            return RedirectToAction("ElectionDashboardForAdmin");
        }
        return View(updatedElection);
    }

    // Delete Election
    public IActionResult Delete(int id)
    {
        var election = _electionRepository.GetElectionById(id);
        if (election == null)
            return NotFound();

        return View(election);
    }

    [HttpPost]
    public IActionResult DeleteConfirmed(int id)
    {
        _electionRepository.DeleteElection(id);
        return RedirectToAction("ElectionDashboardForAdmin");
    }
    // Election Guidelines
    public IActionResult ElectoinGuidelines()
    {
        ViewBag.ClosestElection = _electionRepository.GetClosestElection();
        return View();
    }

    // Live Elections
    public IActionResult LiveElections()
    {
        var liveElections = _electionRepository.GetLiveElections();

        return View(liveElections);
    }

    // Upcoming Elections
    public IActionResult UpcomingElections()
    {
        var upcomingElections = _electionRepository.GetUpcomingElections();

        return View(upcomingElections);
    }

    public IActionResult PreviousElections()
    {
        var previousElections = _electionRepository.GetPreviousElections();
        return View(previousElections);
    }
    [HttpPost]
    public IActionResult ShowResult(int electionId)
    {
        ViewBag.ElectionId = electionId;
        var result = _electionRepository.GetElectionResult(electionId);
        return View(result);
    }

}
