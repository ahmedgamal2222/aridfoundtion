using ARID.Models;

namespace ARID_Foundation_MVC.Models
{
    public class AdminDashboardViewModel
    {
        public int TotalSections { get; set; }
        public int TotalContents { get; set; }
        public int MenuSections { get; set; }
        public int HomePageSections { get; set; }
        public List<SectionSummaryDto> RecentSections { get; set; } = new();
    }

    public class SectionManagementViewModel
    {
        public SectionDto Section { get; set; }
        public List<SectionContentDto> Contents { get; set; } = new();
    }
}