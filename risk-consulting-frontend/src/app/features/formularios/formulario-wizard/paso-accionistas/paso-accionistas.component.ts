import { Component, computed, effect, inject, input, output } from '@angular/core';
import { FormBuilder, FormArray, ReactiveFormsModule, Validators } from '@angular/forms';
import { DecimalPipe } from '@angular/common';
import { startWith } from 'rxjs/operators';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { toSignal } from '@angular/core/rxjs-interop';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSelectModule } from '@angular/material/select';

import { AutoGuardarRequest, FormularioDetalle } from '../../../../core/models/formulario.model';

interface AccionistaForm {
  nombreCompleto: string;
  documento: string;
  idTipoDocumento: number | null;
  porcentajeParticipacion: number | null;
  esRepresentanteLegal: boolean;
  cargo: string | null;
}

@Component({
  selector: 'app-paso-accionistas',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    DecimalPipe,
    MatFormFieldModule,
    MatInputModule,
    MatCheckboxModule,
    MatButtonModule,
    MatIconModule,
    MatSelectModule,
  ],
  template: `
    <div class="max-w-3xl mx-auto">
      <h2 class="text-xl font-semibold mb-2 text-gray-800">Accionistas y Representantes</h2>

      @if (formulario()?.tipoPersona !== 'Jurídica') {
        <div class="text-center py-16 text-gray-400">
          <mat-icon class="text-5xl">info</mat-icon>
          <p class="mt-2">Esta sección aplica únicamente a Personas Jurídicas.</p>
        </div>
      } @else {

        <p class="text-sm text-gray-500 mb-6">
          Registre todos los accionistas con participación igual o superior al 5%.
        </p>

        <div class="flex justify-end mb-4">
          <button mat-flat-button color="primary" type="button" (click)="agregarAccionista()">
            <mat-icon>add</mat-icon> Agregar accionista
          </button>
        </div>

        @if (accionistas.length === 0) {
          <p class="text-sm text-amber-600 bg-amber-50 border border-amber-200 rounded p-3 mb-4">
            Debe registrar al menos un accionista.
          </p>
        }

        <form [formGroup]="form">
          @for (accionista of accionistas.controls; track $index) {
            <div [formGroup]="accionistaGroup($index)"
                 class="border rounded-lg p-4 bg-gray-50 mb-4 grid grid-cols-2 gap-3 relative">

              <div class="col-span-2 flex items-center justify-between mb-1">
                <span class="text-sm font-semibold text-gray-700">Accionista {{ $index + 1 }}</span>
                <button mat-icon-button type="button"
                        class="text-red-400"
                        (click)="eliminarAccionista($index)">
                  <mat-icon>delete_outline</mat-icon>
                </button>
              </div>

              <mat-form-field appearance="outline" class="col-span-2">
                <mat-label>Nombre completo *</mat-label>
                <input matInput formControlName="nombreCompleto" />
                @if (accionistaGroup($index).get('nombreCompleto')?.invalid && accionistaGroup($index).get('nombreCompleto')?.touched) {
                  <mat-error>Campo requerido</mat-error>
                }
              </mat-form-field>

              <mat-form-field appearance="outline">
                <mat-label>Tipo de documento *</mat-label>
                <mat-select formControlName="idTipoDocumento">
                  <mat-option [value]="1">Cédula de ciudadanía</mat-option>
                  <mat-option [value]="2">NIT</mat-option>
                  <mat-option [value]="3">Pasaporte</mat-option>
                  <mat-option [value]="4">Cédula de extranjería</mat-option>
                </mat-select>
                @if (accionistaGroup($index).get('idTipoDocumento')?.invalid && accionistaGroup($index).get('idTipoDocumento')?.touched) {
                  <mat-error>Campo requerido</mat-error>
                }
              </mat-form-field>

              <mat-form-field appearance="outline">
                <mat-label>Número de documento *</mat-label>
                <input matInput formControlName="documento" />
                @if (accionistaGroup($index).get('documento')?.invalid && accionistaGroup($index).get('documento')?.touched) {
                  <mat-error>Campo requerido</mat-error>
                }
              </mat-form-field>

              <mat-form-field appearance="outline">
                <mat-label>Participación (%) *</mat-label>
                <input matInput type="number" min="0" max="100" step="0.01"
                       formControlName="porcentajeParticipacion" />
                @if (accionistaGroup($index).get('porcentajeParticipacion')?.hasError('required') && accionistaGroup($index).get('porcentajeParticipacion')?.touched) {
                  <mat-error>Campo requerido</mat-error>
                }
                @if (accionistaGroup($index).get('porcentajeParticipacion')?.hasError('min') || accionistaGroup($index).get('porcentajeParticipacion')?.hasError('max')) {
                  <mat-error>Debe estar entre 0 y 100</mat-error>
                }
              </mat-form-field>

              <mat-form-field appearance="outline">
                <mat-label>Cargo</mat-label>
                <input matInput formControlName="cargo" />
              </mat-form-field>

              <div class="col-span-2">
                <mat-checkbox formControlName="esRepresentanteLegal">
                  Es representante legal
                </mat-checkbox>
              </div>

            </div>
          }
        </form>

        @if (totalParticipacion() > 100) {
          <p class="text-sm text-red-600 bg-red-50 border border-red-200 rounded p-3 mt-2">
            La suma de participaciones ({{ totalParticipacion() | number:'1.2-2' }}%) supera el 100%.
          </p>
        }
      }
    </div>
  `,
})
export class PasoAccionistasComponent {
  private readonly fb = inject(FormBuilder);

