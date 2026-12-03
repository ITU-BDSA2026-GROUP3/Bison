using Bison.infrastructure.DTOs;
using Bison.infrastructure.Repositories;
public interface IDetailsService
{
    public Task<List<CommentDto>> GetComments(int observationId); // could to a details service?
    public Task<List<ProposalDto>> GetProposals(int observationId); // could to a details service?
    public Task<List<int>> CreateComment(string text, string authorID, int observationID); // could to a details service
    public Task<List<int>> CreateProposal(string text, string authorID, int observationID, int taxonID); // could to a details service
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
    public async Task<List<int>> CreateComment(string text, string authorID, int observationID)
    {
        

        var comment = new CommentDto
        {
            obsId = observationID,
            Text = text.Trim(),
            AuthorId = authorID,

        };

        return await _PostRepository.CreateComments(
            new List<CommentDto> { comment });
    }

    public async Task<List<int>> CreateProposal(string text, string authorID, int observationID, int taxonID)
    {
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

    public async Task<List<CommentDto>> GetComments(int observationId)
    {
        var repoQueryResult =
            await _PostRepository.ReadCommentsFromObs(observationId);

        return repoQueryResult;
    }

    public async Task<List<ProposalDto>> GetProposals(int observationId)
    {

        var repoQueryResult =
            await _PostRepository.ReadProposalsFromObs(observationId);
        return repoQueryResult;
    }

    public async Task<List<CommentDto>> GetCommentsFromAuthor(string authorId)
    {
        var repoQueryResult =
            await _PostRepository.ReadCommentsFromAuthor(authorId);
        if (repoQueryResult == null)
            return new List<CommentDto> {};
        else
            return repoQueryResult;
    }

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
