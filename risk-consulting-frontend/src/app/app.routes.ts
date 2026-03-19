import { Routes } from '@angular/router';

import { authGuard } from './core/guards/auth.guard';
import { roleGuard } from './core/guards/role.guard';
import { AccesoDenegadoComponent } from './features/acceso-denegado/acceso-denegado.component';
import { MainLayoutComponent } from './shared/layout/main-layout.component';

export const routes: Routes = [
  { path: '', redirectTo: 'home', pathMatch: 'full' },

  // ── Rutas públicas (sin layout) ───────────────────────────────────────────
  {
    path: 'auth',
    loadChildren: () => import('./features/auth/auth.routes'),
  },
  {
    path: 'registro',
    loadComponent: () =>
      import('./features/registro/registro.component').then(m => m.RegistroComponent),
  },

  // ── Rutas autenticadas (con sidebar + navbar) ─────────────────────────────
  {
    path: '',
    component: MainLayoutComponent,
    canActivate: [authGuard],
    children: [
      {
        path: 'home',
        loadComponent: () =>
          import('./features/home/home.component').then(m => m.HomeComponent),
      },
      {
        path: 'formularios',
        loadChildren: () => import('./features/formularios/formularios.routes'),
      },
      {
        path: 'usuarios',
        loadChildren: () => import('./features/usuarios/usuarios.routes'),
        canActivate: [roleGuard],
        data: { roles: ['Administrador'] },
      },
      {
        path: 'revisiones',
        loadChildren: () => import('./features/revisiones/revisiones.routes'),
      },
      {
        path: 'scoring',
        loadChildren: () => import('./features/scoring/scoring.routes'),
      },
      {
        path: 'contrapartes',
        loadChildren: () => import('./features/contrapartes/contrapartes.routes'),
        canActivate: [roleGuard],
        data: { roles: ['Administrador'] },
      },
      {
        path: 'declaraciones',
        loadChildren: () => import('./features/declaraciones/declaraciones.routes'),
        canActivate: [roleGuard],
        data: { roles: ['Administrador'] },
      },
      {
        path: 'contraparte/dashboard',
        loadComponent: () =>
          import('./features/contraparte/dashboard/dashboard-contraparte.component')
            .then(m => m.DashboardContraparteComponent),
        canActivate: [roleGuard],
        data: { roles: ['UsuarioExterno'] },
      },
    ],
  },

  { path: 'acceso-denegado', component: AccesoDenegadoComponent },
  { path: '**', redirectTo: 'auth/login' },
];
