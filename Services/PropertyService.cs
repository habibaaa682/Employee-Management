using Employee_Management.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata;

namespace Employee_Management.Services
{
    public interface IPropertyService
    {
        Task<CustomProperty> CreateProperty(CustomProperty property);
        Task<List<CustomProperty>> GetAllProperties();
        Task<bool> DeleteProperty(int propertyId);
    }
    public class PropertyService: IPropertyService
    {
        private readonly AppDbContext _context;

        public PropertyService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<CustomProperty> CreateProperty(CustomProperty property)
        {
            _context.CustomProperties.Add(property);
            await _context.SaveChangesAsync();
            return property;
        }

        public async Task<List<CustomProperty>> GetAllProperties()
        {
            return await _context.CustomProperties
                .Include(cp => cp.DropdownOptions)
                .ToListAsync();
        }

        public async Task<bool> DeleteProperty(int propertyId)
        {
            var property = await _context.CustomProperties
                .Include(cp => cp.DropdownOptions)
                .Include(cp => cp.EmployeeValues)
                .FirstOrDefaultAsync(cp => cp.CustomPropertyId == propertyId);

            if (property == null)
            {
                return false;
            }

            if (property.EmployeeValues.Any())
            {
                _context.EmployeePropertyValues.RemoveRange(property.EmployeeValues);
            }

            if (property.DropdownOptions.Any())
            {
                _context.DropdownOptions.RemoveRange(property.DropdownOptions);
            }

            _context.CustomProperties.Remove(property);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}

