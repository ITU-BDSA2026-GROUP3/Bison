using Bison.infrastructure.DTOs;
using Bison.infrastructure.Repositories;

namespace Bison.Razor.Tests;

[Collection("Sequential Tests")]
public class AuthorServiceUnitTests : IDisposable
{
    IAuthorService service;
    IPostRepository _postRepository;
    IAuthorRepository _authorRepository;

    public AuthorServiceUnitTests()
    {
        _postRepository = new FakePostRepository();
        _authorRepository = new FakeAuthorRepository();

        service = new AuthorService(_postRepository, _authorRepository);
    }

    [Fact]
    public async Task GetAuthorFromId()
    {
        //arrange
        var author1 = new AuthorDto() { Id = "1", Name = "Villads", Email = "Villads@mail.com" };
        var author2 = new AuthorDto() { Id = "2", Name = "Jollads", Email = "Jollads@mail.com" };
        var author3 = new AuthorDto() { Id = "3", Name = "Jonas", Email = "Jonas@mail.com" };
        var author4 = new AuthorDto() { Id = "4", Name = "Jonass", Email = "Jonass@mail.com" }; // evil Jonas
        await _authorRepository.CreateAuthors(new List<AuthorDto> { author1, author2, author3, author4 });

        //act
        AuthorDto result = await service.GetAuthor(author1.Id);

        //assert
        Assert.Equal(author1.Name, result.Name);
    }

