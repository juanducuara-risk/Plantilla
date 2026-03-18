import { Component, computed, effect, inject, input, output } from '@angular/core';
import { FormBuilder, FormArray, ReactiveFormsModule, Validators } from '@angular/forms';
import { startWith } from 'rxjs/operators';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { toSignal } from '@angular/core/rxjs-interop';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatTableModule } from '@angular/material/table';

import { AutoGuardarRequest, FormularioDetalle } from '../../../../core/models/formulario.model';

@Component({
  selector: 'app-paso-pep',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatCheckboxModule,
    MatButtonModule,
    MatIconModule,
    MatTableModule,
  ],
  template: `
    <div class="max-w-2xl mx-auto">
      <h2 class="text-xl font-semibold mb-2 text-gray-800">
        Información sobre Personas Expuestas Políticamente (PEP)
      </h2>
      <p class="text-sm text-gray-500 mb-6">
        Una PEP es una persona que desempeña o ha desempeñado funciones públicas prominentes.
      </p>

      <form [formGroup]="form" class="flex flex-col gap-4">

        <!-- ¿Es PEP? -->
        <mat-checkbox formControlName="esPep">
          ¿Usted es o ha sido una Persona Expuesta Políticamente?
        </mat-checkbox>

        @if (form.get('esPep')?.value) {
          <mat-form-field appearance="outline">
            <mat-label>Cargo PEP *</mat-label>
            <input matInput formControlName="cargoPep" />
            @if (form.get('cargoPep')?.invalid && form.get('cargoPep')?.touched) {
              <mat-error>Campo requerido</mat-error>
            }
          </mat-form-field>

          <mat-form-field appearance="outline">
            <mat-label>Entidad / Institución *</mat-label>
            <input matInput formControlName="entidadPep" />
            @if (form.get('entidadPep')?.invalid && form.get('entidadPep')?.touched) {
              <mat-error>Campo requerido</mat-error>
            }
          </mat-form-field>
        }

        <!-- ¿Tiene familiares PEP? -->
        <mat-checkbox formControlName="tieneFamiliaresPep">
          ¿Tiene familiares que sean o hayan sido PEP?
        </mat-checkbox>

        @if (form.get('tieneFamiliaresPep')?.value) {

          <div class="flex items-center justify-between mt-2">
            <span class="text-sm font-medium text-gray-700">Familiares PEP</span>
            <button mat-stroked-button type="button" (click)="agregarFamiliar()">
              <mat-icon>add</mat-icon> Agregar familiar
            </button>
          </div>

          @if (familiares.length === 0) {
            <p class="text-sm text-amber-600 bg-amber-50 border border-amber-200 rounded p-3">
              Debe agregar al menos un familiar PEP.
            </p>
          }

          @for (familiar of familiares.controls; track $index) {
            <div [formGroup]="familiarGroup($index)"
                 class="border rounded-lg p-4 bg-gray-50 grid grid-cols-2 gap-3 relative">

              <button mat-icon-button type="button"
                      class="absolute top-2 right-2 text-red-400"
                      (click)="eliminarFamiliar($index)">
                <mat-icon>close</mat-icon>
              </button>

              <mat-form-field appearance="outline" class="col-span-2">
                <mat-label>Nombre completo *</mat-label>
                <input matInput formControlName="nombreCompleto" />
                @if (familiarGroup($index).get('nombreCompleto')?.invalid && familiarGroup($index).get('nombreCompleto')?.touched) {
                  <mat-error>Campo requerido</mat-error>
                }
              </mat-form-field>

              <mat-form-field appearance="outline">
                <mat-label>Documento *</mat-label>
                <input matInput formControlName="documento" />
                @if (familiarGroup($index).get('documento')?.invalid && familiarGroup($index).get('documento')?.touched) {
                  <mat-error>Campo requerido</mat-error>
                }
              </mat-form-field>

              <mat-form-field appearance="outline">
                <mat-label>Parentesco *</mat-label>
                <input matInput formControlName="parentesco" placeholder="Cónyuge, hijo, hermano..." />
                @if (familiarGroup($index).get('parentesco')?.invalid && familiarGroup($index).get('parentesco')?.touched) {
                  <mat-error>Campo requerido</mat-error>
                }
              </mat-form-field>

              <mat-form-field appearance="outline" class="col-span-2">
                <mat-label>Cargo PEP del familiar</mat-label>
                <input matInput formControlName="cargoPep" />
              </mat-form-field>
            </div>
          }
        }
      </form>
    </div>
  `,
})
export class PasoPepComponent {
  private readonly fb = inject(FormBuilder);

