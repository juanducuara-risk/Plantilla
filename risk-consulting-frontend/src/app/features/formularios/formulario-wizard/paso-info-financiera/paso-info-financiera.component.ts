import { Component, computed, effect, inject, input, output } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { startWith } from 'rxjs/operators';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { toSignal } from '@angular/core/rxjs-interop';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatCheckboxModule } from '@angular/material/checkbox';

import { AutoGuardarRequest, FormularioDetalle } from '../../../../core/models/formulario.model';

@Component({
  selector: 'app-paso-info-financiera',
  standalone: true,
  imports: [ReactiveFormsModule, MatFormFieldModule, MatInputModule, MatCheckboxModule],
  template: `
    <div class="max-w-2xl mx-auto">
      <h2 class="text-xl font-semibold mb-6 text-gray-800">Información Financiera</h2>

      <form [formGroup]="form" class="grid grid-cols-2 gap-4">

        <mat-form-field appearance="outline">
          <mat-label>Ingresos mensuales *</mat-label>
          <input matInput type="number" min="0" formControlName="ingresosMensuales" />
          @if (form.get('ingresosMensuales')?.invalid && form.get('ingresosMensuales')?.touched) {
            <mat-error>Campo requerido y debe ser mayor o igual a 0</mat-error>
          }
        </mat-form-field>

        <mat-form-field appearance="outline">
          <mat-label>Egresos mensuales *</mat-label>
          <input matInput type="number" min="0" formControlName="egresosMensuales" />
          @if (form.get('egresosMensuales')?.invalid && form.get('egresosMensuales')?.touched) {
            <mat-error>Campo requerido y debe ser mayor o igual a 0</mat-error>
          }
        </mat-form-field>

        <mat-form-field appearance="outline">
          <mat-label>Total activos</mat-label>
          <input matInput type="number" min="0" formControlName="totalActivos" />
        </mat-form-field>

        <mat-form-field appearance="outline">
          <mat-label>Total pasivos</mat-label>
          <input matInput type="number" min="0" formControlName="totalPasivos" />
        </mat-form-field>

        <mat-form-field appearance="outline">
          <mat-label>Patrimonio</mat-label>
          <input matInput type="number" formControlName="patrimonio" />
        </mat-form-field>

        <mat-form-field appearance="outline">
          <mat-label>Actividad económica *</mat-label>
          <input matInput formControlName="actividadEconomica" />
          @if (form.get('actividadEconomica')?.invalid && form.get('actividadEconomica')?.touched) {
            <mat-error>Campo requerido</mat-error>
          }
        </mat-form-field>

        <mat-form-field appearance="outline" class="col-span-2">
          <mat-label>Fuente de ingresos *</mat-label>
          <input matInput formControlName="fuenteIngresos" />
          @if (form.get('fuenteIngresos')?.invalid && form.get('fuenteIngresos')?.touched) {
            <mat-error>Campo requerido</mat-error>
          }
        </mat-form-field>

        <!-- Operaciones en moneda extranjera -->
        <div class="col-span-2">
          <mat-checkbox formControlName="realizaOperacionesMonedaExtranjera">
            ¿Realiza operaciones en moneda extranjera?
          </mat-checkbox>
        </div>

        @if (form.get('realizaOperacionesMonedaExtranjera')?.value) {
          <mat-form-field appearance="outline">
            <mat-label>Moneda extranjera *</mat-label>
            <input matInput formControlName="monedaExtranjera" placeholder="USD, EUR..." />
            @if (form.get('monedaExtranjera')?.invalid && form.get('monedaExtranjera')?.touched) {
              <mat-error>Campo requerido</mat-error>
            }
          </mat-form-field>

          <mat-form-field appearance="outline">
            <mat-label>Monto operaciones M.E. *</mat-label>
            <input matInput type="number" min="0" formControlName="montoOperacionesME" />
            @if (form.get('montoOperacionesME')?.invalid && form.get('montoOperacionesME')?.touched) {
              <mat-error>Campo requerido</mat-error>
            }
          </mat-form-field>
        }

        <!-- Operaciones en efectivo -->
        <div class="col-span-2">
          <mat-checkbox formControlName="realizaOperacionesEfectivo">
            ¿Realiza operaciones en efectivo?
          </mat-checkbox>
        </div>

        @if (form.get('realizaOperacionesEfectivo')?.value) {
          <mat-form-field appearance="outline" class="col-span-2">
            <mat-label>Monto operaciones en efectivo *</mat-label>
            <input matInput type="number" min="0" formControlName="montoOperacionesEfectivo" />
            @if (form.get('montoOperacionesEfectivo')?.invalid && form.get('montoOperacionesEfectivo')?.touched) {
              <mat-error>Campo requerido</mat-error>
            }
          </mat-form-field>
        }

      </form>
    </div>
  `,
})
export class PasoInfoFinancieraComponent {
  private readonly fb = inject(FormBuilder);

