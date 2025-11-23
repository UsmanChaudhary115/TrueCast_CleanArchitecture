using Microsoft.EntityFrameworkCore.Storage;
using Core.Entities;
using Infrastructure.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using static System.Collections.Specialized.BitVector32;

namespace Application.Services
{
    public class ElectionService : IElectionService
    {
        private readonly IElectionRepository _electionRepository;

        public ElectionService(IElectionRepository electionRepository)
        {
            _electionRepository = electionRepository;
        }

        public void AddElection(Election election)
        {
            _electionRepository.AddElection(election);
        }

        public void DeleteElection(int id)
        {
            _electionRepository.DeleteElection(id);
        }

        public List<Election> GetAllElections()
        {
            return _electionRepository.GetAllElections();
        }

        public DateTime GetClosestElection()
        {
            return _electionRepository.GetClosestElection();
        }

        public Election GetElectionById(int id)
        {
            return _electionRepository.GetElectionById(id);
        }

        public ElectionResult GetElectionResult(int electionId)
        {
            return _electionRepository.GetElectionResult(electionId);
        }

        public List<Election> GetLiveElections()
        {
            return _electionRepository.GetLiveElections();
        }

        public List<Election> GetPreviousElections()
        {
            return _electionRepository.GetPreviousElections();
        }

        public List<Election> GetUpcomingElections()
        {
            return _electionRepository.GetUpcomingElections();
        }

        public void UpdateElection(Election updatedElection)
        {
            _electionRepository.UpdateElection(updatedElection);
        }
    }
}
