using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Bison.E2ETests;

public class AuthTests : BisonPageTest
{
    public AuthTests(AppFixture app) : base(app) { }

    [Fact]
    public async Task NewUser_CanRegisterAndLogIn()
    {
        var email = NewEmail();
        await RegisterAndConfirmAsync(email);
        await LoginAsync(email);

        await Expect(LogoutLink).ToBeVisibleAsync();
        await Expect(LogoutLink).ToHaveTextAsync($"Logout [{email}]");
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "My Observations" })).ToBeVisibleAsync();
    }

    [Fact]
    public async Task User_CanLogOutFromNestedPage_AndLogBackIn()
    {
        var email = await RegisterAndLoginAsync();

        // Log out from a nested page, so a relative logout link would be caught.
        await Page.GotoAsync($"{BaseUrl}/obs/{Uri.EscapeDataString(email)}");
        await LogoutLink.ClickAsync();
        await Expect(Page).ToHaveURLAsync(new Regex("/Identity/Account/Logout"));
        await Page.GetByRole(AriaRole.Button, new() { Name = "Click here to Logout" }).ClickAsync();

        await Page.GotoAsync($"{BaseUrl}/obs");
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "Login", Exact = true })).ToBeVisibleAsync();
        await Expect(LogoutLink).ToHaveCountAsync(0);

        await LoginAsync(email);
        await Expect(LogoutLink).ToHaveTextAsync($"Logout [{email}]");
    }

    [Fact]
    public async Task WrongPassword_ShowsError_AndStaysLoggedOut()
    {
        var email = NewEmail();
        await RegisterAndConfirmAsync(email);

        await LoginAsync(email, "not-the-password");

        await Expect(Page.GetByText("Invalid login attempt.")).ToBeVisibleAsync();
        await Expect(Page).ToHaveURLAsync(new Regex("/Identity/Account/Login"));
        await Expect(LogoutLink).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task Anonymous_NewObservation_RedirectsToLogin_ThenBackAfterLogin()
    {
        var email = NewEmail();
        await RegisterAndConfirmAsync(email);

        await Page.GotoAsync($"{BaseUrl}/obs");
        await Page.GetByRole(AriaRole.Link, new() { Name = "New Observation" }).ClickAsync();
        await Expect(Page).ToHaveURLAsync(new Regex("/Identity/Account/Login\\?ReturnUrl=%2FObserve"));

        await SubmitLoginFormAsync(email);

        await Expect(Page).ToHaveURLAsync(new Regex("/Observe$"));
        await Expect(Page.GetByRole(AriaRole.Button, new() { Name = "Share" })).ToBeVisibleAsync();
    }

    [Fact]
    public async Task Anonymous_ChangeUsername_RedirectsToLogin_ThenBackAfterLogin()
    {
        var email = NewEmail();
        await RegisterAndConfirmAsync(email);

        await Page.GotoAsync($"{BaseUrl}/Account/Username");
        await Expect(Page).ToHaveURLAsync(new Regex("/Identity/Account/Login\\?ReturnUrl=%2FAccount%2FUsername"));

        await SubmitLoginFormAsync(email);

        await Expect(Page).ToHaveURLAsync(new Regex("/Account/Username$"));
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Change username" })).ToBeVisibleAsync();
    }
}
