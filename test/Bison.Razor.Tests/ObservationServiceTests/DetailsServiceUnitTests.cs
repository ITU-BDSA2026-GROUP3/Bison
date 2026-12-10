using Bison.Core.domain_model;
using Bison.infrastructure.DTOs;
using Bison.infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using static System.Net.Mime.MediaTypeNames;

namespace Bison.Razor.Tests;

[Collection("Sequential Tests")]
public class DetailsServiceUnitTests : IDisposable
{
    IDetailsService service;
    IPostRepository _postRepository;
    ITaxonRepository _taxonrepository;

    public DetailsServiceUnitTests()
    {
        _postRepository = new FakePostRepository();
        _taxonrepository = new FakeTaxonRepository();

        service = new DetailsService(_postRepository);
    }

    [Fact]
    public async Task CreateComment()
    {
        //Arrange
        var obs = new ObservationDto { AuthorId = "1", AuthorName = "test", Id = 10 };
        await _postRepository.CreateObservations(new List<ObservationDto> { obs });

        //act
        await service.CreateComment("testing", obs.AuthorId, obs.Id);

        //assert
        List<CommentDto> list = await _postRepository.ReadCommentsFromObs(obs.Id);
        CommentDto comment = list.First();
        Assert.Equal("testing", comment.Text);
    }

    [Fact]
    public async Task CreateCommentEmptyText()
    {
        var obs = new ObservationDto { AuthorId = "1", AuthorName = "test", Id = 10 };
        await _postRepository.CreateObservations(new List<ObservationDto> { obs });


        await Assert.ThrowsAsync<ArgumentException>(
            () => service.CreateComment("", "1", 10));


        Assert.Empty(await _postRepository.ReadCommentsFromObs(obs.Id));
    }

    [Fact]
    public async Task CreateCommentNoAuthor()
    {
        var obs = new ObservationDto { AuthorId = "1", AuthorName = "test", Id = 10 };
        await _postRepository.CreateObservations(new List<ObservationDto> { obs });


        await Assert.ThrowsAsync<ArgumentException>(
            () => service.CreateComment("testing", "", 10));


        Assert.Empty(await _postRepository.ReadCommentsFromObs(obs.Id));
    }
    [Fact]
    public async Task CreateCommentInvalidObservation()
    {
        var obs = new ObservationDto { AuthorId = "1", AuthorName = "test", Id = 10 };
        await _postRepository.CreateObservations(new List<ObservationDto> { obs });


        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CreateComment("testing", obs.AuthorId, 9999));


        Assert.Empty(await _postRepository.ReadCommentsFromObs(obs.Id));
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

    [Fact]
    public async void GetCommentsOnNonExistingObservation()
    {
        CommentDto comm = new CommentDto() { Text = "Text", AuthorId = "1" };
        await _postRepository.CreateComments(new List<CommentDto>() {comm});
        List<CommentDto> list = await service.GetComments(999);
        Assert.Empty(list);
    }

