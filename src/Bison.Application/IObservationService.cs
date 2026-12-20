using Bison.Domain.Models;
using Bison.Application.ViewModels;

/// <summary>What the Razor Pages use to read and write posts. 
/// Returns view models, so the pages do not handle domain objects.</summary>
public interface IObservationService
{
    public List<ObservationViewModel> GetObservations(int page);
    public List<ObservationViewModel> GetObservationsFromAuthor(string author, int page);
    public int GetObservationCount();
    public int GetObservationCountFromAuthor(string author);

    ObservationViewModel? GetObservationById(int id);
    List<CommentViewModel> GetCommentsForObservation(int observationId);
    List<ProposalViewModel> GetProposalsForObservation(int observationId);
    void AddObservation(string userId, string message, int? taxonId = null, Picture? picture = null);

    void AddComment(string userId, int observationId, string text);
    void AddProposal(string userId, int observationId, int taxonId, string text);
    void Like (string userId, int postId, bool isLike);

    public List<TaxonViewModel> GetTaxons();

    public int GetObservationCountByTaxon(int taxonID);

    public List<ObservationViewModel> GetObservationsByTaxon(int taxonID, int currentpage);

    Task ForgetUserAsync(string userId, bool keepObservations);
    PersonalDataViewModel? GetPersonalData(string userId);
}