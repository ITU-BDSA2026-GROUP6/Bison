using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Bison.Razor.Pages;

/// <summary>The observations of one user, newest first, one page at a time.</summary>
public class UserTimelineModel : PageModel
{
    private readonly IObservationService _service;
    public List<ObservationViewModel> Observations { get; set; } = [];
    public int CurrentPage { get; private set; }
    public int TotalPages { get; private set; }

    public UserTimelineModel(IObservationService service)
    {
        _service = service;
    }

    public ActionResult OnGet(string author, [FromQuery] int page = 1)
    {
        CurrentPage = Math.Max(page, 1);
        TotalPages = Math.Max(1, (int)Math.Ceiling(
            _service.GetObservationCountFromAuthor(author) / (double)ObservationService.stdPageSize));
        CurrentPage = Math.Min(CurrentPage, TotalPages);
        Observations = _service.GetObservationsFromAuthor(author, CurrentPage);
        return Page();
    }
}
