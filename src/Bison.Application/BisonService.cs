using Bison.Domain.Models;
using Bison.Application.ViewModels;

/// <summary>Implements <see cref="IObservationService"/> on top of <see cref="IPostRepository"/>. Converts domain objects to view models.</summary>
public class ObservationService : IObservationService
{
    private const string DateFormat = "MM/dd/yy H:mm:ss";
    /// <summary>Number of observations on one page.</summary>
    public const int stdPageSize = 32;
    private readonly IPostRepository _repo;

    public ObservationService(IPostRepository repo)
    {
        _repo = repo;
    }

    public List<ObservationViewModel> GetObservations(int page)
    {
        return GetObservations(stdPageSize, page);
    }
    public List<ObservationViewModel> GetObservations(int pageSize, int page = 1)
    {
        return _repo.GetObservations(pageSize, page).Select(ToViewModel).ToList();
    }


    public List<ObservationViewModel> GetObservationsFromAuthor(string author, int page)
    {
        return GetObservationsFromAuthor(author,stdPageSize,page);
    }
    public List<ObservationViewModel> GetObservationsFromAuthor(string author, int pageSize, int page = 1)
    {
        return _repo.GetObservationsByAuthor(author, pageSize, page).Select(ToViewModel).ToList();
    }

    public int GetObservationCount() => _repo.GetObservationCount();

    public int GetObservationCountFromAuthor(string author) => _repo.GetObservationCountByAuthor(author);

    public List<CommentViewModel> GetCommentsForObservation(int observationId)
    {
        return _repo.GetCommentsForObservation(observationId)
            .Select(c => new CommentViewModel(c.Author.UserName!, c.Text, c.TimeStamp.ToString(DateFormat)))
            .ToList();
    }

    public List<ProposalViewModel> GetProposalsForObservation(int observationId)
    {
        return _repo.GetProposalsForObservation(observationId)
            .Select(p => new ProposalViewModel(p.Author.UserName!, p.Text, p.TimeStamp.ToString(DateFormat), p.Taxon.VernacularName))
            .ToList();
    }

    public void AddObservation(string userId, string text, int? taxonId, Picture? picture = null)
    {
        _repo.AddObservation(userId, text, taxonId, picture);
    }

    public void AddComment(string userId, int observationId, string text)
    {
        _repo.AddComment(userId, observationId, text);
    }

    public void AddProposal(string userId, int observationId, int taxonId, string text)
    {
        _repo.AddProposal(userId, observationId, taxonId, text);
    }

        public void Like(string userId, int postId, bool isLike)
    {
        _repo.Like(userId, postId, isLike);
    }

    public ObservationViewModel? GetObservationById(int id)
    {
        var o = _repo.GetObservationById(id);
        return o is null ? null : ToViewModel(o);
    }

    public List<TaxonViewModel> GetTaxons()
    {
        return _repo.GetTaxons().Select(t => new TaxonViewModel(t.TaxonId, t.VernacularName)).ToList();
    }


    public List<ObservationViewModel> GetObservationsByTaxon(int taxonId, int pageSize, int page = 1)
    {
        return _repo.GetObservationsByTaxon(taxonId, pageSize, page).Select(ToViewModel).ToList();   
    }


    public List<ObservationViewModel> GetObservationsByTaxon(int taxonID, int currentpage)
    {
        return GetObservationsByTaxon(taxonID,stdPageSize,currentpage);
    }
       public int GetObservationCountByTaxon(int taxonId)
    {
        return _repo.GetObservationCountByTaxon(taxonId);    
    }

        public PersonalDataViewModel? GetPersonalData(string userId)
    {
        var data = _repo.GetPersonalData(userId);
        if (data is null) return null;

        return new PersonalDataViewModel(
            data.UserId,
            data.Username,
            data.Email,
            data.Posts.Select(o => new PersonalObservationViewModel(o.Text, o.TimeStamp.ToString(DateFormat), o.Taxon?.VernacularName, o.Picture is null ? null : $"data:{o.Picture.ContentType};base64,{Convert.ToBase64String(o.Picture.Data)}")).ToList(),
            data.Comments.Select(c => new PersonalCommentViewModel(c.Text, c.TimeStamp.ToString(DateFormat))).ToList(),
            data.Proposals.Select(p => new PersonalProposalViewModel(p.Text, p.TimeStamp.ToString(DateFormat), p.Taxon?.VernacularName, p.ObservationId)).ToList(),
            data.Likes.Select(l => new PersonalLikeViewModel(l.Post.Text, l.IsLike)).ToList()
        );
    }

    public async Task ForgetUserAsync(string userId, bool keepObservations)
    {
        await _repo.ForgetUserAsync(userId, keepObservations);
    }

    // Formats the timestamp, counts likes and dislikes and turns the picture into a data URI.
    private static ObservationViewModel ToViewModel(Observation o) =>
        new(o.PostId, o.Author.UserName!, o.Text, o.TimeStamp.ToString(DateFormat), o.Taxon?.VernacularName,
            o.Picture is null ? null : $"data:{o.Picture.ContentType};base64,{Convert.ToBase64String(o.Picture.Data)}", o.Likes.Count(v => v.IsLike), o.Likes.Count(v => !v.IsLike),
            o.Picture?.License);
}