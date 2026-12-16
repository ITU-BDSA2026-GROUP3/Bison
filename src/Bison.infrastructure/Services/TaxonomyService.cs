using Bison.infrastructure.DTOs;
using Bison.infrastructure.Repositories;
public interface ITaxonomyService
{
    public Task<List<TaxonDto>> GetTaxons();
}

public class TaxonomyService : ITaxonomyService
{
    private readonly ITaxonRepository _TaxonRepository;

    public TaxonomyService(ITaxonRepository taxonRepository)
    {
        _TaxonRepository = taxonRepository;
    }

    public async Task<List<TaxonDto>> GetTaxons()
    {
        var repoQueryResult = await _TaxonRepository.getAllTaxons();

        return repoQueryResult;
    }
}

