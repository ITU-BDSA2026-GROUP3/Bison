using Bison.infrastructure.DTOs;
using Bison.infrastructure.Repositories;
public interface IAuthorService
{
    public Task<AuthorDto> GetAuthor(string authorId);
    public Task<List<AuthorDto>> GetAuthorsFromSearch(string search);

    public Task ForgetUser(string authorId, bool keepObservations);
}

public class AuthorService : IAuthorService
{
    private readonly IPostRepository _PostRepository;
    private readonly IAuthorRepository _AuthorRepository;

    public AuthorService(IPostRepository postRepository, IAuthorRepository authorRepository)
    {
        _PostRepository = postRepository;
        _AuthorRepository = authorRepository;
    }
    /// <summary>
    /// gets author from ID
    /// </summary>
    /// <param name="authorId"></param>
    /// <returns>author</returns>
    /// <exception cref="InvalidOperationException"></exception>
    public async Task<AuthorDto> GetAuthor(string authorId)
    {

        AuthorDto repoQueryResult = await _AuthorRepository.getAuthor(authorId);
        if (repoQueryResult == null)
        {
            throw new InvalidOperationException("Author not found.");
        }
        AuthorDto dto = new AuthorDto
        {
            Id = repoQueryResult.Id,
            Name = repoQueryResult.Name,
            Email = repoQueryResult.Email
        };
        return dto;
    }
    /// <summary>
    /// gets authors found from search
    /// </summary>
    /// <param name="search"></param>
    /// <returns>List of authors found</returns>
    public async Task<List<AuthorDto>> GetAuthorsFromSearch(string search)
    {
        List<AuthorDto> authors = new List<AuthorDto>();

        var repoQueryResult = await _AuthorRepository.SearchAuthors(search);
        return repoQueryResult;
    }
    /// <summary>
    /// deletes the user and Observations if keepObservations is false
    /// </summary>
    /// <param name="authorId"></param>
    /// <param name="keepObservations"></param>
    /// <returns></returns>
    public async Task ForgetUser(string authorId, bool keepObservations)
    {
        await _PostRepository.HandleForgottenUserPosts(authorId, keepObservations);
        await _AuthorRepository.AnonymizeAuthor(authorId);
    }
}

