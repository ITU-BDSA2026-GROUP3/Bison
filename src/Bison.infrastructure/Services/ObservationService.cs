using Bison.infrastructure.DTOs;
using Bison.infrastructure.Repositories;
public interface IObservationService
{
    public Task<List<ObservationDto>> GetObservations(int page = 1);
    public Task<ObservationDto?> GetObservationFromId(int observationId);
    public Task<List<ObservationDto>> GetObservationsFromAuthor(string authorId, int page = 1);
    public Task<List<ObservationDto>> GetObservationsFromTaxon(int taxonId, int page = 1);
    public Task<List<int>> CreateObservation(string text, string authorID, int taxonID);
    public Task<List<int>> CreateObservation(string text, string authorID, int taxonID, byte[] imgbytes, string licence);
}

public class ObservationService : IObservationService
{
    private readonly IPostRepository _PostRepository;
    private readonly IAuthorRepository _AuthorRepository;
    private readonly ITaxonRepository _TaxonRepository;
    private const int PageSize = 10;
    // These would normally be loaded from a database for example
    public ObservationService(IPostRepository postRepository, IAuthorRepository authorRepository, ITaxonRepository taxonRepository)
    {
        _PostRepository = postRepository;
        _AuthorRepository = authorRepository;
        _TaxonRepository = taxonRepository;
    }
    /// <summary>
    /// creates a observation
    /// </summary>
    /// <param name="text"></param>
    /// <param name="authorID"></param>
    /// <param name="taxonID"></param>
    /// <returns>ID of the observation that was made</returns>
    /// <exception cref="ArgumentException"></exception>
    /// <exception cref="InvalidOperationException"></exception>
    public async Task<List<int>> CreateObservation(string text, string authorID, int taxonID)
    {
        if (string.IsNullOrWhiteSpace(text)){
            throw new ArgumentException("The Observation cannot be empty.");
        }

        //This retrieves the author of obs
        AuthorDto author= await _AuthorRepository.getAuthor(authorID);

        if(author == null)
        {
            throw new InvalidOperationException("Author not found.");
        }

        //Retrieve the taxon
        var taxon = await _TaxonRepository.getTaxon(taxonID);

        if(taxon == null)
        {
            throw new InvalidOperationException("Taxon not found");
        }


        //Creating the observation
        var observation = new ObservationDto
        {
            Text = text.Trim(),
            AuthorId = author.Id,
            TaxonId = taxonID,
        };

        return await _PostRepository.CreateObservations(new List<ObservationDto> {observation});
    }

    //overload
    public async Task<List<int>> CreateObservation(string text, string authorID, int taxonID, byte[] imgbytes, string licence)
    {
        if (string.IsNullOrWhiteSpace(text)){
            throw new ArgumentException("The Observation cannot be empty.");
        }

        //This retrieves the author of obs
        AuthorDto author= await _AuthorRepository.getAuthor(authorID);

        if(author == null)
        {
            throw new InvalidOperationException("Author not found.");
        }

        //Retrieve the taxon
        TaxonDto? taxon = null;
        if (taxonID != 0) {
            taxon = await _TaxonRepository.getTaxon(taxonID);
            if(taxon == null)
            {
                throw new InvalidOperationException("Taxon not found");
            }
        }

        
        ObservationDto observation;
        if(imgbytes == null || imgbytes.Length == 0)
        //Creating the observation
        observation = new ObservationDto
        {
            Text = text.Trim(),
            AuthorId = author.Id,
            TaxonId = taxonID,
        };
        else if(licence != null) 
        observation = new ObservationDto
        {
            Text = text.Trim(),
            AuthorId = author.Id,
            TaxonId = taxonID,
            ImgBytes = imgbytes,
            Licence = licence    
        };
        else observation = new ObservationDto
        {
            Text = text.Trim(),
            AuthorId = author.Id,
            TaxonId = taxonID,
            ImgBytes = imgbytes
        };

        return await _PostRepository.CreateObservations(new List<ObservationDto> {observation});
    }
    /// <summary>
    /// gets observations from page x (default is 1)
    /// </summary>
    /// <param name="page"></param>
    /// <returns>List of observations</returns>
    public async Task<List<ObservationDto>> GetObservations(int page = 1)
    {

        int validPage = Math.Max(page, 1);
        var repoQueryResult = await _PostRepository.ReadAllObservations();

        return repoQueryResult
            .Skip((validPage - 1) * PageSize)
            .Take(PageSize)
            .ToList();
    }
    /// <summary>
    /// gets observations from author on page x (default is 1)
    /// </summary>
    /// <param name="authorId"></param>
    /// <param name="page"></param>
    /// <returns>List of observations</returns>
    public async Task<List<ObservationDto>> GetObservationsFromAuthor(string authorId, int page = 1)
    {
        int validPage = Math.Max(page, 1);
        var repoQueryResult = await _PostRepository.ReadObservations(authorId);

        return repoQueryResult
            .Skip((validPage - 1) * PageSize)
            .Take(PageSize)
            .ToList();
    }
    /// <summary>
    /// gets observations from taxon from page x (default is 1)
    /// </summary>
    /// <param name="taxonId"></param>
    /// <param name="page"></param>
    /// <returns></returns>
    public async Task<List<ObservationDto>> GetObservationsFromTaxon(int taxonId, int page = 1)
    {
        int validPage = Math.Max(page, 1);
        var repoQueryResult = await _PostRepository.ReadObservationsFromTaxon(taxonId);

        return repoQueryResult
            .Skip((validPage - 1) * PageSize)
            .Take(PageSize)
            .ToList();
    }
    /// <summary>
    /// gets observations from its ID
    /// </summary>
    /// <param name="observationId"></param>
    /// <returns>Observation</returns>
    public async Task<ObservationDto?> GetObservationFromId(int observationId)
    {
        var obs = await _PostRepository.ReadSingleObservation(observationId);
        //temp solution
        return obs;
    }
}
