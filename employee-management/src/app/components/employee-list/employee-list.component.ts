import { Component, Input, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { EmployeeService } from '../../services/employee.service';
import {
  Employee,
  CustomProperty,
  PropertyType,
} from '../../models/employee.models';

@Component({
  selector: 'app-employee-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './employee-list.component.html',
})
export class EmployeeListComponent implements OnInit {
  @Input() employees: Employee[] = [];
  @Input() properties: CustomProperty[] = [];

  isLoading = false;
  errorMessage = '';
  PropertyType = PropertyType;

  editingEmployeeId: number | null = null;
  editedEmployee: Employee | null = null;
  editedPropertyValues: { [propertyId: number]: string } = {};

  constructor(private employeeService: EmployeeService) {}

  ngOnInit() {
    this.loadEmployees();
  }

  loadEmployees() {
    this.isLoading = true;
    this.employeeService.getEmployees().subscribe({
      next: (employees) => {
        this.employees = employees;
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error loading employees:', error);
        this.errorMessage = 'Failed to load employees';
        this.isLoading = false;
      },
    });
  }

  getEmployeePropertyValue(employee: Employee, propertyId: number): string {
    if (!employee.employeePropertyValues) return '-';

    const propertyValue = employee.employeePropertyValues.find(
      (pv) => pv.customPropertyId === propertyId
    );

    if (!propertyValue || !propertyValue.value) return '-';
    const property = this.properties.find((p) => p.id === propertyId);
    if (property) {
      switch (property.propertyType) {
        case PropertyType.Date:
          try {
            return new Date(propertyValue.value).toLocaleDateString();
          } catch {
            return propertyValue.value;
          }
        case PropertyType.Integer:
          return propertyValue.value;
        default:
          return propertyValue.value;
      }
    }

    return propertyValue.value;
  }

  deleteEmployee(employeeId: number) {
    if (confirm('Are you sure you want to delete this employee?')) {
      this.isLoading = true;
      this.employeeService.deleteEmployee(employeeId).subscribe({
        next: () => {
          this.employees = this.employees.filter((e) => e.id !== employeeId);
          this.isLoading = false;
        },
        error: (error) => {
          console.error('Error deleting employee:', error);
          this.errorMessage = 'Failed to delete employee';
          this.isLoading = false;
        },
      });
    }
  }

  refreshEmployeeList() {
    this.loadEmployees();
  }

  startEdit(employee: Employee) {
    this.editingEmployeeId = employee.id ?? null;
    this.editedEmployee = {
      id: employee.id,
      code: employee.code,
      name: employee.name,
      employeePropertyValues: employee.employeePropertyValues
        ? [...employee.employeePropertyValues]
        : [],
    };

    this.editedPropertyValues = {};
    if (employee.employeePropertyValues) {
      for (const pv of employee.employeePropertyValues) {
        if (pv.customPropertyId != null && pv.value != null) {
          this.editedPropertyValues[pv.customPropertyId] = pv.value;
        }
      }
    }
  }

  cancelEdit() {
    this.editingEmployeeId = null;
    this.editedEmployee = null;
    this.editedPropertyValues = {};
  }

  saveEdit(employeeId: number) {
    if (!this.editedEmployee) return;

    const payload: Employee = {
      code: this.editedEmployee.code?.trim() || '',
      name: this.editedEmployee.name?.trim() || '',
      employeePropertyValues: [],
    };

    for (const prop of this.properties) {
      if (!prop.id) continue;
      const val = this.editedPropertyValues[prop.id];
      if (val != null && val !== '') {
        payload.employeePropertyValues!.push({
          customPropertyId: prop.id,
          value: val,
        });
      }
    }

    this.isLoading = true;
    this.errorMessage = '';

    this.employeeService.updateEmployee(employeeId, payload).subscribe({
      next: (updated) => {
        const idx = this.employees.findIndex((e) => e.id === employeeId);
        if (idx >= 0) {
          this.employees[idx] = updated;
        }
        this.cancelEdit();
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error updating employee:', error);
        this.errorMessage = 'Failed to update employee';
        this.isLoading = false;
      },
    });
  }
}
