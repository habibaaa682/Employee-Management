using Employee_Management.Models;
using Employee_Management.Models.Dtos;
using Employee_Management.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace Employee_Management.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateEmployee([FromBody] EmployeeDto employee)
        {
            var entity = new Employee
            {
                Code = employee.Code,
                Name = employee.Name,
                PropertyValues = (employee.EmployeePropertyValues ?? new List<EmployeePropertyValueDto>())
                    .Select(pv => new EmployeePropertyValue
                    {
                        CustomPropertyId = pv.CustomPropertyId,
                        Value = pv.Value
                    }).ToList()
            };

            var created = await _employeeService.CreateEmployee(entity);
            return Ok(new EmployeeDto
            {
                Id = created.EmployeeId,
                Code = created.Code,
                Name = created.Name,
                EmployeePropertyValues = created.PropertyValues?.Select(pv => new EmployeePropertyValueDto
                {
                    Id = pv.Id,
                    EmployeeId = pv.EmployeeId,
                    CustomPropertyId = pv.CustomPropertyId,
                    Value = pv.Value
                }).ToList()
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var employees = await _employeeService.GetAllEmployees();

            var result = employees.Select(e => new EmployeeDto
            {
                Id = e.EmployeeId,
                Code = e.Code,
                Name = e.Name,
                EmployeePropertyValues = e.PropertyValues?.Select(pv => new EmployeePropertyValueDto
                {
                    Id = pv.Id,
                    EmployeeId = pv.EmployeeId,
                    CustomPropertyId = pv.CustomPropertyId,
                    Value = pv.Value,
                    CustomProperty = new CustomPropertyDto
                    {
                        Id = pv.CustomProperty.CustomPropertyId,
                        Name = pv.CustomProperty.Name,
                        PropertyType = pv.CustomProperty.Type,
                        IsRequired = pv.CustomProperty.IsRequired,
                        DropdownOptions = pv.CustomProperty.DropdownOptions?.Select(d => new DropdownOptionDto
                        {
                            Id = d.DropdownOptionId,
                    Value = d.Value,
                    CustomPropertyId = d.CustomPropertyId
                }).ToList()
            }
}).ToList()
    }).ToList();

return Ok(result);
}


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var employee = await _employeeService.GetEmployeeById(id);
            if (employee == null)
            {
                return NotFound();
            }
            var dto = new EmployeeDto
            {
                Id = employee.EmployeeId,
                Code = employee.Code,
                Name = employee.Name,
                EmployeePropertyValues = employee.PropertyValues?.Select(pv => new EmployeePropertyValueDto
                {
                    Id = pv.Id,
                    EmployeeId = pv.EmployeeId,
                    CustomPropertyId = pv.CustomPropertyId,
                    Value = pv.Value,
                    CustomProperty = new CustomPropertyDto
                    {
                        Id = pv.CustomProperty.CustomPropertyId,
                        Name = pv.CustomProperty.Name,
                        PropertyType = pv.CustomProperty.Type,
                        IsRequired = pv.CustomProperty.IsRequired,
                        DropdownOptions = pv.CustomProperty.DropdownOptions?.Select(d => new DropdownOptionDto
                        {
                            Id = d.DropdownOptionId,
                            Value = d.Value,
                            CustomPropertyId = d.CustomPropertyId
                        }).ToList()
                    }
                }).ToList()
            };
            return Ok(dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] EmployeeDto employee)
        {
            var entity = new Employee
            {
                Code = employee.Code,
                Name = employee.Name,
            };
            var newPropertyValues = (employee.EmployeePropertyValues ?? new List<EmployeePropertyValueDto>())
                .Select(pv => new EmployeePropertyValue
                {
                    CustomPropertyId = pv.CustomPropertyId,
                    Value = pv.Value
                }).ToList();

            var updated = await _employeeService.UpdateEmployee(id, entity, newPropertyValues);
            if (updated == null)
            {
                return NotFound();
            }
            return Ok(new EmployeeDto
            {
                Id = updated.EmployeeId,
                Code = updated.Code,
                Name = updated.Name,
                EmployeePropertyValues = updated.PropertyValues?.Select(pv => new EmployeePropertyValueDto
                {
                    Id = pv.Id,
                    EmployeeId = pv.EmployeeId,
                    CustomPropertyId = pv.CustomPropertyId,
                    Value = pv.Value
                }).ToList()
            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _employeeService.DeleteEmployee(id);
            if (!deleted)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
