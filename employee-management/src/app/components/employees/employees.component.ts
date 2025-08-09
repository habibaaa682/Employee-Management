import { Component, Input, Output, EventEmitter, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClientModule } from '@angular/common/http';
import { EmployeeService } from '../../services/employee.service';
import {
  Employee,
  CustomProperty,
  PropertyType,
  EmployeePropertyValue,
} from '../../models/employee.models';

@Component({
  selector: 'app-add-employee',
  standalone: true,
  imports: [CommonModule, FormsModule, HttpClientModule],
  templateUrl: './employees.component.html',
})
export class EmployeeComponent implements OnInit {
  @Input() properties: CustomProperty[] = [];
  @Output() employeeSaved = new EventEmitter<Employee>();

  employee: Employee = { code: '', name: '' };
  customPropertyValues: { [propertyId: number]: string } = {};
  isLoading = false;
  errorMessage = '';
  successMessage = '';
  PropertyType = PropertyType;

  constructor(private employeeService: EmployeeService) {}

  ngOnInit() {
    this.initializeCustomPropertyValues();
  }

  ngOnChanges() {
    this.initializeCustomPropertyValues();
  }

  initializeCustomPropertyValues() {
    this.customPropertyValues = {};
    this.properties.forEach((prop) => {
      if (prop.id) {
        this.customPropertyValues[prop.id] = '';
      }
    });
  }

  submitForm() {
    if (!this.validateForm()) {
      return;
    }

    this.isLoading = true;
    this.errorMessage = '';
    this.successMessage = '';

    const employeePropertyValues: EmployeePropertyValue[] = [];

    this.properties.forEach((prop) => {
      if (prop.id && this.customPropertyValues[prop.id]) {
        employeePropertyValues.push({
          customPropertyId: prop.id,
          value: this.customPropertyValues[prop.id],
        });
      }
    });

    const employeeData: Employee = {
      code: this.employee.code.trim(),
      name: this.employee.name.trim(),
      employeePropertyValues: employeePropertyValues,
    };

    this.employeeService.addEmployee(employeeData).subscribe({
      next: (createdEmployee) => {
        this.successMessage = 'Employee added successfully!';
        this.employeeSaved.emit(createdEmployee);
        this.resetForm();
        this.isLoading = false;
        setTimeout(() => {
          this.successMessage = '';
        }, 3000);
      },
      error: (error) => {
        console.error('Error adding employee:', error);
        this.errorMessage = 'Failed to add employee. Please try again.';
        this.isLoading = false;
      },
    });
  }

  validateForm(): boolean {
    if (!this.employee.code.trim()) {
      this.errorMessage = 'Employee code is required';
      return false;
    }

    if (!this.employee.name.trim()) {
      this.errorMessage = 'Employee name is required';
      return false;
    }
    for (const prop of this.properties) {
      if (
        prop.isRequired &&
        prop.id &&
        !this.customPropertyValues[prop.id]?.trim()
      ) {
        this.errorMessage = `${prop.name} is required`;
        return false;
      }
      if (
        prop.propertyType === PropertyType.Integer &&
        prop.id &&
        this.customPropertyValues[prop.id]
      ) {
        const value = this.customPropertyValues[prop.id];
        if (!/^\d+$/.test(value)) {
          this.errorMessage = `${prop.name} must be a valid integer`;
          return false;
        }
      }
    }

    this.errorMessage = '';
    return true;
  }

  resetForm() {
    this.employee = { code: '', name: '' };
    this.initializeCustomPropertyValues();
    this.errorMessage = '';
  }

  getPropertyDisplayValue(property: CustomProperty): string {
    if (!property.id) return '';

    const value = this.customPropertyValues[property.id];
    if (!value) return '';

    switch (property.propertyType) {
      case PropertyType.Date:
        return new Date(value).toLocaleDateString();
      default:
        return value;
    }
  }
}
