using Bison.Domain.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Bison.Razor.Tests;

public class ForgetMeTests
{
    private const string UserId = "forget-me-user";

    [Fact]
    public async Task ForgetUserAsync_WhenKeepingObservations_AnonymizesAccountAndPreservesObservations()
    {
        using var database = new TestDatabase();
        var user = new Author
        {
            Id = UserId,
            UserName = "forgetme",
            Email = "forgetme@example.com",
            PhoneNumber = "123456789",
            PasswordHash = "password-hash"
        };
        var observation = new Observation
        {
            Author = user,
            Text = "A bird in the garden",
            TimeStamp = DateTime.UtcNow
        };
        database.Context.AddRange(user, observation);
        await database.Context.SaveChangesAsync();

        await database.Service.ForgetUserAsync(UserId, keepObservations: true);

        var savedUser = await database.Context.Users.SingleAsync(u => u.Id == UserId);
        var savedObservation = await database.Context.Observations
            .Include(o => o.Author)
            .SingleAsync();

        Assert.StartsWith("deleted-", savedUser.UserName);
        Assert.Null(savedUser.Email);
        Assert.Null(savedUser.PhoneNumber);
        Assert.Null(savedUser.PasswordHash);
        Assert.Equal("A bird in the garden", savedObservation.Text);
        Assert.Equal("deleted-user", savedObservation.Author.UserName);
    }

    [Fact]
    public async Task ForgetUserAsync_WhenNotKeepingObservations_DeletesObservations()
    {
        using var database = new TestDatabase();
        var user = new Author
        {
            Id = UserId,
            UserName = "forgetme",
            Email = "forgetme@example.com"
        };
        var observation = new Observation
        {
            Author = user,
            Text = "A bird in the garden",
            TimeStamp = DateTime.UtcNow
        };
        database.Context.AddRange(user, observation);
        await database.Context.SaveChangesAsync();

        await database.Service.ForgetUserAsync(UserId, keepObservations: false);

        Assert.Empty(await database.Context.Observations.ToListAsync());
        var savedUser = await database.Context.Users.SingleAsync(u => u.Id == UserId);
        Assert.Null(savedUser.Email);
        Assert.StartsWith("deleted-", savedUser.UserName);
    }

    [Fact]
    public async Task ForgetUserAsync_WhenUserDoesNotExist_Throws()
    {
        using var database = new TestDatabase();

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => database.Service.ForgetUserAsync(UserId, keepObservations: false));

        Assert.Equal("Account not found.", exception.Message);
    }

    private sealed class TestDatabase : IDisposable
    {
        private readonly SqliteConnection _connection = new("Data Source=:memory:");

        public TestDatabase()
        {
            _connection.Open();
            var options = new DbContextOptionsBuilder<BisonDbContext>()
                .UseSqlite(_connection)
                .Options;
            Context = new BisonDbContext(options);
            Context.Database.EnsureCreated();
            Service = new ObservationService(new PostRepository(Context));
        }

        public BisonDbContext Context { get; }
        public ObservationService Service { get; }

        public void Dispose()
        {
            Context.Dispose();
            _connection.Dispose();
        }
    }
}