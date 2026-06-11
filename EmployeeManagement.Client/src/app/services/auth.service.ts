import { Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { LoginResponse } from './api.service';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private key = 'ems_user';

  constructor(private router: Router) {}

  saveUser(user: LoginResponse): void {
    localStorage.setItem(this.key, JSON.stringify(user));
  }

  getUser(): LoginResponse | null {
    const savedUser = localStorage.getItem(this.key);
    return savedUser ? JSON.parse(savedUser) : null;
  }

  isLoggedIn(): boolean {
    return this.getUser() !== null;
  }

  logout(): void {
    localStorage.removeItem(this.key);
    this.router.navigate(['/']);
  }
}
