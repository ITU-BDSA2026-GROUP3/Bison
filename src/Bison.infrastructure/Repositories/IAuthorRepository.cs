using Bison.infrastructure.DTOs;

namespace Bison.infrastructure.Repositories
{
    public interface IAuthorRepository
    {
        /// <summary>
        /// creates authors from a list
        /// </summary>
        /// <param name="authors"></param>
        /// <returns>ids of authors made</returns>
        public Task<List<string>> CreateAuthors(List<AuthorDto> authors);

        /// <summary>
        /// gets author from ID
        /// </summary>
        /// <param name="authorID"></param>
        /// <returns>authorDTO</returns>
        public Task<AuthorDto> getAuthor(string authorID);

        /// <summary>
        /// flags deletion and removes information for user
        /// </summary>
        /// <param name="authorID"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        public Task AnonymizeAuthor(string authorID);

        /// <summary>
        /// finds authors from input
        /// </summary>
        /// <param name="searchTerm"></param>
        /// <returns>list of authors found</returns>
        public Task<List<AuthorDto>> SearchAuthors(string searchTerm);
    }
}