using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Bison.E2ETests;

public class ObserveTests : BisonPageTest
{
    public ObserveTests(AppFixture app) : base(app) { }

    // The smallest valid PNG: a 1x1 transparent pixel.
    private static readonly byte[] TinyPng = Convert.FromBase64String(
        "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNkYPhfDwAChwGA60e6kgAAAABJRU5ErkJggg==");

    private Task AttachPictureAsync() =>
        Page.GetByLabel(new Regex("^Picture")).SetInputFilesAsync(new FilePayload
        {
            Name = "bird.png",
            MimeType = "image/png",
            Buffer = TinyPng,
        });

    [Fact]
    public async Task NewObservation_AppearsOnPublicAndOwnTimeline()
    {
        var email = await RegisterAndLoginAsync();
        var message = Unique("Saw a heron");

        await CreateObservationAsync(message, taxon: "Fiskehejre");

        // Newest first, so it is at the top of the public timeline.
        await Expect(ObservationItems.First).ToContainTextAsync(message);
        await Expect(ObservationItems.First).ToContainTextAsync(email);

        await Page.GetByRole(AriaRole.Link, new() { Name = "My Observations" }).ClickAsync();
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = $"{email}'s Observations" })).ToBeVisibleAsync();
        await Expect(ObservationItems.First).ToContainTextAsync(message);
    }

    [Fact]
    public async Task NewObservation_WithPicture_ShowsPictureAndLicenseOnDetails()
    {
        await RegisterAndLoginAsync();
        var message = Unique("Picture of a cormorant");

        await Page.GotoAsync($"{BaseUrl}/Observe");
        await Page.GetByLabel("Message").FillAsync(message);
        await AttachPictureAsync();
        await Page.GetByLabel("License").SelectOptionAsync("CC BY 4.0");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Share" }).ClickAsync();

        await Expect(Page).ToHaveURLAsync(new Regex("/obs$"));
        await Page.GetByRole(AriaRole.Link, new() { Name = message }).ClickAsync();

        await Expect(Page.GetByAltText("Picture of the observed animal")).ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "CC BY 4.0" })).ToBeVisibleAsync();
    }

    [Fact]
    public async Task PictureWithoutLicense_ShowsError_AndCreatesNothing()
    {
        await RegisterAndLoginAsync();
        var message = Unique("No license given");

        await Page.GotoAsync($"{BaseUrl}/Observe");
        await Page.GetByLabel("Message").FillAsync(message);
        await AttachPictureAsync();
        await Page.GetByRole(AriaRole.Button, new() { Name = "Share" }).ClickAsync();

        await Expect(Page.GetByText("Please select a Creative Commons license for the picture.").First).ToBeVisibleAsync();
        await Expect(Page).ToHaveURLAsync(new Regex("/Observe$"));

        await Page.GotoAsync($"{BaseUrl}/obs");
        await Expect(Page.GetByText(message)).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task EmptyMessage_IsNotSubmitted()
    {
        await RegisterAndLoginAsync();

        await Page.GotoAsync($"{BaseUrl}/Observe");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Share" }).ClickAsync();

        // The browser's "required" check stops the form, so we stay on the page.
        await Expect(Page).ToHaveURLAsync(new Regex("/Observe$"));
        var isValid = await Page.GetByLabel("Message").EvaluateAsync<bool>("el => el.checkValidity()");
        Assert.False(isValid);
    }
}
