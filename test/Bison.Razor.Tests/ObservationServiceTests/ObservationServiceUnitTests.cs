using Bison.Core.domain_model;
using Bison.infrastructure.DTOs;
using Bison.infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace Bison.Razor.Tests;

[Collection("Sequential Tests")]
public class ObservationServiceUnitTests : IDisposable
{
    IObservationService service;
    IPostRepository _postRepository;
    IAuthorRepository _authorRepository;
    ITaxonRepository _taxonRepository;

    public ObservationServiceUnitTests()
    {
        _postRepository = new FakePostRepository();
        _authorRepository = new FakeAuthorRepository();
        _taxonRepository = new FakeTaxonRepository();

        service = new ObservationService(_postRepository, _authorRepository, _taxonRepository);
    }

    [Fact]
    public async Task CreateObservation_ValidData_SavesObservation()
    {
        //arrange
        var author = new AuthorDto { Id = "author-1" };
        await _authorRepository.CreateAuthors(new List<AuthorDto> { author });
        var taxon = new TaxonDto { Id = 10, Name = "Bison" };
        await _taxonRepository.CreateTaxons(new List<TaxonDto> { taxon});

        //act
        var result = await service.CreateObservation("I saw a bison!", author.Id, taxon.Id);

        //assert
        var savedObservation = Assert.Single(await _postRepository.ReadAllObservations());

        Assert.Equal("I saw a bison!", savedObservation.Text);
        Assert.Equal(author.Id, savedObservation.AuthorId);
        Assert.Equal(taxon.Id, savedObservation.TaxonId);
        Assert.NotEqual(default(DateTime).ToString("MM/dd/yy H:mm:ss"), savedObservation.Timestamp);

        //result
        Assert.Single(result);
    }

    [Fact]
    public async Task CreateObservation_ValidData_SavesObservation_img()
    {
        //arrange
        var author = new AuthorDto { Id = "author-1" };
        await _authorRepository.CreateAuthors(new List<AuthorDto> { author });
        var taxon = new TaxonDto { Id = 10, Name = "Bison" };
        await _taxonRepository.CreateTaxons(new List<TaxonDto> { taxon });

        using var image = new Image<Rgb24>(668, 720);

        image.ProcessPixelRows(accessor =>
        {
            for (int y = 0; y < accessor.Height; y++)
            {
                Span<Rgb24> row = accessor.GetRowSpan(y);

                for (int x = 0; x < row.Length; x++)
                {
                    row[x] = new Rgb24(255, 0, 0);
                }
            }
        });

        using var ms = new MemoryStream();

        image.SaveAsJpeg(ms);
        byte[] jpegBytes = ms.ToArray();

        // act
        var result = await service.CreateObservation("I saw a bison!", author.Id, taxon.Id, jpegBytes, "CC");

        // assert
        var savedObservation = Assert.Single(await _postRepository.ReadAllObservations());

        Assert.Equal("I saw a bison!", savedObservation.Text);
        Assert.Equal(author.Id, savedObservation.AuthorId);
        Assert.Equal(taxon.Id, savedObservation.TaxonId);
        Assert.Equal(jpegBytes, savedObservation.ImgBytes);
        Assert.Equal("CC", savedObservation.Licence);
        Assert.NotEqual(default(DateTime).ToString("MM/dd/yy H:mm:ss"), savedObservation.Timestamp);


        Assert.Single(result);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateObservation_EmptyText_ThrowsException(string text)
    {
        var author = new AuthorDto { Id = "author-1" };
        await _authorRepository.CreateAuthors(new List<AuthorDto> { author });
        var taxon = new TaxonDto { Id = 10, Name = "Bison" };
        await _taxonRepository.CreateTaxons(new List<TaxonDto> { taxon });

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.CreateObservation(text, "author-1", 10));

        //Nothing should have been saved
        Assert.Empty(await _postRepository.ReadAllObservations());
    }

    [Fact]
    public async Task CreateObservation_InvalidAuthor_ThrowsException()
    {
        var author = new AuthorDto { Id = "author-1" };
        await _authorRepository.CreateAuthors(new List<AuthorDto> { author });
        var taxon = new TaxonDto { Id = 10, Name = "Bison" };
        await _taxonRepository.CreateTaxons(new List<TaxonDto> { taxon });


        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CreateObservation("I saw a bison!", "missing-author", taxon.Id));

