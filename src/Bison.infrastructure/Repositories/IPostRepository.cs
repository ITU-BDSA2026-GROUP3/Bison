using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bison.infrastructure.DTOs;
using Bison.Core.domain_model;

namespace Bison.infrastructure.Repositories
{
    public class TestDTO // for testing!
    {
        public TestDTO(string text, DateTime t) // DateTime is a no no "Usually, it is advisable that DTOs consist of fields of predefined types only, i.e., int, strings, etc. DateTime is not a predefined type"
        {
        }
    }
    public interface IPostRepository
    {
        public Task<List<int>> CreateObservations(List<Observation> observations);

        public Task<Observation?> ReadSingleObservation(int observationID);
        public Task<List<Observation>> ReadObservations(string authorID);
        public Task<List<Post>> ReadPostsByAuthor(string authorID);
        public Task<List<Observation>> ReadAllObservations();
        public Task HandleForgottenUserObservations(string authorID, bool keepObservations);
        public Task<List<int>> CreateComments(List<Comment> comments);
        public Task<List<Comment>> ReadComments(int obsID);
        public Task<List<int>> CreateProposals(List<Proposal> proposals);
        public Task<List<Proposal>> ReadProposals(int obsID);
    }
}
