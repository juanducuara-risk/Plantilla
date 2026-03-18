import { Component, inject } from '@angular/core';
import { ReactiveFormsModule, FormControl, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';

export interface MotivoBandeja {
  titulo: string;
  label: string;
  minLength: number;
}

@Component({
  selector: 'app-motivo-bandeja-dialog',
  standalone: true,
  imports: [ReactiveFormsModule, MatDialogModule, MatButtonModule, MatFormFieldModule, MatInputModule],
  template: `
    <h2 mat-dialog-title>{{ data.titulo }}</h2>
    <mat-dialog-content>
      <mat-form-field appearance="outline" class="w-full mt-2">
        <mat-label>{{ data.label }}</mat-label>
        <textarea matInput [formControl]="motivo" rows="4" cdkTextareaAutosize></textarea>
        @if (motivo.hasError('required') && motivo.touched) {
          <mat-error>Campo obligatorio</mat-error>
        }
        @if (motivo.hasError('minlength') && motivo.touched) {
          <mat-error>Mínimo {{ data.minLength }} caracteres</mat-error>
        }
      </mat-form-field>
    </mat-dialog-content>
    <mat-dialog-actions align="end">
      <button mat-button mat-dialog-close>Cancelar</button>
      <button mat-flat-button color="primary" (click)="confirmar()" [disabled]="motivo.invalid">
        Confirmar
      </button>
    </mat-dialog-actions>
  `,
})
export class MotivoBandejaDialogComponent {
  readonly data    = inject<MotivoBandeja>(MAT_DIALOG_DATA);
  readonly dialogRef = inject(MatDialogRef<MotivoBandejaDialogComponent>);

  readonly motivo = new FormControl('', [
    Validators.required,
    Validators.minLength(this.data.minLength),
  ]);

  confirmar(): void {
    if (this.motivo.valid) this.dialogRef.close(this.motivo.value!);
    else this.motivo.markAsTouched();
  }
}
