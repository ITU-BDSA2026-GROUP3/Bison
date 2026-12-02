

using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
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

        public async Task<List<string>> CreateAuthors(List<AuthorDto> authors)
        {
            List<Author> addedAuthors = new List<Author>();
            foreach(AuthorDto dto in authors)
            {
                Author author = new Author
                {
                    UserName = dto.Name,
                    Email = dto.Email,
                };
                var queryResult = await _bisonContext.Users.AddAsync(author); // does not write to the database!
                addedAuthors.Add(author);
            }
            await _bisonContext.SaveChangesAsync(); // persist the changes in the database

            // count the ideas after the db has been updated
            List<string> ids = new List<string>();
            foreach (Author author in addedAuthors)
            {
                ids.Add(author.Id);
            }
            return ids;
        }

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


        public async Task AnonymizeAuthor(string authorID)
        {
            var author = await _bisonContext.Users
                .SingleOrDefaultAsync(author => author.Id == authorID);

            if (author == null)
            {
                throw new InvalidOperationException("Author not found.");
            }

            var comments = await _bisonContext.Comments
                .Where(comment => comment.Author != null &&
                                  comment.Author.Id == authorID)
                .ToListAsync();

            var proposals = await _bisonContext.Proposals
                .Where(proposal => proposal.Author != null &&
                                   proposal.Author.Id == authorID)
                .ToListAsync();

            author.IsDeleted = true;
            author.UserName = $"deleted-{author.Id}";
            author.NormalizedUserName = $"DELETED-{author.Id}";
            author.Email = null;
            author.NormalizedEmail = null;
            author.PhoneNumber = null;

            foreach (var comment in comments)
            {
                comment.IsDeleted = true;
            }

            foreach (var proposal in proposals)
            {
                proposal.IsDeleted = true;
            }

            await _bisonContext.SaveChangesAsync();
        }
    }
}
