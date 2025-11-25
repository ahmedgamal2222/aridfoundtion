using ARID_Foundation_API.Data;
using ARID.Models;
using Microsoft.EntityFrameworkCore;

namespace ARID_Foundation_API.Services
{
    public interface ISectionService
    {
        Task<List<SectionDto>> GetAllSections();
        Task<SectionDto> GetSectionById(int id);
        Task<List<SectionDto>> GetMenuSections();
        Task<List<SectionDto>> GetHomePageSections();
        Task<List<SectionDto>> GetFooterSections();

        // دوال الترتيب التلقائي الجديدة
        Task<int> GetNextSectionIndex();
        Task<int> GetNextContentOrder(int sectionId);
        Task ReorderSectionsAfterDelete(int deletedIndex);
        Task ReorderContentsAfterDelete(int sectionId, int deletedOrder);
        Task<bool> ReorderSection(int sectionId, int newIndex);
        Task<bool> ReorderContent(int contentId, int newOrder);

        Task<PagedResult<SectionDto>> GetSectionsPaged(int page = 1, int pageSize = 10, string search = "");
        Task<SectionDto> GetSectionWithContents(int id);
        Task<List<SectionSummaryDto>> GetSectionsSummary(); // للقوائم السريعة

        Task<SectionDto> AddSection(SectionDto sectionDto);
        Task<SectionDto> UpdateSection(int id, SectionDto sectionDto);
        Task<bool> DeleteSection(int id);
        Task<List<SectionContentDto>> GetSectionContents(int id);

        Task<SectionContentDto> AddSectionContent(SectionContentDto contentDto);
        Task<SectionContentDto> UpdateSectionContent(int id, SectionContentDto contentDto);
        Task<bool> DeleteSectionContent(int id);
    }

    public class SectionService : ISectionService
    {
        private readonly ApplicationDbContext _context;

        public SectionService(ApplicationDbContext context)
        {
            _context = context;
        }

        #region Helpers
        private static SectionDto MapToDto(Section section)
        {
            return new SectionDto
            {
                Id = section.Id,
                Name = section.Name,
                Indx = section.Indx,
                IsMenu = section.IsMenu,
                IsHomePage = section.IsHomePage,
                IsFooter = section.IsFooter,
                ViewType = section.ViewType,
                LanguageId = section.LanguageId,
                CreatedAt = section.CreatedAt,
                UpdatedAt = section.UpdatedAt,
                Contents = section.Contents?.Select(c => new SectionContentDto
                {
                    Id = c.Id,
                    Subject = c.Subject,
                    Description = c.Description,
                    Image = c.Image,
                    Url = c.Url,
                    Content = c.Content,
                    LanguageId = c.LanguageId,
                    Order = c.Order,
                    IsActive = c.IsActive,
                    CreatedAt = c.CreatedAt,
                    UpdatedAt = c.UpdatedAt,
                    SectionId = c.SectionId
                }).ToList()
            };
        }

        private static Section MapToEntity(SectionDto dto)
        {
            return new Section
            {
                Id = dto.Id,
                Name = dto.Name,
                Indx = dto.Indx,
                IsMenu = dto.IsMenu,
                IsHomePage = dto.IsHomePage,
                IsFooter = dto.IsFooter,
                ViewType = dto.ViewType,
                LanguageId = dto.LanguageId,
                CreatedAt = dto.CreatedAt,
                UpdatedAt = dto.UpdatedAt
            };
        }
        #endregion
        public async Task<int> GetNextSectionIndex()
        {
            var maxIndex = await _context.Sections
                .MaxAsync(s => (int?)s.Indx) ?? 0;
            return maxIndex + 1;
        }

        public async Task<int> GetNextContentOrder(int sectionId)
        {
            var maxOrder = await _context.SectionContents
                .Where(c => c.SectionId == sectionId)
                .MaxAsync(c => (int?)c.Order) ?? 0;
            return maxOrder + 1;
        }

        public async Task ReorderSectionsAfterDelete(int deletedIndex)
        {
            var sectionsToUpdate = await _context.Sections
                .Where(s => s.Indx > deletedIndex)
                .ToListAsync();

            foreach (var section in sectionsToUpdate)
            {
                section.Indx--;
            }

            await _context.SaveChangesAsync();
        }

