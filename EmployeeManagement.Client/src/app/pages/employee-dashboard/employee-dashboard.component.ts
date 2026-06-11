import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService, Employee } from '../../services/api.service';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-employee-dashboard',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './employee-dashboard.component.html'
})
export class EmployeeDashboardComponent implements OnInit {
  employee?: Employee;
  message = '';

  constructor(
    private apiService: ApiService,
    public authService: AuthService
  ) {}

  ngOnInit(): void {
    const user = this.authService.getUser();
    if (user) {
      this.apiService.getEmployee(user.employeeId).subscribe((employee) => {
        this.employee = employee;
      });
    }
  }

  save(): void {
    if (!this.employee) {
      return;
    }

    this.apiService.updateOwnProfile(
      this.employee.employeeId,
      this.employee.phoneNumber,
      this.employee.address
    ).subscribe(() => {
      this.message = 'Profile updated successfully.';
    });
  }
}
