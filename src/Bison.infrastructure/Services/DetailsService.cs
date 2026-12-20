using Bison.infrastructure.DTOs;
using Bison.infrastructure.Repositories;
public interface IDetailsService
{
    public Task<List<CommentDto>> GetComments(int observationId);
    public Task<List<ProposalDto>> GetProposals(int observationId);
    public Task<List<int>> CreateComment(string text, string authorID, int observationID);
    public Task<List<int>> CreateProposal(string text, string authorID, int observationID, int taxonID);
    public Task<List<CommentDto>> GetCommentsFromAuthor(string authorId); 
    public Task<List<ProposalDto>> GetProposalsFromAuthor(string authorId);
}

public class DetailsService : IDetailsService
{
    private readonly IPostRepository _PostRepository;

    public DetailsService(IPostRepository postRepository)
    {
        _PostRepository = postRepository;
    }
    /// <summary>
    /// creates a comment
    /// </summary>
    /// <param name="text"></param>
    /// <param name="authorID"></param>
    /// <param name="observationID"></param>
    /// <returns>ID of comment</returns>
    /// <exception cref="ArgumentException"></exception>
    /// <exception cref="InvalidOperationException"></exception>
    public async Task<List<int>> CreateComment(string text, string authorID, int observationID)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ArgumentException("The Observation cannot be empty.");
        }
        if (string.IsNullOrWhiteSpace(authorID))
        {
            throw new ArgumentException("Author guid cannot be empty.");
        }

        ObservationDto repoQueryResult = await _PostRepository.ReadSingleObservation(observationID);

        if (repoQueryResult == null)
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
    /// <summary>
    /// creates a proposal
    /// </summary>
    /// <param name="text"></param>
    /// <param name="authorID"></param>
    /// <param name="observationID"></param>
    /// <param name="taxonID"></param>
    /// <returns>ID of Proposal made</returns>
    /// <exception cref="ArgumentException"></exception>
    /// <exception cref="InvalidOperationException"></exception>
    public async Task<List<int>> CreateProposal(string text, string authorID, int observationID, int taxonID)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ArgumentException("The Observation cannot be empty.");
        }
        if (string.IsNullOrWhiteSpace(authorID))
        {
            throw new ArgumentException("Author guid cannot be empty.");
        }

        ObservationDto repoQueryResult = await _PostRepository.ReadSingleObservation(observationID);

        if (repoQueryResult == null)
        {
            throw new InvalidOperationException("Observation not found.");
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
    /// <summary>
    /// gets comments from the observation
    /// </summary>
    /// <param name="observationId"></param>
    /// <returns>List of comments</returns>
    public async Task<List<CommentDto>> GetComments(int observationId)
    {
        var repoQueryResult =
            await _PostRepository.ReadCommentsFromObs(observationId);

        return repoQueryResult;
    }
    /// <summary>
    /// gets proposals from the observation
    /// </summary>
    /// <param name="observationId"></param>
    /// <returns>List of proposals</returns>
    public async Task<List<ProposalDto>> GetProposals(int observationId)
    {

        var repoQueryResult =
            await _PostRepository.ReadProposalsFromObs(observationId);
        return repoQueryResult;
    }
    /// <summary>
    /// gets comments made by author
    /// </summary>
    /// <param name="authorId"></param>
    /// <returns>List of comments made by author</returns>
    public async Task<List<CommentDto>> GetCommentsFromAuthor(string authorId)
    {
        var repoQueryResult =
            await _PostRepository.ReadCommentsFromAuthor(authorId);
        if (repoQueryResult == null)
            return new List<CommentDto> {};
        else
            return repoQueryResult;
    }
    /// <summary>
    /// gets proposals made by the author
    /// </summary>
    /// <param name="authorId"></param>
    /// <returns>List of proposals made by author</returns>
    public async Task<List<ProposalDto>> GetProposalsFromAuthor(string authorId)
    {
        List<ProposalDto> proposals = new List<ProposalDto>();

        var repoQueryResult =
            await _PostRepository.ReadProposalsFromAuthor(authorId);
        if (repoQueryResult == null)
            return new List<ProposalDto> { };
        else
            return repoQueryResult;
    }
}
