import { Component, computed, effect, inject, input, output } from '@angular/core';
import {
  AbstractControl,
  FormBuilder,
  ReactiveFormsModule,
  ValidationErrors,
  ValidatorFn,
  Validators,
} from '@angular/forms';
import { merge } from 'rxjs';
import { startWith } from 'rxjs/operators';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { toSignal } from '@angular/core/rxjs-interop';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';

import {
  AutoGuardarRequest,
  FormularioDetalle,
} from '../../../../core/models/formulario.model';

function mayorDeEdadValidator(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    if (!control.value) return null;
    const fechaNac = new Date(control.value as string);
    if (isNaN(fechaNac.getTime())) return { fechaInvalida: true };
    const hoy = new Date();
    let edad = hoy.getFullYear() - fechaNac.getFullYear();
    const m = hoy.getMonth() - fechaNac.getMonth();
    if (m < 0 || (m === 0 && hoy.getDate() < fechaNac.getDate())) edad--;
    return edad >= 18 ? null : { menorDeEdad: { edadActual: edad } };
  };
}

@Component({
  selector: 'app-paso-datos-generales',
  standalone: true,
  imports: [ReactiveFormsModule, MatFormFieldModule, MatInputModule],
  template: `
    <div class="max-w-2xl mx-auto">
      <h2 class="text-xl font-semibold mb-6 text-gray-800">Datos Generales</h2>

      @if (formulario()?.tipoPersona === 'Natural') {
        <form [formGroup]="naturalForm" class="grid grid-cols-2 gap-4">

          <mat-form-field appearance="outline">
            <mat-label>Primer nombre *</mat-label>
            <input matInput formControlName="primerNombre" />
            @if (naturalForm.get('primerNombre')?.invalid && naturalForm.get('primerNombre')?.touched) {
              <mat-error>Campo requerido</mat-error>
            }
          </mat-form-field>

          <mat-form-field appearance="outline">
            <mat-label>Segundo nombre</mat-label>
            <input matInput formControlName="segundoNombre" />
          </mat-form-field>

          <mat-form-field appearance="outline">
            <mat-label>Primer apellido *</mat-label>
            <input matInput formControlName="primerApellido" />
            @if (naturalForm.get('primerApellido')?.invalid && naturalForm.get('primerApellido')?.touched) {
              <mat-error>Campo requerido</mat-error>
            }
          </mat-form-field>

          <mat-form-field appearance="outline">
            <mat-label>Segundo apellido</mat-label>
            <input matInput formControlName="segundoApellido" />
          </mat-form-field>

          <mat-form-field appearance="outline" class="col-span-2">
            <mat-label>Fecha de nacimiento *</mat-label>
            <input matInput type="date" formControlName="fechaNacimiento" />
            @if (naturalForm.get('fechaNacimiento')?.hasError('required') && naturalForm.get('fechaNacimiento')?.touched) {
              <mat-error>Campo requerido</mat-error>
            }
            @if (naturalForm.get('fechaNacimiento')?.hasError('menorDeEdad')) {
              <mat-error>El titular debe ser mayor de 18 años</mat-error>
            }
            @if (naturalForm.get('fechaNacimiento')?.hasError('fechaInvalida')) {
              <mat-error>Fecha inválida</mat-error>
            }
          </mat-form-field>

          <mat-form-field appearance="outline">
            <mat-label>Correo electrónico</mat-label>
            <input matInput type="email" formControlName="email" />
            @if (naturalForm.get('email')?.hasError('email') && naturalForm.get('email')?.touched) {
              <mat-error>Formato de correo inválido</mat-error>
            }
          </mat-form-field>

          <mat-form-field appearance="outline">
            <mat-label>Teléfono</mat-label>
            <input matInput formControlName="telefono" />
          </mat-form-field>

        </form>
      }

      @if (formulario()?.tipoPersona === 'Jurídica') {
        <form [formGroup]="juridicaForm" class="grid grid-cols-2 gap-4">

          <mat-form-field appearance="outline" class="col-span-2">
            <mat-label>Razón social *</mat-label>
            <input matInput formControlName="razonSocial" />
            @if (juridicaForm.get('razonSocial')?.invalid && juridicaForm.get('razonSocial')?.touched) {
              <mat-error>Campo requerido</mat-error>
            }
          </mat-form-field>

          <mat-form-field appearance="outline" class="col-span-2">
            <mat-label>Nombre comercial</mat-label>
            <input matInput formControlName="nombreComercial" />
          </mat-form-field>

          <mat-form-field appearance="outline">
            <mat-label>Correo electrónico</mat-label>
            <input matInput type="email" formControlName="email" />
            @if (juridicaForm.get('email')?.hasError('email') && juridicaForm.get('email')?.touched) {
              <mat-error>Formato de correo inválido</mat-error>
            }
          </mat-form-field>

          <mat-form-field appearance="outline">
            <mat-label>Teléfono</mat-label>
            <input matInput formControlName="telefono" />
          </mat-form-field>

        </form>
      }
    </div>
  `,
})
export class PasoDatosGeneralesComponent {
  private readonly fb = inject(FormBuilder);

  readonly formulario       = input<FormularioDetalle | null>(null);
  readonly validChange      = output<boolean>();
  readonly autoGuardarEmit  = output<Partial<AutoGuardarRequest>>();

  readonly naturalForm = this.fb.group({
    primerNombre:    ['', Validators.required],
    segundoNombre:   [''],
    primerApellido:  ['', Validators.required],
    segundoApellido: [''],
    fechaNacimiento: ['', [Validators.required, mayorDeEdadValidator()]],
    email:           ['', Validators.email],
    telefono:        [''],
  });

  readonly juridicaForm = this.fb.group({
    razonSocial:     ['', Validators.required],
    nombreComercial: [''],
    email:           ['', Validators.email],
    telefono:        [''],
  });

  private readonly naturalStatus = toSignal(
    this.naturalForm.statusChanges.pipe(startWith(this.naturalForm.status)),
    { initialValue: this.naturalForm.status },
  );

  private readonly juridicaStatus = toSignal(
    this.juridicaForm.statusChanges.pipe(startWith(this.juridicaForm.status)),
    { initialValue: this.juridicaForm.status },
  );

  private readonly esValido = computed(() => {
    const tipo = this.formulario()?.tipoPersona;
    if (tipo === 'Natural')   return this.naturalStatus()  === 'VALID';
    if (tipo === 'Jurídica') return this.juridicaStatus() === 'VALID';
    return false;
  });

  constructor() {
    // Propagar validez al wizard
    effect(() => this.validChange.emit(this.esValido()));

    // Pre-rellenar desde datos del backend
    effect(() => {
      const f = this.formulario();
      if (!f) return;
      if (f.personaNatural) {
        const { nombreCompleto, ...campos } = f.personaNatural;
        this.naturalForm.patchValue(campos, { emitEvent: false });
      }
      if (f.personaJuridica) {
        this.juridicaForm.patchValue(f.personaJuridica, { emitEvent: false });
      }
    });

    // Emitir datos al wizard en cada cambio (el wizard maneja el debounce)
    merge(
      this.naturalForm.valueChanges,
      this.juridicaForm.valueChanges,
    ).pipe(
      takeUntilDestroyed(),
    ).subscribe(() => {
      const tipo = this.formulario()?.tipoPersona;
      const datos: Partial<AutoGuardarRequest> = tipo === 'Natural'
        ? { personaNatural: this.naturalForm.getRawValue() }
        : { personaJuridica: this.juridicaForm.getRawValue() };
      this.autoGuardarEmit.emit(datos);
    });
  }
}
