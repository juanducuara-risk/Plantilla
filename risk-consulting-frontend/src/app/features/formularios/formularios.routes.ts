import { Routes } from '@angular/router';

export const FORMULARIOS_ROUTES: Routes = [
  { path: '', redirectTo: 'lista', pathMatch: 'full' },
  {
    path: 'lista',
    loadComponent: () =>
      import('./lista-formularios/lista-formularios.component').then(
        m => m.ListaFormulariosComponent,
      ),
  },
  {
    path: ':id/wizard',
    loadComponent: () =>
      import('./formulario-wizard/formulario-wizard.component').then(
        m => m.FormularioWizardComponent,
      ),
  },
  {
    path: ':id/detalle',
    loadComponent: () =>
      import('./detalle-formulario/detalle-formulario.component').then(
        m => m.DetalleFormularioComponent,
      ),
  },
];

export default FORMULARIOS_ROUTES;
