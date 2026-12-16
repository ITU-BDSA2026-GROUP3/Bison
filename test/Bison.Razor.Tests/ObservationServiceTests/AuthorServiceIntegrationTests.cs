using System.Data.Common;
using Bison.Core.domain_model;
using Bison.infrastructure.DTOs;
using Bison.infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Bison.Razor.Tests;

[Collection("Sequential Tests")]
public class AuthornServiceIntegrationTests : IDisposable
{
    DbConnection _connection;
    DbContextOptions<BisonContext> _contextOptions;
    BisonContext bc;
    IAuthorService service;
    
    public AuthornServiceIntegrationTests()
    {
        _connection = new SqliteConnection("Filename=:memory:");
        _connection.Open();

        _contextOptions = new DbContextOptionsBuilder<BisonContext>()
            .UseSqlite(_connection)
            .Options;

        bc = new BisonContext(_contextOptions);

        bc.Database.EnsureDeleted();
        bc.Database.EnsureCreated();

        IPostRepository _postRepository = new PostRepository(bc);
        IAuthorRepository _authorRepository = new AuthorRepository(bc);

        service = new AuthorService(_postRepository, _authorRepository);
    }

    [Fact]
    public async Task GetAuthorFromId()
    {
        //arrange
        var author1 = new Author() {Id = "Author-1",UserName = "Villads", Email = "Villads@mail.com" };
        var author2 = new Author() {Id = "Author-2", UserName = "Jollads", Email = "Jollads@mail.com" };
        var author3 = new Author() {Id = "Author-3", UserName = "Jonas", Email = "Jonas@mail.com" };
        var author4 = new Author() {Id = "Author-4", UserName = "Jonass", Email = "Jonass@mail.com" }; // evil Jonas
        bc.AddRange(author1, author2, author3, author4);
        bc.SaveChanges();

        //act
        AuthorDto result = await service.GetAuthor(author1.Id);

        //assert
        CompareAuthorToDTO(result, author1);
    }

