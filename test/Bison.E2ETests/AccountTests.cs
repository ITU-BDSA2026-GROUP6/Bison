using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Bison.E2ETests;

public class AccountTests : BisonPageTest
{
    public AccountTests(AppFixture app) : base(app) { }

    // Usernames may only hold letters, digits, '_' and '-', and be 3-30 characters.
    private static string NewUsername() => $"e2e_{Guid.NewGuid():N}"[..20];

    private async Task ChangeUsernameAsync(string username)
    {
        await Page.GetByRole(AriaRole.Link, new() { Name = "Change username" }).ClickAsync();
        await Page.GetByLabel("Username").FillAsync(username);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Save username" }).ClickAsync();
    }

    [Fact]
    public async Task ChangeUsername_ShowsNewNameEverywhere()
    {
        await RegisterAndLoginAsync();
        var message = Unique("Posted before renaming");
        await CreateObservationAsync(message);
        var username = NewUsername();

        await ChangeUsernameAsync(username);

        await Expect(Page.GetByRole(AriaRole.Status)).ToHaveTextAsync("Your username has been updated.");
        await Expect(LogoutLink).ToHaveTextAsync($"Logout [{username}]");

        await Page.GetByRole(AriaRole.Link, new() { Name = "My Observations" }).ClickAsync();
        await Expect(Page).ToHaveURLAsync(new Regex($"/obs/{username}$"));
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = $"{username}'s Observations" })).ToBeVisibleAsync();
        var item = ObservationItems.Filter(new() { HasText = message });
        await Expect(item.Locator(".observation-author")).ToHaveTextAsync(username);
    }

    [Fact]
    public async Task TakenUsername_ShowsError()
    {
        var taken = NewUsername();
        await RegisterAndLoginAsync();
        await ChangeUsernameAsync(taken);
        await Expect(Page.GetByRole(AriaRole.Status)).ToBeVisibleAsync();

        await Context.ClearCookiesAsync();
        var secondEmail = await RegisterAndLoginAsync();
        await ChangeUsernameAsync(taken);

        await Expect(Page.GetByText(new Regex("already taken")).First).ToBeVisibleAsync();
        await Expect(LogoutLink).ToHaveTextAsync($"Logout [{secondEmail}]");
    }
}
