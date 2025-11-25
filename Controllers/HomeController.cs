using ARID.Models;
using ARID_Foundation_API.Services;
using ARID_Foundation_MVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace ARID_Foundation_MVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly IStringLocalizer<HomeController> _localizer;

        private readonly ISectionService _sectionService;
        private readonly ILogger<HomeController> _logger;

        public HomeController(ISectionService sectionService, ILogger<HomeController> logger, IStringLocalizer<HomeController> localizer)
        {
            _sectionService = sectionService;
            _logger = logger;
            _localizer = localizer;

        }
        public IActionResult Test()
        {
            var text = _localizer["NAVHOME"];
            return Content($"Localized: {text}");
        }
        public async Task<IActionResult> Index()
        {
            try
            {
                var allSections = await _sectionService.GetHomePageSections();
                var model = new HomeViewModel();

                foreach (var section in allSections)
                {
                    switch (section.ViewType)
                    {
                        case ViewType.HeroImage:
                            model.HeroSections.Add(section);
                            break;
                        case ViewType.SliderHero:
                            model.SliderSections.Add(section);
                            break;
                        case ViewType.HtmlBlock:
                            model.HtmlSections.Add(section);
                            break;
                        case ViewType.List3Items:
                        case ViewType.List4Items:
                            model.ListSections.Add(section);
                            break;
                        case ViewType.AutoScroll:
                        case ViewType.ArrowScroll:
                        case ViewType.FixedScroll:
                            model.ScrollSections.Add(section);
                            break;
                        case ViewType.Video:
                            model.VideoSections.Add(section);
                            break;
                    }
                }

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading home page sections");
                return View(new HomeViewModel());
            }
        }

        public async Task<IActionResult> Section(int id)
        {
            var section = await _sectionService.GetSectionWithContents(id);
            if (section == null)
                return NotFound();

            return View(section);
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}