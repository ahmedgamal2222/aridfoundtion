using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace ARID_Foundation_MVC.ViewComponents
{
    [ViewComponent(Name = "LanguageSelector")]
    public class LanguageViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(string variant = "default")
        {
            // استخدام نفس الثقافات المحددة في Program.cs
            var languages = new List<LanguageDto>
            {
                new LanguageDto { Code = "en-US", Name = "English", Flag = "🇺🇸", IsRTL = false },
                new LanguageDto { Code = "ar", Name = "العربية", Flag = "🇸🇦", IsRTL = true },
                new LanguageDto { Code = "tr-TR", Name = "Türkçe", Flag = "🇹🇷", IsRTL = false }
            };

            var currentCulture = System.Globalization.CultureInfo.CurrentCulture.Name;
            var currentLanguage = languages.FirstOrDefault(l => l.Code == currentCulture) ?? languages.First();

            ViewBag.CurrentLanguage = currentLanguage;
            ViewBag.Variant = variant;
            ViewBag.CurrentCulture = currentCulture;
            ViewBag.IsRTL = currentCulture.StartsWith("ar");

            return View(languages);
        }
    }

    public class LanguageDto
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Flag { get; set; }
        public bool IsRTL { get; set; }
        public int? Id { get; set; }
    }
}