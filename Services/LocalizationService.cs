using ARID.Models;
using ARID_Foundation_API.Data;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace ARID_Foundation_MVC.Services
{
    public interface ILocalizationService
    {
        string GetString(string key);
        string CurrentCulture { get; }
        void SetCulture(string culture, HttpContext context);
        List<LanguageDto> GetSupportedLanguages();
    }

    public class LocalizationService : ILocalizationService
    {
        private readonly IStringLocalizer<LocalizationService> _localizer;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ApplicationDbContext _context;

        public LocalizationService(
            IStringLocalizer<LocalizationService> localizer,
            IHttpContextAccessor httpContextAccessor,
            ApplicationDbContext context)
        {
            _localizer = localizer;
            _httpContextAccessor = httpContextAccessor;
            _context = context;
        }

        public string GetString(string key)
        {
            var value = _localizer[key];
            return string.IsNullOrEmpty(value) ? key : value;
        }

        public string CurrentCulture
        {
            get
            {
                return _httpContextAccessor.HttpContext?.Features
                    .Get<IRequestCultureFeature>()?.RequestCulture?.Culture?.Name
                    ?? "en";
            }
        }

        public void SetCulture(string culture, HttpContext context)
        {
            try
            {
                var cultureInfo = new System.Globalization.CultureInfo(culture);

                // استخدام Middleware بدلاً من الكوكيز مباشرة
                context.Response.Cookies.Append(
                    CookieRequestCultureProvider.DefaultCookieName,
                    CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(cultureInfo)),
                    new CookieOptions
                    {
                        Expires = DateTimeOffset.UtcNow.AddYears(1),
                        Path = "/",
                        IsEssential = true,
                        HttpOnly = false,
                        Secure = context.Request.IsHttps,
                        SameSite = SameSiteMode.Lax
                    }
                );

                // أيضًا ضع الكوكيز للاستخدام الخاص بك
                context.Response.Cookies.Append(
                    "culture",
                    culture,
                    new CookieOptions
                    {
                        Expires = DateTimeOffset.UtcNow.AddYears(1),
                        Path = "/",
                        IsEssential = true,
                        HttpOnly = false,
                        Secure = context.Request.IsHttps,
                        SameSite = SameSiteMode.Lax
                    }
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error setting culture: {ex.Message}");
            }
        }

        public List<LanguageDto> GetSupportedLanguages()
        {
            try
            {
                var languages = _context.Languages
                    .Where(l => l.IsActive)
                    .Select(l => new LanguageDto
                    {
                        Id = l.Id,
                        Code = l.Code,
                        Name = l.Name,
                        Flag = l.Flag,
                        IsRTL = l.IsRTL
                    })
                    .ToList();

                return languages.Any() ? languages : GetDefaultLanguages();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting languages: {ex.Message}");
                return GetDefaultLanguages();
            }
        }

        private List<LanguageDto> GetDefaultLanguages()
        {
            return new List<LanguageDto>
            {
                new LanguageDto { Code = "en", Name = "English", Flag = "🇺🇸", IsRTL = false },
                new LanguageDto { Code = "ar", Name = "العربية", Flag = "🇸🇦", IsRTL = true },         new LanguageDto { Code = "es", Name = "Español", Flag = "🇪🇸", IsRTL = false },
         new LanguageDto { Code = "fr", Name = "Français", Flag = "🇫🇷", IsRTL = false },
         new LanguageDto { Code = "de", Name = "Deutsch", Flag = "🇩🇪", IsRTL = false },
         new LanguageDto { Code = "zh", Name = "中文", Flag = "🇨🇳", IsRTL = false },
         new LanguageDto { Code = "ru", Name = "Русский", Flag = "🇷🇺", IsRTL = false },
         new LanguageDto { Code = "pt", Name = "Português", Flag = "🇵🇹", IsRTL = false },
         new LanguageDto { Code = "ja", Name = "日本語", Flag = "🇯🇵", IsRTL = false },
         new LanguageDto { Code = "hi", Name = "हिन्दी", Flag = "🇮🇳", IsRTL = false },
         new LanguageDto { Code = "tr", Name = "Türkçe", Flag = "🇹🇷", IsRTL = false }
            };
        }
    }
}