namespace Employee_Management.Models
{
    public class CustomProperty
    {
        public int CustomPropertyId { get; set; }
        public string Name { get; set; } = string.Empty;
        public PropertyType Type { get; set; }
        public bool IsRequired { get; set; }
        public ICollection<DropdownOption> DropdownOptions { get; set; } = new List<DropdownOption>();
        public ICollection<EmployeePropertyValue> EmployeeValues { get; set; } = new List<EmployeePropertyValue>();
    }
}
