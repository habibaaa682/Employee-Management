using Employee_Management.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata;

namespace Employee_Management.Services
{
    public interface IPropertyService
    {
        Task<CustomProperty> CreateProperty(CustomProperty property);
        Task<List<CustomProperty>> GetAllProperties();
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
            return await _context.CustomProperties.ToListAsync();
        }
    }
}

