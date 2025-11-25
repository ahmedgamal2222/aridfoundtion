using ARID.Models;
using System.ComponentModel.DataAnnotations;

namespace ARID_Foundation_MVC.Models
{
    public class HomeViewModel
    {
        public List<SectionDto> HeroSections { get; set; } = new();
        public List<SectionDto> SliderSections { get; set; } = new();
        public List<SectionDto> HtmlSections { get; set; } = new();
        public List<SectionDto> ListSections { get; set; } = new();
        public List<SectionDto> ScrollSections { get; set; } = new();
        public List<SectionDto> VideoSections { get; set; } = new();
    }

   
}