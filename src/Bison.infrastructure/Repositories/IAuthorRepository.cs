using Bison.infrastructure.DTOs;

namespace Bison.infrastructure.Repositories
{
    public interface IAuthorRepository
    {
        public Task<List<string>> CreateAuthors(List<AuthorDto> authors);
        public Task<AuthorDto> getAuthor(string authorID);
        public Task AnonymizeAuthor(string authorID);
        public Task<List<AuthorDto>> SearchAuthors(string searchTerm);
    }
}