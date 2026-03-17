import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';

import { AuthService } from '../auth/auth.service';
import { RolUsuario } from '../models/auth.model';

export const roleGuard: CanActivateFn = route => {
  const authService  = inject(AuthService);
  const router       = inject(Router);

  const rolesPermitidos = route.data['roles'] as RolUsuario[] | undefined;

  if (!rolesPermitidos || rolesPermitidos.length === 0) {
    return true;
  }

  const rolActual = authService.currentRol();

  if (rolActual && rolesPermitidos.includes(rolActual)) {
    return true;
  }

  return router.createUrlTree(['/acceso-denegado']);
};
