using Bison.Domain.Models;


/// <summary>All data stored about one user. Used for the user data page.</summary>
public record PersonalData
(
    string UserId,
    string? Username,
    string Email,
    IReadOnlyList<Observation> Posts,
    IReadOnlyList<Comment> Comments,
    IReadOnlyList<Proposal> Proposals,
    IReadOnlyList<Like> Likes
);
/// <summary>Data access for posts. <c>PostRepository</c> in Bison.Infrastructure implements it.</summary>
public interface IPostRepository
{
    /// <summary>Returns one page of observations. Page numbers start at 1.</summary>
    List<Observation> GetObservations(int pageSize, int page);
    List<Observation> GetObservationsByAuthor(string authorName, int pageSize, int page);
    List<Observation> GetObservationsByTaxon(int taxonId, int pageSize, int page);

    PersonalData? GetPersonalData(string userId);
    int GetObservationCount();
    int GetObservationCountByAuthor(string authorName);
    int GetObservationCountByTaxon(int taxonId);

    Observation? GetObservationById(int id); // inkl. Comments og Proposals

    List<Comment> GetCommentsForObservation(int observationId);
    List<Proposal> GetProposalsForObservation(int observationId);

    void AddObservation(string userId, string text, int? taxonId = null, Picture? picture = null);

    void AddComment(string userId, int observationId, string text);
    void AddProposal(string userId, int observationId, int taxonId, string text);
    /// <summary>Adds a like or dislike. The same value again removes it, and the opposite value switches it.</summary>
    void Like(string userId, int postId, bool isLike);

    List<Taxon> GetTaxons();
    /// <summary>
    /// Removes the user's comments, proposals and likes and clears the account data.
    /// If <paramref name="keepObservations"/> is true, the observations stay under the user "deleted-user". Otherwise they are deleted.
    /// </summary>
    Task ForgetUserAsync(string userId, bool keepObservations);
}
