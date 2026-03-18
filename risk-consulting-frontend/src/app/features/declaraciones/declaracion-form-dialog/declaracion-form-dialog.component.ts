import { Component, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatCheckboxModule } from '@angular/material/checkbox';

import { DeclaracionService } from '../../../core/services/declaracion.service';
import { TipoDeclaracion } from '../../../core/models/declaracion.model';

@Component({
  selector: 'app-declaracion-form-dialog',
  standalone: true,
  imports: [ReactiveFormsModule, MatButtonModule, MatDialogModule, MatFormFieldModule, MatInputModule, MatCheckboxModule],
  template: `
    <h2 mat-dialog-title>{{ esEdicion ? 'Editar' : 'Nueva' }} Declaración</h2>
    <mat-dialog-content>
      <form [formGroup]="form" class="flex flex-col gap-4 pt-2">
        <mat-form-field appearance="outline">
          <mat-label>Título</mat-label>
          <input matInput formControlName="titulo" />
          @if (form.get('titulo')?.invalid && form.get('titulo')?.touched) {
            <mat-error>Campo requerido (máx. 500 caracteres)</mat-error>
          }
        </mat-form-field>
        <mat-form-field appearance="outline">
          <mat-label>Descripción</mat-label>
          <textarea matInput formControlName="descripcion" rows="4"></textarea>
          @if (form.get('descripcion')?.invalid && form.get('descripcion')?.touched) {
            <mat-error>Campo requerido</mat-error>
          }
        </mat-form-field>
        <mat-form-field appearance="outline">
          <mat-label>Orden</mat-label>
          <input matInput type="number" formControlName="orden" />
        </mat-form-field>
        <mat-checkbox formControlName="esObligatoria">Es obligatoria</mat-checkbox>
        @if (esEdicion) {
          <mat-checkbox formControlName="activa">Activa</mat-checkbox>
        }
        @if (error()) {
          <p class="text-sm text-red-600 bg-red-50 rounded px-3 py-2">{{ error() }}</p>
        }
      </form>
    </mat-dialog-content>
    <mat-dialog-actions align="end">
      <button mat-button mat-dialog-close>Cancelar</button>
      <button mat-flat-button color="primary" [disabled]="guardando()" (click)="guardar()">
        {{ guardando() ? 'Guardando...' : 'Guardar' }}
      </button>
    </mat-dialog-actions>
  `,
})
export class DeclaracionFormDialogComponent {
  private readonly service   = inject(DeclaracionService);
  private readonly dialogRef = inject(MatDialogRef<DeclaracionFormDialogComponent>);
  readonly data: TipoDeclaracion | null = inject(MAT_DIALOG_DATA);
  private readonly fb = inject(NonNullableFormBuilder);

  readonly esEdicion = !!this.data;
  readonly guardando = signal(false);
  readonly error     = signal<string | null>(null);

  readonly form = this.fb.group({
    titulo:        [this.data?.titulo        ?? '', [Validators.required, Validators.maxLength(500)]],
    descripcion:   [this.data?.descripcion   ?? '', [Validators.required, Validators.maxLength(2000)]],
    orden:         [this.data?.orden         ?? 0,  Validators.required],
    esObligatoria: [this.data?.esObligatoria ?? false],
    activa:        [this.data?.activa        ?? true],
  });

  guardar(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.guardando.set(true);
    this.error.set(null);

    const { activa, ...crearPayload } = this.form.getRawValue();
    const op = this.esEdicion
      ? this.service.editar(this.data!.idTipoDeclaracion, { ...crearPayload, activa })
      : this.service.crear(crearPayload);

    op.subscribe({
      next: () => { this.guardando.set(false); this.dialogRef.close(true); },
      error: () => { this.guardando.set(false); this.error.set('Error al guardar.'); },
    });
  }
}
