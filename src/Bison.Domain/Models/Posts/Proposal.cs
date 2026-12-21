namespace Bison.Domain.Models;

/// <summary>A suggestion that an observation shows a different taxon.</summary>
public class Proposal : Post
{
    public int ObservationId { get; set; }
    public Observation Observation { get; set; } = null!;

    public int TaxonId { get; set; }
    public Taxon Taxon { get; set; } = null!;
}