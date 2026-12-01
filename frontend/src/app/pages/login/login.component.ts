import { HttpErrorResponse, HttpStatusCode } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { errorMessage } from '../../utils/form-errors';

@Component({
  selector: 'app-login',
  imports: [
    ReactiveFormsModule,
    RouterLink,
    MatButtonModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
  ],
  templateUrl: './login.component.html',
})
export class LoginComponent {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  protected readonly form = inject(NonNullableFormBuilder).group({
    // Right after sign-up the email comes filled in. It travels in the router state, never in the URL.
    email: [this.router.currentNavigation()?.extras.state?.['email'] ?? '', Validators.required],
    password: ['', Validators.required],
  });
  protected readonly error = signal('');
  protected readonly signingIn = signal(false);
  protected readonly errorMessage = errorMessage;

  protected signIn(): void {
    if (this.form.invalid) {
      return;
    }

    this.signingIn.set(true);
    this.error.set('');
    const { email, password } = this.form.getRawValue();
    this.auth.login(email, password).subscribe({
      next: () => this.router.navigate(['/books']),
      error: (error: HttpErrorResponse) => {
        this.signingIn.set(false);
        this.error.set(
          error.status === HttpStatusCode.Unauthorized
            ? error.error.title
            : 'Could not sign in. Try again.',
        );
      },
    });
  }
}
