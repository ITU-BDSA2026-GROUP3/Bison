using Bison.infrastructure.DTOs;

namespace Bison.infrastructure.Repositories
{
    public interface ITaxonRepository
    {
        public Task<List<int>> CreateTaxons(List<TaxonDto> taxons);
        public Task<TaxonDto?> getTaxon(int taxonId);
        public Task<List<TaxonDto>> getAllTaxons();
    }
}