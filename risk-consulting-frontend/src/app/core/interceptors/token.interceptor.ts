import { HttpErrorResponse, HttpInterceptorFn, HttpRequest } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, switchMap, throwError } from 'rxjs';

import { AuthService } from '../auth/auth.service';

const AUTH_URLS = ['/auth/login', '/auth/refresh'];

function esUrlAuth(url: string): boolean {
  return AUTH_URLS.some(path => url.includes(path));
}

function clonarConToken(req: HttpRequest<unknown>, token: string): HttpRequest<unknown> {
  return req.clone({
    setHeaders: { Authorization: `Bearer ${token}` },
  });
}

export const tokenInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const router      = inject(Router);

  // No tocar peticiones que ya traen su propio Authorization
  if (req.headers.has('Authorization')) {
    return next(req);
  }

  const token       = authService.getAccessToken();
  const reqConToken = token ? clonarConToken(req, token) : req;

  return next(reqConToken).pipe(
    catchError((error: unknown) => {
      if (!(error instanceof HttpErrorResponse)) {
        return throwError(() => error);
      }

      if (error.status === 403) {
        void router.navigate(['/acceso-denegado']);
        return throwError(() => error);
      }

      if (error.status === 401 && !esUrlAuth(req.url)) {
        return authService.refreshToken().pipe(
          switchMap(auth => {
            return next(clonarConToken(req, auth.accessToken));
          }),
          catchError(refreshError => {
            authService.logout();
            return throwError(() => refreshError);
          }),
        );
      }

      return throwError(() => error);
    }),
  );
};
