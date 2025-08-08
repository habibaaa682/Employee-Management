namespace Employee_Management.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public ICollection<EmployeePropertyValue> PropertyValues { get; set; } = new List<EmployeePropertyValue>();
    }
}
