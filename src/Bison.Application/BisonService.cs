using Bison.Domain.Models;
public record ObservationViewModel(int ObservationId, string Author, string Message, string Timestamp, string? VernacularName, string? PictureSrc = null, int Likes = 0, int Dislikes = 0, string? License = null);
public record CommentViewModel(string Author, string Message, string Timestamp);
public record ProposalViewModel(string Author, string Message, string Timestamp, string? TaxonName);


public class ObservationService : IObservationService
{
    private const string DateFormat = "MM/dd/yy H:mm:ss";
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

    public List<Taxon> GetTaxons()
    {
        return _repo.GetTaxons();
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

        public PersonalData? GetPersonalData(string userId)
    {
        return _repo.GetPersonalData(userId);
    }

    public async Task ForgetUserAsync(string userId, bool keepObservations)
    {
        await _repo.ForgetUserAsync(userId, keepObservations);
    }

    private static ObservationViewModel ToViewModel(Observation o) =>
        new(o.PostId, o.Author.UserName!, o.Text, o.TimeStamp.ToString(DateFormat), o.Taxon?.VernacularName,
            o.Picture is null ? null : $"data:{o.Picture.ContentType};base64,{Convert.ToBase64String(o.Picture.Data)}", o.Likes.Count(v => v.IsLike), o.Likes.Count(v => !v.IsLike),
            o.Picture?.License);
}