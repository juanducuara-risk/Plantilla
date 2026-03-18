import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { MatInputModule } from '@angular/material/input';
import { MatIconModule } from '@angular/material/icon';
import { MatDividerModule } from '@angular/material/divider';

import { CalcularScoringRequest, ScoringDimension } from '../../../core/models/scoring.model';

const NIVELES = [
  { value: 1, label: 'Bajo' },
  { value: 2, label: 'Medio' },
  { value: 3, label: 'Alto' },
  { value: 4, label: 'Muy Alto' },
];

const FACTORES: { key: keyof Omit<CalcularScoringRequest, 'mesesMercado'>; label: string; descripcion: string }[] = [
  { key: 'nacionalidad',          label: 'Nacionalidad',           descripcion: 'País de origen o domicilio' },
  { key: 'analisisPEP',           label: 'Análisis PEP',           descripcion: 'Persona Expuesta Políticamente' },
  { key: 'listasInternacionales', label: 'Listas Internacionales', descripcion: 'Coincidencias en listas de control' },
  { key: 'prensaNegativa',        label: 'Prensa Negativa',        descripcion: 'Menciones negativas en medios' },
  { key: 'actividadEconomica',    label: 'Actividad Económica',    descripcion: 'Código CIIU de la actividad' },
  { key: 'tipoSociedad',          label: 'Tipo de Sociedad',       descripcion: 'Estructura societaria' },
  { key: 'ciudad',                label: 'Ciudad',                 descripcion: 'Riesgo por zona geográfica' },
];

@Component({
  selector: 'app-calcular-scoring-dialog',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    MatDialogModule,
    MatButtonModule,
    MatFormFieldModule,
    MatSelectModule,
    MatInputModule,
    MatIconModule,
    MatDividerModule,
  ],
  template: `
    <h2 mat-dialog-title class="dialog-title">
      <mat-icon>analytics</mat-icon>
      Calcular Scoring de Riesgo
    </h2>

    <mat-dialog-content>
      <form [formGroup]="form" class="scoring-form">

        <!-- Antigüedad en el mercado -->
        <div class="section-label">Antigüedad en el mercado</div>
        <mat-form-field appearance="outline" class="full-width">
          <mat-label>Meses en el mercado</mat-label>
          <input matInput type="number" formControlName="mesesMercado" min="0" placeholder="Ej: 24" />
          <mat-hint>Ingrese los meses de operación del cliente</mat-hint>
        </mat-form-field>

        <mat-divider class="my-divider" />

        <!-- Factores de riesgo -->
        <div class="section-label">Factores de Riesgo</div>
        <p class="section-hint">Asigne un nivel para SAGRILAFT y PTEE en cada factor.</p>

        <div class="factors-grid">
          @for (factor of factores; track factor.key) {
            <div class="factor-card" [formGroupName]="factor.key">
              <div class="factor-header">
                <span class="factor-label">{{ factor.label }}</span>
                <span class="factor-desc">{{ factor.descripcion }}</span>
              </div>
              <div class="factor-selects">
                <mat-form-field appearance="outline" class="select-field">
                  <mat-label>SAGRILAFT</mat-label>
                  <mat-select formControlName="sagrilaft">
                    @for (n of niveles; track n.value) {
                      <mat-option [value]="n.value">{{ n.label }}</mat-option>
                    }
                  </mat-select>
                </mat-form-field>
                <mat-form-field appearance="outline" class="select-field">
                  <mat-label>PTEE</mat-label>
                  <mat-select formControlName="ptee">
                    @for (n of niveles; track n.value) {
                      <mat-option [value]="n.value">{{ n.label }}</mat-option>
                    }
                  </mat-select>
                </mat-form-field>
              </div>
            </div>
          }
        </div>

      </form>
    </mat-dialog-content>

    <mat-dialog-actions align="end">
      <button mat-button (click)="cancelar()">Cancelar</button>
      <button
        mat-flat-button
        color="primary"
        [disabled]="form.invalid"
        (click)="confirmar()"
      >
        <mat-icon>calculate</mat-icon>
        Calcular
      </button>
    </mat-dialog-actions>
  `,
  styles: [`
    .dialog-title {
      display: flex;
      align-items: center;
      gap: 8px;
      font-size: 18px;
      font-weight: 600;
      color: #1E293B;
      mat-icon { color: #FF6600; }
    }
    mat-dialog-content { max-height: 70vh; padding: 16px 24px; }
    .scoring-form { display: flex; flex-direction: column; gap: 12px; min-width: 540px; }
    .section-label { font-size: 13px; font-weight: 600; color: #64748B; text-transform: uppercase; letter-spacing: 0.5px; }
    .section-hint { font-size: 12px; color: #94A3B8; margin: -8px 0 4px; }
    .full-width { width: 100%; }
    .my-divider { margin: 4px 0; }
    .factors-grid { display: flex; flex-direction: column; gap: 8px; }
    .factor-card {
      border: 1px solid #E2E8F0;
      border-radius: 8px;
      padding: 12px;
      background: #F8FAFC;
    }
    .factor-header { margin-bottom: 10px; }
    .factor-label { font-size: 14px; font-weight: 600; color: #1E293B; display: block; }
    .factor-desc { font-size: 12px; color: #94A3B8; }
    .factor-selects { display: flex; gap: 12px; }
    .select-field { flex: 1; }
    mat-dialog-actions { padding: 12px 24px; gap: 8px; }
  `],
})
export class CalcularScoringDialogComponent {
  private readonly fb     = inject(FormBuilder);
  private readonly dialog = inject(MatDialogRef<CalcularScoringDialogComponent>);

  readonly niveles  = NIVELES;
  readonly factores = FACTORES;

  private buildDimension() {
    return this.fb.group({ sagrilaft: [1, Validators.required], ptee: [1, Validators.required] });
  }

  readonly form = this.fb.group({
    mesesMercado:          [0, [Validators.required, Validators.min(0)]],
    nacionalidad:          this.buildDimension(),
    analisisPEP:           this.buildDimension(),
    listasInternacionales: this.buildDimension(),
    prensaNegativa:        this.buildDimension(),
    actividadEconomica:    this.buildDimension(),
    tipoSociedad:          this.buildDimension(),
    ciudad:                this.buildDimension(),
  });

  cancelar(): void {
    this.dialog.close();
  }

  confirmar(): void {
    if (this.form.invalid) return;
    const v = this.form.getRawValue();
    const request: CalcularScoringRequest = {
      mesesMercado:          v.mesesMercado ?? 0,
      nacionalidad:          v.nacionalidad          as ScoringDimension,
      analisisPEP:           v.analisisPEP           as ScoringDimension,
      listasInternacionales: v.listasInternacionales as ScoringDimension,
      prensaNegativa:        v.prensaNegativa        as ScoringDimension,
      actividadEconomica:    v.actividadEconomica    as ScoringDimension,
      tipoSociedad:          v.tipoSociedad          as ScoringDimension,
      ciudad:                v.ciudad                as ScoringDimension,
    };
    this.dialog.close(request);
  }
}