        Assert.Empty(await _postRepository.ReadAllObservations());

    }

    [Fact]
    public async Task CreateObservation_InvalidTaxon_ThrowsException()
    {
        var author = new AuthorDto { Id = "author-1" };
        await _authorRepository.CreateAuthors(new List<AuthorDto> { author });
        var taxon = new TaxonDto { Id = 10, Name = "Bison" };
        await _taxonRepository.CreateTaxons(new List<TaxonDto> { taxon });

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateObservation("I saw a bison!", author.Id, 999));

        Assert.Empty(await _postRepository.ReadAllObservations());

    }

    [Fact]
    public async Task GetSingleObservationFromRepository()
    {
        //Arrange
        ObservationDto obs = new ObservationDto{Id = 1,AuthorName = "Emil", TaxonName = "Real Animal", Text = "Sej and der var ægte", Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss") };

        await _postRepository.CreateObservations([obs]);

        //Act
        var records = await service.GetObservations();

        //Assert
        Assert.NotEmpty(records);
        Assert.Single(records);

        var record = records[0];

        CompareObservations(obs, record);
    }

    [Fact]
    public async Task GetMultipleObservationsFromRepository()
    {

        ObservationDto obs1 = new ObservationDto { Id = 0, AuthorName = "Emil", TaxonName = "Real Animal", Text = "Sej and der var ægte", Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss") };
        ObservationDto obs2 = new ObservationDto { Id = 1, AuthorName = "Emil", TaxonName = "Real Animal", Text = "Jeg så HC Andersen IN THE FLESH", Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss") };

        await _postRepository.CreateObservations([obs1, obs2]);

        //Act
        var records = await service.GetObservations();

        //Assert
        Assert.NotEmpty(records);
        Assert.Equal(2, records.Count);

        var record1 = Assert.Single(records.Where(o => o.Id == obs1.Id));
        var record2 = Assert.Single(records.Where(o => o.Id == obs2.Id));

        CompareObservations(obs1, record1);
        CompareObservations(obs2, record2);
    }

    [Fact]
    public async Task GetObservationsFromEmptyRepository()
    {
        //Arrange

        //Act
        var records = await service.GetObservations();

        //Assert
        Assert.Empty(records);
    }

    [Fact]
    public async Task GetObservationsReturnsFirstPage()
    {
        //Arrange
        var observations = Enumerable.Range(1, 64)
            .Select(id => new ObservationDto
            {
                Id = id,
                AuthorId = "1",
                AuthorName = "Test Author",
                TaxonName = "Test Taxon",
                Text = $"Observation {id}",
                Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss")
            })
            .ToList();

        await _postRepository.CreateObservations(observations);

        //Act
        var records = await service.GetObservations(1);

        //Assert
        Assert.Equal(32, records.Count);
        Assert.Equal(Enumerable.Range(1, 32), records.Select(o => o.Id));
    }

    [Fact]
    public async Task GetObservationsReturnsSecondPage()
    {
        //Arrange
        var observations = Enumerable.Range(1, 64)
            .Select(id => new ObservationDto
            {
                Id = id,
                AuthorId = "1",
                AuthorName = "Test Author",
                TaxonName = "Test Taxon",
                Text = $"Observation {id}",
                Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss")
            })
            .ToList();

        await _postRepository.CreateObservations(observations);

        //Act
        var records = await service.GetObservations(2);

        //Assert
        Assert.Equal(32, records.Count);
        Assert.Equal(Enumerable.Range(33, 32), records.Select(o => o.Id));
    }

    [Fact]
    public async Task GetObservationsFromAuthorReturnsSecondPage()
    {
        //Arrange
        var authorObservations = Enumerable.Range(1, 64)
            .Select(id => new ObservationDto
            {
                Id = id,
                AuthorId = "author-1",
                AuthorName = "Test Author",
                TaxonName = "Test Taxon",
                Text = $"Observation {id}",
                Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss")
            });

        var otherAuthorObservations = Enumerable.Range(65, 10)
            .Select(id => new ObservationDto
            {
                Id = id,
                AuthorId = "author-2",
                AuthorName = "Other Author",
                TaxonName = "Test Taxon",
                Text = $"Observation {id}",
                Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss")
            });

        await _postRepository.CreateObservations(
            authorObservations.Concat(otherAuthorObservations).ToList());

        //Act
        var records = await service.GetObservationsFromAuthor("author-1", 2);

        //Assert
        Assert.Equal(32, records.Count);
        Assert.Equal(Enumerable.Range(33, 32), records.Select(o => o.Id));
        Assert.All(records, observation =>
            Assert.Equal("author-1", observation.AuthorId));
    }


    [Fact]
    public async Task GetObservationsFromAuthor()
    {
        //Arrange
        ObservationDto obs1 = new ObservationDto { Id = 1, AuthorName = "Emil",AuthorId = "0", TaxonName = "Real Animal", Text = "Jeg hader kemi :(", Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss") };
        ObservationDto obs2 = new ObservationDto { Id = 2, AuthorName = "Kemil (The evil version of Emil that likes Chemestry (VERY DANGEROUS!!!))", AuthorId = "1", TaxonName = "Real Animal", Text = "Jeg ELSKER KEMI", Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss") };
        ObservationDto obs3 = new ObservationDto { Id = 3, AuthorName = "Emil", AuthorId = "0", TaxonName = "Real Animal", Text = "En sand tragedie for menneskeheden", Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss") };

        await _postRepository.CreateObservations([obs1, obs2, obs3]);

        //Act
        var records = await service.GetObservationsFromAuthor("0");


        //Assert
        Assert.NotEmpty(records);
        Assert.Equal(2, records.Count);

        var record1 = Assert.Single(records.Where(o => o.Id == obs1.Id));
        var record2 = Assert.Single(records.Where(o => o.Id == obs3.Id));

        CompareObservations(obs1, record1);
        CompareObservations(obs3, record2);
    }

    [Fact]
    public async Task GetObservationsFromNonExistingAuthor()
    {
        //Arrange
        ObservationDto obs1 = new ObservationDto { Id = 2, AuthorName = "Kemil (The evil version of Emil that likes Chemestry (VERY DANGEROUS!!!))", AuthorId = "1", TaxonName = "Real Animal", Text = "Jeg ELSKER KEMI", Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss") };
        await _postRepository.CreateObservations([obs1]);

        //Act
        var records = await service.GetObservationsFromAuthor("0");

        //Assert
        Assert.Empty(records);
    }

    [Fact]
    public async Task GetObservationById()
    {
        //Arrange
        ObservationDto obs1 = new ObservationDto { Id = 1, AuthorName = "Emil", AuthorId = "0", TaxonName = "Real Animal", Text = "jeg er den eneste der har observeret noget nogensinde", Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss") };

        await _postRepository.CreateObservations([obs1]);

        //Act
        var records = await service.GetObservationFromId(obs1.Id);

        //Assert
        Assert.NotNull(records);
        CompareObservations(obs1, records);
    }

    [Fact]
    public async Task GetObservationByInvalidId()
    {
        //Arrange
        ObservationDto obs1 = new ObservationDto { Id = 1, AuthorName = "Kemil (The evil version of Emil that likes Chemestry (VERY DANGEROUS!!!))", AuthorId = "11", TaxonName = "Real Animal", Text = "Jeg ELSKER KEMI", Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss") };

        await _postRepository.CreateObservations([obs1]);

        //Act
        var records = await service.GetObservationFromId(-3);

        //Assert
        Assert.Null(records);
    }

    


    private void CompareObservations(ObservationDto obs1, ObservationDto obs2)
    {
        Assert.NotNull(obs1);
        Assert.NotNull(obs2);

        Assert.Equal(obs1.Id, obs2.Id);
        Assert.Equal(obs1.AuthorName, obs2.AuthorName);
        Assert.Equal(obs1.Text, obs2.Text);
        Assert.Equal(obs1.Timestamp, obs2.Timestamp);
        Assert.Equal(obs1.TaxonName, obs2.TaxonName);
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
            return Task.FromResult(Enumerable.Range(1, observations.Count).ToList());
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
            throw new NotImplementedException();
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
            return Task.CompletedTask;
        }
        public Task<List<AuthorDto>> SearchAuthors(string searchTerm)
        {
            return Task.FromResult(new List<AuthorDto>());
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