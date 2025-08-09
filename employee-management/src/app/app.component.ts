import { Component, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { EmployeeComponent } from './components/employees/employees.component';
import { CustomPropertiesComponent } from './components/custom-properties/custom-properties.component';
import { EmployeeListComponent } from './components/employee-list/employee-list.component';
import { Employee, CustomProperty } from './models/employee.models';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [
    CommonModule,
    CustomPropertiesComponent,
    EmployeeComponent,
    EmployeeListComponent,
  ],
  templateUrl: './app.component.html',
})
export class AppComponent {
  @ViewChild(EmployeeListComponent)
  employeeListComponent!: EmployeeListComponent;

  properties: CustomProperty[] = [];
  employees: Employee[] = [];

  updateProperties(newProps: CustomProperty[]) {
    this.properties = newProps;
  }

  onEmployeeSaved(emp: Employee) {
    if (this.employeeListComponent) {
      this.employeeListComponent.refreshEmployeeList();
    }
  }
}
