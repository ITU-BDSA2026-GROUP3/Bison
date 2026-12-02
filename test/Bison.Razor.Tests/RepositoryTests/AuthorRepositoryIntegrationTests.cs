using System.Data.Common;
using Bison.Core.domain_model;
using Bison.infrastructure.DTOs;
using Bison.infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Bison.Razor.Tests;

[Collection("Sequential Tests")]
public class AuthorRepositoryIntegrationTests : IDisposable
{
    DbConnection _connection;
    DbContextOptions<BisonContext> _contextOptions;
    BisonContext bc;
    IAuthorRepository _authorRepository;
    
    public AuthorRepositoryIntegrationTests()
    {
        _connection = new SqliteConnection("Filename=:memory:");
        _connection.Open();

        _contextOptions = new DbContextOptionsBuilder<BisonContext>()
            .UseSqlite(_connection)
            .Options;

        bc = new BisonContext(_contextOptions);

        bc.Database.EnsureCreated();

        _authorRepository = new AuthorRepository(bc);
    }

    [Fact]
    public async Task CreateSingleAuthor()
    {
        //Arrange
        AuthorDto author = new AuthorDto{Name = "Emil", Email = "Email@email.email", Id = "fakeGIDEmil"};

        //Act
        await _authorRepository.CreateAuthors([author]);
        var records = await bc.Users.ToListAsync();
        

        //Assert
        Assert.NotEmpty(records);
        Assert.Single(records);

        CompareAuthorToDTO(author, records[0]);
    }

    [Fact]
    public async Task CreateMultipleAuthors()
    {
        //Arrange
        AuthorDto author1 = new AuthorDto{Name = "Emil", Email = "Email@email.email"};
        AuthorDto author2 = new AuthorDto{Name = "Villads", Email = "Villads@villads.villads"};

        //Act
        await _authorRepository.CreateAuthors([author1, author2]);
        var records = await bc.Users.ToListAsync();

        //Assert
        Assert.NotEmpty(records);
        Assert.Equal(2, records.Count);

        var record1 = Assert.Single(records.Where(o => o.UserName == author1.Name));
        var record2 = Assert.Single(records.Where(o => o.UserName == author2.Name));

        CompareAuthorToDTO(author1, record1);
        CompareAuthorToDTO(author2, record2);
    }

    //Removed since Authors are not meant to have posts before existing
    /*[Fact]
    public async Task PostsSavedWhenCreatingAuthor()
    {
        //Arrange
        Taxon taxon = new Taxon{Name = "Taxon"};
        Observation obs1 = new Observation{Text = "Hej", Taxon = taxon};
        Observation obs2 = new Observation{Text = "WOW", Taxon = taxon};
        Author author = new Author{UserName = "Emil", Email = "Email@email.email", Posts = new List<Post>(){obs1, obs2}};
        obs1.Author = author;
        obs2.Author = author;

        //Act
        await _authorRepository.CreateAuthors([author]);
        var records = await bc.Users.ToListAsync();

        //Assert
        Assert.NotEmpty(records);
        Assert.Single(records);

        CompareAuthors(author, records[0]);

        var posts = records[0].Posts;

        var post1 = Assert.Single(posts.Where(o => o.Id == obs1.Id));
        var post2 = Assert.Single(posts.Where(o => o.Id == obs2.Id));

        Assert.Equal(obs1.Id, post1.Id);
        Assert.Equal(obs1.Text, post1.Text);
        Assert.Equal(obs2.Id, post2.Id);
        Assert.Equal(obs2.Text, post2.Text);
    }*/

    [Fact]
    public async Task GetAuthorByValidId()
    {
        //Arrange
        AuthorDto author1 = new AuthorDto{Name = "Waygal", Email = "Waygal@waygal.waygal"};
        AuthorDto author2 = new AuthorDto{Name = "Rune", Email = "Rune@rune.rune"};
        await _authorRepository.CreateAuthors([author1, author2]);
        var records = await bc.Users.ToListAsync();
        var Author1Id = Assert.Single(records.Where(o => o.UserName == author1.Name)).Id;

        //Act
        var record = await _authorRepository.getAuthor(Author1Id);

        //Assert
        Assert.NotNull(record);
        CompareAuthorDTOs(record, author1);
    }

    [Fact]
    public async Task GetAuthorByInvalidId()
    {
        //Arrange
        AuthorDto author1 = new AuthorDto { Name = "Emil", Email = "Jonas@villads.waygal" };
        AuthorDto author2 = new AuthorDto { Name = "Rune", Email = "Rune@rune.rune" };
        await _authorRepository.CreateAuthors([author1, author2]);

        //Act
        var record = await _authorRepository.getAuthor("badUd");

        //Assert
        Assert.Null(record);
    }

    private void CompareAuthorToDTO(AuthorDto authorDto, Author author)
    {
        Assert.NotNull(authorDto);
        Assert.NotNull(author);

        Assert.Equal(authorDto.Name, author.UserName);
        Assert.Equal(authorDto.Email, author.Email);
    }
    private void CompareAuthorDTOs(AuthorDto authorDto1, AuthorDto authorDto2)
    {
        Assert.NotNull(authorDto1);
        Assert.NotNull(authorDto2);

        Assert.Equal(authorDto1.Name, authorDto2.Name);
        Assert.Equal(authorDto1.Email, authorDto2.Email);
    }

    public void Dispose()
    {
        bc.Dispose();
        _connection.Dispose();
    }
}