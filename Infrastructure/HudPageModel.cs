using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Wikitroid.Infrastructure;

/// <summary>Base page model with flash messages that survive a redirect.</summary>
public abstract class HudPageModel : PageModel
{
    public const string SuccessKey = "Flash.Success";
    public const string ErrorKey = "Flash.Error";

    protected void Flash(string message) => TempData[SuccessKey] = message;

    protected void FlashError(string message) => TempData[ErrorKey] = message;

    protected IActionResult MissingRecord(string what)
    {
        FlashError($"{what} not found. It may already have been deleted.");
        return RedirectToPage("Index");
    }
}
