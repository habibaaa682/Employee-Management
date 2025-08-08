using Employee_Management.Models;
using Microsoft.EntityFrameworkCore;

namespace Employee_Management.Services
{
    public interface IEmployeeService
    {
        Task<Employee> CreateEmployee(Employee employee);
        Task<List<Employee>> GetAllEmployees();
    }
    public class EmployeeService: IEmployeeService
    {
        private readonly AppDbContext _context;

        public EmployeeService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Employee> CreateEmployee(Employee employee)
        {
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();
            return employee;
        }

        public async Task<List<Employee>> GetAllEmployees()
        {
            return await _context.Employees
                .Include(e => e.PropertyValues)
                .ThenInclude(s => s.Value)
                .ToListAsync();
        }
    }
}

