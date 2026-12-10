using Bison.Core.domain_model;
using Bison.infrastructure.DTOs;
using Bison.infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Data.Common;
using Xunit;

namespace Bison.Razor.Tests;

[Collection("Sequential Tests")]
public class DetailsServiceIntegrationTests : IDisposable
{
    DbConnection _connection;
    DbContextOptions<BisonContext> _contextOptions;
    BisonContext bc;
    IDetailsService service;
    
    public DetailsServiceIntegrationTests()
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

        service = new DetailsService(_postRepository);
    }

    [Fact]
    public async Task GetComments()
    {
        //Arrange
        Author author = new Author{UserName = "Emil"};
        Taxon taxon = new Taxon{Name = "Cool taxon"};
        Observation obs1 = new Observation{Author = author, Taxon = taxon, Text = "Wow", TimeStamp = DateTime.Now};
        Observation obs2 = new Observation{Author = author, Taxon = taxon, Text = "coolmand", TimeStamp = DateTime.Now};
        Comment com1 = new Comment{Author = author, Observation = obs1, Text = "sejt bro", TimeStamp = DateTime.Now};
        Comment com2 = new Comment{Author = author, Observation = obs1, Text = "sejt bro 2", TimeStamp = DateTime.Now};
        Comment com3 = new Comment{Author = author, Observation = obs2, Text = "sejt bro 3", TimeStamp = DateTime.Now};

        bc.AddRange(author, taxon, obs1, obs2, com1, com2, com3);
        bc.SaveChanges();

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
    public async Task createComment()
    {
        //Arrange
        Author author = new Author { UserName = "Emil" };
        Taxon taxon = new Taxon { Name = "Cool taxon" };
        Observation obs = new Observation { Author = author, Taxon = taxon, Text = "Wow", TimeStamp = DateTime.Now };

        bc.AddRange(author, taxon, obs);
        bc.SaveChanges();

        //Act
        await service.CreateComment("testing", author.Id, obs.Id);

        //assert
        Comment comment = Assert.Single(bc.Comments);
        Assert.Equal("testing", comment.Text);
        Assert.Same(author, comment.Author);
        Assert.Same(obs, comment.Observation);
    }

    [Fact]
    public async Task GetProposals()
    {
        //Arrange
        Author author = new Author{UserName = "Emil"};
        Taxon taxon = new Taxon{Name = "Cool taxon"};
        Observation obs1 = new Observation{Author = author, Taxon = taxon, Text = "Wow", TimeStamp = DateTime.Now};
        Observation obs2 = new Observation{Author = author, Taxon = taxon, Text = "coolmand", TimeStamp = DateTime.Now};
        Proposal prop1 = new Proposal{Author = author, Observation = obs1, Text = "sejt bro", Taxon = taxon, TimeStamp = DateTime.Now};
        Proposal prop2 = new Proposal{Author = author, Observation = obs1, Text = "sejt bro 2", Taxon = taxon, TimeStamp = DateTime.Now};
        Proposal prop3 = new Proposal{Author = author, Observation = obs2, Text = "sejt bro 3", Taxon = taxon, TimeStamp = DateTime.Now};

        bc.AddRange(author, taxon, obs1, obs2, prop1, prop2, prop3);
        bc.SaveChanges();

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

    public async Task createProposal()
    {
        //Arrange
        Author author = new Author { UserName = "Emil" };
        Taxon taxon = new Taxon { Name = "Cool taxon" };
        Observation obs = new Observation { Author = author, Taxon = taxon, Text = "Wow", TimeStamp = DateTime.Now };

        bc.AddRange(author, taxon, obs);
        bc.SaveChanges();

        //Act
        await service.CreateProposal("testing", author.Id, obs.Id,taxon.Id);

        //assert
        Proposal proposal = Assert.Single(bc.Proposals);
        Assert.Equal("testing", proposal.Text);
        Assert.Same(author, proposal.Author);
        Assert.Same(taxon, proposal.Taxon);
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