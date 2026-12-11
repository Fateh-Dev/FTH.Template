import { HttpInterceptorFn, HttpErrorResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from './auth.service';
import { catchError, throwError } from 'rxjs';

/**
 * On 401 responses, clears auth state and redirects to /login.
 * 403 responses are surfaced to the caller (permission denied is app-level).
 */
export const unauthInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthService);
  const router = inject(Router);

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      if (error.status === 401) {
        auth.clear();
        void router.navigate(['/login']);
      }
      return throwError(() => error);
    })
  );
};
