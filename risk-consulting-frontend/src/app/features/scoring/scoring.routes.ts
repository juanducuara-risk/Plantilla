import { Routes } from '@angular/router';

export const SCORING_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./dashboard-scoring/dashboard-scoring.component').then(m => m.DashboardScoringComponent),
  },
];

export default SCORING_ROUTES;