  readonly formulario      = input<FormularioDetalle | null>(null);
  readonly validChange     = output<boolean>();
  readonly autoGuardarEmit = output<Partial<AutoGuardarRequest>>();

  readonly form = this.fb.group({
    ingresosMensuales:                   [null as number | null, [Validators.required, Validators.min(0)]],
    egresosMensuales:                    [null as number | null, [Validators.required, Validators.min(0)]],
    totalActivos:                        [null as number | null, Validators.min(0)],
    totalPasivos:                        [null as number | null, Validators.min(0)],
    patrimonio:                          [null as number | null],
    actividadEconomica:                  ['', Validators.required],
    fuenteIngresos:                      ['', Validators.required],
    realizaOperacionesMonedaExtranjera:  [false],
    monedaExtranjera:                    [null as string | null],
    montoOperacionesME:                  [null as number | null],
    realizaOperacionesEfectivo:          [false],
    montoOperacionesEfectivo:            [null as number | null],
  });

  private readonly formStatus = toSignal(
    this.form.statusChanges.pipe(startWith(this.form.status)),
    { initialValue: this.form.status },
  );

  private readonly esValido = computed(() => this.formStatus() === 'VALID');

  constructor() {
    effect(() => this.validChange.emit(this.esValido()));

    effect(() => {
      const f = this.formulario();
      if (!f?.informacionFinanciera) return;
      this.form.patchValue(f.informacionFinanciera, { emitEvent: false });
    });

    // Validadores condicionales para campos de moneda extranjera y efectivo
    this.form.get('realizaOperacionesMonedaExtranjera')!.valueChanges
      .pipe(takeUntilDestroyed())
      .subscribe(valor => {
        const moneda = this.form.get('monedaExtranjera')!;
        const monto  = this.form.get('montoOperacionesME')!;
        if (valor) {
          moneda.setValidators(Validators.required);
          monto.setValidators([Validators.required, Validators.min(0)]);
        } else {
          moneda.clearValidators();
          monto.clearValidators();
          moneda.setValue(null, { emitEvent: false });
          monto.setValue(null, { emitEvent: false });
        }
        moneda.updateValueAndValidity();
        monto.updateValueAndValidity();
      });

    this.form.get('realizaOperacionesEfectivo')!.valueChanges
      .pipe(takeUntilDestroyed())
      .subscribe(valor => {
        const monto = this.form.get('montoOperacionesEfectivo')!;
        if (valor) {
          monto.setValidators([Validators.required, Validators.min(0)]);
        } else {
          monto.clearValidators();
          monto.setValue(null, { emitEvent: false });
        }
        monto.updateValueAndValidity();
      });

    this.form.valueChanges
      .pipe(takeUntilDestroyed())
      .subscribe(() => {
        this.autoGuardarEmit.emit({ informacionFinanciera: this.form.getRawValue() });
      });
  }
}
