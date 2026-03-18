import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { MatInputModule } from '@angular/material/input';
import { MatIconModule } from '@angular/material/icon';

import { CrearFormularioRequest } from '../../../core/models/formulario.model';

const TIPOS_FORMULARIO = [
  { id: 1, label: 'Cliente' },
  { id: 2, label: 'Proveedor' },
  { id: 3, label: 'Colaborador' },
  { id: 4, label: 'Accionista' },
];

const TIPOS_PERSONA = [
  { id: 1, label: 'Persona Natural' },
  { id: 2, label: 'Persona Jurídica' },
];

const DOCS_NATURAL = [
  { id: 1, label: 'Cédula de Ciudadanía (CC)' },
  { id: 3, label: 'Pasaporte' },
  { id: 4, label: 'Cédula de Extranjería (CE)' },
];

const DOCS_JURIDICA = [
  { id: 2, label: 'NIT' },
  { id: 5, label: 'RUC' },
];

@Component({
  selector: 'app-nuevo-formulario-dialog',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    MatDialogModule,
    MatButtonModule,
    MatFormFieldModule,
    MatSelectModule,
    MatInputModule,
    MatIconModule,
  ],
  template: `
    <h2 mat-dialog-title class="dialog-title">
      <mat-icon>add_circle</mat-icon>
      Nuevo Formulario
    </h2>

    <mat-dialog-content>
      <form [formGroup]="form" class="form-grid">

        <mat-form-field appearance="outline">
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
            @for (d of tiposDocumento; track d.id) {
              <mat-option [value]="d.id">{{ d.label }}</mat-option>
            }
          </mat-select>
        </mat-form-field>

        <mat-form-field appearance="outline">
          <mat-label>Número de documento</mat-label>
          <input matInput formControlName="documento" placeholder="Ej: 1234567890" />
        </mat-form-field>

      </form>
    </mat-dialog-content>

    <mat-dialog-actions align="end">
      <button mat-button (click)="cancelar()">Cancelar</button>
      <button mat-flat-button color="primary" [disabled]="form.invalid" (click)="confirmar()">
        <mat-icon>add</mat-icon>
        Crear formulario
      </button>
    </mat-dialog-actions>
  `,
  styles: [`
    .dialog-title {
      display: flex; align-items: center; gap: 8px;
      font-size: 18px; font-weight: 600; color: #1E293B;
      mat-icon { color: #FF6600; }
    }
    mat-dialog-content { padding: 16px 24px; }
    .form-grid {
      display: grid; grid-template-columns: 1fr 1fr;
      gap: 12px; min-width: 480px;
    }
    mat-dialog-actions { padding: 12px 24px; gap: 8px; }
  `],
})
export class NuevoFormularioDialogComponent implements OnInit {
  private readonly fb     = inject(FormBuilder);
  private readonly dialog = inject(MatDialogRef<NuevoFormularioDialogComponent>);

  readonly tiposFormulario = TIPOS_FORMULARIO;
  readonly tiposPersona    = TIPOS_PERSONA;
  tiposDocumento           = DOCS_NATURAL;

  readonly form = this.fb.group({
    idTipoFormulario: [1,    Validators.required],
    idTipoPersona:    [1,    Validators.required],
    idTipoDocumento:  [1,    Validators.required],
    documento:        ['',  [Validators.required, Validators.minLength(5)]],
  });

  ngOnInit(): void {
    this.form.get('idTipoPersona')!.valueChanges.subscribe(val => {
      this.tiposDocumento = val === 2 ? DOCS_JURIDICA : DOCS_NATURAL;
      this.form.get('idTipoDocumento')!.setValue(this.tiposDocumento[0].id);
    });
  }

  cancelar(): void { this.dialog.close(); }

  confirmar(): void {
    if (this.form.invalid) return;
    const v = this.form.getRawValue();
    const request: CrearFormularioRequest = {
      idTipoFormulario: v.idTipoFormulario!,
      idTipoPersona:    v.idTipoPersona!,
      idTipoDocumento:  v.idTipoDocumento!,
      documento:        v.documento!,
    };
    this.dialog.close(request);
  }
}
