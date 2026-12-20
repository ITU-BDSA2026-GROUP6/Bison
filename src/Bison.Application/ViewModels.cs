namespace Bison.Application.ViewModels;
/// <summary>An observation as shown on a page. The timestamp is formatted and the picture is a data URI.</summary>
public record ObservationViewModel(int ObservationId, string Author, string Message, string Timestamp, string? VernacularName, string? PictureSrc = null, int Likes = 0, int Dislikes = 0, string? License = null);
public record CommentViewModel(string Author, string Message, string Timestamp);
public record ProposalViewModel(string Author, string Message, string Timestamp, string? TaxonName);
public record TaxonViewModel(int TaxonId, string? VernacularName);
public record PersonalObservationViewModel(string Text, string Timestamp, string? VernacularName, string? PictureSrc);
public record PersonalCommentViewModel(string Message, string Timestamp);
public record PersonalProposalViewModel(string Message, string Timestamp, string? VernacularName, int ObservationId);
public record PersonalLikeViewModel(string PostText, bool IsLike);
/// <summary>The data shown on the user data page: the user's posts, comments, proposals and likes.</summary>
public record PersonalDataViewModel(
    string UserId,
    string? Username,
    string Email,
    IReadOnlyList<PersonalObservationViewModel> Posts,
    IReadOnlyList<PersonalCommentViewModel> Comments,
    IReadOnlyList<PersonalProposalViewModel> Proposals,
    IReadOnlyList<PersonalLikeViewModel> Likes
);