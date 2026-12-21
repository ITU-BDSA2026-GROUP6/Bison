namespace Bison.Domain.Models;

/// <summary>A bird observation with a text, and optionally a taxon and a picture. 
/// Others can comment on it or propose a taxon.</summary>
public class Observation : Post
{
    public int? TaxonId { get; set; }
    public Taxon? Taxon { get; set; }

    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public ICollection<Proposal> Proposals { get; set; } = new List<Proposal>();

    /// <summary>Used by the Dafny-verified taxon filter.</summary>
    public Taxon? getTaxon() => Taxon;
    public int? PictureId { get; set; }
    public Picture? Picture { get; set; }
}