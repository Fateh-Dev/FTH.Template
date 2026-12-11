import { CanActivateFn, Router } from '@angular/router';
import { inject } from '@angular/core';
import { AuthService } from './auth.service';

/**
 * Blocks navigation to protected routes when no access token is present.
 * Role-based checks belong in feature-level guards (e.g. employeesGuard).
 */
export const authGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);

  if (auth.isAuthenticated()) {
    return true;
  }

  void router.navigate(['/login']);
  return false;
};
