using System.Data.Common;
using Bison.Core.domain_model;
using Bison.infrastructure.DTOs;
using Bison.infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Bison.Razor.Tests;

[Collection("Sequential Tests")]
public class PostRepositoryIntegrationTests : IDisposable
{
    DbConnection _connection;
    DbContextOptions<BisonContext> _contextOptions;
    BisonContext bc;
    IPostRepository _postRepository;
    
    public PostRepositoryIntegrationTests()
    {
        _connection = new SqliteConnection("Filename=:memory:");
        _connection.Open();

        _contextOptions = new DbContextOptionsBuilder<BisonContext>()
            .UseSqlite(_connection)
            .Options;

        bc = new BisonContext(_contextOptions);

        bc.Database.EnsureDeleted();
        bc.Database.EnsureCreated();

        _postRepository = new PostRepository(bc);
    }

    [Fact]
    public async Task CreateSingleObservation()
    {
        //Arrange
        Author author = new Author { Id = "testId", UserName = "Emil" };
        Taxon taxon = new Taxon { Id = 1, Name = "Taxon" };
        bc.AddRange(author, taxon);
        await bc.SaveChangesAsync();
        ObservationDto obs = new ObservationDto { Id = 1, AuthorName = "Emil", AuthorId = "testId", TaxonName = "Taxon", TaxonId = 1, Text = "I observe"};

        //Act
        await _postRepository.CreateObservations([obs]);
        var records = await bc.Observations.ToListAsync();

        //Assert
        Assert.NotEmpty(records);
        Assert.Single(records);

        CompareObservationToDTO(obs, records[0]);
    }

    [Fact]
    public async Task CreateMultipleObservations()
    {
        //Arrange
        Author author = new Author { Id = "testId", UserName = "Emil" };
        Taxon taxon = new Taxon {Id = 1, Name = "Taxon" };
        bc.AddRange(author, taxon);
        await bc.SaveChangesAsync();

        ObservationDto obs1 = new ObservationDto{Id = 1, AuthorName = "Emil", AuthorId = "testId", TaxonName = "Taxon", TaxonId = 1, Text = "I observe"};
        ObservationDto obs2 = new ObservationDto{Id = 2, AuthorName = "Emil", AuthorId = "testId", TaxonName = "Taxon", TaxonId = 1, Text = "I observed"};

        //Act
        await _postRepository.CreateObservations([obs1, obs2]);
        var records = await bc.Observations.ToListAsync();

        //Assert
        Assert.NotEmpty(records);
        Assert.Equal(2, records.Count);

        var record1 = Assert.Single(records.Where(o => o.Text == obs1.Text));
        var record2 = Assert.Single(records.Where(o => o.Text == obs2.Text));

        CompareObservationToDTO(obs1, record1);
        CompareObservationToDTO(obs2, record2);
    }

    [Fact]
    public async Task GetObservationByValidId()
    {
        //Arrange
        Author author = new Author { Id = "testId", UserName = "Emil" };
        Taxon taxon = new Taxon { Id = 1, Name = "Taxon" };
        bc.AddRange(author, taxon);
        await bc.SaveChangesAsync();

        ObservationDto obs1 = new ObservationDto { Id = 1, AuthorName = "Emil", AuthorId = "testId", TaxonName = "Taxon", TaxonId = 1, Text = "I observe" };
        ObservationDto obs2 = new ObservationDto { Id = 2, AuthorName = "Emil", AuthorId = "testId", TaxonName = "Taxon", TaxonId = 1, Text = "I observed" };
        await _postRepository.CreateObservations([obs1, obs2]);

        //Act
        var record = await _postRepository.ReadSingleObservation(obs1.Id);

        //Assert
        Assert.NotNull(record);

        CompareObservationDTOs(obs1, record);
    }

    [Fact]
    public async Task GetObservationByInvalidId()
    {
        //Arrange
        Author author = new Author { Id = "testId", UserName = "Emil" };
        Taxon taxon = new Taxon { Id = 1, Name = "Taxon" };
        bc.AddRange(author, taxon);
        await bc.SaveChangesAsync();

        ObservationDto obs1 = new ObservationDto { Id = 1, AuthorName = "Emil", AuthorId = "testId", TaxonName = "Taxon", TaxonId = 1, Text = "I observe" };
        await _postRepository.CreateObservations([obs1]);

        //Act
        var record = await _postRepository.ReadSingleObservation(-51515);

        //Assert
        Assert.Null(record);
    }

