using ARID.Models;
using ARID_Foundation_API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace ARID_Foundation_MVC.ViewComponents
{
    public class FooterSectionsViewComponent : ViewComponent
    {
        private readonly ISectionService _sectionService;
        private readonly IStringLocalizer<FooterSectionsViewComponent> _localizer;
        private readonly ILogger<FooterSectionsViewComponent> _logger;

        public FooterSectionsViewComponent(
            ISectionService sectionService,
            IStringLocalizer<FooterSectionsViewComponent> localizer,
            ILogger<FooterSectionsViewComponent> logger)
        {
            _sectionService = sectionService;
            _localizer = localizer;
            _logger = logger;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            try
            {
                var sections = await _sectionService.GetFooterSections();

                // ترشيح الأقسام النشطة فقط
                var activeSections = sections.Where(s => s.IsFooter).ToList();

                // استخدام الثقافة الحالية من السياق بدلاً من الخدمة
                var currentCulture = System.Globalization.CultureInfo.CurrentCulture.Name;
                ViewBag.CurrentCulture = currentCulture;
                ViewBag.IsRTL = currentCulture.StartsWith("ar");

                return View(activeSections);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading footer sections");
                // إرجاع قائمة فارغة في حالة الخطأ
                return View(new List<SectionDto>());
            }
        }
    }
}