        public async Task ReorderContentsAfterDelete(int sectionId, int deletedOrder)
        {
            var contentsToUpdate = await _context.SectionContents
                .Where(c => c.SectionId == sectionId && c.Order > deletedOrder)
                .ToListAsync();

            foreach (var content in contentsToUpdate)
            {
                content.Order--;
            }

            await _context.SaveChangesAsync();
        }

        public async Task<List<SectionDto>> GetAllSections()
        {
            var sections = await _context.Sections
                .Include(s => s.Contents) // ⬅️ تأكد من تضمين المحتويات
                .OrderBy(s => s.Indx)
                .ToListAsync();

            return sections.Select(s => new SectionDto
            {
                Id = s.Id,
                Name = s.Name,
                Indx = s.Indx,
                IsMenu = s.IsMenu,
                IsHomePage = s.IsHomePage,
                IsFooter = s.IsFooter,
                ViewType = s.ViewType,
                LanguageId = s.LanguageId,
                CreatedAt = s.CreatedAt,
                UpdatedAt = s.UpdatedAt,
                Contents = s.Contents?.Select(c => new SectionContentDto
                {
                    Id = c.Id,
                    Subject = c.Subject,
                    Description = c.Description,
                    Image = c.Image,
                    Url = c.Url,
                    Content = c.Content,
                    LanguageId = c.LanguageId,
                    Order = c.Order,
                    IsActive = c.IsActive,
                    CreatedAt = c.CreatedAt,
                    UpdatedAt = c.UpdatedAt,
                    SectionId = c.SectionId
                }).ToList() ?? new List<SectionContentDto>()
            }).ToList();
        }


        public async Task<SectionDto> GetSectionById(int id)
        {
            var section = await _context.Sections
                .Include(s => s.Contents)
                .FirstOrDefaultAsync(s => s.Id == id);

            return section == null ? null : MapToDto(section);
        }

        public async Task<List<SectionDto>> GetMenuSections()
        {
            var sections = await _context.Sections
                .Where(s => s.IsMenu)
                .OrderBy(s => s.Indx)
                .ToListAsync();

            return sections.Select(MapToDto).ToList();
        }

        public async Task<List<SectionDto>> GetHomePageSections()
        {
            var sections = await _context.Sections
                .Where(s => s.IsHomePage)
                .Include(s => s.Contents)
                .OrderBy(s => s.Indx)
                .ToListAsync();

            return sections.Select(MapToDto).ToList();
        }

        public async Task<List<SectionDto>> GetFooterSections()
        {
            var sections = await _context.Sections
                .Where(s => s.IsFooter)
                .Include(s => s.Contents)
                .OrderBy(s => s.Indx)
                .ToListAsync();

            return sections.Select(MapToDto).ToList();
        }

        public async Task<SectionDto> AddSection(SectionDto dto)
        {
            var section = MapToEntity(dto);
            section.Indx = await GetNextSectionIndex();

            // ✅ تحقق من اللغة
            if (section.LanguageId.HasValue && section.LanguageId.Value > 0)
            {
                var languageExists = await _context.Languages
                    .AnyAsync(l => l.Id == section.LanguageId.Value && l.IsActive);

                if (!languageExists)
                    throw new ArgumentException("Invalid language selected");
            }
            else
            {
                section.LanguageId = null;
            }

            // ✅ تحقق من التكرارات
            if (await _context.Sections.AnyAsync(s => s.Name == section.Name))
                throw new ApplicationException("A section with this name already exists");

            section.CreatedAt = DateTime.UtcNow;
            section.UpdatedAt = DateTime.UtcNow;

            _context.Sections.Add(section);
            await _context.SaveChangesAsync();

            return MapToDto(section);
        }

