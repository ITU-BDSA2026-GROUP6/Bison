using Bison.Domain.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
/// <summary>The database context. Adds the posts and taxa to the Identity tables.</summary>
public class BisonDbContext : IdentityDbContext<Author>
{
    public DbSet<Post> Posts { get; set; }
    public DbSet<Observation> Observations { get; set; }
    public DbSet<Comment> Comments { get; set; }
    public DbSet<Proposal> Proposals { get; set; }
    public DbSet<Taxon> Taxons { get; set; }
    public DbSet<Author> Authors { get; set; }

    public DbSet<Like> Likes { get; set;}

    public BisonDbContext(DbContextOptions<BisonDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        // A tabel pr class tabel
        modelBuilder.Entity<Post>().UseTptMappingStrategy();

        modelBuilder.Entity<Post>()
            .HasOne(p => p.Author)
            .WithMany(a => a.Posts)
            .HasForeignKey(p => p.AuthorId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Like>()
            .HasKey(l => new {l.PostId, l.AuthorId});
    }
}
