namespace Bison.Domain.Models;

/// <summary>A comment on an observation.</summary>
public class Comment : Post
{
    public int ObservationId { get; set; }
    public Observation Observation { get; set; } = null!;
}