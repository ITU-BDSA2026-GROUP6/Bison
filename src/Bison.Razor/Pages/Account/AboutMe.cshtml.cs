using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication;
using Bison.Application.ViewModels;

namespace Bison.Razor.Pages.Account;

[Authorize]
/// <summary>Shows the data stored about the logged-in user, and lets the user delete the account.</summary>
public class AboutMeModel : PageModel
{
    private readonly IObservationService _service;
    public AboutMeModel(IObservationService service)
    {
        _service = service;
    }

    public PersonalDataViewModel Data {get;private set;} = default!;

    public IActionResult OnGet()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Challenge();
        }

        var data = _service.GetPersonalData(userId);
        if(data is null)
        {
            return NotFound();
        }
        Data = data;
        return Page();
    }

    public async Task<IActionResult> OnPostForgetMeAsync()
    {
        if(!ConfirmForgetMe)
        {
            ModelState.AddModelError(string.Empty, "You must confirm that you want to delete your account.");
            return BadRequest();
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Challenge();
        }

        await _service.ForgetUserAsync(userId, KeepObservations);
        await HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);
        return Redirect("/obs");
    }

    [BindProperty]
    public bool KeepObservations { get; set; }

    [BindProperty]
    public bool ConfirmForgetMe { get; set; }
}
