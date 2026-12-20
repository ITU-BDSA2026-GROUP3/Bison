using Microsoft.EntityFrameworkCore;
using Bison.Core.domain_model;
using Bison.infrastructure.DTOs;

namespace Bison.infrastructure.Repositories
{


    public class AuthorRepository : IAuthorRepository
    {
        private readonly BisonContext _bisonContext;
        public AuthorRepository(BisonContext bisonContext)
        {
            _bisonContext = bisonContext;
        }
        /// <summary>
        /// creates authors from a list
        /// </summary>
        /// <param name="authors"></param>
        /// <returns>ids of authors made</returns>
        public async Task<List<string>> CreateAuthors(List<AuthorDto> authors)
        {
            List<string> ids = new List<string>();
            foreach (AuthorDto dto in authors)
            {
                Author author = new Author
                {
                    UserName = dto.Name,
                    Email = dto.Email,
                };
                var queryResult = await _bisonContext.Users.AddAsync(author); // does not write to the database!
                ids.Add(queryResult.Entity.Id);
            }
            _bisonContext.SaveChanges(); // persist the changes in the database
            return ids;
        }
        /// <summary>
        /// gets author from ID
        /// </summary>
        /// <param name="authorID"></param>
        /// <returns>authorDTO</returns>
        public async Task<AuthorDto?> getAuthor(string authorID)
        {
            // Define the query - with our setup, EF Core translates this to an SQLite query in the background
            var query = _bisonContext.Users
             .Where(author => author.Id == authorID);
            // Execute the query and store the results
            var result = await query.SingleOrDefaultAsync(); //Temporary change to fix bug when calling the function with an ID that doesn't exist. Can now return null
            if (result == null)
                return null;
            AuthorDto dto = new AuthorDto
            {
                Id = result.Id,
                Name = result.UserName ?? "deleted user",
                Email = result.Email
            };
            return dto;
        }
        /// <summary>
        /// finds authors from input
        /// </summary>
        /// <param name="searchTerm"></param>
        /// <returns>list of authors found</returns>
        public async Task<List<AuthorDto>> SearchAuthors(string searchTerm)
        {
            List<AuthorDto> authors = new List<AuthorDto>();
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return new List<AuthorDto>();
            }

            var trimmedSearchTerm = searchTerm.Trim();

            var QueryResult = await _bisonContext.Users
                .Where(author =>!author.IsDeleted && author.UserName != null && EF.Functions.Like(author.UserName, $"%{trimmedSearchTerm}%"))
                .OrderBy(author => author.UserName)
                .ToListAsync();

            foreach (var author in QueryResult)
            {
                AuthorDto dto = new AuthorDto
                {
                    Id = author.Id,
                    Name = author.UserName,
                    Email = author.Email
                };

                authors.Add(dto);
            }
            return authors;
        }
        /// <summary>
        /// flags deletion and removes information for user
        /// </summary>
        /// <param name="authorID"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        public async Task AnonymizeAuthor(string authorID)
        {
            var author = await _bisonContext.Users
                .SingleOrDefaultAsync(author => author.Id == authorID);

            if (author == null)
            {
                throw new InvalidOperationException("Author not found.");
            }

            author.IsDeleted = true;
            author.UserName = $"deleted-{author.Id}";
            author.NormalizedUserName = $"DELETED-{author.Id}";
            author.Email = null;
            author.NormalizedEmail = null;
            author.PhoneNumber = null;

            await _bisonContext.SaveChangesAsync();
        }
    }
}
