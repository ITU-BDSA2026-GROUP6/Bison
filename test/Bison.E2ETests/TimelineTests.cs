using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Bison.E2ETests;

public class TimelineTests : BisonPageTest
{
    // A seeded author with 51 observations, so their timeline has two pages.
    private const string SeededAuthor = "Jacqualine Gilcoine";

    public TimelineTests(AppFixture app) : base(app) { }

    [Fact]
    public async Task Root_RedirectsToPublicTimeline()
    {
        await Page.GotoAsync(BaseUrl);

        await Expect(Page).ToHaveURLAsync(new Regex("/obs$"));
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Public Timeline" })).ToBeVisibleAsync();
    }

    [Fact]
    public async Task PublicTimeline_ShowsFullPageOfObservations()
    {
        await Page.GotoAsync($"{BaseUrl}/obs");

        await Expect(Page.Locator("#messagelist > li")).ToHaveCountAsync(32);
    }

    [Fact]
    public async Task PublicTimeline_NextAndPreviousNavigateBetweenPages()
    {
        await Page.GotoAsync($"{BaseUrl}/obs");

        await Page.GetByRole(AriaRole.Link, new() { Name = "Next" }).ClickAsync();
        await Expect(Page).ToHaveURLAsync(new Regex(@"[?&]page=2(?:&|$)"));

        await Page.GetByRole(AriaRole.Link, new() { Name = "Previous" }).ClickAsync();
        await Expect(Page).ToHaveURLAsync(new Regex(@"[?&]page=1(?:&|$)"));
    }

    [Fact]
    public async Task ClickingAuthor_ShowsOnlyThatAuthorsObservations()
    {
        await Page.GotoAsync($"{BaseUrl}/obs");
        var authorLink = Page.Locator("#messagelist li strong a").First;
        var author = await authorLink.InnerTextAsync();

        await authorLink.ClickAsync();

        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = $"{author}'s Observations" })).ToBeVisibleAsync();
        var authors = await Page.Locator("#messagelist li strong a").AllInnerTextsAsync();
        Assert.All(authors, a => Assert.Equal(author, a));
    }

    [Fact]
    public async Task TaxonFilter_ShowsOnlyThatTaxon_AndSurvivesPaging()
    {
        await Page.GotoAsync($"{BaseUrl}/obs");
        var filter = Page.Locator("select[name='SelectedTaxonId']");

        await filter.SelectOptionAsync(new SelectOptionValue { Label = "Fiskehejre" });
        await Page.GetByRole(AriaRole.Button, new() { Name = "Filter" }).ClickAsync();
        await Expect(Page).ToHaveURLAsync(new Regex(@"[?&]SelectedTaxonId=26(?:&|$)"));

        await Page.GetByRole(AriaRole.Link, new() { Name = "Next" }).ClickAsync();
        await Expect(Page).ToHaveURLAsync(new Regex(@"[?&]page=2(?:&|$)"));
        await Expect(Page).ToHaveURLAsync(new Regex(@"[?&]SelectedTaxonId=26(?:&|$)"));
        await Expect(filter).ToHaveValueAsync("26");

        // An observation on the filtered page 2 really is a Fiskehejre.
        await ObservationItems.First.Locator(".observation-message a").ClickAsync();
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Taxon" })).ToBeVisibleAsync();
        await Expect(Page.GetByText("Fiskehejre", new() { Exact = true })).ToBeVisibleAsync();
    }

    [Fact]
    public async Task UserTimeline_PaginatesOnlyThatAuthorsObservations()
    {
        await Page.GotoAsync($"{BaseUrl}/obs/{Uri.EscapeDataString(SeededAuthor)}");
        await Expect(ObservationItems).ToHaveCountAsync(32);

        await Page.GetByRole(AriaRole.Link, new() { Name = "Next" }).ClickAsync();

        await Expect(Page).ToHaveURLAsync(new Regex(@"[?&]page=2(?:&|$)"));
        await Expect(ObservationItems).ToHaveCountAsync(51 - 32);
        var authors = await Page.Locator("#messagelist li strong a").AllInnerTextsAsync();
        Assert.All(authors, a => Assert.Equal(SeededAuthor, a));

        await Page.GetByRole(AriaRole.Link, new() { Name = "Previous" }).ClickAsync();
        await Expect(Page).ToHaveURLAsync(new Regex(@"[?&]page=1(?:&|$)"));
    }
}
