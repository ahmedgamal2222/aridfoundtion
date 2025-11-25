using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ARID_Foundation_API.Services;
using ARID_Foundation_MVC.Models;
using ARID.Models;

namespace ARID_Foundation_MVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ISectionService _sectionService;
        private readonly ILogger<AdminController> _logger;

        public AdminController(ISectionService sectionService, ILogger<AdminController> logger)
        {
            _sectionService = sectionService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var sections = await _sectionService.GetAllSections();
                return View(sections);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading sections for admin");
                TempData["Error"] = "Error loading sections";
                return View(new List<SectionDto>());
            }
        }

        [HttpGet]
        public async Task<IActionResult> Sections(int page = 1, int pageSize = 10, string search = "")
        {
            try
            {
                var result = await _sectionService.GetSectionsPaged(page, pageSize, search);
                return View(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading paged sections");
                TempData["Error"] = "Error loading sections";
                return View(new PagedResult<SectionDto>());
            }
        }

        [HttpGet]
        public IActionResult CreateSection()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateSection(SectionDto sectionDto)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var newSection = await _sectionService.AddSection(sectionDto);
                    TempData["Success"] = "Section created successfully!";
                    return RedirectToAction("Sections");
                }
                return View(sectionDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating section");
                TempData["Error"] = ex.Message;
                return View(sectionDto);
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditSection(int id)
        {
            try
            {
                var section = await _sectionService.GetSectionById(id);
                if (section == null)
                {
                    TempData["Error"] = "Section not found";
                    return RedirectToAction("Sections");
                }
                return View(section);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading section for edit");
                TempData["Error"] = "Error loading section";
                return RedirectToAction("Sections");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditSection(int id, SectionDto sectionDto)
        {
            try
            {
                if (id != sectionDto.Id)
                {
                    TempData["Error"] = "Section ID mismatch";
                    return View(sectionDto);
                }

                if (ModelState.IsValid)
                {
                    var updated = await _sectionService.UpdateSection(id, sectionDto);
                    if (updated != null)
                    {
                        TempData["Success"] = "Section updated successfully!";
                        return RedirectToAction("Sections");
                    }
                    TempData["Error"] = "Section not found";
                }
                return View(sectionDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating section");
                TempData["Error"] = ex.Message;
                return View(sectionDto);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteSection(int id)
        {
            try
            {
                var result = await _sectionService.DeleteSection(id);
                if (result)
                {
                    TempData["Success"] = "Section deleted successfully!";
                }
                else
                {
                    TempData["Error"] = "Section not found";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting section");
                TempData["Error"] = "Error deleting section: " + ex.Message;
            }
            return RedirectToAction("Sections");
        }

        [HttpGet]
        public async Task<IActionResult> SectionContents(int id)
        {
            try
            {
                var section = await _sectionService.GetSectionWithContents(id);
                if (section == null)
                {
                    TempData["Error"] = "Section not found";
                    return RedirectToAction("Sections");
                }
                return View(section);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading section contents");
                TempData["Error"] = "Error loading section contents";
                return RedirectToAction("Sections");
            }
        }

        [HttpGet]
        public IActionResult CreateContent(int sectionId)
        {
            var contentDto = new SectionContentDto { SectionId = sectionId };
            return View(contentDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateContent(SectionContentDto contentDto)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var newContent = await _sectionService.AddSectionContent(contentDto);
                    TempData["Success"] = "Content created successfully!";
                    return RedirectToAction("SectionContents", new { id = contentDto.SectionId });
                }
                return View(contentDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating content");
                TempData["Error"] = ex.Message;
                return View(contentDto);
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditContent(int id)
        {
            try
            {
                // نحتاج للحصول على المحتوى من خلال القسم
                var sections = await _sectionService.GetAllSections();
                var content = sections.SelectMany(s => s.Contents ?? new List<SectionContentDto>())
                                    .FirstOrDefault(c => c.Id == id);

                if (content == null)
                {
                    TempData["Error"] = "Content not found";
                    return RedirectToAction("Sections");
                }
                return View(content);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading content for edit");
                TempData["Error"] = "Error loading content";
                return RedirectToAction("Sections");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditContent(int id, SectionContentDto contentDto)
        {
            try
            {
                if (id != contentDto.Id)
                {
                    TempData["Error"] = "Content ID mismatch";
                    return View(contentDto);
                }

                if (ModelState.IsValid)
                {
                    var updated = await _sectionService.UpdateSectionContent(id, contentDto);
                    if (updated != null)
                    {
                        TempData["Success"] = "Content updated successfully!";
                        return RedirectToAction("SectionContents", new { id = contentDto.SectionId });
                    }
                    TempData["Error"] = "Content not found";
                }
                return View(contentDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating content");
                TempData["Error"] = ex.Message;
                return View(contentDto);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteContent(int id, int sectionId)
        {
            try
            {
                var result = await _sectionService.DeleteSectionContent(id);
                if (result)
                {
                    TempData["Success"] = "Content deleted successfully!";
                }
                else
                {
                    TempData["Error"] = "Content not found";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting content");
                TempData["Error"] = "Error deleting content: " + ex.Message;
            }
            return RedirectToAction("SectionContents", new { id = sectionId });
        }

        [HttpGet]
        public async Task<IActionResult> GetSectionSummary()
        {
            try
            {
                var summary = await _sectionService.GetSectionsSummary();
                return Json(summary);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting section summary");
                return Json(new { error = "Error loading summary" });
            }
        }
    }
}