  readonly formulario      = input<FormularioDetalle | null>(null);
  readonly validChange     = output<boolean>();
  readonly autoGuardarEmit = output<Partial<AutoGuardarRequest>>();

  readonly form = this.fb.group({
    accionistas: this.fb.array<ReturnType<typeof this.crearAccionistaGroup>>([]),
  });

  get accionistas(): FormArray {
    return this.form.get('accionistas') as FormArray;
  }

  accionistaGroup(index: number) {
    return this.accionistas.at(index) as ReturnType<typeof this.crearAccionistaGroup>;
  }

  private crearAccionistaGroup(data?: Partial<AccionistaForm>) {
    return this.fb.group({
      nombreCompleto:          [data?.nombreCompleto          ?? '', Validators.required],
      documento:               [data?.documento               ?? '', Validators.required],
      idTipoDocumento:         [data?.idTipoDocumento         ?? null as number | null, Validators.required],
      porcentajeParticipacion: [data?.porcentajeParticipacion ?? null as number | null, [Validators.required, Validators.min(0), Validators.max(100)]],
      esRepresentanteLegal:    [data?.esRepresentanteLegal    ?? false],
      cargo:                   [data?.cargo                   ?? null as string | null],
    });
  }

  agregarAccionista(): void {
    this.accionistas.push(this.crearAccionistaGroup());
  }

  eliminarAccionista(index: number): void {
    this.accionistas.removeAt(index);
  }

  readonly totalParticipacion = computed(() => {
    return this.accionistas.controls.reduce((sum, ctrl) => {
      const val = Number(ctrl.get('porcentajeParticipacion')?.value ?? 0);
      return sum + (isNaN(val) ? 0 : val);
    }, 0);
  });

  private readonly formStatus = toSignal(
    this.form.statusChanges.pipe(startWith(this.form.status)),
    { initialValue: this.form.status },
  );

  private readonly esValido = computed(() => {
    const tipoPersona = this.formulario()?.tipoPersona;
    if (tipoPersona !== 'Jurídica') return true;
    return this.formStatus() === 'VALID'
      && this.accionistas.length > 0
      && this.totalParticipacion() <= 100;
  });

  constructor() {
    effect(() => this.validChange.emit(this.esValido()));

    effect(() => {
      const f = this.formulario();
      if (!f?.accionistas?.length) return;
      this.accionistas.clear({ emitEvent: false });
      for (const a of f.accionistas) {
        this.accionistas.push(this.crearAccionistaGroup(a), { emitEvent: false });
      }
    });

    this.form.valueChanges
      .pipe(takeUntilDestroyed())
      .subscribe(() => {
        // El backend no tiene endpoint de auto-guardado para accionistas individual,
        // se envían al guardar el formulario completo. Solo propagamos la validez.
      });
  }
}
