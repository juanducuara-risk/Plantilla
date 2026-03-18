import { Component, inject, signal } from '@angular/core';
import { AbstractControl, NonNullableFormBuilder, ReactiveFormsModule, ValidationErrors, ValidatorFn, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatIconModule } from '@angular/material/icon';

import { environment } from '../../../environments/environment';
import { ApiResponse } from '../../core/models/api-response.model';
import { ApiError } from '../../core/models/api-response.model';

interface RegistroResult {
  idUsuarioExterno: number;
  idFormulario: number;
  mensajeBienvenida: string;
}

function passwordsCoinciden(): ValidatorFn {
  return (group: AbstractControl): ValidationErrors | null => {
    const password = group.get('password')?.value as string;
    const confirmar = group.get('confirmarPassword')?.value as string;
    return password === confirmar ? null : { passwordsMismatch: true };
  };
}

const TIPOS_FORMULARIO = [
  { id: 1, label: 'Cliente' },
  { id: 2, label: 'Proveedor' },
  { id: 3, label: 'Colaboradores' },
  { id: 4, label: 'Accionistas' },
];

const TIPOS_PERSONA = [
  { id: 1, label: 'Persona Natural' },
  { id: 2, label: 'Persona Jurídica' },
];

const TIPOS_DOCUMENTO = [
  { id: 1, label: 'Cédula de ciudadanía' },
  { id: 2, label: 'NIT' },
  { id: 3, label: 'Pasaporte' },
  { id: 4, label: 'Cédula de extranjería' },
];

@Component({
  selector: 'app-registro',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink, MatButtonModule, MatCardModule,
            MatFormFieldModule, MatInputModule, MatSelectModule, MatIconModule],
  template: `
    <div class="min-h-screen bg-gray-50 flex items-center justify-center p-4">
      <mat-card class="w-full max-w-lg shadow-lg">
        <mat-card-header class="pb-4 pt-6 px-6">
          <mat-card-title class="text-2xl font-bold text-gray-800">Registro de Contraparte</mat-card-title>
          <mat-card-subtitle>Complete sus datos para iniciar el proceso KYC</mat-card-subtitle>
        </mat-card-header>

        <mat-card-content class="px-6">

          @if (exitoso()) {
            <div class="text-center py-8">
              <mat-icon class="text-5xl text-green-500 mb-4">check_circle</mat-icon>
              <p class="text-lg font-medium text-gray-800 mb-2">¡Registro exitoso!</p>
              <p class="text-gray-500 mb-6">{{ mensajeBienvenida() }}</p>
              <button mat-flat-button color="primary" routerLink="/auth/login">
                Iniciar sesión
              </button>
            </div>
          } @else {
            <form [formGroup]="form" (ngSubmit)="onSubmit()" class="space-y-4 py-2">

              <div class="grid grid-cols-2 gap-4">
                <mat-form-field appearance="outline" class="col-span-2">
                  <mat-label>Tipo de formulario</mat-label>
                  <mat-select formControlName="idTipoFormulario">
                    @for (t of tiposFormulario; track t.id) {
                      <mat-option [value]="t.id">{{ t.label }}</mat-option>
                    }
                  </mat-select>
                </mat-form-field>

                <mat-form-field appearance="outline">
                  <mat-label>Tipo de persona</mat-label>
                  <mat-select formControlName="idTipoPersona">
                    @for (t of tiposPersona; track t.id) {
                      <mat-option [value]="t.id">{{ t.label }}</mat-option>
                    }
                  </mat-select>
                </mat-form-field>

                <mat-form-field appearance="outline">
                  <mat-label>Tipo de documento</mat-label>
                  <mat-select formControlName="idTipoDocumento">
                    @for (t of tiposDocumento; track t.id) {
                      <mat-option [value]="t.id">{{ t.label }}</mat-option>
                    }
                  </mat-select>
                </mat-form-field>

                <mat-form-field appearance="outline" class="col-span-2">
                  <mat-label>Número de identificación</mat-label>
                  <input matInput formControlName="identificacion" />
                  @if (form.get('identificacion')?.hasError('required') && form.get('identificacion')?.touched) {
                    <mat-error>Campo requerido</mat-error>
                  }
                  @if (form.get('identificacion')?.hasError('pattern') && form.get('identificacion')?.touched) {
                    <mat-error>Solo números, letras y guiones</mat-error>
                  }
                </mat-form-field>

                <mat-form-field appearance="outline">
                  <mat-label>Nombres</mat-label>
                  <input matInput formControlName="nombres" />
                  @if (form.get('nombres')?.invalid && form.get('nombres')?.touched) {
                    <mat-error>Campo requerido</mat-error>
                  }
                </mat-form-field>

                <mat-form-field appearance="outline">
                  <mat-label>Apellidos</mat-label>
                  <input matInput formControlName="apellidos" />
                  @if (form.get('apellidos')?.invalid && form.get('apellidos')?.touched) {
                    <mat-error>Campo requerido</mat-error>
                  }
                </mat-form-field>

                <mat-form-field appearance="outline" class="col-span-2">
                  <mat-label>Correo electrónico</mat-label>
                  <input matInput type="email" formControlName="email" />
                  @if (form.get('email')?.hasError('required') && form.get('email')?.touched) {
                    <mat-error>Campo requerido</mat-error>
                  }
                  @if (form.get('email')?.hasError('email') && form.get('email')?.touched) {
                    <mat-error>Email inválido</mat-error>
                  }
                </mat-form-field>

                <mat-form-field appearance="outline">
                  <mat-label>Contraseña</mat-label>
                  <input matInput [type]="ocultarPass() ? 'password' : 'text'" formControlName="password" />
                  <button mat-icon-button matSuffix type="button" (click)="ocultarPass.update(v => !v)">
                    <mat-icon>{{ ocultarPass() ? 'visibility_off' : 'visibility' }}</mat-icon>
                  </button>
                  @if (form.get('password')?.hasError('minlength') && form.get('password')?.touched) {
                    <mat-error>Mínimo 8 caracteres</mat-error>
                  }
                </mat-form-field>

                <mat-form-field appearance="outline">
                  <mat-label>Confirmar contraseña</mat-label>
                  <input matInput [type]="ocultarPass() ? 'password' : 'text'" formControlName="confirmarPassword" />
                </mat-form-field>

                @if (form.hasError('passwordsMismatch') && form.get('confirmarPassword')?.touched) {
                  <p class="col-span-2 text-sm text-red-600">Las contraseñas no coinciden.</p>
                }
              </div>

              @if (errorMessage()) {
                <p class="text-sm text-red-600 bg-red-50 rounded px-3 py-2">{{ errorMessage() }}</p>
              }

              <div class="flex flex-col gap-3 pt-2">
                <button mat-flat-button color="primary" type="submit" [disabled]="guardando()" class="w-full">
                  {{ guardando() ? 'Registrando...' : 'Registrarme' }}
                </button>
                <p class="text-center text-sm text-gray-500">
                  ¿Ya tienes cuenta? <a routerLink="/auth/login" class="text-blue-600 hover:underline">Iniciar sesión</a>
                </p>
              </div>

            </form>
          }

        </mat-card-content>
      </mat-card>
    </div>
  `,
})
export class RegistroComponent {
  private readonly http   = inject(HttpClient);
  protected readonly router = inject(Router);
  private readonly fb     = inject(NonNullableFormBuilder);

