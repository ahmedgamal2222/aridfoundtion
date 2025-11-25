using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;

namespace ARID_Foundation_MVC.Controllers
{
    public class LocalizationController : Controller
    {
        [HttpPost("SetLanguageApi")]
        public IActionResult SetLanguageApi([FromBody] LanguageRequest request)
        {
            try
            {
                if (request != null && !string.IsNullOrEmpty(request.Culture))
                {
                    var validCultures = new[] { "en-US", "ar", "tr-TR" };
                    var culture = validCultures.Contains(request.Culture) ? request.Culture : "en-US";

                    Response.Cookies.Append(
                        CookieRequestCultureProvider.DefaultCookieName,
                        CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                        new CookieOptions
                        {
                            Expires = DateTimeOffset.UtcNow.AddYears(1),
                            Path = "/",
                            IsEssential = true,
                            HttpOnly = false,
                            Secure = Request.IsHttps,
                            SameSite = SameSiteMode.Lax
                        }
                    );

                    return Json(new { success = true, message = "Language changed successfully" });
                }

                return Json(new { success = false, message = "Invalid request" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error changing language" });
            }
        }

        [HttpPost("SetLanguage")]
        public IActionResult SetLanguage(string culture, string returnUrl = "/")
        {
            try
            {
                if (!string.IsNullOrEmpty(culture))
                {
                    var validCultures = new[] { "en-US", "ar", "tr-TR" };
                    if (!validCultures.Contains(culture))
                    {
                        culture = "en-US";
                    }

                    Response.Cookies.Append(
                        CookieRequestCultureProvider.DefaultCookieName,
                        CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                        new CookieOptions
                        {
                            Expires = DateTimeOffset.UtcNow.AddYears(1),
                            Path = "/",
                            IsEssential = true,
                            HttpOnly = false,
                            Secure = Request.IsHttps,
                            SameSite = SameSiteMode.Lax
                        }
                    );

                    TempData["Success"] = "Language changed successfully";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Failed to change language";
            }

            return LocalRedirect(returnUrl);
        }
    }

    public class LanguageRequest
    {
        public string Culture { get; set; }
        public string ReturnUrl { get; set; }
    }
}