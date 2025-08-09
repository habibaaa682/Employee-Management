using Employee_Management.Models;
using System.Linq;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Employee_Management.Services
{
    public interface IEmployeeService
    {
        Task<Employee> CreateEmployee(Employee employee);
        Task<List<Employee>> GetAllEmployees();
        Task<Employee?> GetEmployeeById(int employeeId);
        Task<Employee?> UpdateEmployee(int employeeId, Employee updatedEmployee, List<EmployeePropertyValue> newPropertyValues);
        Task<bool> DeleteEmployee(int employeeId);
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
                    .ThenInclude(pv => pv.CustomProperty)
                        .ThenInclude(cp => cp.DropdownOptions)
                .ToListAsync();
        }


        public async Task<Employee?> GetEmployeeById(int employeeId)
        {
            return await _context.Employees
                .Include(e => e.PropertyValues)
                .ThenInclude(pv => pv.CustomProperty)
                .FirstOrDefaultAsync(e => e.EmployeeId == employeeId);
        }

        public async Task<Employee?> UpdateEmployee(int employeeId, Employee updatedEmployee, List<EmployeePropertyValue> newPropertyValues)
        {
            var existing = await _context.Employees
                .Include(e => e.PropertyValues)
                .FirstOrDefaultAsync(e => e.EmployeeId == employeeId);

            if (existing == null)
            {
                return null;
            }

            existing.Code = updatedEmployee.Code;
            existing.Name = updatedEmployee.Name;

            var newValuesByPropertyId = newPropertyValues
                .GroupBy(pv => pv.CustomPropertyId)
                .ToDictionary(g => g.Key, g => g.Last());

            var toRemove = new List<EmployeePropertyValue>();
            foreach (var existingPv in existing.PropertyValues)
            {
                if (newValuesByPropertyId.TryGetValue(existingPv.CustomPropertyId, out var incoming))
                {
                    existingPv.Value = incoming.Value;
                    newValuesByPropertyId.Remove(existingPv.CustomPropertyId);
                }
                else
                {
                    toRemove.Add(existingPv);
                }
            }

            if (toRemove.Count > 0)
            {
                _context.EmployeePropertyValues.RemoveRange(toRemove);
            }

            foreach (var remaining in newValuesByPropertyId.Values)
            {
                existing.PropertyValues.Add(new EmployeePropertyValue
                {
                    CustomPropertyId = remaining.CustomPropertyId,
                    Value = remaining.Value,
                    EmployeeId = existing.EmployeeId,
                });
            }

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteEmployee(int employeeId)
        {
            var existing = await _context.Employees
                .Include(e => e.PropertyValues)
                .FirstOrDefaultAsync(e => e.EmployeeId == employeeId);

            if (existing == null)
            {
                return false;
            }

            _context.Employees.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}

