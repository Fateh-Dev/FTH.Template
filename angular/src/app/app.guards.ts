import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { SessionService } from './features/workspace/session.service';
import { ToastService } from './features/workspace/toast.service';

/** Blocks child routes until the session is restored; sends anonymous users to /login. */
export const authGuard: CanActivateFn = () => {
  const session = inject(SessionService);
  const router = inject(Router);
  return session.user() ? true : router.createUrlTree(['/login']);
};

/** Keeps authenticated users away from the login screen. */
export const loginGuard: CanActivateFn = () => {
  const session = inject(SessionService);
  const router = inject(Router);
  return session.user() ? router.createUrlTree([`/${session.defaultLandingPage()}`]) : true;
};

/** Blocks a route when the active role lacks `<resource>.view`. */
export const permissionGuard = (resource: string): CanActivateFn => () => {
  const session = inject(SessionService);
  const router = inject(Router);
  const toast = inject(ToastService);
  if (session.can(`${resource}.view`)) return true;
  toast.show(session.lang() === 'ar' ? 'ليس لديك إذن للوصول إلى هذه الصفحة.' : 'Votre rôle ne permet pas d’accéder à cet espace.');
  return router.createUrlTree([`/${session.defaultLandingPage()}`]);
};
