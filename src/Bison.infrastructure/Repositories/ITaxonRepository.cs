using Bison.infrastructure.DTOs;

namespace Bison.infrastructure.Repositories
{
    public interface ITaxonRepository
    {
        /// <summary>
        /// creates Taxons from a list of taxons
        /// </summary>
        /// <param name="taxons"></param>
        /// <returns>IDs on created Taxons</returns>
        public Task<List<int>> CreateTaxons(List<TaxonDto> taxons);

        /// <summary>
        /// gets taxon from the ID on the taxon if it exists
        /// </summary>
        /// <param name="taxonId"></param>
        /// <returns>Taxon</returns>
        public Task<TaxonDto?> getTaxon(int taxonId);

        /// <summary>
        /// gets all taxons that exist
        /// </summary>
        /// <returns>List of all taxons</returns>
        public Task<List<TaxonDto>> getAllTaxons();
    }
}