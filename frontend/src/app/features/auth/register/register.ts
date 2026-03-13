import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { RegisterRequest } from '../../../core/models/auth.models';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './register.html',
  styleUrl: './register.css',
})
export class Register {
  private fb = inject(FormBuilder);
  private authService = inject(AuthService);
  private router = inject(Router);

  errorMessage = '';
  successMessage = '';
  isLoading = false;

  registerForm = this.fb.nonNullable.group({
    fullName: ['', [Validators.required]],
    gender: [''],
    address: ['', [Validators.required]],
    dateOfBirth: ['', [Validators.required]],
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(6)]],
    profilePictureUrl: ['']
  });

  onSubmit(): void {
    if (this.registerForm.invalid) {
      this.registerForm.markAllAsTouched();
      return;
    }

    this.errorMessage = '';
    this.successMessage = '';
    this.isLoading = true;

    const formValue = this.registerForm.getRawValue();

    const payload: RegisterRequest = {
      fullName: formValue.fullName,
      gender: formValue.gender || null,
      address: formValue.address,
      dateOfBirth: new Date(formValue.dateOfBirth).toISOString(),
      email: formValue.email,
      password: formValue.password,
      profilePictureUrl: formValue.profilePictureUrl || null
    };

    this.authService.register(payload).subscribe({
      next: () => {
        this.isLoading = false;
        this.successMessage = 'Registration successful. Please confirm your email before logging in.';
        this.registerForm.reset();
      },
      error: (error) => {
        this.isLoading = false;
        this.errorMessage = error?.error?.message || 'Registration failed.';
      }
    });
  }

  goToLogin(): void {
    this.router.navigateByUrl('/login');
  }
}