        public async Task<SectionDto> UpdateSection(int id, SectionDto dto)
        {
            var existing = await _context.Sections.FindAsync(id);
            if (existing == null) return null;

            // ✅ تحقق من التكرارات
            if (await _context.Sections.AnyAsync(s => s.Name == dto.Name && s.Id != id))
                throw new ApplicationException("Another section with this name already exists");

            if (await _context.Sections.AnyAsync(s => s.Indx == dto.Indx && s.Id != id))
                throw new ApplicationException("Another section with this index already exists");

            existing.Name = dto.Name;
            existing.Indx = dto.Indx;
            existing.IsMenu = dto.IsMenu;
            existing.IsHomePage = dto.IsHomePage;
            existing.IsFooter = dto.IsFooter;
            existing.ViewType = dto.ViewType;
            existing.LanguageId = dto.LanguageId;
            existing.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return MapToDto(existing);
        }
        public async Task<List<SectionContentDto>> GetSectionContents(int sectionId)
        {
            var contents = await _context.SectionContents
                .Where(c => c.SectionId == sectionId)
                .OrderBy(c => c.Order)
                .ToListAsync();

            return contents.Select(c => new SectionContentDto
            {
                Id = c.Id,
                SectionId = c.SectionId,
                Subject = c.Subject,
                Content = c.Content,
                Description = c.Description,
                Image = c.Image,
                Url = c.Url,
                Order = c.Order,
                IsActive = c.IsActive,
                LanguageId = c.LanguageId,
                CreatedAt = c.CreatedAt,
                UpdatedAt = c.UpdatedAt
            }).ToList();
        }
        public async Task<bool> DeleteSection(int id)
        {
            var section = await _context.Sections
                .Include(s => s.Contents)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (section == null) return false;

            var deletedIndex = section.Indx;

            // حذف جميع المحتويات المرتبطة أولاً
            if (section.Contents?.Any() == true)
            {
                _context.SectionContents.RemoveRange(section.Contents);
            }

            _context.Sections.Remove(section);
            await _context.SaveChangesAsync();

            // ⬅️ إعادة ترتيب الأقسام المتبقية
            await ReorderSectionsAfterDelete(deletedIndex);

            return true;
        }