    [Fact]
    public async Task GetAuthorFromInvalidId()
    {
        var author1 = new Author() { Id = "Author-1", UserName = "Villads", Email = "Villads@mail.com" };
        var author2 = new Author() { Id = "Author-2", UserName = "Jollads", Email = "Jollads@mail.com" };
        var author3 = new Author() { Id = "Author-3", UserName = "Jonas", Email = "Jonas@mail.com" };
        var author4 = new Author() { Id = "Author-4", UserName = "Jonass", Email = "Jonass@mail.com" }; // evil Jonas
        bc.AddRange(author1, author2, author3, author4);
        bc.SaveChanges();

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.GetAuthor("Author-999999"));
    }

    [Fact]
    public async void GetAuthorsFromSearch()
    {
        //arrange
        var author1 = new Author() { Id = "Author-1", UserName = "Villads", Email = "Villads@mail.com" };
        var author2 = new Author() { Id = "Author-2", UserName = "Jollads", Email = "Jollads@mail.com" };
        var author3 = new Author() { Id = "Author-3", UserName = "Jonas", Email = "Jonas@mail.com" };
        var author4 = new Author() { Id = "Author-4", UserName = "Jonass", Email = "Jonass@mail.com" }; // evil Jonas
        bc.AddRange(author1, author2, author3, author4);
        bc.SaveChanges();

        //act
        List<AuthorDto> result = await service.GetAuthorsFromSearch(author1.UserName);

        //assert
        AuthorDto onlyDto= Assert.Single(result);
        CompareAuthorToDTO(onlyDto, author1);
    }

    [Fact]
    public async void GetMultipleFromSearch()
    {
        //arrange
        var author1 = new Author() { Id = "Author-1", UserName = "Villads", Email = "Villads@mail.com" };
        var author2 = new Author() { Id = "Author-2", UserName = "Jollads", Email = "Jollads@mail.com" };
        var author3 = new Author() { Id = "Author-3", UserName = "Jonas", Email = "Jonas@mail.com" };
        var author4 = new Author() { Id = "Author-4", UserName = "Jonass", Email = "Jonass@mail.com" }; // evil Jonas
        bc.AddRange(author1, author2, author3, author4);
        bc.SaveChanges();

        //act
        List<AuthorDto> result = await service.GetAuthorsFromSearch("Jonas");

        //assert
        Assert.Equal(2, result.Count);
        Assert.Single(result.Where(author => author.Id == author3.Id));
        Assert.Single(result.Where(author => author.Id == author4.Id));
    }

    [Fact]
    public async void ForgetUser()
    {
        //arrange
        var author1 = new Author() { Id = "Author-1", UserName = "Villads", Email = "Villads@mail.com" };
        var author2 = new Author() { Id = "Author-2", UserName = "Jollads", Email = "Jollads@mail.com" };
        var author3 = new Author() { Id = "Author-3", UserName = "Jonas", Email = "Jonas@mail.com" };

        Taxon taxon = new Taxon { Name = "Test Taxon" };

        var obs1 = new Observation() { Id = 1, Author = author1, Taxon = taxon, Text = "I saw this thing at my home address at...", TimeStamp = DateTime.Now };
        var obs2 = new Observation() { Id = 2, Author = author1, Taxon = taxon, Text = "I saw a blurred shape", TimeStamp = DateTime.Now };
        var obs3 = new Observation() { Id = 3, Author = author2, Taxon = taxon, Text = "My name is Jollads king of kings look on my works ye Mighty and despair!", TimeStamp = DateTime.Now };

        var comment1 = new Comment() {Id = 4, Observation = obs2, Author = author3, Text = "Get better glasses", TimeStamp = DateTime.Now };
        var comment2 = new Comment() {Id = 5, Observation = obs3, Author = author1, Text = "I would, but i can't see", TimeStamp = DateTime.Now };

        var proposal = new Proposal() { Id = 6, Observation = obs3, Author = author1, Text = "Looks like a Test, not a king", Taxon = taxon, TimeStamp = DateTime.Now };

        bc.AddRange(author1, author2, author3, taxon, obs1, obs2, obs3, comment1, comment2, proposal);
        bc.SaveChanges();


        //act
        await service.ForgetUser(author1.Id, false);

        //assert
        Assert.True(author1.IsDeleted);
        Assert.Equal("deleted-Author-1", author1.UserName);
        Assert.Null(author1.Email);
        Assert.Null(author1.PhoneNumber);

        Assert.Empty(bc.Observations.Where(ob => ob.Author == author1));
        Assert.Empty(bc.Comments.Where(com => com.Author == author1));
        Assert.Empty(bc.Proposals.Where(prop => prop.Author == author1));
    }


    [Fact]
    public async void ForgetUser_keep_posts()
    {
        //arrange
        var author1 = new Author() { Id = "Author-1", UserName = "Villads", Email = "Villads@mail.com" };
        var author2 = new Author() { Id = "Author-2", UserName = "Jollads", Email = "Jollads@mail.com" };
        var author3 = new Author() { Id = "Author-3", UserName = "Jonas", Email = "Jonas@mail.com" };

        Taxon taxon = new Taxon { Name = "Test Taxon" };

        var obs1 = new Observation() { Id = 1, Author = author1, Taxon = taxon, Text = "I saw this thing at my home address at...", TimeStamp = DateTime.Now };
        var obs2 = new Observation() { Id = 2, Author = author1, Taxon = taxon, Text = "I saw a blurred shape", TimeStamp = DateTime.Now };
        var obs3 = new Observation() { Id = 3, Author = author2, Taxon = taxon, Text = "My name is Jollads king of kings look on my works ye Mighty and despair!", TimeStamp = DateTime.Now };

        var comment1 = new Comment() { Id = 4, Observation = obs2, Author = author3, Text = "Get better glasses", TimeStamp = DateTime.Now };
        var comment2 = new Comment() { Id = 5, Observation = obs3, Author = author1, Text = "I would, but i can't see", TimeStamp = DateTime.Now };

        var proposal = new Proposal() { Id = 6, Observation = obs3, Author = author1, Text = "Looks like a Test, not a king", Taxon = taxon, TimeStamp = DateTime.Now };

        bc.AddRange(author1, author2, author3, taxon, obs1, obs2, obs3, comment1, comment2, proposal);
        bc.SaveChanges();

        //act
        await service.ForgetUser(author1.Id, true);

        //assert
        Assert.True(author1.IsDeleted);
        Assert.Equal("deleted-Author-1", author1.UserName);
        Assert.Null(author1.Email);
        Assert.Null(author1.PhoneNumber);

        Assert.Empty(bc.Observations.Where(ob => ob.Author == author1));
        Assert.Empty(bc.Comments.Where(com => com.Author == author1));
        Assert.Empty(bc.Proposals.Where(prop => prop.Author == author1));

        Assert.Empty(bc.Observations.Where(ob => ob.IsDeleted));
        Assert.Empty(bc.Comments.Where(com => com.IsDeleted));
        Assert.Empty(bc.Proposals.Where(prop => prop.IsDeleted));
    }

    private void CompareAuthorToDTO(AuthorDto authorDto, Author author)
    {
        Assert.NotNull(authorDto);
        Assert.NotNull(author);

        Assert.Equal(authorDto.Name, author.UserName);
        Assert.Equal(authorDto.Email, author.Email);
    }
    public void Dispose()
    {
        bc.Dispose();
        _connection.Dispose();
    }
}