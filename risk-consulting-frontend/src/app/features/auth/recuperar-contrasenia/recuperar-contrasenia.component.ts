import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';

@Component({
  selector: 'app-recuperar-contrasenia',
  standalone: true,
  imports: [RouterLink, MatButtonModule],
  template: `
    <div class="min-h-screen flex items-center justify-center">
      <div class="text-center">
        <h2 class="text-xl font-semibold mb-4">Recuperar contraseña</h2>
        <p class="text-gray-500 mb-4">Módulo en construcción.</p>
        <a mat-stroked-button routerLink="/auth/login">Volver al login</a>
      </div>
    </div>
  `,
})
export class RecuperarContraseniaComponent {}
