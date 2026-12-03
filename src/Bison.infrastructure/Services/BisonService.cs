using Bison.infrastructure.DTOs;
using Bison.infrastructure.Repositories;
public interface IObservationService
{
    public Task<List<ObservationDto>> GetObservations(int page = 1);
    public Task<List<ObservationDto>> GetObservationsFromAuthor(string authorId, int page = 1);  // could go to a user timeline service?

    public Task<ObservationDto> GetObservationFromId(int observationId, int page = 1);

    public Task<List<ObservationDto>> GetObservationsFromTaxon(int taxonId, int page = 1);

    public Task<List<CommentDto>> GetComments(int observationId); // could to a details service?
    public Task<List<CommentDto>> GetCommentsFromAuthor(string authorId); // could go to a user timeline service?

    public Task<List<ProposalDto>> GetProposals(int observationId); // could to a details service?
    public Task<List<ProposalDto>> GetProposalsFromAuthor(string authorId); // could go to a user timeline service?
    public Task<AuthorDto?> GetAuthor(string authorId); // maybe go to an author service?
    public Task<List<AuthorDto?>> GetAuthorsFromSearch(string search);// maybe go to an author service?

    public Task ForgetUser(string authorId, bool keepObservations); // could go to a service for personal information

    public Task<List<int>> CreateObservation(string text, string authorID, int taxonID);
    public Task<List<int>> CreateObservation(string text, string authorID, int taxonID, byte[] imgbytes, string licence);
    public Task<List<int>> CreateComment(string text, string authorID, int observationID); // could to a details service
    public Task<List<int>> CreateProposal(string text, string authorID, int observationID, int taxonID); // could to a details service
}

public class ObservationService : IObservationService
{

    private readonly IPostRepository _PostRepository;
    private readonly IAuthorRepository _AuthorRepository;
    private readonly ITaxonRepository _TaxonRepository;
    public ObservationService(IPostRepository postRepository, IAuthorRepository authorRepository, ITaxonRepository taxonRepository)
    {
        _PostRepository = postRepository;
        _AuthorRepository = authorRepository;
        _TaxonRepository = taxonRepository;
    }

    public async Task ForgetUser(string authorId, bool keepObservations)
    {
        await _PostRepository.HandleForgottenUserObservations(authorId, keepObservations);
        await _AuthorRepository.AnonymizeAuthor(authorId);
    }


    public async Task<List<int>> CreateComment(string text, string authorID, int observationID)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ArgumentException("The comment cannot be empty.");
        }

        AuthorDto author = await _AuthorRepository.getAuthor(authorID);

        if (author == null)
        {
            throw new InvalidOperationException("Author not found.");
        }

        var observation = await _PostRepository.ReadSingleObservation(observationID);

        if (observation == null)
        {
            throw new InvalidOperationException("Observation not found.");
        }

        var comment = new CommentDto
        {
            obsId = observationID,
            Text = text.Trim(),
            AuthorId = authorID,
            
        };

        return await _PostRepository.CreateComments(
            new List<CommentDto> { comment });
    }

    public async Task<List<int>> CreateProposal(string text, string authorID, int observationID,int taxonID)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ArgumentException("The proposal cannot be empty.");
        }

        var author = await _AuthorRepository.getAuthor(authorID);

        if (author == null)
        {
            throw new InvalidOperationException("Author not found.");
        }

        var observation = await _PostRepository.ReadSingleObservation(observationID);

        if (observation == null)
        {
            throw new InvalidOperationException("Observation not found.");
        }

        var taxon = await _TaxonRepository.getTaxon(taxonID);

        if (taxon == null)
        {
            throw new InvalidOperationException("Taxon not found.");
        }

        var proposal = new ProposalDto
        {
            obsId = observationID,
            Text = text.Trim(),
            AuthorId = authorID,
            TaxonId = taxonID,
        };

        return await _PostRepository.CreateProposals(
            new List<ProposalDto> { proposal });
    }
    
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

    private const int PageSize = 32;
    // These would normally be loaded from a database for example
   

    public async Task<List<ObservationDto>> GetObservations(int page = 1)
    {
        int validPage = Math.Max(page, 1);
        var repoQueryResult = await _PostRepository.ReadAllObservations();

        return repoQueryResult
            .Skip((validPage - 1) * PageSize)
            .Take(PageSize)
            .ToList();
    }

    public async Task<List<ObservationDto>> GetObservationsFromAuthor(string authorId, int page = 1)
    {
        int validPage = Math.Max(page, 1);
        var repoQueryResult = await _PostRepository.ReadObservations(authorId);
         
        return repoQueryResult
            .Skip((validPage - 1) * PageSize)
            .Take(PageSize)
            .ToList();
    }

    public async Task<List<ObservationDto>> GetObservationsFromTaxon(int taxonId, int page = 1)
    {
        int validPage = Math.Max(page, 1);
        var repoQueryResult = await _PostRepository.ReadObservationsFromTaxon(taxonId);

        return repoQueryResult;
    }

    public async Task<ObservationDto> GetObservationFromId(int observationId, int page = 1)
    {
        var obs = await _PostRepository.ReadSingleObservation(observationId);
        if (obs is null)
            return null; //temp solution
        return obs;
    }
    public async Task<List<CommentDto>> GetComments(int observationId)
    {
        var repoQueryResult =
            await _PostRepository.ReadCommentsFromObs(observationId);

        return repoQueryResult;
    }

    public async Task<List<CommentDto>> GetCommentsFromAuthor(string authorId)
    {
        List<CommentDto> comments = new List<CommentDto>();

        var repoQueryResult =
            await _PostRepository.ReadCommentsFromAuthor(authorId);
        return repoQueryResult;
    }

    public async Task<List<ProposalDto>> GetProposals(int observationId)
    {

        var repoQueryResult =
            await _PostRepository.ReadProposalsFromObs(observationId);
        return repoQueryResult;
    }

    public async Task<List<ProposalDto>> GetProposalsFromAuthor(string authorId)
    {
        List<ProposalDto> proposals = new List<ProposalDto>();

        var repoQueryResult =
            await _PostRepository.ReadProposalsFromAuthor(authorId);
        return repoQueryResult;
    }

    public async Task<AuthorDto?> GetAuthor(string authorId)
    {

        AuthorDto repoQueryResult = await _AuthorRepository.getAuthor(authorId);
        if (repoQueryResult == null)
        {
            return null;
        }
        AuthorDto dto = new AuthorDto
        {
            Id = repoQueryResult.Id,
            Name = repoQueryResult.Name,
            Email = repoQueryResult.Email
        };
        return dto;

    }

    public async Task<List<AuthorDto?>> GetAuthorsFromSearch(string search)
    {
        List<AuthorDto?> authors = new List<AuthorDto?>();

        var repoQueryResult = await _AuthorRepository.SearchAuthors(search);
        return repoQueryResult;
    }

    private static string UnixTimeStampToDateTimeString(double unixTimeStamp)
    {
        // Unix timestamp is seconds past epoch
        DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
        dateTime = dateTime.AddSeconds(unixTimeStamp);
        return dateTime.ToString("MM/dd/yy H:mm:ss");
    }
    private static string DateTimeToString(DateTime timestamp)
    {
        return timestamp.ToString("MM/dd/yy H:mm:ss");
    }
}
