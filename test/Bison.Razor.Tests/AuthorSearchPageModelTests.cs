using Bison.infrastructure.DTOs;
using Bison.Razor.Pages.Authors;


namespace Bison.Razor.Tests;

public class AuthorSearchPageModelTests
{
    [Fact]
    public async Task AuthorSearchReturnsMatchingAuthors()
    {
        FakeAuthorService fakeAuthorService = new FakeAuthorService();
        SearchModel model = new(fakeAuthorService)
        {
            SearchTerm = "Emil"
        };

        await model.OnGetAsync();

        Assert.True(model.HasSearched);
        Assert.Single(model.Authors);
        Assert.Equal("Emil", model.Authors[0].Name);
        Assert.Equal("Emil", fakeAuthorService.ReceivedSearchTerm);
    }

    [Fact]
    public async Task EmptySearchDoesNotSearchRepository()
    {
        FakeAuthorService fakeObservationService = new FakeAuthorService();
        SearchModel model = new(fakeObservationService)
        {
            SearchTerm = " "
        };

        await model.OnGetAsync();

        Assert.False(model.HasSearched);
        Assert.Empty(model.Authors);
        Assert.Null(fakeObservationService.ReceivedSearchTerm);
    }

    private class FakeAuthorService : IAuthorService
    {
        public string ReceivedSearchTerm;
        List<AuthorDto> authors =
            [
                new AuthorDto
                {
                    Id = "author-1",
                    Name = "Emil"
                }
            ];
       
        

        public int RequestedPublicPage { get; private set; }

        public string RequestedAuthor { get; private set; }

        public int RequestedPage { get; private set; }
        public int RequestedTaxon { get; private set; }



        public Task<AuthorDto?> GetAuthor(string authorId)
        {
            return Task.FromResult(new AuthorDto {Id = authorId});
        }

        public Task ForgetUser(string authorId, bool keepObservations)
        {
            return Task.CompletedTask;
        }

        public Task<List<AuthorDto?>> GetAuthorsFromSearch(string search)
        {
            ReceivedSearchTerm = search;
            return Task.FromResult(authors);
        }
    }
}