  readonly tiposFormulario = TIPOS_FORMULARIO;
  readonly tiposPersona    = TIPOS_PERSONA;
  readonly tiposDocumento  = TIPOS_DOCUMENTO;

  readonly ocultarPass  = signal(true);
  readonly guardando    = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly exitoso      = signal(false);
  readonly mensajeBienvenida = signal('');

  readonly form = this.fb.group({
    idTipoFormulario: [1, Validators.required],
    idTipoPersona:    [1, Validators.required],
    idTipoDocumento:  [1, Validators.required],
    identificacion:   ['', [Validators.required, Validators.minLength(6), Validators.maxLength(20),
                            Validators.pattern(/^[0-9A-Za-z\-]+$/)]],
    nombres:          ['', [Validators.required, Validators.maxLength(200)]],
    apellidos:        ['', [Validators.required, Validators.maxLength(200)]],
    email:            ['', [Validators.required, Validators.email, Validators.maxLength(200)]],
    password:         ['', [Validators.required, Validators.minLength(8)]],
    confirmarPassword:['', Validators.required],
  }, { validators: passwordsCoinciden() });

  onSubmit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }

    this.guardando.set(true);
    this.errorMessage.set(null);

    const api = `${environment.apiUrl}/api/v1/registro`;
    this.http.post<ApiResponse<RegistroResult>>(api, this.form.getRawValue()).subscribe({
      next: res => {
        this.guardando.set(false);
        if (res.success && res.data) {
          this.mensajeBienvenida.set(res.data.mensajeBienvenida);
          this.exitoso.set(true);
        }
      },
      error: (err: unknown) => {
        this.guardando.set(false);
        if (err instanceof HttpErrorResponse) {
          const apiError = (err.error as { error?: ApiError })?.error;
          this.errorMessage.set(apiError?.message ?? 'Error al registrarse.');
        } else {
          this.errorMessage.set('Error inesperado.');
        }
      },
    });
  }
}
