import { Routes } from '@angular/router';

export const AUTH_ROUTES: Routes = [
  {
    path: 'login',
    loadComponent: () =>
      import('./login/login.component').then(m => m.LoginComponent),
  },
  {
    path: 'recuperar-contrasenia',
    loadComponent: () =>
      import('./recuperar-contrasenia/recuperar-contrasenia.component').then(
        m => m.RecuperarContraseniaComponent,
      ),
  },
  { path: '', redirectTo: 'login', pathMatch: 'full' },
];

export default AUTH_ROUTES;
