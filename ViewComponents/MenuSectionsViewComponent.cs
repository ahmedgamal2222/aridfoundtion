using ARID.Models;
using ARID_Foundation_API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace ARID_Foundation_MVC.ViewComponents
{
    public class MenuSectionsViewComponent : ViewComponent
    {
        private readonly ISectionService _sectionService;
        private readonly IStringLocalizer<MenuSectionsViewComponent> _localizer;
        private readonly ILogger<MenuSectionsViewComponent> _logger;

        public MenuSectionsViewComponent(
            ISectionService sectionService,
            IStringLocalizer<MenuSectionsViewComponent> localizer,
            ILogger<MenuSectionsViewComponent> logger)
        {
            _sectionService = sectionService;
            _localizer = localizer;
            _logger = logger;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            try
            {
                var sections = await _sectionService.GetMenuSections();

                // ترشيح الأقسام النشطة فقط
                var activeSections = sections.Where(s => s.IsMenu).ToList();

                // استخدام الثقافة الحالية من السياق
                var currentCulture = System.Globalization.CultureInfo.CurrentCulture.Name;
                ViewBag.CurrentCulture = currentCulture;
                ViewBag.IsRTL = currentCulture.StartsWith("ar");

                return View(activeSections);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading menu sections");
                // إرجاع قائمة فارغة في حالة الخطأ
                return View(new List<SectionDto>());
            }
        }
    }
}