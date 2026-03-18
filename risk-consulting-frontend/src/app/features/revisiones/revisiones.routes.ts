import { Routes } from '@angular/router';
import { roleGuard } from '../../core/guards/role.guard';

export const REVISIONES_ROUTES: Routes = [
  { path: '', redirectTo: 'bandeja-dm', pathMatch: 'full' },
  {
    path: 'bandeja-dm',
    canActivate: [roleGuard],
    data: { roles: ['VerificadorDM', 'Administrador'] },
    loadComponent: () =>
      import('./bandeja-revision-dm/bandeja-revision-dm.component').then(
        m => m.BandejaRevisionDmComponent,
      ),
  },
  {
    path: 'bandeja-compliance',
    canActivate: [roleGuard],
    data: { roles: ['VerificadorCompliance', 'Administrador'] },
    loadComponent: () =>
      import('./bandeja-revision-compliance/bandeja-revision-compliance.component').then(
        m => m.BandejaRevisionComplianceComponent,
      ),
  },
];

export default REVISIONES_ROUTES;
