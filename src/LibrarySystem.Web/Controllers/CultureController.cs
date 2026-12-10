using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;

namespace LibrarySystem.Web.Controllers;

public class CultureController : Controller
{
    private static readonly string[] SupportedCultures =
    [
        "en-US",
        "ar-LB",
        "fr-FR"
    ];

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Set(string culture, string returnUrl)
    {
        if (string.IsNullOrWhiteSpace(culture) ||
            !Array.Exists(SupportedCultures,
                supported => supported == culture))
        {
            return BadRequest();
        }

        Response.Cookies.Append(
            CookieRequestCultureProvider.DefaultCookieName,
            CookieRequestCultureProvider.MakeCookieValue(
                new RequestCulture(culture)),
            new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddYears(1),
                IsEssential = true
            });

        return LocalRedirect(
            Url.IsLocalUrl(returnUrl) ? returnUrl : "~/");
    }
}
