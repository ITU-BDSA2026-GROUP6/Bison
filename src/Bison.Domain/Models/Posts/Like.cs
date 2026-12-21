namespace Bison.Domain.Models;

/// <summary>A users like or dislike of a post. A user has at most one per post.</summary>
public class Like
{
    public int PostId { get; set; }
    public Post Post { get; set; } = null!;

    public string AuthorId { get; set; } = string.Empty;
    public Author Author { get; set; } = null!;

    /// <summary>True for a like, false for a dislike.</summary>
    public bool IsLike { get; set; }
}