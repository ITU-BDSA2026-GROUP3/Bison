using Bison.infrastructure.DTOs;
using Bison.infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Bison.Razor.Tests;

[Collection("Sequential Tests")]
public class AuthorServiceUnitTests : IDisposable
{
    IAuthorService service;
    IPostRepository _postRepository;
    IAuthorRepository _authorRepository;

    public AuthorServiceUnitTests()
    {
        _postRepository = new FakePostRepository();
        _authorRepository = new FakeAuthorRepository();

        service = new AuthorService(_postRepository, _authorRepository);
    }

    [Fact]
    public async Task GetAuthorFromId()
    {
        var author = new AuthorDto();
        author.Id = "10";
        author.Name = "testname";
        
        await _authorRepository.CreateAuthors(new List<AuthorDto> {author});
        AuthorDto result = await service.GetAuthor(author.Id);
        Assert.Equal(author.Name, result.Name);
    }

    [Fact]
    public async void GetAuthorsFromSearch()
    {
        var author = new AuthorDto();
        author.Id = "10";
        author.Name = "testname";
        
        await _authorRepository.CreateAuthors(new List<AuthorDto> {author});
        List<AuthorDto> result = await service.GetAuthorsFromSearch(author.Name);
        Assert.Equal(author.Name, result.First().Name);
    }

    [Fact]
    public async void ForgetUser()
    {
        var author = new AuthorDto();
        author.Id = "10";
        author.Name = "testname";
        
        await _authorRepository.CreateAuthors(new List<AuthorDto> {author});
        await service.ForgetUser(author.Id, true);
        List<AuthorDto> list = await _authorRepository.SearchAuthors(author.Name);
        Assert.Empty(list);
    }

    




    public void Dispose()
    {
        
    }

    //---------------------------- Fake Repository Classes --------------------------------------------------------------------------------------------------------------------------------

    private class FakePostRepository : IPostRepository
    {
        List<ObservationDto> Observations;
        List<CommentDto> Comments;
        List<ProposalDto> Proposals;

        public FakePostRepository()
        {
            Observations = new List<ObservationDto>();
            Comments = new List<CommentDto>();
            Proposals = new List<ProposalDto>();
        }

        public Task<List<int>> CreateObservations(List<ObservationDto> observations)
        {
            foreach(ObservationDto observation in observations)
            {
                Observations.Add(observation);
            }

            return Task.FromResult(new List<int>());
        }

        public Task<ObservationDto?> ReadSingleObservation(int observationID)
        {
            var observation = Observations.FirstOrDefault(o => o.Id == observationID);

            return Task.FromResult(observation);
        }
        public Task<List<ObservationDto>> ReadObservations(string authorID)
        {
            List<ObservationDto> authorvations = new List<ObservationDto>();
            foreach(ObservationDto observation in Observations)
            {
                if(observation.AuthorId == authorID) authorvations.Add(observation);
            }
            return Task.FromResult(authorvations);
        }
        public Task<List<ObservationDto>> ReadAllObservations()
        {
            return Task.FromResult(Observations);
        }   
        public Task HandleForgottenUserObservations(string authorID, bool keepObservations)
        {
            foreach (var observation in Observations)
            {
                if (keepObservations)
                {
                    observation.AuthorName = null;
                }
                else
                {
                    Observations.Remove(observation);
                }
            };
            return Task.CompletedTask;
        }

        public Task<List<int>> CreateComments(List<CommentDto> comments)
        {
            foreach(CommentDto comment in comments)
            {
                Comments.Add(comment);
            }

            return Task.FromResult(new List<int>());
        }
        public Task<List<CommentDto>> ReadCommentsFromObs(int obsID)
        {
            List<CommentDto> comments = new List<CommentDto>();
            foreach(CommentDto comment in Comments)
            {
                if(comment.obsId == obsID) comments.Add(comment);
            }
            return Task.FromResult(comments);
        }
        public Task<List<CommentDto>> ReadCommentsFromAuthor(string authorID)
        {
            List<CommentDto> comments = new List<CommentDto>();
            foreach (CommentDto comment in Comments)
            {
                if (comment.AuthorId == authorID)
                    comments.Add(comment);
            }
            return Task.FromResult(comments);
        }
        public Task<List<int>> CreateProposals(List<ProposalDto> proposals)
        {
            foreach(ProposalDto proposal in proposals)
            {
                Proposals.Add(proposal);
            }

            return Task.FromResult(new List<int>());
        }
        public Task<List<ProposalDto>> ReadProposalsFromObs(int obsID)
        {
            List<ProposalDto> proposals = new List<ProposalDto>();
            foreach(ProposalDto proposal in Proposals)
            {
                if(proposal.obsId == obsID) proposals.Add(proposal);
            }
            return Task.FromResult(proposals);
        }
        public Task<List<ProposalDto>> ReadProposalsFromAuthor(string authorID)
        {
            List<ProposalDto> proposals = new List<ProposalDto>();
            foreach (ProposalDto proposal in Proposals)
            {
                if (proposal.AuthorId == authorID)
                    proposals.Add(proposal);
            }
            return Task.FromResult(proposals);
        }

        public Task<List<ObservationDto>> ReadObservationsFromTaxon(int taxonID)
        {
            throw new NotImplementedException();
        }
    }

    private class FakeAuthorRepository : IAuthorRepository
    {
        List<AuthorDto> Authors;

        public FakeAuthorRepository()
        {
            Authors = new List<AuthorDto>();
        }

        public Task<List<string>> CreateAuthors(List<AuthorDto> authors)
        {
            foreach(AuthorDto author in authors)
            {
                Authors.Add(author);
            }

            return Task.FromResult(new List<string>());
        }
        public Task<AuthorDto?> getAuthor(string authorID)
        {
            var author = Authors.FirstOrDefault(o => o.Id == authorID);

            return Task.FromResult(author);
        }
        public Task AnonymizeAuthor(string authorID)
        {
            
            foreach(AuthorDto auth in Authors)
            {
                if (auth.Id == authorID) {
                    auth.Name = "";
                    return Task.FromResult(auth); 
                }
            }
            return Task.CompletedTask;
        }
        public Task<List<AuthorDto>> SearchAuthors(string searchTerm)
        {
            List<AuthorDto> returning = new List<AuthorDto>();
            foreach(AuthorDto author in Authors)
            {
                if (!string.IsNullOrEmpty(searchTerm) && author.Name == searchTerm) returning.Add(author);
            }
            return Task.FromResult(returning);
        }
    }

    private class FakeTaxonRepository : ITaxonRepository
    {
        List<TaxonDto> Taxons;

        public FakeTaxonRepository()
        {
            Taxons = new List<TaxonDto>();
        }
        
        public Task<List<int>> CreateTaxons(List<TaxonDto> taxons)
        {
            foreach(TaxonDto taxon in taxons)
            {
                Taxons.Add(taxon);
            }

            return Task.FromResult(new List<int>());
        }
        public Task<TaxonDto?> getTaxon(int taxonId)
        {
            var taxon = Taxons.FirstOrDefault(o => o.Id == taxonId);

            return Task.FromResult(taxon);
        }
        public Task<List<TaxonDto>> getAllTaxons()
        {
            return Task.FromResult(Taxons);
        }
    }
}