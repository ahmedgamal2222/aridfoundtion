// ARID.Models/Section.cs
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ARID.Models
{
    // ARID.Models/Section.cs
    public class Section
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        public int Indx { get; set; }
        public bool IsFooter { get; set; } = false;
        public bool IsMenu { get; set; } = false;
        public bool IsHomePage { get; set; } = false;

        [Required]
        public ViewType ViewType { get; set; }

        // Change from LanguageId to Language object
        public virtual Language Language { get; set; }
        public int? LanguageId { get; set; } // Keep as backing field

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public virtual ICollection<SectionContent> Contents { get; set; }
    }


    public class SectionContent
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int SectionId { get; set; }

        [Required]
        [MaxLength(200)]
        public string? Subject { get; set; }

        public string? Content { get; set; }

        public int? LanguageId { get; set; }

        public string ?Image { get; set; }
        public string? Description { get; set; }
        public string ?Url { get; set; }
        public int Order { get; set; } = 0;
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey("SectionId")]
        public virtual Section Section { get; set; }

        [ForeignKey("LanguageId")]
        public virtual Language Language { get; set; }
    }


    public class SectionContentDto
    {
        public int Id { get; set; }
        public string? Subject { get; set; }
        public string? Description { get; set; }
        public string? Image { get; set; }
        public string? Url { get; set; }
        public int SectionId { get; set; }
        public string? Content { get; set; }

        public int? LanguageId { get; set; }   // 👈 من الأصل
        public int Order { get; set; } = 0;    // 👈 من الأصل
        public bool IsActive { get; set; } = true;  // 👈 من الأصل
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;  // 👈 من الأصل
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;  // 👈 من الأصل
    }

    public enum ViewType
    {
        HeroImage,
        SliderHero,
        HtmlBlock,
        List4Items,
        List3Items,
        AutoScroll,
        ArrowScroll,
        Video,
        FixedScroll
    }
}