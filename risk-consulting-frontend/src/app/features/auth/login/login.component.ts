import { Component, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';

import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';

import { AuthService } from '../../../core/auth/auth.service';
import { ApiError } from '../../../core/models/api-response.model';
import { RolUsuario } from '../../../core/models/auth.model';

const RUTA_POR_ROL: Record<RolUsuario, string> = {
  Administrador:          '/contrapartes',
  VerificadorDM:          '/revisiones/bandeja-dm',
  VerificadorCompliance:  '/revisiones/bandeja-compliance',
  UsuarioExterno:         '/contraparte/dashboard',
};

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    RouterLink,
    MatButtonModule,
    MatCardModule,
    MatFormFieldModule,
    MatIconModule,
    MatInputModule,
    MatProgressSpinnerModule,
  ],
  templateUrl: './login.component.html',
})
export class LoginComponent {
  private readonly authService = inject(AuthService);
  private readonly router      = inject(Router);
  private readonly fb          = inject(NonNullableFormBuilder);

  readonly form = this.fb.group({
    usuarioOIdentificacion: ['', Validators.required],
    password:               ['', Validators.required],
  });

  readonly cargando       = signal(false);
  readonly ocultarPassword = signal(true);
  readonly errorMessage   = signal<string | null>(null);

  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.cargando.set(true);
    this.errorMessage.set(null);

    this.authService.login(this.form.getRawValue()).subscribe({
      next: auth => {
        const ruta = RUTA_POR_ROL[auth.perfil.rol] ?? '/formularios';
        void this.router.navigate([ruta]);
      },
      error: (err: unknown) => {
        this.cargando.set(false);
        this.errorMessage.set(this.extraerMensaje(err));
      },
    });
  }

  private extraerMensaje(err: unknown): string {
    if (err instanceof HttpErrorResponse) {
      const apiError = (err.error as { error?: ApiError })?.error;
      return apiError?.message ?? 'Error al conectar con el servidor.';
    }
    if (err instanceof Error) return err.message;
    return 'Ocurrió un error inesperado.';
  }
}
