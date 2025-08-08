namespace Employee_Management.Models
{
    public class DropdownOption
    {
        public int DropdownOptionId { get; set; }
        public int CustomPropertyId { get; set; }
        public CustomProperty CustomProperty { get; set; }
        public string Value { get; set; } = string.Empty;
    }
}