    [Fact]
    public async Task GetAuthorFromInvalidId()
    {
        var author1 = new AuthorDto() { Id = "1", Name = "Villads", Email = "Villads@mail.com" };
        var author2 = new AuthorDto() { Id = "2", Name = "Jollads", Email = "Jollads@mail.com" };
        var author3 = new AuthorDto() { Id = "3", Name = "Jonas", Email = "Jonas@mail.com" };
        var author4 = new AuthorDto() { Id = "4", Name = "Jonass", Email = "Jonass@mail.com" }; // evil Jonas
        await _authorRepository.CreateAuthors(new List<AuthorDto> { author1, author2, author3, author4 });

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.GetAuthor("LUPPABA!"));
    }

    [Fact]
    public async void GetAuthorsFromSearch()
    {
        //arrange
        var author1 = new AuthorDto() { Id = "1", Name = "Villads", Email = "Villads@mail.com" };
        var author2 = new AuthorDto() { Id = "2", Name = "Jollads", Email = "Jollads@mail.com" };
        var author3 = new AuthorDto() { Id = "3", Name = "Jonas", Email = "Jonas@mail.com" };
        var author4 = new AuthorDto() { Id = "4", Name = "Jonass", Email = "Jonass@mail.com" }; // evil Jonas
        await _authorRepository.CreateAuthors(new List<AuthorDto> { author1, author2, author3, author4 });

        //act
        List<AuthorDto> result = await service.GetAuthorsFromSearch(author1.Name);

        //assert
        Assert.Single(result);
        Assert.Equal(author1.Id, result.First().Id);
    }

    [Fact]
    public async void GetMultipleFromSearch()
    {
        //arrange
        var author1 = new AuthorDto() { Id = "1", Name = "Villads", Email = "Villads@mail.com" };
        var author2 = new AuthorDto() { Id = "2", Name = "Jollads", Email = "Jollads@mail.com" };
        var author3 = new AuthorDto() { Id = "3", Name = "Jonas", Email = "Jonas@mail.com" };
        var author4 = new AuthorDto() { Id = "4", Name = "Jonass", Email = "Jonass@mail.com" }; // evil Jonas
        await _authorRepository.CreateAuthors(new List<AuthorDto> { author1, author2, author3, author4 });

        //act
        List<AuthorDto> result = await service.GetAuthorsFromSearch("Jonas");

        //assert
        Assert.Equal(2, result.Count);
        Assert.Single(result.Where(author => author.Id == author3.Id));
        Assert.Single(result.Where(author => author.Id == author4.Id));
    }

    [Fact]
    public async void ForgetUser()
    {
        //arrange
        var author1 = new AuthorDto() { Id = "Author-1", Name = "Villads", Email = "Villads@mail.com" };
        var author2 = new AuthorDto() { Id = "Author-2", Name = "Jollads", Email = "Jollads@mail.com" };
        var author3 = new AuthorDto() { Id = "Author-3", Name = "Jonas", Email = "Jonas@mail.com" };
        await _authorRepository.CreateAuthors(new List<AuthorDto> { author1, author2, author3 });


        var obs1 = new ObservationDto() { Id = 1, AuthorId = "Author-1", AuthorName = "Villads", Text = "I saw this thing at my home address at..." };
        var obs2 = new ObservationDto() { Id = 2, AuthorId = "Author-1", AuthorName = "Villads", Text = "I saw a blurred shape" };
        var obs3 = new ObservationDto() { Id = 3, AuthorId = "Author-2", AuthorName = "Jollads", Text = "My name is Jollads king of kings look on my works ye Mighty and despair!" };
        await _postRepository.CreateObservations(new List<ObservationDto> { obs1, obs2, obs3 });

        var comment1 = new CommentDto() { obsId = 2, AuthorId = "Author-3", AuthorName = "Jonas", Text = "Get better glasses" };
        var comment2 = new CommentDto() { obsId = 3, AuthorId = "Author-1", AuthorName = "Villads", Text = "I would, but i can't see" };
        await _postRepository.CreateComments(new List<CommentDto> { comment1, comment2 });

        var proposal = new ProposalDto() { obsId = 3, AuthorId = "Author-1", AuthorName = "Villads", Text = "Looks like a Test, not a king", TaxonId = 1, TaxonName = "Test Taxon" };
        await _postRepository.CreateProposals(new List<ProposalDto> { proposal });

        //act
        await service.ForgetUser(author1.Id, false);

        //assert
        List<AuthorDto> list = await service.GetAuthorsFromSearch(author1.Name);
        Assert.Empty(list);
        Assert.Single(await _postRepository.ReadAllObservations());
        Assert.Empty(await _postRepository.ReadCommentsFromObs(3));
        Assert.Empty(await _postRepository.ReadProposalsFromObs(3));
    }

    [Fact]
    public async void ForgetUser_keep_posts()
    {
        //arrange
        var author1 = new AuthorDto() { Id = "Author-1", Name = "Villads", Email = "Villads@mail.com" };
        var author2 = new AuthorDto() { Id = "Author-2", Name = "Jollads", Email = "Jollads@mail.com" };
        var author3 = new AuthorDto() { Id = "Author-3", Name = "Jonas", Email = "Jonas@mail.com" };
        await _authorRepository.CreateAuthors(new List<AuthorDto> {author1,author2,author3});


        var obs1 = new ObservationDto() { Id = 1, AuthorId = "Author-1", AuthorName = "Villads", Text = "I saw this thing at my home address at..." };
        var obs2 = new ObservationDto() { Id = 2, AuthorId = "Author-1", AuthorName = "Villads", Text = "I saw a blurred shape"};
        var obs3 = new ObservationDto() { Id = 3, AuthorId = "Author-2", AuthorName = "Jollads", Text = "My name is Jollads king of kings look on my works ye Mighty and despair!" };
        await _postRepository.CreateObservations(new List<ObservationDto> { obs1, obs2, obs3 });

        var comment1 = new CommentDto() { obsId = 2, AuthorId = "Author-3", AuthorName = "Jonas", Text = "Get better glasses" };
        var comment2 = new CommentDto() { obsId = 3, AuthorId = "Author-1", AuthorName = "Villads", Text = "I would, but i can't see" };
        await _postRepository.CreateComments(new List<CommentDto> { comment1, comment2 });

        var proposal = new ProposalDto() { obsId = 3, AuthorId = "Author-1", AuthorName = "Villads", Text = "Looks like a Test, not a king", TaxonId = 1, TaxonName = "Test Taxon" };
        await _postRepository.CreateProposals(new List<ProposalDto> { proposal });

        //act
        await service.ForgetUser(author1.Id, true);

        //assert
        List<AuthorDto> list = await service.GetAuthorsFromSearch(author1.Name);
        Assert.Empty(list);
        var observations = await _postRepository.ReadAllObservations();
        Assert.Equal(3, observations.Count);
        Assert.Single(await _postRepository.ReadCommentsFromObs(2));
        Assert.Single(await _postRepository.ReadProposalsFromObs(3));
    }



    public void Dispose()
    {
        
    }

    //---------------------------- Fake Repository Classes --------------------------------------------------------------------------------------------------------------------------------

    private class FakePostRepository : IPostRepository
    {
        List<ObservationDto> Observations;
        List<CommentDto> Comments;
        List<ProposalDto> Proposals;

        public FakePostRepository()
        {
            Observations = new List<ObservationDto>();
            Comments = new List<CommentDto>();
            Proposals = new List<ProposalDto>();
        }

        public Task<List<int>> CreateObservations(List<ObservationDto> observations)
        {
            foreach(ObservationDto observation in observations)
            {
                Observations.Add(observation);
            }

            return Task.FromResult(new List<int>());
        }

        public Task<ObservationDto?> ReadSingleObservation(int observationID)
        {
            var observation = Observations.FirstOrDefault(o => o.Id == observationID);

            return Task.FromResult(observation);
        }
        public Task<List<ObservationDto>> ReadObservations(string authorID)
        {
            List<ObservationDto> authorvations = new List<ObservationDto>();
            foreach(ObservationDto observation in Observations)
            {
                if(observation.AuthorId == authorID) authorvations.Add(observation);
            }
            return Task.FromResult(authorvations);
        }
        public Task<List<ObservationDto>> ReadAllObservations()
        {
            return Task.FromResult(Observations);
        }   
        public Task HandleForgottenUserPosts(string authorID, bool keepPosts)
        {
            var userObservations = Observations.Where(o => o.AuthorId == authorID).ToArray();
            foreach (var observation in userObservations)
            {
                if (keepPosts)
                {
                    observation.AuthorName = null;
                    observation.AuthorId = null;
                }
                else
                {
                    Observations.Remove(observation);
                }
            }
            var userComments = Comments.Where(com => com.AuthorId == authorID).ToArray();
            foreach (var comment in userComments)
            {
                if (keepPosts)
                {
                    comment.AuthorName = null;
                    comment.AuthorId = null;
                }
                else
                {
                    Comments.Remove(comment);
                }
            }
            var userProposals = Proposals.Where(prop => prop.AuthorId == authorID).ToArray();
            foreach (var proposal in userProposals)
            {
                if (keepPosts)
                {
                    proposal.AuthorName = null;
                    proposal.AuthorId = null;
                }
                else
                {
                    Proposals.Remove(proposal);
                }
            }

            return Task.CompletedTask;
        }

        public Task<List<int>> CreateComments(List<CommentDto> comments)
        {
            foreach(CommentDto comment in comments)
            {
                Comments.Add(comment);
            }

            return Task.FromResult(new List<int>());
        }
        public Task<List<CommentDto>> ReadCommentsFromObs(int obsID)
        {
            List<CommentDto> comments = new List<CommentDto>();
            foreach(CommentDto comment in Comments)
            {
                if(comment.obsId == obsID) comments.Add(comment);
            }
            return Task.FromResult(comments);
        }
        public Task<List<CommentDto>> ReadCommentsFromAuthor(string authorID)
        {
            List<CommentDto> comments = new List<CommentDto>();
            foreach (CommentDto comment in Comments)
            {
                if (comment.AuthorId == authorID)
                    comments.Add(comment);
            }
            return Task.FromResult(comments);
        }
        public Task<List<int>> CreateProposals(List<ProposalDto> proposals)
        {
            foreach(ProposalDto proposal in proposals)
            {
                Proposals.Add(proposal);
            }

            return Task.FromResult(new List<int>());
        }
        public Task<List<ProposalDto>> ReadProposalsFromObs(int obsID)
        {
            List<ProposalDto> proposals = new List<ProposalDto>();
            foreach(ProposalDto proposal in Proposals)
            {
                if(proposal.obsId == obsID) proposals.Add(proposal);
            }
            return Task.FromResult(proposals);
        }
        public Task<List<ProposalDto>> ReadProposalsFromAuthor(string authorID)
        {
            List<ProposalDto> proposals = new List<ProposalDto>();
            foreach (ProposalDto proposal in Proposals)
            {
                if (proposal.AuthorId == authorID)
                    proposals.Add(proposal);
            }
            return Task.FromResult(proposals);
        }

        public Task<List<ObservationDto>> ReadObservationsFromTaxon(int taxonID)
        {
            throw new NotImplementedException();
        }
    }

    private class FakeAuthorRepository : IAuthorRepository
    {
        List<AuthorDto> Authors;

        public FakeAuthorRepository()
        {
            Authors = new List<AuthorDto>();
        }

        public Task<List<string>> CreateAuthors(List<AuthorDto> authors)
        {
            foreach(AuthorDto author in authors)
            {
                Authors.Add(author);
            }

            return Task.FromResult(new List<string>());
        }
        public Task<AuthorDto?> getAuthor(string authorID)
        {
            var author = Authors.FirstOrDefault(o => o.Id == authorID);

            return Task.FromResult(author);
        }
        public Task AnonymizeAuthor(string authorID)
        {
            
            foreach(AuthorDto auth in Authors)
            {
                if (auth.Id == authorID) {
                    auth.Name = "";
                    return Task.FromResult(auth); 
                }
            }
            return Task.CompletedTask;
        }
        public Task<List<AuthorDto>> SearchAuthors(string searchTerm)
        {
            List<AuthorDto> returning = new List<AuthorDto>();
            foreach(AuthorDto author in Authors)
            {
                if (!string.IsNullOrEmpty(searchTerm) && author.Name.Contains(searchTerm)) returning.Add(author);
            }
            return Task.FromResult(returning);
        }
    }

    private class FakeTaxonRepository : ITaxonRepository
    {
        List<TaxonDto> Taxons;

        public FakeTaxonRepository()
        {
            Taxons = new List<TaxonDto>();
        }
        
        public Task<List<int>> CreateTaxons(List<TaxonDto> taxons)
        {
            foreach(TaxonDto taxon in taxons)
            {
                Taxons.Add(taxon);
            }

            return Task.FromResult(new List<int>());
        }
        public Task<TaxonDto?> getTaxon(int taxonId)
        {
            var taxon = Taxons.FirstOrDefault(o => o.Id == taxonId);

            return Task.FromResult(taxon);
        }
        public Task<List<TaxonDto>> getAllTaxons()
        {
            return Task.FromResult(Taxons);
        }
    }
}