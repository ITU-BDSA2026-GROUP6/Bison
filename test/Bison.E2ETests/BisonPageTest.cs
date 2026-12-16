using System.Text.RegularExpressions;
using Microsoft.Playwright;
using Microsoft.Playwright.Xunit;

namespace Bison.E2ETests;

// All E2E test classes share one running app (and one database), and run one class at a time.
[CollectionDefinition(Name)]
public class AppCollection : ICollectionFixture<AppFixture>
{
    public const string Name = "Bison app";
}

// Base class for the E2E tests: knows where the app runs and how to get a logged-in user.
// Every test makes its own user, so tests never depend on each other's data.
[Collection(AppCollection.Name)]
public abstract class BisonPageTest : PageTest
{
    protected const string Password = "password123";

    protected string BaseUrl { get; }

    protected BisonPageTest(AppFixture app) => BaseUrl = app.BaseUrl;

    protected static string NewEmail() => $"e2e-{Guid.NewGuid():N}@test.local";

    // A unique string to find again on a page, e.g. an observation message.
    protected static string Unique(string prefix) => $"{prefix} {Guid.NewGuid():N}";

    protected async Task RegisterAndConfirmAsync(string email)
    {
        await Page.GotoAsync($"{BaseUrl}/Identity/Account/Register");
        await Page.GetByLabel("Email").FillAsync(email);
        await Page.GetByLabel("Password", new() { Exact = true }).FillAsync(Password);
        await Page.GetByLabel("Confirm Password").FillAsync(Password);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Register" }).ClickAsync();

        // RequireConfirmedAccount = true, and with no email sender the app shows a confirm link instead.
        await Page.GetByRole(AriaRole.Link, new() { Name = "Click here to confirm your account" }).ClickAsync();
    }

    // Fills in the login form on the current page, so a ReturnUrl in the address is kept.
    protected async Task SubmitLoginFormAsync(string email, string password = Password)
    {
        await Page.GetByLabel("Email").FillAsync(email);
        await Page.GetByLabel("Password", new() { Exact = true }).FillAsync(password);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Log in" }).ClickAsync();
    }

    protected async Task LoginAsync(string email, string password = Password)
    {
        await Page.GotoAsync($"{BaseUrl}/Identity/Account/Login");
        await SubmitLoginFormAsync(email, password);
    }

    // Registers a brand new user, logs in and returns its email (which is also its username).
    protected async Task<string> RegisterAndLoginAsync()
    {
        var email = NewEmail();
        await RegisterAndConfirmAsync(email);
        await LoginAsync(email);
        await Expect(LogoutLink).ToBeVisibleAsync();
        return email;
    }

    protected async Task CreateObservationAsync(string message, string? taxon = null)
    {
        await Page.GotoAsync($"{BaseUrl}/Observe");
        await Page.GetByLabel("Message").FillAsync(message);
        if (taxon is not null)
            await Page.GetByLabel("Taxon").SelectOptionAsync(new SelectOptionValue { Label = taxon });
        await Page.GetByRole(AriaRole.Button, new() { Name = "Share" }).ClickAsync();
        await Expect(Page).ToHaveURLAsync(new Regex("/obs$"));
    }

    protected ILocator LogoutLink => Page.GetByRole(AriaRole.Link, new() { NameRegex = new Regex("^Logout") });

    protected ILocator ObservationItems => Page.Locator("#messagelist > li");
}