    [Fact]
    public async Task GetAllObservationsFromDatabase()
    {
        //Arrange
        Author author = new Author { Id = "testId", UserName = "Emil" };
        Taxon taxon = new Taxon { Id = 1, Name = "Taxon" };
        bc.AddRange(author, taxon);
        await bc.SaveChangesAsync();

        ObservationDto obs1 = new ObservationDto { Id = 1, AuthorName = "Emil", AuthorId = "testId", TaxonName = "Taxon", TaxonId = 1, Text = "I observe" };
        ObservationDto obs2 = new ObservationDto { Id = 2, AuthorName = "Emil", AuthorId = "testId", TaxonName = "Taxon", TaxonId = 1, Text = "I observed" };

        await _postRepository.CreateObservations([obs1, obs2]);

        //Act
        var records = await _postRepository.ReadAllObservations();

        //Assert
        Assert.NotEmpty(records);
        Assert.Equal(2, records.Count);

        var record1 = Assert.Single(records.Where(o => o.Id == obs1.Id));
        var record2 = Assert.Single(records.Where(o => o.Id == obs2.Id));

        CompareObservationDTOs(obs1, record1);
        CompareObservationDTOs(obs2, record2);
    }

    [Fact]
    public async Task GetAllObservationsFromEmptyDatabase()
    {
        //Arrange

        //Act
        var records = await _postRepository.ReadAllObservations();

        //Assert
        Assert.Empty(records);
    }

    [Fact]
    public async Task CreateSingleComment()
    {
        //Arrange
        Author author = new Author { Id = "testId", UserName = "Emil" };
        Taxon taxon = new Taxon { Id = 1, Name = "Taxon" };
        Observation obs = new Observation { Id = 1, Author = author, Taxon = taxon, Text = "I observe", TimeStamp = DateTime.Now };
        bc.AddRange(author, taxon, obs);
        await bc.SaveChangesAsync();

        CommentDto com = new CommentDto{AuthorName = "Emil", AuthorId = "testId", obsId = 1, Text = "I cant believe you just did that"};

        //Act
        await _postRepository.CreateComments([com]);
        var records = await bc.Comments.ToListAsync();

        //Assert
        Assert.NotEmpty(records);
        Assert.Single(records);

        CompareCommentToDTO(com, records[0]);
    }

    [Fact]
    public async Task CreateMultipleComments()
    {
        //Arrange
        Author author = new Author { Id = "testId", UserName = "Emil" };
        Taxon taxon = new Taxon { Id = 1, Name = "Taxon" };
        Observation obs = new Observation { Id = 1, Author = author, Taxon = taxon, Text = "I observe", TimeStamp = DateTime.Now };
        bc.AddRange(author, taxon, obs);
        await bc.SaveChangesAsync();

        CommentDto com1 = new CommentDto {AuthorName = "Emil", AuthorId = "testId", obsId = 1, Text = "I cant believe you just did that" };
        CommentDto com2 = new CommentDto {AuthorName = "Emil", AuthorId = "testId", obsId = 1, Text = "He didn't just do what i think he did did he?" };

        //Act
        await _postRepository.CreateComments([com1, com2]);
        var records = await bc.Comments.ToListAsync();

        //Assert
        Assert.NotEmpty(records);
        Assert.Equal(2, records.Count);

        var record1 = Assert.Single(records.Where(o => o.Text == com1.Text));
        var record2 = Assert.Single(records.Where(o => o.Text == com2.Text));

        CompareCommentToDTO(com1, record1);
        CompareCommentToDTO(com2, record2);
    }

    [Fact]
    public async Task GetSingleCommentFromObservation()
    {
        //Arrange
        Author author = new Author { Id = "testId", UserName = "Emil" };
        Taxon taxon = new Taxon { Id = 1, Name = "Taxon" };
        Observation obs = new Observation { Id = 1, Author = author, Taxon = taxon, Text = "I observe", TimeStamp = DateTime.Now };
        bc.AddRange(author, taxon, obs);
        await bc.SaveChangesAsync();

        CommentDto com = new CommentDto {AuthorName = "Emil", AuthorId = "testId", obsId = 1, Text = "I cant believe you just did that" };

        await _postRepository.CreateComments([com]);

        //Act
        var records = await _postRepository.ReadCommentsFromObs(obs.Id);

        //Assert
        Assert.NotEmpty(records);
        Assert.Single(records);

        CompareCommentDTOs(com, records[0]);
    }

