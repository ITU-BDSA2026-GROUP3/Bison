using Bison.Core.domain_model;
using Bison.infrastructure.DTOs;
using Bison.Razor.Pages;
using Bison.infrastructure.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Bison.Razor.Tests;

public class PaginationPageModelTests
{
    [Fact]
    public async Task PublicTimelinePassesRequestedPageToService()
    {
        FakeObservationService service = new();
        FakeTaxonomyService service = new();
        PublicModel model = new(service, repository);

        await model.OnGetAsync(2);

        Assert.Equal(2, model.CurrentPage);
        Assert.Equal(2, service.RequestedPublicPage);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task PublicTimelineNormalizesInvalidPageToOne(int page)
    {
        FakeObservationService observationservice = new();
        FakeTaxonomyService taxonomyService = new();
        PublicModel model = new(observationservice, taxonomyService);

        await model.OnGetAsync(page);

        Assert.Equal(1, model.CurrentPage);
        Assert.Equal(1, observationservice.RequestedPublicPage);
    }

    [Fact]
    public async Task UserTimelinePassesAuthorAndPageToService()
    {
        FakeObservationService observationservice = new();
        FakeTaxonomyService taxonomyService = new();
        PublicModel model = new(observationservice, taxonomyService);

        await model.OnGetAsync("1", 2);

        Assert.Equal("1", model.author.Id);
        Assert.Equal(2, model.CurrentPage);
        Assert.Equal("1", service.RequestedAuthor);
        Assert.Equal(2, service.RequestedPage);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task UserTimelineNormalizesInvalidPageToOne(int page)
    {
        FakeObservationService service = new();
        FakeTaxonRepository taxonRepository = new();
        UserTimelineModel model = new(service, taxonRepository);

        await model.OnGetAsync("1", page);

        Assert.Equal(1, model.CurrentPage);
        Assert.Equal(1, service.RequestedPage);
    }

    private class FakeObservationService : IObservationService
    {
        public Task<List<int>> CreateObservation(
            string text, string authorID, int taxonID)
        {
            return Task.FromResult(new List<int>());
            
        }

        public Task<List<int>> CreateComment(
            string text,
            string authorID,
            int observationID)
        {
            return Task.FromResult(new List<int>());
        }

        public Task<List<int>> CreateProposal(
            string text,
            string authorID,
            int observationID,
            int taxonID)
        {
            return Task.FromResult(new List<int>());
        }
        

        public int RequestedPublicPage { get; private set; }

        public string RequestedAuthor { get; private set; }

        public int RequestedPage { get; private set; }
        public int RequestedTaxon { get; private set; }

        public Task<List<ObservationDto>> GetObservations(int page = 1)
        {
            RequestedPublicPage = page;

            return Task.FromResult(new List<ObservationDto>());
        }

        public Task<List<ObservationDto>> GetObservationsFromAuthor(string authorId, int page = 1)
        {
            RequestedAuthor = authorId;
            RequestedPage = page;

            return Task.FromResult(new List<ObservationDto>());
        }

        public Task<List<CommentDto>> GetComments(int observationId)
        {
            return Task.FromResult(new List<CommentDto>());
        }

        public Task<List<ObservationDto>> GetObservationsFromTaxon(int taxonId, int page = 1)
        {
            RequestedTaxon = taxonId;
            RequestedPage = page;

            return Task.FromResult(new List<ObservationDto>());
        }

        public Task<ObservationDto> GetObservationFromId(int observationId, int page = 1)
        {
            throw new NotImplementedException();
        }

        public Task<List<ProposalDto>> GetProposals(int observationId)
        {
            throw new NotImplementedException();
        }

        public Task<AuthorDto?> GetAuthor(string authorId)
        {
            return Task.FromResult(new AuthorDto {Id = authorId});
        }

        public Task ForgetUser(string authorId, bool keepObservations)
        {
            return Task.CompletedTask;
        }

        public Task<List<int>> CreateObservation(string text, string authorID, int taxonID, byte[] imgbytes)
        {
            throw new NotImplementedException();
        }

        public Task<List<int>> CreateObservation(
            string text, string authorID, int taxonID, byte[] imgbytes, string license)
        {
            return Task.FromResult(new List<int>());
            
        }

        public Task<List<CommentDto>> GetCommentsFromAuthor(string authorId)
        {
            return Task.FromResult(new List<CommentDto>());
        }

        public Task<List<ProposalDto>> GetProposalsFromAuthor(string authorId)
        {
            return Task.FromResult(new List<ProposalDto>());
        }

        public Task<List<AuthorDto?>> GetAuthorsFromSearch(string search)
        {
            throw new NotImplementedException();
        }
    }

    private class FakeTaxonRepository : ITaxonRepository
    {
        List<TaxonDto> fakeTaxons = new List<TaxonDto> {new TaxonDto{Id = 0}};
        public FakeTaxonRepository()
        {
            
        }
        public Task<List<int>> CreateTaxons(List<TaxonDto> taxons)
        {
            foreach(TaxonDto taxon in taxons)
            {
                fakeTaxons.Add(taxon);
            }
            return Task.FromResult(new List<int>());
        }

        public Task<List<TaxonDto>> getAllTaxons()
        {
            return Task.FromResult(fakeTaxons);
        }

        public Task<TaxonDto?> getTaxon(int id)
        {
            var taxon = fakeTaxons.FirstOrDefault(o => o.Id == id);

            return Task.FromResult(taxon);
        }
    }

    private class FakeAuthorService : IAuthorService
    {
        List<AuthorDto> fakeAuthors = new List<AuthorDto> {new AuthorDto{Id = "1" }};
        public FakeAuthorService()
        {
            
        }

        public Task<AuthorDto?> GetAuthor(string authorId)
        {
            var author = fakeAuthors.FirstOrDefault(o => o.Id == id);
            return Task.FromResult(author);
        }

        public Task<List<AuthorDto>> GetAuthorsFromSearch(string search)
        {
            return Task.FromResult(new List<AuthorDto>());
        }

        public Task ForgetUser(string authorId, bool keepObservations)
        {
            return Task.CompletedTask;
        }
    }

    private class FakeTaxonomyService : ITaxonomyService
    {
        public FakeTaxonomyService()
        {

        }

        public Task<List<TaxonDto>> GetTaxons()
        {
            return Task.FromResult(new List<TaxonDto>());
        }
    }
}