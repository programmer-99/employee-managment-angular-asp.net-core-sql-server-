import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

export interface LoginResponse {
  employeeId: number;
  firstName: string;
  lastName: string;
  email: string;
  role: string;
}

export interface Department {
  departmentId: number;
  departmentName: string;
  description?: string;
  isActive: boolean;
  createdDate?: string;
}

export interface Designation {
  designationId: number;
  departmentId: number;
  departmentName?: string;
  designationName: string;
  description?: string;
  isActive: boolean;
  createdDate?: string;
}

export interface Employee {
  employeeId: number;
  firstName: string;
  lastName: string;
  email: string;
  phoneNumber?: string;
  passwordHash?: string;
  roleId: number;
  roleName?: string;
  departmentId: number;
  departmentName?: string;
  designationId: number;
  designationName?: string;
  dateOfBirth?: string;
  gender?: string;
  address?: string;
  joiningDate: string;
  salary?: number;
  isActive: boolean;
}

@Injectable({ providedIn: 'root' })
export class ApiService {
  private apiUrl = 'http://localhost:5193/api';

  constructor(private http: HttpClient) {}

  login(email: string, password: string): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(`${this.apiUrl}/Auth/login`, { email, password });
  }

  getDepartments(): Observable<Department[]> {
    return this.http.get<Department[]>(`${this.apiUrl}/Departments`);
  }

  createDepartment(department: Department): Observable<Department> {
    return this.http.post<Department>(`${this.apiUrl}/Departments`, department);
  }

  updateDepartment(department: Department): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/Departments/${department.departmentId}`, department);
  }

  deleteDepartment(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/Departments/${id}`);
  }

  getDesignations(): Observable<Designation[]> {
    return this.http.get<Designation[]>(`${this.apiUrl}/Designations`);
  }

  getDesignationsByDepartment(departmentId: number): Observable<Designation[]> {
    return this.http.get<Designation[]>(`${this.apiUrl}/Designations/by-department/${departmentId}`);
  }

  createDesignation(designation: Designation): Observable<Designation> {
    return this.http.post<Designation>(`${this.apiUrl}/Designations`, designation);
  }

  updateDesignation(designation: Designation): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/Designations/${designation.designationId}`, designation);
  }

  deleteDesignation(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/Designations/${id}`);
  }

  getEmployees(): Observable<Employee[]> {
    return this.http.get<Employee[]>(`${this.apiUrl}/Employees`);
  }

  getEmployee(id: number): Observable<Employee> {
    return this.http.get<Employee>(`${this.apiUrl}/Employees/${id}`);
  }

  createEmployee(employee: Employee): Observable<{ employeeId: number }> {
    return this.http.post<{ employeeId: number }>(`${this.apiUrl}/Employees`, employee);
  }

  updateEmployee(employee: Employee): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/Employees/${employee.employeeId}`, employee);
  }

  updateOwnProfile(employeeId: number, phoneNumber?: string, address?: string): Observable<void> {
    return this.http.patch<void>(`${this.apiUrl}/Employees/${employeeId}/self`, { phoneNumber, address });
  }

  deleteEmployee(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/Employees/${id}`);
  }
}
