import { Component, inject, OnInit, signal } from '@angular/core';
import { DatePipe, DecimalPipe } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatChipsModule } from '@angular/material/chips';
import { MatTooltipModule } from '@angular/material/tooltip';

import { FormularioService } from '../../../core/services/formulario.service';
import { ScoringService } from '../../../core/services/scoring.service';
import { FormularioSummary } from '../../../core/models/formulario.model';
import { CalcularScoringRequest, ScoringResult } from '../../../core/models/scoring.model';
import { CalcularScoringDialogComponent } from '../calcular-scoring-dialog/calcular-scoring-dialog.component';

interface FilaScoring {
  formulario: FormularioSummary;
  resultado: ScoringResult | null;
  calculando: boolean;
}

@Component({
  selector: 'app-dashboard-scoring',
  standalone: true,
  imports: [
    DatePipe,
    DecimalPipe,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule,
    MatSnackBarModule,
    MatDialogModule,
    MatChipsModule,
    MatTooltipModule,
  ],
  templateUrl: './dashboard-scoring.component.html',
  styleUrl:    './dashboard-scoring.component.scss',
})
export class DashboardScoringComponent implements OnInit {
  private readonly formService    = inject(FormularioService);
  private readonly scoringService = inject(ScoringService);
  private readonly snack          = inject(MatSnackBar);
  private readonly dialog         = inject(MatDialog);

  readonly filas    = signal<FilaScoring[]>([]);
  readonly cargando = signal(true);

  ngOnInit(): void {
    this.cargar();
  }

  cargar(): void {
    this.cargando.set(true);
    // Estado 3 = Aprobado
    this.formService.getFormularios(1, 100, 3).subscribe({
      next: res => {
        const items = res.data ?? [];
        this.filas.set(items.map(f => ({ formulario: f, resultado: null, calculando: false })));
        this.cargando.set(false);
      },
      error: () => this.cargando.set(false),
    });
  }

  abrirDialogo(fila: FilaScoring): void {
    const ref = this.dialog.open<CalcularScoringDialogComponent, void, CalcularScoringRequest>(
      CalcularScoringDialogComponent,
      { width: '620px', maxHeight: '90vh' },
    );

    ref.afterClosed().subscribe(request => {
      if (!request) return;
      this.calcular(fila, request);
    });
  }

  calcular(fila: FilaScoring, request: CalcularScoringRequest): void {
    this.filas.update(rows =>
      rows.map(r => r === fila ? { ...r, calculando: true } : r),
    );

    this.scoringService.calcular(fila.formulario.idFormulario, request).subscribe({
      next: res => {
        if (res.success && res.data) {
          this.filas.update(rows =>
            rows.map(r => r === fila ? { ...r, resultado: res.data!, calculando: false } : r),
          );
          this.snack.open('Scoring calculado correctamente.', 'Cerrar', { duration: 3000 });
        }
      },
      error: () => {
        this.filas.update(rows =>
          rows.map(r => r === fila ? { ...r, calculando: false } : r),
        );
        this.snack.open('Error al calcular el scoring.', 'Cerrar', { duration: 4000 });
      },
    });
  }

  descargarPdf(fila: FilaScoring): void {
    this.scoringService.descargarPdf(fila.formulario.idFormulario).subscribe({
      next: blob => {
        const url = URL.createObjectURL(blob);
        const a   = document.createElement('a');
        a.href     = url;
        a.download = `reporte-kyc-${fila.formulario.idFormulario}.pdf`;
        a.click();
        URL.revokeObjectURL(url);
      },
      error: () => this.snack.open('Error al generar el PDF.', 'Cerrar', { duration: 4000 }),
    });
  }

  nivelColor(nivel: string): string {
    return ({ BAJO: 'success', MEDIO: 'accent', ALTO: 'warn', MUY_ALTO: 'warn' } as Record<string, string>)[nivel] ?? 'default';
  }

  nivelLabel(nivel: string): string {
    return ({ BAJO: 'Bajo', MEDIO: 'Medio', ALTO: 'Alto', MUY_ALTO: 'Muy Alto' } as Record<string, string>)[nivel] ?? nivel;
  }
}
