import { Component, inject, signal } from '@angular/core';
import { AbstractControl, NonNullableFormBuilder, ReactiveFormsModule, ValidationErrors, ValidatorFn, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';

import { ContraparteService } from '../../../core/services/contraparte.service';
import { Contraparte } from '../../../core/models/contraparte.model';

function passwordsCoinciden(): ValidatorFn {
  return (group: AbstractControl): ValidationErrors | null => {
    const nueva    = group.get('nuevaPassword')?.value as string;
    const confirmar = group.get('confirmarPassword')?.value as string;
    return nueva === confirmar ? null : { passwordsMismatch: true };
  };
}

@Component({
  selector: 'app-resetear-password-dialog',
  standalone: true,
  imports: [ReactiveFormsModule, MatButtonModule, MatDialogModule, MatFormFieldModule, MatIconModule, MatInputModule],
  template: `
    <h2 mat-dialog-title>Resetear contraseña</h2>
    <mat-dialog-content>
      <p class="text-sm text-gray-500 mb-4">
        Contraparte: <strong>{{ data.nombres }} {{ data.apellidos }}</strong>
      </p>
      <form [formGroup]="form" class="flex flex-col gap-4">
        <mat-form-field appearance="outline">
          <mat-label>Nueva contraseña</mat-label>
          <input matInput [type]="ocultar() ? 'password' : 'text'" formControlName="nuevaPassword" />
          <button mat-icon-button matSuffix type="button" (click)="ocultar.update(v => !v)">
            <mat-icon>{{ ocultar() ? 'visibility_off' : 'visibility' }}</mat-icon>
          </button>
          @if (form.get('nuevaPassword')?.hasError('minlength') && form.get('nuevaPassword')?.touched) {
            <mat-error>Mínimo 8 caracteres</mat-error>
          }
        </mat-form-field>
        <mat-form-field appearance="outline">
          <mat-label>Confirmar contraseña</mat-label>
          <input matInput [type]="ocultar() ? 'password' : 'text'" formControlName="confirmarPassword" />
        </mat-form-field>
        @if (form.hasError('passwordsMismatch') && form.get('confirmarPassword')?.touched) {
          <p class="text-sm text-red-600">Las contraseñas no coinciden.</p>
        }
        @if (error()) {
          <p class="text-sm text-red-600 bg-red-50 rounded px-3 py-2">{{ error() }}</p>
        }
      </form>
    </mat-dialog-content>
    <mat-dialog-actions align="end">
      <button mat-button mat-dialog-close>Cancelar</button>
      <button mat-flat-button color="warn" [disabled]="guardando()" (click)="resetear()">
        {{ guardando() ? 'Reseteando...' : 'Resetear' }}
      </button>
    </mat-dialog-actions>
  `,
})
export class ResetearPasswordDialogComponent {
  private readonly service   = inject(ContraparteService);
  private readonly dialogRef = inject(MatDialogRef<ResetearPasswordDialogComponent>);
  readonly data: Contraparte = inject(MAT_DIALOG_DATA);
  private readonly fb        = inject(NonNullableFormBuilder);

  readonly guardando = signal(false);
  readonly error     = signal<string | null>(null);
  readonly ocultar   = signal(true);

  readonly form = this.fb.group({
    nuevaPassword:    ['', [Validators.required, Validators.minLength(8)]],
    confirmarPassword: ['', Validators.required],
  }, { validators: passwordsCoinciden() });

  resetear(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.guardando.set(true);
    this.error.set(null);
    this.service.resetearPassword(this.data.idUsuarioExterno, {
      nuevaPassword: this.form.getRawValue().nuevaPassword,
    }).subscribe({
      next: () => { this.guardando.set(false); this.dialogRef.close(true); },
      error: () => { this.guardando.set(false); this.error.set('Error al resetear contraseña.'); },
    });
  }
}
