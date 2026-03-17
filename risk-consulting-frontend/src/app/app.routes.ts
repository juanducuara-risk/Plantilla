import { Routes } from '@angular/router';

import { authGuard } from './core/guards/auth.guard';
import { roleGuard } from './core/guards/role.guard';
import { AccesoDenegadoComponent } from './features/acceso-denegado/acceso-denegado.component';

export const routes: Routes = [
  { path: '', redirectTo: 'auth/login', pathMatch: 'full' },

  {
    path: 'auth',
    loadChildren: () => import('./features/auth/auth.routes'),
  },
  {
    path: 'formularios',
    loadChildren: () => import('./features/formularios/formularios.routes'),
    canActivate: [authGuard],
  },
  {
    path: 'usuarios',
    loadChildren: () => import('./features/usuarios/usuarios.routes'),
    canActivate: [authGuard, roleGuard],
    data: { roles: ['Administrador'] },
  },
  {
    path: 'revisiones',
    loadChildren: () => import('./features/revisiones/revisiones.routes'),
    canActivate: [authGuard],
  },
  {
    path: 'scoring',
    loadChildren: () => import('./features/scoring/scoring.routes'),
    canActivate: [authGuard],
  },

  { path: 'acceso-denegado', component: AccesoDenegadoComponent },
  { path: '**', redirectTo: 'auth/login' },
];
