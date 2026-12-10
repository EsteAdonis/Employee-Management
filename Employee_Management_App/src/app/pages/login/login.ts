import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { finalize } from 'rxjs';
import { EmployeeService } from '../../services/employee.service';

@Component({
  imports: [FormsModule],
  selector: 'app-login',
  styleUrl: './login.css',
  templateUrl: './login.html',
})
export class Login {
  private readonly employeeService = inject(EmployeeService);
  private readonly router = inject(Router);

  protected loginModel = {
    Email: '',
    ContactNumber: '',
  };
  protected isSubmitting = false;
  protected errorMessage: string | null = null;

  protected onContactNumberChange(value: string): void {
    this.loginModel.ContactNumber = value.replace(/\D/g, '').slice(0, 10);
  }

  protected onSubmit(): void {
    if (this.isSubmitting) {
      return;
    }

    this.errorMessage = null;
    this.isSubmitting = true;

    this.employeeService
      .login({
        email: this.loginModel.Email.trim(),
        contactNumber: this.loginModel.ContactNumber.trim(),
      })
      .pipe(finalize(() => (this.isSubmitting = false)))
      .subscribe({
        next: () => {
          void this.router.navigateByUrl('/dashboard');
        },
        error: (error: unknown) => {
          this.errorMessage = this.getLoginErrorMessage(error);
        },
      });
  }

  private getLoginErrorMessage(error: unknown): string {
    if (!(error instanceof HttpErrorResponse)) {
      return 'Unable to sign in right now. Please try again.';
    }

    if (error.status === 401) {
      return 'The email address or contact number is incorrect.';
    }

    if (error.status === 0) {
      return 'Cannot reach the employee service. Check that the Web API is running and try again.';
    }

    if (error.status === 400) {
      return 'Enter a valid email address and contact number.';
    }

    return 'The employee service could not sign you in. Please try again.';
  }
}
