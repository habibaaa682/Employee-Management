export interface Employee {
  id?: number;
  code: string;
  name: string;
  employeePropertyValues?: EmployeePropertyValue[];
}

export interface CustomProperty {
  id?: number;
  name: string;
  propertyType: PropertyType;
  isRequired: boolean;
  dropdownOptions?: DropdownOption[];
}

export interface DropdownOption {
  id?: number;
  value: string;
  customPropertyId?: number;
}

export interface EmployeePropertyValue {
  id?: number;
  employeeId?: number;
  customPropertyId: number;
  value: string;
  customProperty?: CustomProperty;
}

export enum PropertyType {
  String = 0,
  Integer = 1,
  Date = 2,
  Dropdown = 3
}
