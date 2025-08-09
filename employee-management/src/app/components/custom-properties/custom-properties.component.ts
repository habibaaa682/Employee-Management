import { Component, EventEmitter, Output, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { PropertyService } from '../../services/property.service';
import {
  CustomProperty,
  PropertyType,
  DropdownOption,
} from '../../models/employee.models';

@Component({
  selector: 'app-custom-properties',
  imports: [CommonModule, FormsModule],
  templateUrl: './custom-properties.component.html',
})
export class CustomPropertiesComponent implements OnInit {
  @Output() propertiesChange = new EventEmitter<CustomProperty[]>();

  property: CustomProperty = {
    name: '',
    propertyType: PropertyType.String,
    isRequired: false,
    dropdownOptions: [],
  };

  properties: CustomProperty[] = [];
  newOption = '';
  PropertyType = PropertyType;
  isLoading = false;
  errorMessage = '';

  constructor(private propertyService: PropertyService) {}

  ngOnInit() {
    this.loadProperties();
  }

  loadProperties() {
    this.isLoading = true;
    this.propertyService.getProperties().subscribe({
      next: (properties) => {
        this.properties = properties;
        this.propertiesChange.emit(this.properties);
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error loading properties:', error);
        this.errorMessage = 'Failed to load properties';
        this.isLoading = false;
      },
    });
  }

  addProperty() {
    if (!this.property.name.trim()) {
      this.errorMessage = 'Property name is required';
      return;
    }

    if (
      this.properties.some(
        (p) => p.name.toLowerCase() === this.property.name.toLowerCase()
      )
    ) {
      this.errorMessage = 'Property name already exists';
      return;
    }

    this.isLoading = true;
    this.errorMessage = '';

    const newProperty: CustomProperty = {
      name: this.property.name.trim(),
      propertyType: this.property.propertyType,
      isRequired: this.property.isRequired,
      dropdownOptions:
        this.property.dropdownOptions?.map((opt) => ({ value: opt.value })) ||
        [],
    };

    this.propertyService.addProperty(newProperty).subscribe({
      next: (createdProperty) => {
        this.properties.push(createdProperty);
        this.propertiesChange.emit(this.properties);
        this.resetForm();
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error adding property:', error);
        this.errorMessage = 'Failed to add property';
        this.isLoading = false;
      },
    });
  }

  addOption() {
    if (this.newOption.trim()) {
      if (!this.property.dropdownOptions) {
        this.property.dropdownOptions = [];
      }
      const trimmedOption = this.newOption.trim();
      if (
        trimmedOption.toLowerCase() === this.property.name.trim().toLowerCase()
      ) {
        this.errorMessage = 'Option cannot be the same as the property name';
        return;
      }
      if (
        !this.property.dropdownOptions.some(
          (opt) => opt.value.toLowerCase() === trimmedOption.toLowerCase()
        )
      ) {
        this.property.dropdownOptions.push({ value: trimmedOption });
        this.newOption = '';
      } else {
        this.errorMessage = 'Option already exists';
      }
    }
  }

  removeOption(index: number) {
    if (this.property.dropdownOptions) {
      this.property.dropdownOptions.splice(index, 1);
    }
  }

  deleteProperty(propertyId: number) {
    if (
      confirm(
        'Are you sure you want to delete this property? This will also remove all employee data for this property.'
      )
    ) {
      this.isLoading = true;
      this.propertyService.deleteProperty(propertyId).subscribe({
        next: () => {
          this.properties = this.properties.filter((p) => p.id !== propertyId);
          this.propertiesChange.emit(this.properties);
          this.isLoading = false;
        },
        error: (error) => {
          console.error('Error deleting property:', error);
          this.errorMessage = 'Failed to delete property';
          this.isLoading = false;
        },
      });
    }
  }

  resetForm() {
    this.property = {
      name: '',
      propertyType: PropertyType.String,
      isRequired: false,
      dropdownOptions: [],
    };
    this.newOption = '';
    this.errorMessage = '';
  }

  getPropertyTypeText(type: PropertyType): string {
    switch (type) {
      case PropertyType.String:
        return 'String';
      case PropertyType.Integer:
        return 'Integer';
      case PropertyType.Date:
        return 'Date';
      case PropertyType.Dropdown:
        return 'Dropdown';
      default:
        return 'Unknown';
    }
  }
}
