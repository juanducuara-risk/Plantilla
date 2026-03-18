import { Routes } from '@angular/router';

export const CONTRAPARTES_ROUTES: Routes = [
  { path: '', redirectTo: 'lista', pathMatch: 'full' },
  {
    path: 'lista',
    loadComponent: () =>
      import('./lista-contrapartes/lista-contrapartes.component').then(m => m.ListaContrapartesComponent),
  },
];

export default CONTRAPARTES_ROUTES;