    [Fact]
    public async Task GetMultipleCommentsFromObservation()
    {
        //Arrange
        Author author = new Author { Id = "testId", UserName = "Emil" };
        Taxon taxon = new Taxon { Id = 1, Name = "Taxon" };
        Observation obs1 = new Observation { Id = 1, Author = author, Taxon = taxon, Text = "I observe", TimeStamp = DateTime.Now };
        Observation obs2 = new Observation { Id = 2, Author = author, Taxon = taxon, Text = "I observe but again", TimeStamp = DateTime.Now };
        bc.AddRange(author, taxon, obs1, obs2);
        await bc.SaveChangesAsync();

        CommentDto com1 = new CommentDto { Id = 0, AuthorName = "Emil", AuthorId = "testId", obsId = 1, Text = "I cant believe you just did that" };
        CommentDto com2 = new CommentDto { Id = 1, AuthorName = "Emil", AuthorId = "testId", obsId = 2, Text = "Someone has to stop him" };
        CommentDto com3 = new CommentDto { Id = 2, AuthorName = "Emil", AuthorId = "testId", obsId = 1, Text = "his power is nearly incomprehensable" };

        await _postRepository.CreateComments([com1, com2, com3]);

        //Act
        var records = await _postRepository.ReadCommentsFromObs(obs1.Id);

        //Assert
        Assert.NotEmpty(records);
        Assert.Equal(2, records.Count);

        var record1 = Assert.Single(records.Where(o => o.Text == com1.Text));
        var record2 = Assert.Single(records.Where(o => o.Text == com3.Text));

        CompareCommentDTOs(com1, record1);
        CompareCommentDTOs(com3, record2);
    }

    [Fact]
    public async Task GetCommentsFromNonExistingObservation()
    {
        //Arrange
        Author author = new Author { Id = "testId", UserName = "Emil" };
        Taxon taxon = new Taxon { Id = 1, Name = "Taxon" };
        Observation obs1 = new Observation { Id = 1, Author = author, Taxon = taxon, Text = "I observe", TimeStamp = DateTime.Now };
        Observation obs2 = new Observation { Id = 2, Author = author, Taxon = taxon, Text = "I observe but again", TimeStamp = DateTime.Now };
        bc.AddRange(author, taxon, obs1, obs2);
        await bc.SaveChangesAsync();

        CommentDto com1 = new CommentDto { Id = 0, AuthorName = "Emil", AuthorId = "testId", obsId = 1, Text = "I cant believe you just did that" };
        CommentDto com2 = new CommentDto { Id = 1, AuthorName = "Emil", AuthorId = "testId", obsId = 2, Text = "Someone has to stop him" };
        CommentDto com3 = new CommentDto { Id = 2, AuthorName = "Emil", AuthorId = "testId", obsId = 1, Text = "his power is nearly incomprehensable" };

        await _postRepository.CreateComments([com1, com2, com3]);

        //Act
        var records = await _postRepository.ReadCommentsFromObs(-123454321);

        //Assert
        Assert.Empty(records);
    }

    [Fact]
    public async Task CreateSingleProposal()
    {
        //Arrange
        Author author = new Author { Id = "testId", UserName = "Emil" };
        Taxon taxon = new Taxon { Id = 1, Name = "Taxon" };
        Observation obs = new Observation {Id = 1, Author = author, Taxon = taxon, Text = "I observe", TimeStamp = DateTime.Now };
        bc.AddRange(author, taxon, obs);
        await bc.SaveChangesAsync();

        ProposalDto prop = new ProposalDto{AuthorName = "Emil", AuthorId = "testId", obsId = 1, Text = "Yes you did, and it was an animal", TaxonName = "Taxon", TaxonId = 1};

        //Act
        await _postRepository.CreateProposals([prop]);
        var records = await bc.Proposals.ToListAsync();

        //Assert
        Assert.NotEmpty(records);
        Assert.Single(records);

        CompareProposalToDTO(prop, records[0]);
    }

