import { Routes } from '@angular/router';

export const DECLARACIONES_ROUTES: Routes = [
  { path: '', redirectTo: 'lista', pathMatch: 'full' },
  {
    path: 'lista',
    loadComponent: () =>
      import('./lista-declaraciones/lista-declaraciones.component').then(m => m.ListaDeclaracionesComponent),
  },
];

export default DECLARACIONES_ROUTES;
