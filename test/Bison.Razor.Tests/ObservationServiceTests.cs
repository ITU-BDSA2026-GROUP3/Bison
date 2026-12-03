using Bison.Core.domain_model;
using Bison.infrastructure.DTOs;
using Bison.infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using Xunit;

namespace Bison.Razor.Tests;


public class ObservationServiceTests
{
    [Fact]
    public async Task CreateObservation_ValidData_SavesObservation()
    {
        var author = new AuthorDto {Id = "author-1"};
        var taxon = new TaxonDto {Id =10, Name = "Bison"};

        var postRepository = new FakePostRepository();
        var authorRepository = new FakeAuthorRepository(author);
        var taxonRepository = new FakeTaxonRepository(taxon);

        var service = new ObservationService(postRepository,authorRepository,taxonRepository);

        var result = await service.CreateObservation("I saw a bison!",author.Id,taxon.Id);

        
        var savedObservation = Assert.Single(postRepository.CreatedObservations);

        Assert.Equal("I saw a bison!", savedObservation.Text);
        Assert.Equal(author.Id,savedObservation.AuthorId);
        Assert.Equal(taxon.Id, savedObservation.TaxonId);
        Assert.NotEqual(default(DateTime).ToString("MM/dd/yy H:mm:ss"), savedObservation.Timestamp);

        //result
        Assert.Single(result);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]

    public async Task CreateObservation_EmptyText_ThrowsException(string text)
    {
        var author = new AuthorDto {Id = "author-1"};
        var taxon = new TaxonDto {Id = 10, Name ="Bison"};

        var postRepository = new FakePostRepository();

        var service = new ObservationService(postRepository,new FakeAuthorRepository(author), new FakeTaxonRepository(taxon));

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.CreateObservation(text, author.Id, taxon.Id));

            //Nothing should have been saved
            Assert.Empty(postRepository.CreatedObservations);   
        }

        [Fact]
        public async Task CreateObservation_InvalidAuthor_ThrowsException(){
            var taxon = new TaxonDto {Id =10, Name = "Bison"};

            var postRepository = new FakePostRepository();

            var service = new ObservationService(postRepository, 
            new FakeAuthorRepository(null), 
            new FakeTaxonRepository(taxon));

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.CreateObservation("I saw a bison!","missing-author",taxon.Id));

                Assert.Empty(postRepository.CreatedObservations);

    }

     [Fact]
     public async  Task CreateObservation_InvalidTaxon_ThrowsException()
        {
            var author = new AuthorDto{Id = "author-1"};

            var postRepository = new FakePostRepository();

            var service = new ObservationService(postRepository, new FakeAuthorRepository(author),new FakeTaxonRepository(null));

            await Assert.ThrowsAsync<InvalidOperationException>( () => service.CreateObservation("I saw a bison!", author.Id,999));

            Assert.Empty(postRepository.CreatedObservations);

           
        }

        private class FakeAuthorRepository :IAuthorRepository
    {
        private readonly AuthorDto? _author;

        public FakeAuthorRepository(AuthorDto? author)
        {
            _author = author;
        }

        public Task<AuthorDto?> getAuthor(string id)
        {
            return Task.FromResult<AuthorDto?>(
                _author?.Id == id ? _author : null);
            
        }

        public Task<List<string>> CreateAuthors(List<AuthorDto> authors)
        {
            return Task.FromResult(new List<string>());
        }
        public Task AnonymizeAuthor(string authorID)
        {
            return Task.CompletedTask;
        }
        public Task<List<AuthorDto>> SearchAuthors(string searchTerm)
        {
            return Task.FromResult(new List<AuthorDto>());
        }
    }

        //Fake TaxonRepo
        private class FakeTaxonRepository : ITaxonRepository
        {
            private readonly TaxonDto? _taxon;

            public FakeTaxonRepository(TaxonDto? taxon)
            {
                _taxon = taxon;
            }

            public Task<TaxonDto?> getTaxon(int id)
            {
                return Task.FromResult<TaxonDto?>(
                    _taxon?.Id == id ? _taxon : null);                
            }

            public Task<List<TaxonDto>> getAllTaxons()
            {
                var taxons = _taxon == null
                ? new List<TaxonDto>()
                : new List<TaxonDto> {_taxon};
                
                return Task.FromResult(taxons); 
        
            }
            public Task<List<int>> CreateTaxons(List<TaxonDto> taxons)
                {
                    return Task.FromResult(new List<int>());
                }    
    }


    //Fake repository for testing, for post
    private class FakePostRepository : IPostRepository
    {

        public List<ObservationDto> CreatedObservations{get;} = new();
        public Task<List<int>> CreateObservations(List<ObservationDto> observations)
        {
            CreatedObservations.AddRange(observations);

            return Task.FromResult(Enumerable.Range(1,observations.Count).ToList());
        }
        public Task<ObservationDto?> ReadSingleObservation(int observationID)
        {
            return Task.FromResult<ObservationDto?>(null);
        }

        public Task<List<ObservationDto>> ReadObservations(string authorID)
        {
            return Task.FromResult(new List<ObservationDto>());
        }

        public Task<List<ObservationDto>> ReadAllObservations()
        {
            return Task.FromResult(new List<ObservationDto>());
        }

        public Task HandleForgottenUserObservations(string authorID, bool keepObservations)
        {
            throw new NotImplementedException();
        }             
    
        public Task<List<int>> CreateComments(List<CommentDto> comments)
        {
            return Task.FromResult(new List<int>());

        }

        public Task<List<CommentDto>> ReadCommentsFromObs(int obsID)
        {
            return Task.FromResult(new List<CommentDto>());
        }
        public Task<List<CommentDto>> ReadCommentsFromAuthor(string authorId)
        {
            throw new NotImplementedException();
        }

        public Task<List<int>> CreateProposals(List<ProposalDto> proposals)
        {
            return Task.FromResult(new List<int>());
        }

        public Task<List<ProposalDto>> ReadProposalsFromObs(int obsID)
        {
            return Task.FromResult(new List<ProposalDto>());
        }

        public Task<List<ProposalDto>> ReadProposalsFromAuthor(string authorID)
        {
            return Task.FromResult(new List<ProposalDto>());
        }

        public Task<List<ObservationDto>> ReadObservationsFromTaxon(int taxonID)
        {
            return Task.FromResult(new List<ObservationDto>());
        }
    }
}