    [Fact]
    public async Task CreateMultipleProposals()
    {
        //Arrange
        Author author = new Author { Id = "testId", UserName = "Emil" };
        Taxon taxon = new Taxon { Id = 1, Name = "Taxon" };
        Observation obs = new Observation { Id = 1, Author = author, Taxon = taxon, Text = "I observe", TimeStamp = DateTime.Now };
        bc.AddRange(author, taxon, obs);
        await bc.SaveChangesAsync();

        ProposalDto prop1 = new ProposalDto { AuthorName = "Emil", AuthorId = "testId", obsId = 1, Text = "Yes you did, and it was an animal", TaxonName = "Taxon", TaxonId = 1 };
        ProposalDto prop2 = new ProposalDto { AuthorName = "Emil", AuthorId = "testId", obsId = 1, Text = "I cant believe you just did that", TaxonName = "Taxon", TaxonId = 1 };

        //Act
        await _postRepository.CreateProposals([prop1, prop2]);
        var records = await bc.Proposals.ToListAsync();

        //Assert
        Assert.NotEmpty(records);
        Assert.Equal(2, records.Count);

        var record1 = Assert.Single(records.Where(o => o.Text == prop1.Text));
        var record2 = Assert.Single(records.Where(o => o.Text == prop2.Text));

        CompareProposalToDTO(prop1, record1);
        CompareProposalToDTO(prop2, record2);
    }

    [Fact]
    public async Task GetSingleProposalFromObservation()
    {
        //Arrange
        Author author = new Author { Id = "testId", UserName = "Emil" };
        Taxon taxon = new Taxon { Id = 1, Name = "Taxon" };
        Observation obs1 = new Observation { Id = 1, Author = author, Taxon = taxon, Text = "I observe", TimeStamp = DateTime.Now };
        Observation obs2 = new Observation { Id = 2, Author = author, Taxon = taxon, Text = "I observe but again", TimeStamp = DateTime.Now };
        bc.AddRange(author, taxon, obs1, obs2);
        await bc.SaveChangesAsync();

        ProposalDto prop = new ProposalDto { AuthorName = "Emil", AuthorId = "testId", obsId = 1, Text = "Yes you did, and it was an animal", TaxonName = "Taxon", TaxonId = 1 };

        await _postRepository.CreateProposals([prop]);

        //Act
        var records = await _postRepository.ReadProposalsFromObs(obs1.Id);

        //Assert
        Assert.NotEmpty(records);
        Assert.Single(records);

        CompareProposalDTOs(prop, records[0]);
    }

    [Fact]
    public async Task GetMultipleProposalsFromObservation()
    {
        //Arrange
        Author author = new Author { Id = "testId", UserName = "Emil" };
        Taxon taxon = new Taxon { Id = 1, Name = "Taxon" };
        Observation obs1 = new Observation { Id = 1, Author = author, Taxon = taxon, Text = "I observe", TimeStamp = DateTime.Now };
        Observation obs2 = new Observation { Id = 2, Author = author, Taxon = taxon, Text = "I observe but again", TimeStamp = DateTime.Now };
        bc.AddRange(author, taxon, obs1, obs2);
        await bc.SaveChangesAsync();

        ProposalDto prop1 = new ProposalDto { AuthorName = "Emil", AuthorId = "testId", obsId = 1, Text = "Yes you did, and it was an animal", TaxonName = "Taxon", TaxonId = 1 };
        ProposalDto prop2 = new ProposalDto { AuthorName = "Emil", AuthorId = "testId", obsId = 1, Text = "I cant believe you just did that", TaxonName = "Taxon", TaxonId = 1 };
        ProposalDto prop3 = new ProposalDto { AuthorName = "Emil", AuthorId = "testId", obsId = 2, Text = "STOP HIM BEFORE HIS POWER KILLS US", TaxonName = "Taxon", TaxonId = 1 };


        await _postRepository.CreateProposals([prop1, prop2, prop3]);

        //Act
        var records = await _postRepository.ReadProposalsFromObs(obs1.Id);

        //Assert
        Assert.NotEmpty(records);
        Assert.Equal(2, records.Count);

        var record1 = Assert.Single(records.Where(o => o.Text == prop1.Text));
        var record2 = Assert.Single(records.Where(o => o.Text == prop2.Text));

        CompareProposalDTOs(prop1, record1);
        CompareProposalDTOs(prop2, record2);
    }