    [Fact]
    public async Task GetMultipleCommentsOnObservation()
    {
        //Arrange
        ObservationDto obs1 = new ObservationDto{Id = 0, AuthorId = "Author-1", AuthorName = "Emil", TaxonName = "Real Animal", Text = "Prøv at se den her abe jeg lige så", Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss") };
        CommentDto com1 = new CommentDto{AuthorId = "Author-2",AuthorName = "Jonas", obsId = 0, Text = "L abe + jeg framemogger dig + aben ligner dig + downvoter alle dine posts + sletter din account"};
        CommentDto com2 = new CommentDto { AuthorId = "Author-2", AuthorName = "Jonas", obsId = 0, Text = "+ goofy" };
        CommentDto com3 = new CommentDto { AuthorId = "Author-3", AuthorName = "Ballon", obsId = 0, Text = "oh no..." };
        ObservationDto obs2 = new ObservationDto { Id = 1, AuthorId = "Author-2", AuthorName = "Jonas", TaxonName = "Real Animal", Text = "Ødelagde lige ham her gutten i hans kommentarfelt", Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss") };

        await _postRepository.CreateObservations([obs1, obs2]);
        await _postRepository.CreateComments([com1, com2, com3]);

        //Act
        var records = await service.GetComments(obs1.Id);

        //Assert
        Assert.NotEmpty(records);
        Assert.Equal(3, records.Count);

        var record1 = Assert.Single(records.Where(o => o.Text == com1.Text));
        var record2 = Assert.Single(records.Where(o => o.Text == com2.Text));
        var record3 = Assert.Single(records.Where(o => o.Text == com3.Text));

        CompareComments(com1, record1);
        CompareComments(com2, record2);
        CompareComments(com3, record3);
    }

    [Fact]
    public async Task GetCommentsFromAuthor()
    {
        //Arrange
        ObservationDto obs1 = new ObservationDto { Id = 0, AuthorId = "Author-1", AuthorName = "Emil", TaxonName = "Real Animal", Text = "Prøv at se den her abe jeg lige så", Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss") };
        CommentDto com1 = new CommentDto { AuthorId = "Author-2", AuthorName = "Jonas", obsId = 0, Text = "L abe + jeg framemogger dig + aben ligner dig + downvoter alle dine posts + sletter din account" };
        CommentDto com2 = new CommentDto { AuthorId = "Author-2", AuthorName = "Jonas", obsId = 0, Text = "+ goofy" };
        CommentDto com3 = new CommentDto { AuthorId = "Author-3", AuthorName = "Ballon", obsId = 0, Text = "oh no..." };
        ObservationDto obs2 = new ObservationDto { Id = 1, AuthorId = "Author-2", AuthorName = "Jonas", TaxonName = "Real Animal", Text = "Ødelagde lige ham her gutten i hans kommentarfelt", Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss") };

        await _postRepository.CreateObservations([obs1, obs2]);
        await _postRepository.CreateComments([com1, com2, com3]);

        //Act
        var records = await service.GetCommentsFromAuthor("Author-2");

        //Assert
        Assert.NotEmpty(records);
        Assert.Equal(2, records.Count);

        var record1 = Assert.Single(records.Where(o => o.Text == com1.Text));
        var record2 = Assert.Single(records.Where(o => o.Text == com2.Text));

        CompareComments(com1, record1);
        CompareComments(com2, record2);
    }

    [Fact]
    public async Task GetCommentsFromNonExistingAuthor()
    {
        //Arrange
        ObservationDto obs1 = new ObservationDto { Id = 0, AuthorId = "Author-1", AuthorName = "Emil", TaxonName = "Real Animal", Text = "Prøv at se den her abe jeg lige så", Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss") };
        CommentDto com1 = new CommentDto { AuthorId = "Author-2", AuthorName = "Jonas", obsId = 0, Text = "L abe + jeg framemogger dig + aben ligner dig + downvoter alle dine posts + sletter din account" };
        CommentDto com2 = new CommentDto { AuthorId = "Author-2", AuthorName = "Jonas", obsId = 0, Text = "+ goofy" };
        CommentDto com3 = new CommentDto { AuthorId = "Author-3", AuthorName = "Ballon", obsId = 0, Text = "oh no..." };
        ObservationDto obs2 = new ObservationDto { Id = 1, AuthorId = "Author-2", AuthorName = "Jonas", TaxonName = "Real Animal", Text = "Ødelagde lige ham her gutten i hans kommentarfelt", Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss") };

        await _postRepository.CreateObservations([obs1, obs2]);
        await _postRepository.CreateComments([com1, com2, com3]);

        //Act
        var records = await service.GetCommentsFromAuthor("HJOLK!");

        //Assert
        Assert.Empty(records);
    }

    [Fact]
    public async void CreateProposal()
    {
        //arrange
        TaxonDto taxon = new TaxonDto { Id = 1, Name = "test taxon" };
        await _taxonrepository.CreateTaxons(new List<TaxonDto>() { taxon });

        var obs = new ObservationDto { AuthorId = "1", AuthorName = "test", Id = 10, TaxonId = 1, TaxonName = "test taxon" };
        await _postRepository.CreateObservations(new List<ObservationDto> { obs });

        //act
        await service.CreateProposal("testing", obs.AuthorId, obs.Id, taxon.Id);

        //assert
        List<ProposalDto> list = await _postRepository.ReadProposalsFromAuthor(obs.AuthorId);
        ProposalDto proposal = list.First();
        Assert.Equal("testing", proposal.Text);
    }

    [Fact]
    public async Task CreateProposalEmptyText()
    {
        TaxonDto taxon = new TaxonDto { Id = 1, Name = "test taxon" };
        await _taxonrepository.CreateTaxons(new List<TaxonDto>() { taxon });

        var obs = new ObservationDto { AuthorId = "1", AuthorName = "test", Id = 10, TaxonId = 1, TaxonName = "test taxon" };
        await _postRepository.CreateObservations(new List<ObservationDto> { obs });


        await Assert.ThrowsAsync<ArgumentException>(
            () => service.CreateProposal("", obs.AuthorId, obs.Id, taxon.Id));


        Assert.Empty(await _postRepository.ReadProposalsFromObs(obs.Id));
    }

    [Fact]
    public async Task CreateProposalNoAuthor()
    {
        TaxonDto taxon = new TaxonDto { Id = 1, Name = "test taxon" };
        await _taxonrepository.CreateTaxons(new List<TaxonDto>() { taxon });

        var obs = new ObservationDto { AuthorId = "1", AuthorName = "test", Id = 10, TaxonId = 1, TaxonName = "test taxon" };
        await _postRepository.CreateObservations(new List<ObservationDto> { obs });


        await Assert.ThrowsAsync<ArgumentException>(
            () => service.CreateProposal("testing", "", obs.Id, taxon.Id));


        Assert.Empty(await _postRepository.ReadProposalsFromObs(obs.Id));
    }

    [Fact]
    public async Task CreateProposalInvalidObservation()
    {
        TaxonDto taxon = new TaxonDto { Id = 1, Name = "test taxon" };
        await _taxonrepository.CreateTaxons(new List<TaxonDto>() { taxon });

        var obs = new ObservationDto { AuthorId = "1", AuthorName = "test", Id = 10, TaxonId = 1, TaxonName = "test taxon" };
        await _postRepository.CreateObservations(new List<ObservationDto> { obs });


        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CreateProposal("testing", obs.AuthorId, 9999, taxon.Id));


        Assert.Empty(await _postRepository.ReadProposalsFromObs(obs.Id));
    }


    [Fact]
    public async Task GetSingleProposalsOnObservation()
    {
        //Arrange
        ObservationDto obs1 = new ObservationDto{Id = 0, AuthorName = "Emil", TaxonName = "Real Animal", Text = "Sej and der var ægte", Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss") };
        ObservationDto obs2 = new ObservationDto{Id = 1, AuthorName = "Jonas", TaxonName = "Real Animal", Text = "sikke en sjov tur på papmuseet", Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss") };
        ProposalDto prop = new ProposalDto{Id = 2, AuthorName = "Jonas", obsId = 0, TaxonName = "Fake Animal", Text = "den var lavet af pap. er du blind? eller bare dum?", Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss") };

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

    [Fact]
    public async void GetProposalsOnNonExistingObservation()
    {
        var propal = new ProposalDto{Text = "test", Id = 10, AuthorId = "text"};

        await _postRepository.CreateProposals(new List<ProposalDto> {propal});
        List<ProposalDto> list = await service.GetProposals(999);
        Assert.Empty(list);
    }

    [Fact]
    public async Task GetMultipleProposalsOnObservation()
    {
        //Arrange
        ObservationDto obs1 = new ObservationDto { Id = 0, AuthorName = "Emil", AuthorId = "Author-1", TaxonName = "Real Animal", Text = "Sej and der var ægte", Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss") };
        ObservationDto obs2 = new ObservationDto { Id = 1, AuthorName = "Jonas", AuthorId = "Author-2", TaxonName = "Real Animal", Text = "sikke en sjov tur på papmuseet", Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss") };
        ProposalDto prop1 = new ProposalDto { Id = 3, AuthorName = "Jonas", AuthorId = "Author-2", obsId = 0, TaxonName = "Fake Animal", Text = "den var lavet af pap. er du blind? eller bare dum?", Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss") };
        ProposalDto prop2 = new ProposalDto{Id = 4, AuthorName = "Villads", AuthorId = "Author-3", obsId = 0, TaxonName = "Fake Animal", Text = "den er meget flot, men det er altså ikke en rigtig and", Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss") };
        ProposalDto prop3 = new ProposalDto { Id = 5, AuthorName = "Villads", AuthorId = "Author-3", obsId = 1, TaxonName = "Fake Animal", Text = "den er falsk", Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss") };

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

    [Fact]
    public async Task GetProposalsFromAuthor()
    {
        //Arrange
        ObservationDto obs1 = new ObservationDto { Id = 0, AuthorName = "Emil", AuthorId = "Author-1", TaxonName = "Real Animal", Text = "Sej and der var ægte", Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss") };
        ObservationDto obs2 = new ObservationDto { Id = 1, AuthorName = "Jonas", AuthorId = "Author-2", TaxonName = "Real Animal", Text = "sikke en sjov tur på papmuseet", Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss") };
        ProposalDto prop1 = new ProposalDto { Id = 3, AuthorName = "Jonas", AuthorId = "Author-2", obsId = 0, TaxonName = "Fake Animal", Text = "den var lavet af pap. er du blind? eller bare dum?", Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss") };
        ProposalDto prop2 = new ProposalDto { Id = 4, AuthorName = "Villads", AuthorId = "Author-3", obsId = 0, TaxonName = "Fake Animal", Text = "den er meget flot, men det er altså ikke en rigtig and", Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss") };
        ProposalDto prop3 = new ProposalDto { Id = 5, AuthorName = "Villads", AuthorId = "Author-3", obsId = 1, TaxonName = "Fake Animal", Text = "den er falsk", Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss") };

        await _postRepository.CreateObservations([obs1, obs2]);
        await _postRepository.CreateProposals([prop1, prop2,prop3]);

        //Act
        var records = await service.GetProposalsFromAuthor("Author-3");

        //Assert
        Assert.NotEmpty(records);
        Assert.Equal(2, records.Count);

        var record1 = Assert.Single(records.Where(o => o.Text == prop2.Text));
        var record2 = Assert.Single(records.Where(o => o.Text == prop3.Text));

        CompareProposals(prop2, record1);
        CompareProposals(prop3, record2);
    }

    [Fact]
    public async Task GetProposalsFromNonExistingAuthor()
    {
        //Arrange
        ObservationDto obs1 = new ObservationDto { Id = 0, AuthorName = "Emil", AuthorId = "Author-1", TaxonName = "Real Animal", Text = "Sej and der var ægte", Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss") };
        ObservationDto obs2 = new ObservationDto { Id = 1, AuthorName = "Jonas", AuthorId = "Author-2", TaxonName = "Real Animal", Text = "sikke en sjov tur på papmuseet", Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss") };
        ProposalDto prop1 = new ProposalDto { Id = 3, AuthorName = "Jonas", AuthorId = "Author-2", obsId = 0, TaxonName = "Fake Animal", Text = "den var lavet af pap. er du blind? eller bare dum?", Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss") };
        ProposalDto prop2 = new ProposalDto { Id = 4, AuthorName = "Villads", AuthorId = "Author-3", obsId = 0, TaxonName = "Fake Animal", Text = "den er meget flot, men det er altså ikke en rigtig and", Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss") };
        ProposalDto prop3 = new ProposalDto { Id = 5, AuthorName = "Villads", AuthorId = "Author-3", obsId = 1, TaxonName = "Fake Animal", Text = "den er falsk", Timestamp = DateTime.Now.ToString("MM/dd/yy H:mm:ss") };

        await _postRepository.CreateObservations([obs1, obs2]);
        await _postRepository.CreateProposals([prop1, prop2, prop3]);

        //Act
        var records = await service.GetProposalsFromAuthor("TRUGEL");

        //Assert
        Assert.Empty(records);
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
            var observation = Observations.FirstOrDefault(o => o.Id == observationID, null);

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
        public Task HandleForgottenUserPosts(string authorID, bool keepPosts)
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
    private class FakeTaxonRepository : ITaxonRepository
    {
        List<TaxonDto> taxi;
        public FakeTaxonRepository() 
        {
            taxi = new List<TaxonDto>();
        }

        public Task<List<int>> CreateTaxons(List<TaxonDto> taxons)
        {
            foreach(TaxonDto tax in taxons)
            {
                taxi.Add(tax);
            }
            return Task.FromResult(new List<int>());
        }

        public Task<List<TaxonDto>> getAllTaxons()
        {
            throw new NotImplementedException();
        }

        public Task<TaxonDto?> getTaxon(int taxonId)
        {
            throw new NotImplementedException();
        }

        public Task<List<TaxonDto>> GetTaxons()
        {
            return Task.FromResult(taxi);
        }
    }
}