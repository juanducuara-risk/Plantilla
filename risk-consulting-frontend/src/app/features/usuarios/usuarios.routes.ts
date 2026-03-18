import { Routes } from '@angular/router';

export const USUARIOS_ROUTES: Routes = [
  { path: '', redirectTo: 'lista', pathMatch: 'full' },
  {
    path: 'lista',
    loadComponent: () =>
      import('./lista-usuarios/lista-usuarios.component').then(m => m.ListaUsuariosComponent),
  },
  {
    path: 'crear',
    loadComponent: () =>
      import('./crear-usuario/crear-usuario.component').then(m => m.CrearUsuarioComponent),
  },
];

export default USUARIOS_ROUTES;
