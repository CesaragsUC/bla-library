import { HttpErrorResponse, HttpStatusCode } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSnackBar } from '@angular/material/snack-bar';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { errorMessage, showApiErrors } from '../../utils/form-errors';

@Component({
  selector: 'app-register',
  imports: [
    ReactiveFormsModule,
    RouterLink,
    MatButtonModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
  ],
  templateUrl: './register.component.html',
})
export class RegisterComponent {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly snackBar = inject(MatSnackBar);

  protected readonly form = inject(NonNullableFormBuilder).group({
    name: ['', Validators.required],
    email: ['', Validators.required],
    password: ['', Validators.required],
  });
  protected readonly saving = signal(false);
  protected readonly errorMessage = errorMessage;

  protected register(): void {
    if (this.form.invalid) {
      return;
    }

    this.saving.set(true);
    const { name, email, password } = this.form.getRawValue();
    this.auth.register(name, email, password).subscribe({
      next: () => {
        this.snackBar.open('Account created. Sign in to continue.', 'OK');
        this.router.navigate(['/login'], { state: { email } });
      },
      error: (error: HttpErrorResponse) => {
        this.saving.set(false);
        if (error.status === HttpStatusCode.Conflict) {
          this.form.controls.email.setErrors({ api: error.error.title });
        } else if (error.status === HttpStatusCode.BadRequest) {
          showApiErrors(this.form, error);
        } else {
          this.snackBar.open('Could not create the account. Try again.', 'OK');
        }
      },
    });
  }
}
