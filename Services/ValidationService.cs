// ARID_Foundation_API.Services/ValidationService.cs
using ARID_Foundation_API.Data;
using Microsoft.EntityFrameworkCore;

public class ValidationService
{
    private readonly ApplicationDbContext _context;

    public ValidationService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> IsValidLanguageId(int? languageId)
    {
        if (!languageId.HasValue) return true;

        return await _context.Languages
            .AnyAsync(l => l.Id == languageId.Value && l.IsActive);
    }

    public async Task<bool> IsSectionNameUnique(string name, int? excludeId = null)
    {
        var query = _context.Sections.Where(s => s.Name == name);

        if (excludeId.HasValue)
        {
            query = query.Where(s => s.Id != excludeId.Value);
        }

        return !await query.AnyAsync();
    }

    public async Task<bool> IsSectionIndexUnique(int index, int? excludeId = null)
    {
        var query = _context.Sections.Where(s => s.Indx == index);

        if (excludeId.HasValue)
        {
            query = query.Where(s => s.Id != excludeId.Value);
        }

        return !await query.AnyAsync();
    }
}