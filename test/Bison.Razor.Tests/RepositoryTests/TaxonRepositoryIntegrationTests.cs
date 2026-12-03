using System.Data.Common;
using Bison.Core.domain_model;
using Bison.infrastructure.DTOs;
using Bison.infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Bison.Razor.Tests;

[Collection("Sequential Tests")]
public class TaxonRepositoryIntegrationTests : IDisposable
{
    DbConnection _connection;
    DbContextOptions<BisonContext> _contextOptions;
    BisonContext bc;
    ITaxonRepository _taxonRepository;
    
    public TaxonRepositoryIntegrationTests()
    {
        _connection = new SqliteConnection("Filename=:memory:");
        _connection.Open();

        _contextOptions = new DbContextOptionsBuilder<BisonContext>()
            .UseSqlite(_connection)
            .Options;

        bc = new BisonContext(_contextOptions);

        bc.Database.EnsureCreated();

        _taxonRepository = new TaxonRepository(bc);
    }

    [Fact]
    public async Task CreateSingleTaxon()
    {
        //Arrange
        TaxonDto taxon = new TaxonDto{Name = "Cool animal", Description = "EPIC ANIMAL"};

        //Act
        await _taxonRepository.CreateTaxons([taxon]);
        var records = await bc.Taxons.ToListAsync();

        //Assert
        Assert.NotEmpty(records);
        Assert.Single(records);

        CompareTaxonToDTO(taxon, records[0]);
    }

    [Fact]
    public async Task CreateMultipleTaxons()
    {
        //Arrange
        TaxonDto taxon1 = new TaxonDto { Name = "Cool animal", Description = "EPIC ANIMAL" };
        TaxonDto taxon2 = new TaxonDto{Name = "Cooler animal", Description = "SUPER EPIC ANIMAL"};

        //Act
        await _taxonRepository.CreateTaxons([taxon1, taxon2]);
        var records = await bc.Taxons.ToListAsync();

        //Assert
        Assert.NotEmpty(records);
        Assert.Equal(2, records.Count);

        var record1 = Assert.Single(records.Where(o => o.Name == taxon1.Name));
        var record2 = Assert.Single(records.Where(o => o.Name == taxon2.Name));

        CompareTaxonToDTO(taxon1, record1);
        CompareTaxonToDTO(taxon2, record2);
    }

    [Fact]
    public async Task GetTaxonByValidId()
    {
        //Arrange
        TaxonDto taxon1 = new TaxonDto { Name = "Cool animal", Description = "EPIC ANIMAL" };
        TaxonDto taxon2 = new TaxonDto { Name = "Cooler animal", Description = "SUPER EPIC ANIMAL" };
        await _taxonRepository.CreateTaxons([taxon1, taxon2]);
        var records = await bc.Taxons.ToListAsync();
        var taxon1Id = Assert.Single(records.Where(o => o.Name == taxon1.Name)).Id;

        //Act
        var record = await _taxonRepository.getTaxon(taxon1Id);

        //Assert
        Assert.NotNull(record);

        CompareTaxonDTOs(taxon1, record);
    }

    [Fact]
    public async Task GetTaxonByInvalidId()
    {
        //Arrange
        TaxonDto taxon1 = new TaxonDto { Name = "Cool animal", Description = "EPIC ANIMAL" };
        TaxonDto taxon2 = new TaxonDto { Name = "Cooler animal", Description = "SUPER EPIC ANIMAL" };
        await _taxonRepository.CreateTaxons([taxon1, taxon2]);

        //Act
        var record = await _taxonRepository.getTaxon(-12328173);

        //Assert
        Assert.Null(record);
    }

    [Fact]
    public async Task GetAllTaxonsFromDatabase()
    {
        //Arrange
        TaxonDto taxon1 = new TaxonDto { Name = "Cool animal", Description = "EPIC ANIMAL" };
        TaxonDto taxon2 = new TaxonDto { Name = "Cooler animal", Description = "SUPER EPIC ANIMAL" };
        await _taxonRepository.CreateTaxons([taxon1, taxon2]);

        //Act
        var records = await _taxonRepository.getAllTaxons();

        //Assert
        Assert.NotEmpty(records);

        var record1 = Assert.Single(records.Where(o => o.Name == taxon1.Name));
        var record2 = Assert.Single(records.Where(o => o.Name == taxon2.Name));

        CompareTaxonDTOs(taxon1, record1);
        CompareTaxonDTOs(taxon2, record2);
    }

    [Fact]
    public async Task GetAllTaxonsFromEmptyDatabase()
    {
        //Arrange


        //Act
        var records = await _taxonRepository.getAllTaxons();

        //Assert
        Assert.Empty(records);
    }

    private void CompareTaxonToDTO(TaxonDto taxDto, Taxon tax)
    {
        Assert.NotNull(taxDto);
        Assert.NotNull(tax);

        Assert.Equal(taxDto.Name, tax.Name);
        if (taxDto.ancestorId == 0)
            Assert.Null(tax.ancestor);
        else
            Assert.Equal(taxDto.ancestorId, tax.ancestor?.Id);
    }
    private void CompareTaxonDTOs(TaxonDto taxDto1, TaxonDto taxDto2)
    {
        Assert.NotNull(taxDto1);
        Assert.NotNull(taxDto2);

        Assert.Equal(taxDto1.Name, taxDto2.Name);
        Assert.Equal(taxDto1.ancestorId, taxDto2.ancestorId);
    }

    public void Dispose()
    {
        bc.Dispose();
        _connection.Dispose();
    }
}