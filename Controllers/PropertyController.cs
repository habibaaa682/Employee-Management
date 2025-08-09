using Employee_Management.Models;
using Employee_Management.Models.Dtos;
using Employee_Management.Services;
using Microsoft.AspNetCore.Mvc;

namespace Employee_Management.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PropertyController : ControllerBase
    {
        private readonly IPropertyService _propertyService;

        public PropertyController(IPropertyService propertyService)
        {
            _propertyService = propertyService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateProperty([FromBody] CustomPropertyDto property)
        {
            var entity = new CustomProperty
            {
                Name = property.Name,
                Type = property.PropertyType,
                IsRequired = property.IsRequired,
                DropdownOptions = property.DropdownOptions?.Select(o => new DropdownOption
                {
                    Value = o.Value
                }).ToList() ?? new List<DropdownOption>()
            };
            var created = await _propertyService.CreateProperty(entity);
            return Ok(new CustomPropertyDto
            {
                Id = created.CustomPropertyId,
                Name = created.Name,
                PropertyType = created.Type,
                IsRequired = created.IsRequired,
                DropdownOptions = created.DropdownOptions?.Select(o => new DropdownOptionDto
                {
                    Id = o.DropdownOptionId,
                    Value = o.Value,
                    CustomPropertyId = o.CustomPropertyId
                }).ToList()
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var properties = await _propertyService.GetAllProperties();
            var dtos = properties.Select(p => new CustomPropertyDto
            {
                Id = p.CustomPropertyId,
                Name = p.Name,
                PropertyType = p.Type,
                IsRequired = p.IsRequired,
                DropdownOptions = p.DropdownOptions?.Select(o => new DropdownOptionDto
                {
                    Id = o.DropdownOptionId,
                    Value = o.Value,
                    CustomPropertyId = o.CustomPropertyId
                }).ToList()
            }).ToList();
            return Ok(dtos);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _propertyService.DeleteProperty(id);
            if (!deleted)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
