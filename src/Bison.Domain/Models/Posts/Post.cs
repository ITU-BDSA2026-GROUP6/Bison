namespace Bison.Domain.Models;

/// <summary>Base class for what a user writes: observations, comments and proposals.</summary>
public abstract class Post
{
    public int PostId { get; set; }
    public string AuthorId { get; set; } = string.Empty;
    public Author Author { get; set; } = null!;
    public string Text { get; set; } = string.Empty;
    public DateTime TimeStamp { get; set; }
    public ICollection<Like> Likes {get; set;} = new List <Like>();
}
