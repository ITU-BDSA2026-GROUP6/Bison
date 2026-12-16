using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Bison.E2ETests;

public class ObservationDetailsTests : BisonPageTest
{
    public ObservationDetailsTests(AppFixture app) : base(app) { }

    private ILocator CommentInput => Page.Locator("input[name='CommentText']");
    private ILocator ProposalInput => Page.Locator("input[name='ProposalText']");
    private ILocator ProposeButton => Page.GetByRole(AriaRole.Button, new() { Name = "Propose" });

    // Makes a fresh observation and opens its details page, so each test has its own.
    private async Task OpenOwnObservationAsync(string message)
    {
        await CreateObservationAsync(message);
        await Page.GetByRole(AriaRole.Link, new() { Name = message }).ClickAsync();
        await Expect(Page).ToHaveURLAsync(new Regex(@"/ob/\d+$"));
    }

    [Fact]
    public async Task ClickingObservation_OpensItsDetails()
    {
        await Page.GotoAsync($"{BaseUrl}/obs");
        var first = ObservationItems.First;
        var author = await first.Locator(".observation-author a").InnerTextAsync();
        var messageLink = first.Locator(".observation-message a");
        var message = await messageLink.InnerTextAsync();

        await messageLink.ClickAsync();

        await Expect(Page).ToHaveURLAsync(new Regex(@"/ob/\d+$"));
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Observation", Exact = true })).ToBeVisibleAsync();
        await Expect(Page.GetByText(author, new() { Exact = true }).First).ToBeVisibleAsync();
        await Expect(Page.GetByText(message, new() { Exact = true }).First).ToBeVisibleAsync();
    }

    [Fact]
    public async Task LoggedInUser_CanComment()
    {
        var email = await RegisterAndLoginAsync();
        await OpenOwnObservationAsync(Unique("Comment on me"));
        var comment = Unique("Nice find");

        await CommentInput.FillAsync(comment);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Share" }).ClickAsync();

        var shown = Page.Locator("p", new() { HasText = comment });
        await Expect(shown).ToHaveTextAsync($"{email}: {comment}");
    }

    [Fact]
    public async Task LoggedInUser_CanProposeTaxon()
    {
        var email = await RegisterAndLoginAsync();
        await OpenOwnObservationAsync(Unique("What is this bird?"));
        var reason = Unique("Grey with a long neck");

        await ProposalInput.FillAsync(reason);
        await Page.Locator("select[name='SelectedTaxonId']").SelectOptionAsync(new SelectOptionValue { Label = "Fiskehejre" });
        await ProposeButton.ClickAsync();

        var shown = Page.Locator("p", new() { HasText = reason });
        await Expect(shown).ToHaveTextAsync($"{email} proposed Fiskehejre: {reason}");
    }

    [Fact]
    public async Task Anonymous_CannotCommentOrPropose()
    {
        await Page.GotoAsync($"{BaseUrl}/obs");
        await ObservationItems.First.Locator(".observation-message a").ClickAsync();
        await Expect(Page).ToHaveURLAsync(new Regex(@"/ob/\d+$"));

        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Comments" })).ToBeVisibleAsync();
        await Expect(CommentInput).ToHaveCountAsync(0);
        await Expect(ProposalInput).ToHaveCountAsync(0);
        await Expect(ProposeButton).ToHaveCountAsync(0);
    }
}
