namespace ARID.Models
{
    public class SectionDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Indx { get; set; }
        public bool IsMenu { get; set; }
        public bool IsHomePage { get; set; }
        public bool IsFooter { get; set; }
        public ViewType ViewType { get; set; }
        public int? LanguageId { get; set; } // ✅ المطلوب فقط
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public List<SectionContentDto>? Contents { get; set; }
    }
    public class PagedResult<T>
    {
        public List<T> Items { get; set; }
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    }

    public class SectionSummaryDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Indx { get; set; }
        public bool IsMenu { get; set; }
        public bool IsHomePage { get; set; }
        public bool IsFooter { get; set; }
        public ViewType ViewType { get; set; }
        public int ContentCount { get; set; } // عدد المحتويات فقط
    }
}
