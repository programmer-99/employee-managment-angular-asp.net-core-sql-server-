import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService, Department, Designation, Employee } from '../../services/api.service';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-hr-dashboard',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './hr-dashboard.component.html'
})
export class HrDashboardComponent implements OnInit {
  activeTab = 'employees';
  message = '';

  departments: Department[] = [];
  designations: Designation[] = [];
  employees: Employee[] = [];

  departmentForm: Department = this.emptyDepartment();
  designationForm: Designation = this.emptyDesignation();
  employeeForm: Employee = this.emptyEmployee();

  constructor(
    private apiService: ApiService,
    public authService: AuthService
  ) {}

  ngOnInit(): void {
    this.loadAll();
  }

  loadAll(): void {
    this.apiService.getDepartments().subscribe((data) => this.departments = data);
    this.apiService.getDesignations().subscribe((data) => this.designations = data);
    this.apiService.getEmployees().subscribe((data) => this.employees = data);
  }

  saveDepartment(): void {
    const afterSave = () => {
      this.message = 'Department saved.';
      this.departmentForm = this.emptyDepartment();
      this.loadAll();
    };

    if (this.departmentForm.departmentId) {
      this.apiService.updateDepartment(this.departmentForm).subscribe(afterSave);
    } else {
      this.apiService.createDepartment(this.departmentForm).subscribe(afterSave);
    }
  }

  editDepartment(department: Department): void {
    this.departmentForm = { ...department };
  }

  deleteDepartment(id: number): void {
    if (confirm('Delete this department?')) {
      this.apiService.deleteDepartment(id).subscribe(() => this.loadAll());
    }
  }

  saveDesignation(): void {
    const afterSave = () => {
      this.message = 'Designation saved.';
      this.designationForm = this.emptyDesignation();
      this.loadAll();
    };

    if (this.designationForm.designationId) {
      this.apiService.updateDesignation(this.designationForm).subscribe(afterSave);
    } else {
      this.apiService.createDesignation(this.designationForm).subscribe(afterSave);
    }
  }

  editDesignation(designation: Designation): void {
    this.designationForm = { ...designation };
  }

  deleteDesignation(id: number): void {
    if (confirm('Delete this designation?')) {
      this.apiService.deleteDesignation(id).subscribe(() => this.loadAll());
    }
  }

  saveEmployee(): void {
    const employee = this.cleanEmployee(this.employeeForm);
    const afterSave = () => {
      this.message = 'Employee saved.';
      this.employeeForm = this.emptyEmployee();
      this.loadAll();
    };

    if (employee.employeeId) {
      this.apiService.updateEmployee(employee).subscribe(afterSave);
    } else {
      this.apiService.createEmployee(employee).subscribe(afterSave);
    }
  }

  editEmployee(employee: Employee): void {
    this.employeeForm = { ...employee, passwordHash: '' };
  }

  deleteEmployee(id: number): void {
    if (confirm('Delete this employee?')) {
      this.apiService.deleteEmployee(id).subscribe(() => this.loadAll());
    }
  }

  filteredDesignations(): Designation[] {
    return this.designations.filter(item => item.departmentId == this.employeeForm.departmentId);
  }

  emptyDepartment(): Department {
    return {
      departmentId: 0,
      departmentName: '',
      description: '',
      isActive: true
    };
  }

  emptyDesignation(): Designation {
    return {
      designationId: 0,
      departmentId: 0,
      designationName: '',
      description: '',
      isActive: true
    };
  }

  emptyEmployee(): Employee {
    return {
      employeeId: 0,
      firstName: '',
      lastName: '',
      email: '',
      phoneNumber: '',
      passwordHash: '',
      roleId: 1,
      departmentId: 0,
      designationId: 0,
      dateOfBirth: '',
      gender: '',
      address: '',
      joiningDate: new Date().toISOString().substring(0, 10),
      salary: 0,
      isActive: true
    };
  }

  private cleanEmployee(employee: Employee): Employee {
    return {
      ...employee,
      dateOfBirth: employee.dateOfBirth || undefined,
      salary: employee.salary || undefined
    };
  }
}
