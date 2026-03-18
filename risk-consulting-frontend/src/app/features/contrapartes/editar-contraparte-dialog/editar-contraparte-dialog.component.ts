import { Component, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';

import { ContraparteService } from '../../../core/services/contraparte.service';
import { Contraparte } from '../../../core/models/contraparte.model';

@Component({
  selector: 'app-editar-contraparte-dialog',
  standalone: true,
  imports: [ReactiveFormsModule, MatButtonModule, MatDialogModule, MatFormFieldModule, MatInputModule],
  template: `
    <h2 mat-dialog-title>Editar Contraparte</h2>
    <mat-dialog-content>
      <form [formGroup]="form" class="flex flex-col gap-4 pt-2">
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
        <mat-form-field appearance="outline">
          <mat-label>Email</mat-label>
          <input matInput type="email" formControlName="email" />
          @if (form.get('email')?.hasError('required') && form.get('email')?.touched) {
            <mat-error>Campo requerido</mat-error>
          }
          @if (form.get('email')?.hasError('email') && form.get('email')?.touched) {
            <mat-error>Email inválido</mat-error>
          }
        </mat-form-field>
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
export class EditarContraparteDialogComponent {
  private readonly service = inject(ContraparteService);
  private readonly dialogRef = inject(MatDialogRef<EditarContraparteDialogComponent>);
  readonly data: Contraparte = inject(MAT_DIALOG_DATA);
  private readonly fb = inject(NonNullableFormBuilder);

  readonly guardando = signal(false);
  readonly error     = signal<string | null>(null);

  readonly form = this.fb.group({
    nombres:   [this.data.nombres,   [Validators.required, Validators.maxLength(200)]],
    apellidos: [this.data.apellidos, [Validators.required, Validators.maxLength(200)]],
    email:     [this.data.email,     [Validators.required, Validators.email, Validators.maxLength(200)]],
  });

  guardar(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.guardando.set(true);
    this.error.set(null);
    this.service.editar(this.data.idUsuarioExterno, this.form.getRawValue()).subscribe({
      next: () => { this.guardando.set(false); this.dialogRef.close(true); },
      error: () => { this.guardando.set(false); this.error.set('Error al guardar los cambios.'); },
    });
  }
}