  readonly formulario      = input<FormularioDetalle | null>(null);
  readonly validChange     = output<boolean>();
  readonly autoGuardarEmit = output<Partial<AutoGuardarRequest>>();

  readonly form = this.fb.group({
    esPep:               [false],
    cargoPep:            [null as string | null],
    entidadPep:          [null as string | null],
    tieneFamiliaresPep:  [false],
    familiares: this.fb.array<ReturnType<typeof this.crearFamiliarGroup>>([]),
  });

  get familiares(): FormArray {
    return this.form.get('familiares') as FormArray;
  }

  familiarGroup(index: number) {
    return this.familiares.at(index) as ReturnType<typeof this.crearFamiliarGroup>;
  }

  private crearFamiliarGroup(data?: { nombreCompleto: string; documento: string; parentesco: string; cargoPep: string | null }) {
    return this.fb.group({
      nombreCompleto: [data?.nombreCompleto ?? '', Validators.required],
      documento:      [data?.documento      ?? '', Validators.required],
      parentesco:     [data?.parentesco     ?? '', Validators.required],
      cargoPep:       [data?.cargoPep       ?? null as string | null],
    });
  }

  agregarFamiliar(): void {
    this.familiares.push(this.crearFamiliarGroup());
  }

  eliminarFamiliar(index: number): void {
    this.familiares.removeAt(index);
  }

  private readonly formStatus = toSignal(
    this.form.statusChanges.pipe(startWith(this.form.status)),
    { initialValue: this.form.status },
  );

  private readonly esValido = computed(() => this.formStatus() === 'VALID');

  constructor() {
    effect(() => this.validChange.emit(this.esValido()));

    effect(() => {
      const f = this.formulario();
      if (!f?.informacionPep) return;
      const pep = f.informacionPep;
      this.form.patchValue({
        esPep:              pep.esPep,
        cargoPep:           pep.cargoPep,
        entidadPep:         pep.entidadPep,
        tieneFamiliaresPep: pep.tieneFamiliaresPep,
      }, { emitEvent: false });

      this.familiares.clear({ emitEvent: false });
      for (const fam of pep.familiares) {
        this.familiares.push(this.crearFamiliarGroup(fam), { emitEvent: false });
      }
    });

    // Validadores condicionales para campos PEP propios
    this.form.get('esPep')!.valueChanges
      .pipe(takeUntilDestroyed())
      .subscribe(esPep => {
        const cargo   = this.form.get('cargoPep')!;
        const entidad = this.form.get('entidadPep')!;
        if (esPep) {
          cargo.setValidators(Validators.required);
          entidad.setValidators(Validators.required);
        } else {
          cargo.clearValidators();
          entidad.clearValidators();
          cargo.setValue(null, { emitEvent: false });
          entidad.setValue(null, { emitEvent: false });
        }
        cargo.updateValueAndValidity();
        entidad.updateValueAndValidity();
      });

    // Emitir para auto-guardado (solo los campos que el backend acepta)
    this.form.valueChanges
      .pipe(takeUntilDestroyed())
      .subscribe(() => {
        const v = this.form.getRawValue();
        this.autoGuardarEmit.emit({
          informacionPep: {
            esPep:              v.esPep,
            cargoPep:           v.cargoPep,
            entidadPep:         v.entidadPep,
            tieneFamiliaresPep: v.tieneFamiliaresPep,
          },
        });
      });
  }
}
