import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';

@Component({
  selector: 'app-acceso-denegado',
  standalone: true,
  imports: [RouterLink, MatButtonModule],
  template: `
    <div class="min-h-screen flex flex-col items-center justify-center gap-6 text-center p-8">
      <h1 class="text-6xl font-bold text-red-500">403</h1>
      <p class="text-xl text-gray-700">No tiene permisos para acceder a esta página.</p>
      <a mat-flat-button color="primary" routerLink="/">Volver al inicio</a>
    </div>
  `,
})
export class AccesoDenegadoComponent {}
