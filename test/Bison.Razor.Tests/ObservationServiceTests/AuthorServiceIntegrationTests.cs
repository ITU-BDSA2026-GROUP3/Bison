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


    
    private void CompareObservations(Observation obs1, ObservationDto obs2)
    {
        Assert.NotNull(obs1);
        Assert.NotNull(obs2);

        Assert.Equal(obs1.Id, obs2.Id);
        Assert.Equal(obs1.Author.UserName, obs2.AuthorName);
        Assert.Equal(obs1.Text, obs2.Text);
        Assert.Equal(obs1.TimeStamp.ToString("MM/dd/yy H:mm:ss"), obs2.Timestamp);
        Assert.Equal(obs1.Taxon.Name, obs2.TaxonName);
    }

    private void CompareComments(Comment com1, CommentDto com2)
    {
        Assert.NotNull(com1);
        Assert.NotNull(com2);

        Assert.Equal(com1.Text, com2.Text);
        Assert.Equal(com1.Author.UserName, com2.AuthorName);
        Assert.Equal(com1.TimeStamp.ToString("MM/dd/yy H:mm:ss"), com2.Timestamp);
    }

    private void CompareProposals(Proposal prop1, ProposalDto prop2)
    {
        Assert.NotNull(prop1);
        Assert.NotNull(prop2);

        Assert.Equal(prop1.Observation.Id, prop2.Id);
        Assert.Equal(prop1.Taxon.Name, prop2.TaxonName);
        Assert.Equal(prop1.Text, prop2.Text);
        Assert.Equal(prop1.Author.UserName, prop2.AuthorName);
        Assert.Equal(prop1.TimeStamp.ToString("MM/dd/yy H:mm:ss"), prop2.Timestamp);
    }

    public void Dispose()
    {
        bc.Dispose();
        _connection.Dispose();
    }
}