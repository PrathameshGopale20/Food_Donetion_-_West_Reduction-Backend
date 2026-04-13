import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { SessionService } from '../services/session';

export const roleGuard: CanActivateFn = (route) => {
  const session = inject(SessionService);
  const router = inject(Router);

  if (!session.isLoggedIn()) {
    return router.parseUrl('/login');
  }

  const allowed: string[] | undefined = route.data?.['roles'];
  const role = session.getRole();

  if (!allowed || allowed.length === 0) {
    return true;
  }

  if (role && allowed.includes(role)) {
    return true;
  }

  return router.parseUrl('/login');
};
