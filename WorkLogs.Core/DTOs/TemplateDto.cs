using System;
using System.Collections.Generic;

namespace WorkLogs.Core.DTOs
{
    public class TemplateDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int? UserId { get; set; }
        public bool IsSystem { get; set; }
        public bool IsDefault { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public List<TemplateSectionDto> Sections { get; set; } = new List<TemplateSectionDto>();
    }

    public class TemplateSectionDto
    {
        public int Id { get; set; }
        public int TemplateId { get; set; }
        public string SectionName { get; set; }
        public int DisplayOrder { get; set; }
        public string Icon { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateTemplateDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsDefault { get; set; }
        public List<CreateTemplateSectionDto> Sections { get; set; } = new List<CreateTemplateSectionDto>();
    }

    public class CreateTemplateSectionDto
    {
        public string SectionName { get; set; }
        public int DisplayOrder { get; set; }
        public string Icon { get; set; }
    }

    public class UpdateTemplateDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public bool? IsDefault { get; set; }
    }

    public class TemplateListDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsSystem { get; set; }
        public bool IsDefault { get; set; }
        public int SectionCount { get; set; }
    }
}
