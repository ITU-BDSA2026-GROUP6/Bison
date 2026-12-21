using Microsoft.AspNetCore.Identity;

namespace Bison.Domain.Models;

/// <summary>A registered user. 
/// Extends the Identity user with the posts the user has written.</summary>
public class Author : IdentityUser
{
    public ICollection<Post> Posts { get; set; } = new List<Post>();
}