    [Fact]
    public async Task GetProposalsFromNonExistingObservation()
    {
        //Arrange
        Author author = new Author { Id = "testId", UserName = "Emil" };
        Taxon taxon = new Taxon { Id = 1, Name = "Taxon" };
        Observation obs1 = new Observation { Id = 1, Author = author, Taxon = taxon, Text = "I observe", TimeStamp = DateTime.Now };
        Observation obs2 = new Observation { Id = 2, Author = author, Taxon = taxon, Text = "I observe but again", TimeStamp = DateTime.Now };
        bc.AddRange(author, taxon, obs1, obs2);
        await bc.SaveChangesAsync();

        ProposalDto prop1 = new ProposalDto { AuthorName = "Emil", AuthorId = "testId", obsId = 1, Text = "Yes you did, and it was an animal", TaxonName = "Taxon", TaxonId = 1 };
        ProposalDto prop2 = new ProposalDto { AuthorName = "Emil", AuthorId = "testId", obsId = 1, Text = "I cant believe you just did that", TaxonName = "Taxon", TaxonId = 1 };
        ProposalDto prop3 = new ProposalDto { AuthorName = "Emil", AuthorId = "testId", obsId = 2, Text = "STOP HIM BEFORE HIS POWER KILLS US", TaxonName = "Taxon", TaxonId = 1 };

        await _postRepository.CreateProposals([prop1, prop2, prop3]);

        //Act
        var records = await _postRepository.ReadProposalsFromObs(-456576447);

        //Assert
        Assert.Empty(records);
    }

    private void CompareObservationToDTO(ObservationDto obsDto, Observation obs)
    {
        Assert.NotNull(obsDto);
        Assert.NotNull(obs);

        Assert.Equal(obsDto.Id, obs.Id);
        Assert.Equal(obsDto.AuthorName, obs.Author.UserName);
        Assert.Equal(obsDto.AuthorId, obs.Author.Id);
        Assert.Equal(obsDto.Text, obs.Text);
        Assert.Equal(obsDto.TaxonName, obs.Taxon.Name);
    }

    private void CompareObservationDTOs(ObservationDto obsDto1, ObservationDto obsDto2)
    {
        Assert.NotNull(obsDto1);
        Assert.NotNull(obsDto2);

        Assert.Equal(obsDto1.Id, obsDto2.Id);
        Assert.Equal(obsDto1.AuthorName, obsDto2.AuthorName);
        Assert.Equal(obsDto1.AuthorId, obsDto2.AuthorId);
        Assert.Equal(obsDto1.Text, obsDto2.Text);
        Assert.Equal(obsDto1.TaxonName, obsDto2.TaxonName);
    }

    private void CompareCommentToDTO(CommentDto comDto, Comment com)
    {
        Assert.NotNull(comDto);
        Assert.NotNull(com);

        Assert.Equal(comDto.Text, com.Text);
        Assert.Equal(comDto.obsId, com.Observation.Id);
        Assert.Equal(comDto.AuthorName, com.Author.UserName);
        Assert.Equal(comDto.AuthorId, com.Author.Id);
    }
    private void CompareCommentDTOs(CommentDto comDto1, CommentDto comDto2)
    {
        Assert.NotNull(comDto1);
        Assert.NotNull(comDto2);

        Assert.Equal(comDto1.Text, comDto2.Text);
        Assert.Equal(comDto1.obsId, comDto2.obsId);
        Assert.Equal(comDto1.AuthorName, comDto2.AuthorName);
        Assert.Equal(comDto1.AuthorId, comDto2.AuthorId);
    }
    private void CompareProposalToDTO(ProposalDto propDto, Proposal prop)
    {
        Assert.NotNull(propDto);
        Assert.NotNull(prop);

        Assert.Equal(propDto.TaxonName, prop.Taxon.Name);
        Assert.Equal(propDto.obsId, prop.Observation.Id);
        Assert.Equal(propDto.Text, prop.Text);
        Assert.Equal(propDto.AuthorName, prop.Author.UserName);
        Assert.Equal(propDto.AuthorId, prop.Author.Id);
    }

    private void CompareProposalDTOs(ProposalDto propDto1, ProposalDto propDto2)
    {
        Assert.NotNull(propDto1);
        Assert.NotNull(propDto2);

        Assert.Equal(propDto1.TaxonName, propDto2.TaxonName);
        Assert.Equal(propDto1.obsId, propDto2.obsId);
        Assert.Equal(propDto1.Text, propDto2.Text);
        Assert.Equal(propDto1.AuthorName, propDto2.AuthorName);
        Assert.Equal(propDto1.AuthorId, propDto2.AuthorId);
    }

    public void Dispose()
    {
        bc.Dispose();
        _connection.Dispose();
    }
}