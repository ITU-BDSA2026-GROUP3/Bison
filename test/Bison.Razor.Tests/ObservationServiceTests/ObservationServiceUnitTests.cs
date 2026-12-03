using Bison.Core.domain_model;
using Bison.infrastructure.DTOs;
using Bison.infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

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

    [Fact]
    public async Task GetSingleCommentOnObservation()
    {
        //Arrange
        ObservationDto obs1 = new ObservationDto{Id = 0, AuthorName = "Emil", TaxonName = "Real Animal", Text = "Prøv at se den her abe jeg lige så", Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss") };
        CommentDto com = new CommentDto {obsId = 0, AuthorName = "Jonas", Text = "L abe + jeg framemogger dig + aben ligner dig + downvoter alle dine posts + sletter din account"};
        ObservationDto obs2 = new ObservationDto{Id = 1, AuthorName = "Jonas", TaxonName = "Real Animal", Text = "Ødelagde lige ham her gutten i hans kommentarfelt", Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss") };

        await _postRepository.CreateObservations([obs1, obs2]);
        await _postRepository.CreateComments([com]);

        //Act
        var comments = await service.GetComments(obs1.Id);

        //Assert
        Assert.NotEmpty(comments);
        Assert.Single(comments);

        var comment = comments[0];
        CompareComments(com, comment);
    }

    
    //NEEDS LOGIC WHEN INSERTING COMMENTS TO WORK. CAN'T CURRENTLY TEST :(
    /*[Fact]
    public void GetCommentsOnNonExistingObservation()
    {
        //Arrange
        var com = new CommentViewModel(0L, "I COMMENTED HIHIIHIHIHIH");
        DatabaseHandler.AddComment(com);

        //Act
        var comments = service.GetComments(0L);

        //Assert
        Assert.Empty(comments);
    }*/

    [Fact]
    public async Task GetMultipleCommentsOnObservation()
    {
        //Arrange
        Author author1 = new Author{UserName = "Emil"};
        Author author2 = new Author{UserName = "Jonas"};
        Taxon taxon = new Taxon{Name = "Real Animal"};
        ObservationDto obs1 = new ObservationDto{Id = 0, AuthorName = "Emil", TaxonName = "Real Animal", Text = "Prøv at se den her abe jeg lige så", Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss") };
        CommentDto com1 = new CommentDto{AuthorName = "Jonas", obsId = 0, Text = "L abe + jeg framemogger dig + aben ligner dig + downvoter alle dine posts + sletter din account"};
        CommentDto com2 = new CommentDto { AuthorName = "Jonas", obsId = 0, Text = "+ goofy" };
        ObservationDto obs2 = new ObservationDto { Id = 1, AuthorName = "Jonas", TaxonName = "Real Animal", Text = "Ødelagde lige ham her gutten i hans kommentarfelt", Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss") };

        await _postRepository.CreateObservations([obs1, obs2]);
        await _postRepository.CreateComments([com1, com2]);

        //Act
        var records = await service.GetComments(obs1.Id);

        //Assert
        Assert.NotEmpty(records);
        Assert.Equal(2, records.Count);

        var record1 = Assert.Single(records.Where(o => o.Text == com1.Text));
        var record2 = Assert.Single(records.Where(o => o.Text == com2.Text));

        CompareComments(com1, record1);
        CompareComments(com2, record2);
    }

    [Fact]
    public async Task GetSingleProposalsOnObservation()
    {
        //Arrange
        ObservationDto obs1 = new ObservationDto{Id = 0, AuthorName = "Emil", TaxonName = "Real Animal", Text = "Sej and der var ægte", Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss") };
        ObservationDto obs2 = new ObservationDto{Id = 1, AuthorName = "Jonas", TaxonName = "Real Animal", Text = "sikke en sjov tur på papmuseet", Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss") };
        ProposalDto prop = new ProposalDto{Id = 0, AuthorName = "Jonas", obsId = 0, TaxonName = "Fake Animal", Text = "den var lavet af pap. er du blind? eller bare dum?", Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss") };

        await _postRepository.CreateObservations([obs1, obs2]);
        await _postRepository.CreateProposals([prop]);

        //Act
        var proposals = await service.GetProposals(obs1.Id);

        //Assert
        Assert.NotEmpty(proposals);
        Assert.Single(proposals);

        var proposal = proposals[0];

        CompareProposals(prop, proposal);
    }

    //NEEDS LOGIC WHEN INSERTING PROPOSALS TO WORK. CAN'T CURRENTLY TEST :(
    /*[Fact]
    public void GetProposalsOnNonExistingObservation()
    {
        //Arrange


        //Act


        //Assert
        
    }*/

    [Fact]
    public async Task GetMultipleProposalsOnObservation()
    {
        //Arrange
        ObservationDto obs1 = new ObservationDto { Id = 0, AuthorName = "Emil", TaxonName = "Real Animal", Text = "Sej and der var ægte", Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss") };
        ObservationDto obs2 = new ObservationDto { Id = 1, AuthorName = "Jonas", TaxonName = "Real Animal", Text = "sikke en sjov tur på papmuseet", Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss") };
        ProposalDto prop1 = new ProposalDto { Id = 0, AuthorName = "Jonas", obsId = 0, TaxonName = "Fake Animal", Text = "den var lavet af pap. er du blind? eller bare dum?", Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss") };
        ProposalDto prop2 = new ProposalDto{Id = 1, AuthorName = "Emil", obsId = 0, TaxonName = "Fake Animal", Text = "den er meget flot, men det er altså ikke en rigtig and", Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss") };

        await _postRepository.CreateObservations([obs1, obs2]);
        await _postRepository.CreateProposals([prop1, prop2]);

        //Act
        var records = await service.GetProposals(obs1.Id);

        //Assert
        Assert.NotEmpty(records);
        Assert.Equal(2, records.Count);

        var record1 = Assert.Single(records.Where(o => o.Text == prop1.Text));
        var record2 = Assert.Single(records.Where(o => o.Text == prop2.Text));

        CompareProposals(prop1, record1);
        CompareProposals(prop2, record2);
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

    private void CompareComments(CommentDto com1, CommentDto com2)
    {
        Assert.NotNull(com1);
        Assert.NotNull(com2);

        Assert.Equal(com1.Text, com2.Text);
        Assert.Equal(com1.AuthorName, com2.AuthorName);
        Assert.Equal(com1.Timestamp, com2.Timestamp);
    }

    private void CompareProposals(ProposalDto prop1, ProposalDto prop2)
    {
        Assert.NotNull(prop1);
        Assert.NotNull(prop2);

        Assert.Equal(prop1.Id, prop2.Id);
        Assert.Equal(prop1.TaxonName, prop2.TaxonName);
        Assert.Equal(prop1.Text, prop2.Text);
        Assert.Equal(prop1.AuthorName, prop2.AuthorName);
        Assert.Equal(prop1.Timestamp, prop2.Timestamp);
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