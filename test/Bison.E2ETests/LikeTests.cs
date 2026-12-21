using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Bison.E2ETests;

public class LikeTests : BisonPageTest
{
    public LikeTests(AppFixture app) : base(app) { }

    private ILocator LikeButton => Page.GetByRole(AriaRole.Button, new() { Name = "Like", Exact = true });
    private ILocator DislikeButton => Page.GetByRole(AriaRole.Button, new() { Name = "Dislike", Exact = true });

    // The buttons show the count after the symbol, for example "👍 1".
    private static Regex Count(string symbol, int count) => new($@"{symbol}\s*{count}$");

    // Makes a fresh observation and opens its details page, so each test starts with no likes.
    private async Task OpenOwnObservationAsync(string message)
    {
        await CreateObservationAsync(message);
        await Page.GetByRole(AriaRole.Link, new() { Name = message }).ClickAsync();
        await Expect(Page).ToHaveURLAsync(new Regex(@"/ob/\d+$"));
    }

    [Fact]
    public async Task LoggedInUser_CanLikeObservation()
    {
        await RegisterAndLoginAsync();
        await OpenOwnObservationAsync(Unique("Like me"));

        await LikeButton.ClickAsync();

        await Expect(LikeButton).ToHaveTextAsync(Count("👍", 1));
        await Expect(DislikeButton).ToHaveTextAsync(Count("👎", 0));
    }

    [Fact]
    public async Task PressingLikeTwice_RemovesTheLike()
    {
        await RegisterAndLoginAsync();
        await OpenOwnObservationAsync(Unique("Like me twice"));

        await LikeButton.ClickAsync();
        await Expect(LikeButton).ToHaveTextAsync(Count("👍", 1));

        await LikeButton.ClickAsync();
        await Expect(LikeButton).ToHaveTextAsync(Count("👍", 0));
    }

    [Fact]
    public async Task Dislike_AfterLike_ReplacesTheLike()
    {
        await RegisterAndLoginAsync();
        await OpenOwnObservationAsync(Unique("Change my mind"));

        await LikeButton.ClickAsync();
        await Expect(LikeButton).ToHaveTextAsync(Count("👍", 1));

        await DislikeButton.ClickAsync();

        await Expect(LikeButton).ToHaveTextAsync(Count("👍", 0));
        await Expect(DislikeButton).ToHaveTextAsync(Count("👎", 1));
    }

    [Fact]
    public async Task Anonymous_Like_RedirectsToLogin_AndSavesNothing()
    {
        await Page.GotoAsync($"{BaseUrl}/obs");
        await ObservationItems.First.Locator(".observation-message a").ClickAsync();
        await Expect(Page).ToHaveURLAsync(new Regex(@"/ob/\d+$"));
        var detailsUrl = Page.Url;
        var before = Regex.Replace(await LikeButton.InnerTextAsync(), @"\s+", " ").Trim();

        await LikeButton.ClickAsync();
        await Expect(Page).ToHaveURLAsync(new Regex("/Identity/Account/Login"));

        await Page.GotoAsync(detailsUrl);
        await Expect(LikeButton).ToHaveTextAsync(before);
    }
}