        public async Task<SectionContentDto> AddSectionContent(SectionContentDto dto)
        {
            var sectionExists = await _context.Sections.AnyAsync(s => s.Id == dto.SectionId);
            if (!sectionExists)
                throw new ArgumentException("Invalid section reference");

            var content = new SectionContent
            {
                Subject = dto.Subject,
                Description = dto.Description,
                Image = dto.Image,
                Url = dto.Url,
                Content = dto.Content,
                LanguageId = dto.LanguageId,
                Order = await GetNextContentOrder(dto.SectionId),
                IsActive = dto.IsActive,
                SectionId = dto.SectionId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.SectionContents.Add(content);
            await _context.SaveChangesAsync();

            return new SectionContentDto
            {
                Id = content.Id,
                Subject = content.Subject,
                Description = content.Description,
                Image = content.Image,
                Url = content.Url,
                Content = content.Content,
                LanguageId = content.LanguageId,
                Order = content.Order,
                IsActive = content.IsActive,
                CreatedAt = content.CreatedAt,
                UpdatedAt = content.UpdatedAt,
                SectionId = content.SectionId
            };
        }

        public async Task<SectionContentDto> UpdateSectionContent(int id, SectionContentDto contentDto)
        {
            var existing = await _context.SectionContents.FindAsync(id);
            if (existing == null) return null;

            existing.Subject = contentDto.Subject;
            existing.Description = contentDto.Description;
            existing.Image = contentDto.Image;
            existing.Url = contentDto.Url;
            existing.Content = contentDto.Content;
            existing.LanguageId = contentDto.LanguageId;
            existing.Order = contentDto.Order;
            existing.IsActive = contentDto.IsActive;
            existing.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return new SectionContentDto
            {
                Id = existing.Id,
                Subject = existing.Subject,
                Description = existing.Description,
                Image = existing.Image,
                Url = existing.Url,
                Content = existing.Content,
                LanguageId = existing.LanguageId,
                Order = existing.Order,
                IsActive = existing.IsActive,
                CreatedAt = existing.CreatedAt,
                UpdatedAt = existing.UpdatedAt,
                SectionId = existing.SectionId
            };
        }
        public async Task<bool> ReorderSection(int sectionId, int newIndex)
        {
            var section = await _context.Sections.FindAsync(sectionId);
            if (section == null) return false;

            var currentIndex = section.Indx;

            if (newIndex < currentIndex)
            {
                // نقل لأعلى - زيادة index الأقسام بين newIndex و currentIndex
                var sectionsToUpdate = await _context.Sections
                    .Where(s => s.Indx >= newIndex && s.Indx < currentIndex)
                    .ToListAsync();

                foreach (var s in sectionsToUpdate)
                {
                    s.Indx++;
                }
            }
            else if (newIndex > currentIndex)
            {
                // نقل لأسفل - تقليل index الأقسام بين currentIndex و newIndex
                var sectionsToUpdate = await _context.Sections
                    .Where(s => s.Indx > currentIndex && s.Indx <= newIndex)
                    .ToListAsync();

                foreach (var s in sectionsToUpdate)
                {
                    s.Indx--;
                }
            }

            section.Indx = newIndex;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ReorderContent(int contentId, int newOrder)
        {
            var content = await _context.SectionContents.FindAsync(contentId);
            if (content == null) return false;

            var sectionId = content.SectionId;
            var currentOrder = content.Order;

            if (newOrder < currentOrder)
            {
                // نقل لأعلى - زيادة order المحتويات بين newOrder و currentOrder
                var contentsToUpdate = await _context.SectionContents
                    .Where(c => c.SectionId == sectionId && c.Order >= newOrder && c.Order < currentOrder)
                    .ToListAsync();

                foreach (var c in contentsToUpdate)
                {
                    c.Order++;
                }
            }
            else if (newOrder > currentOrder)
            {
                // نقل لأسفل - تقليل order المحتويات بين currentOrder و newOrder
                var contentsToUpdate = await _context.SectionContents
                    .Where(c => c.SectionId == sectionId && c.Order > currentOrder && c.Order <= newOrder)
                    .ToListAsync();

                foreach (var c in contentsToUpdate)
                {
                    c.Order--;
                }
            }

            content.Order = newOrder;
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> DeleteSectionContent(int id)
        {
            var content = await _context.SectionContents.FindAsync(id);
            if (content == null) return false;

            var sectionId = content.SectionId;
            var deletedOrder = content.Order;

            _context.SectionContents.Remove(content);
            await _context.SaveChangesAsync();

            // ⬅️ إعادة ترتيب المحتويات المتبقية
            await ReorderContentsAfterDelete(sectionId, deletedOrder);

            return true;
        }
        public async Task<PagedResult<SectionDto>> GetSectionsPaged(int page = 1, int pageSize = 10, string search = "")
        {
            var query = _context.Sections.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(s => s.Name.Contains(search));
            }

            var totalCount = await query.CountAsync();

            var sections = await query
                .Include(s => s.Contents) // ⬅️ إضافة هذه السطر
                .OrderBy(s => s.Indx)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(s => new SectionDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Indx = s.Indx,
                    IsMenu = s.IsMenu,
                    IsHomePage = s.IsHomePage,
                    IsFooter = s.IsFooter,
                    ViewType = s.ViewType,
                    LanguageId = s.LanguageId,
                    CreatedAt = s.CreatedAt,
                    UpdatedAt = s.UpdatedAt,
                    Contents = s.Contents.Select(c => new SectionContentDto
                    {
                        Id = c.Id,
                        Subject = c.Subject,
                        Description = c.Description,
                        Image = c.Image,
                        Url = c.Url,
                        Content = c.Content,
                        LanguageId = c.LanguageId,
                        Order = c.Order,
                        IsActive = c.IsActive,
                        CreatedAt = c.CreatedAt,
                        UpdatedAt = c.UpdatedAt,
                        SectionId = c.SectionId
                    }).ToList()
                })
                .ToListAsync();

            return new PagedResult<SectionDto>
            {
                Items = sections,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }
        public async Task<SectionDto> GetSectionWithContents(int id)
        {
            // جلب قسم مع محتوياته فقط عند الحاجة
            var section = await _context.Sections
                .AsNoTracking()
                .Include(s => s.Contents)
                .FirstOrDefaultAsync(s => s.Id == id);

            return section == null ? null : MapToDto(section);
        }

        public async Task<List<SectionSummaryDto>> GetSectionsSummary()
        {
            return await _context.Sections
                .AsNoTracking()
                .Select(s => new SectionSummaryDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Indx = s.Indx,
                    IsMenu = s.IsMenu,
                    IsHomePage = s.IsHomePage,
                    IsFooter = s.IsFooter,
                    ViewType = s.ViewType,
                    ContentCount = s.Contents.Count
                })
                .OrderBy(s => s.Indx)
                .ToListAsync();
        }

    }
}
