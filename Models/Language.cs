using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ARID.Models
{
    public class Language
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; }

        [Required]
        [MaxLength(10)]
        public string Code { get; set; }

        public bool IsDefault { get; set; } = false;
        public bool IsActive { get; set; } = true;

        [MaxLength(10)]
        public string Flag { get; set; } // جعلها غير مطلوبة أو تعيين قيمة افتراضية

        public bool IsRTL { get; set; }

        // Navigation properties
        public virtual ICollection<Section> Sections { get; set; }
        public virtual ICollection<SectionContent> SectionContents { get; set; }
    }

    public class LanguageDto
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Flag { get; set; }
        public bool IsRTL { get; set; }
    }
}