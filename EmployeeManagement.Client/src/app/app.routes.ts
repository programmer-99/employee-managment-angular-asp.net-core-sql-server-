import { Routes } from '@angular/router';
import { authGuard } from './guards/auth.guard';
import { roleGuard } from './guards/role.guard';
import { EmployeeDashboardComponent } from './pages/employee-dashboard/employee-dashboard.component';
import { HrDashboardComponent } from './pages/hr-dashboard/hr-dashboard.component';
import { LoginComponent } from './pages/login/login.component';

export const routes: Routes = [
  { path: '', component: LoginComponent },
  {
    path: 'employee',
    component: EmployeeDashboardComponent,
    canActivate: [authGuard, roleGuard],
    data: { role: 'Employee' }
  },
  {
    path: 'hr',
    component: HrDashboardComponent,
    canActivate: [authGuard, roleGuard],
    data: { role: 'HR' }
  },
  { path: '**', redirectTo: '' }
];
