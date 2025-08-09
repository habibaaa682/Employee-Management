using System.Collections.Generic;

namespace Employee_Management.Models.Dtos
{
    public class CustomPropertyDto
    {
        public int? Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public PropertyType PropertyType { get; set; }
        public bool IsRequired { get; set; }
        public List<DropdownOptionDto>? DropdownOptions { get; set; }
    }

    public class DropdownOptionDto
    {
        public int? Id { get; set; }
        public string Value { get; set; } = string.Empty;
        public int? CustomPropertyId { get; set; }
    }
}


