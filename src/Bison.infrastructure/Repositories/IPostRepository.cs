using Bison.infrastructure.DTOs;


namespace Bison.infrastructure.Repositories
{
    public interface IPostRepository
    {
        /// <summary>
        /// adds observations to the database from a list of observations
        /// </summary>
        /// <param name="observations"></param>
        /// <returns>ids from observations made</returns>
        /// <remarks>Please be aware that if the DTO AuthorName or TaxonName does not exist, they will be saved as null</remarks>
        public Task<List<int>> CreateObservations(List<ObservationDto> observations);

        /// <summary>
        /// gets a single observation from ID
        /// </summary>
        /// <param name="observationID"></param>
        /// <returns>the observation from id if i exists</returns>
        public Task<ObservationDto?> ReadSingleObservation(int observationID);

        /// <summary>
        /// reads observations from authorID
        /// </summary>
        /// <param name="authorID"></param>
        /// <returns>List of observations from author</returns>
        public Task<List<ObservationDto>> ReadObservations(string authorID);

        /// <summary>
        /// Gets observations on Taxon
        /// </summary>
        /// <param name="taxonID"></param>
        /// <returns>List of observation</returns>
        public Task<List<ObservationDto>> ReadObservationsFromTaxon(int taxonID);

        /// <summary>
        /// reads ALL observations made
        /// </summary>
        /// <returns>List of all observations made</returns>
        public Task<List<ObservationDto>> ReadAllObservations();

        /// <summary>
        /// deletes all posts made by author if keepPosts is true
        /// </summary>
        /// <param name="authorID"></param>
        /// <param name="keepPosts"></param>
        /// <returns></returns>
        public Task HandleForgottenUserPosts(string authorID, bool keepPosts);

        /// <summary>
        /// creates comments from a list of comments
        /// </summary>
        /// <param name="comments"></param>
        /// <returns>the IDs of the comments made</returns>
        public Task<List<int>> CreateComments(List<CommentDto> comments);

        /// <summary>
        /// gets all comments on a observation
        /// </summary>
        /// <param name="obsID"></param>
        /// <returns>List of comments on observation</returns>
        public Task<List<CommentDto>> ReadCommentsFromObs(int obsID);

        /// <summary>
        /// reads comments made by author
        /// </summary>
        /// <param name="authorID"></param>
        /// <returns>list of comments from author</returns>
        public Task<List<CommentDto>> ReadCommentsFromAuthor(string authorId);

        /// <summary>
        /// creates proposals from a list of proposals
        /// </summary>
        /// <param name="proposals"></param>
        /// <returns>IDs from created proposals</returns>
        public Task<List<int>> CreateProposals(List<ProposalDto> proposals);

        /// <summary>
        /// reads proposals on observation ID
        /// </summary>
        /// <param name="obsID"></param>
        /// <returns>List of proposals on observation</returns>
        public Task<List<ProposalDto>> ReadProposalsFromObs(int obsID);

        /// <summary>
        /// reads proposals made by author from ID
        /// </summary>
        /// <param name="authorID"></param>
        /// <returns>List of Proposals</returns>
        public Task<List<ProposalDto>> ReadProposalsFromAuthor(string authorID);
    }
}
