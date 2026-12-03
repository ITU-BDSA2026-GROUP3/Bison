using Bison.infrastructure.DTOs;
using Bison.infrastructure.Repositories;
public interface IAuthorService
{
    public Task<AuthorDto?> GetAuthor(string authorId); // maybe go to an author service?
    public Task<List<AuthorDto>> GetAuthorsFromSearch(string search);// maybe go to an author service?

    public Task ForgetUser(string authorId, bool keepObservations); // could go to a service for personal information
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

    public async Task<List<AuthorDto>> GetAuthorsFromSearch(string search)
    {
        List<AuthorDto> authors = new List<AuthorDto>();

        var repoQueryResult = await _AuthorRepository.SearchAuthors(search);
        return repoQueryResult;
    }

    public async Task ForgetUser(string authorId, bool keepObservations)
    {
        await _PostRepository.HandleForgottenUserObservations(authorId, keepObservations);
        await _AuthorRepository.AnonymizeAuthor(authorId);
    }
}

