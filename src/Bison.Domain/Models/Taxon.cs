namespace Bison.Domain.Models;

/// <summary>A species or other group in the taxonomy.
/// Taxa form a tree through Parent and Children.</summary>
public class Taxon
{
    public int TaxonId { get; set; }
    public string dwc_TaxonID { get; set; } = string.Empty;
    public string? VernacularName { get; set; }

    public int? ParentId { get; set; }
    public Taxon? Parent { get; set; }
    public ICollection<Taxon> Children { get; set; } = new List<Taxon>();

    public ICollection<Observation> Observations { get; set; } = new List<Observation>();
    public ICollection<Proposal> Proposals { get; set; } = new List<Proposal>();

    /// <summary>True if <paramref name="ancestor"/> is above this taxon in the tree (a parent, grandparent and so on).</summary>
    public bool isSubTaxon(Taxon ancestor)
{
    var current = Parent;
    while (current != null)
    {
        if (current.TaxonId == ancestor.TaxonId) return true;
        current = current.Parent;
    }
    return false;
}
}