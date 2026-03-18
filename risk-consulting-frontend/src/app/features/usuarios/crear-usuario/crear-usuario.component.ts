import { Component, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatIconModule } from '@angular/material/icon';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { HttpErrorResponse } from '@angular/common/http';

import { UsuarioService } from '../../../core/services/usuario.service';
import { ApiError } from '../../../core/models/api-response.model';

const ROLES = [
  { id: 1, label: 'Administrador' },
  { id: 2, label: 'Verificador DM' },
  { id: 3, label: 'Verificador Compliance' },
];

@Component({
  selector: 'app-crear-usuario',
  standalone: true,
  imports: [ReactiveFormsModule, MatButtonModule, MatFormFieldModule, MatInputModule, MatSelectModule, MatIconModule, MatSnackBarModule],
  template: `
    <div class="p-6 max-w-xl mx-auto">
      <div class="flex items-center gap-3 mb-6">
        <button mat-icon-button (click)="router.navigate(['/usuarios'])">
          <mat-icon>arrow_back</mat-icon>
        </button>
        <h1 class="text-2xl font-bold text-gray-800">Nuevo Usuario</h1>
      </div>

      <div class="bg-white rounded-xl border border-gray-200 shadow-sm p-6">
        <form [formGroup]="form" (ngSubmit)="onSubmit()" class="space-y-4">

          <mat-form-field appearance="outline" class="w-full">
            <mat-label>Nombre completo</mat-label>
            <input matInput formControlName="nombreCompleto" />
            @if (form.get('nombreCompleto')?.invalid && form.get('nombreCompleto')?.touched) {
              <mat-error>Campo requerido</mat-error>
            }
          </mat-form-field>

          <mat-form-field appearance="outline" class="w-full">
            <mat-label>Nombre de usuario</mat-label>
            <input matInput formControlName="usuario" />
            @if (form.get('usuario')?.invalid && form.get('usuario')?.touched) {
              <mat-error>Campo requerido</mat-error>
            }
          </mat-form-field>

          <mat-form-field appearance="outline" class="w-full">
            <mat-label>Email</mat-label>
            <input matInput type="email" formControlName="email" />
            @if (form.get('email')?.hasError('required') && form.get('email')?.touched) {
              <mat-error>Campo requerido</mat-error>
            }
            @if (form.get('email')?.hasError('email') && form.get('email')?.touched) {
              <mat-error>Email inválido</mat-error>
            }
          </mat-form-field>

          <mat-form-field appearance="outline" class="w-full">
            <mat-label>Rol</mat-label>
            <mat-select formControlName="idRol">
              @for (rol of roles; track rol.id) {
                <mat-option [value]="rol.id">{{ rol.label }}</mat-option>
              }
            </mat-select>
          </mat-form-field>

          <mat-form-field appearance="outline" class="w-full">
            <mat-label>Contraseña</mat-label>
            <input matInput [type]="ocultarPassword() ? 'password' : 'text'" formControlName="password" />
            <button mat-icon-button matSuffix type="button" (click)="ocultarPassword.update(v => !v)">
              <mat-icon>{{ ocultarPassword() ? 'visibility_off' : 'visibility' }}</mat-icon>
            </button>
            @if (form.get('password')?.hasError('required') && form.get('password')?.touched) {
              <mat-error>Campo requerido</mat-error>
            }
            @if (form.get('password')?.hasError('minlength') && form.get('password')?.touched) {
              <mat-error>Mínimo 8 caracteres</mat-error>
            }
          </mat-form-field>

          @if (errorMessage()) {
            <p class="text-sm text-red-600 bg-red-50 rounded px-3 py-2">{{ errorMessage() }}</p>
          }

          <div class="flex justify-end gap-3 pt-2">
            <button mat-button type="button" (click)="router.navigate(['/usuarios'])">Cancelar</button>
            <button mat-flat-button color="primary" type="submit" [disabled]="guardando()">
              {{ guardando() ? 'Guardando...' : 'Crear usuario' }}
            </button>
          </div>

        </form>
      </div>
    </div>
  `,
})
export class CrearUsuarioComponent {
  private readonly service = inject(UsuarioService);
  protected readonly router = inject(Router);
  private readonly snack   = inject(MatSnackBar);
  private readonly fb      = inject(NonNullableFormBuilder);

  readonly roles = ROLES;
  readonly ocultarPassword = signal(true);
  readonly guardando       = signal(false);
  readonly errorMessage    = signal<string | null>(null);

  readonly form = this.fb.group({
    nombreCompleto: ['', Validators.required],
    usuario:        ['', Validators.required],
    email:          ['', [Validators.required, Validators.email]],
    idRol:          [1, Validators.required],
    password:       ['', [Validators.required, Validators.minLength(8)]],
  });

  onSubmit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.guardando.set(true);
    this.errorMessage.set(null);

    this.service.crear(this.form.getRawValue()).subscribe({
      next: () => {
        this.snack.open('Usuario creado exitosamente.', 'Cerrar', { duration: 3000 });
        void this.router.navigate(['/usuarios']);
      },
      error: (err: unknown) => {
        this.guardando.set(false);
        if (err instanceof HttpErrorResponse) {
          const apiError = (err.error as { error?: ApiError })?.error;
          this.errorMessage.set(apiError?.message ?? 'Error al crear el usuario.');
        } else {
          this.errorMessage.set('Error inesperado.');
        }
      },
    });
  }
}
