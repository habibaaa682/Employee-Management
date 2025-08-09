using System.Collections.Generic;

namespace Employee_Management.Models.Dtos
{
    public class EmployeeDto
    {
        public int? Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public List<EmployeePropertyValueDto>? EmployeePropertyValues { get; set; }
    }

    public class EmployeePropertyValueDto
    {
        public int? Id { get; set; }
        public int? EmployeeId { get; set; }
        public int CustomPropertyId { get; set; }
        public string? Value { get; set; }
        public CustomPropertyDto? CustomProperty { get; set; }
    }
}


