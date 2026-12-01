import { HttpErrorResponse, HttpInterceptorFn, HttpStatusCode } from '@angular/common/http';
import { inject } from '@angular/core';
import { MatSnackBar } from '@angular/material/snack-bar';
import { Router } from '@angular/router';
import { catchError, EMPTY, throwError } from 'rxjs';
import { AuthService } from '../services/auth.service';

export const authInterceptor: HttpInterceptorFn = (request, next) => {
  const auth = inject(AuthService);
  const router = inject(Router);
  const snackBar = inject(MatSnackBar);

  const token = auth.token();
  const authorizedRequest = token
    ? request.clone({ setHeaders: { Authorization: `Bearer ${token}` } })
    : request;

  return next(authorizedRequest).pipe(
    catchError((error: HttpErrorResponse) => {
      // On the login route a 401 means a wrong password, not an expired session.
      if (error.status !== HttpStatusCode.Unauthorized || request.url.endsWith('/auth/login')) {
        return throwError(() => error);
      }

      // The session is over: the page that made the call has nothing left to do, so the error stops here.
      auth.logout();
      snackBar.open('Your session has expired', 'OK');
      router.navigate(['/login']);
      return EMPTY;
    }),
  );
};
