import { Component, inject, OnInit, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { Router } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';

import { FormularioService } from '../../../core/services/formulario.service';
import { FormularioSummary } from '../../../core/models/formulario.model';
import { StatusBadgeComponent } from '../../../shared/components/status-badge/status-badge.component';
import { MotivoBandeja, MotivoBandejaDialogComponent } from '../motivo-bandeja-dialog/motivo-bandeja-dialog.component';

// ID de estado RevisionCompliance = 7
const ID_ESTADO_REVISION_COMPLIANCE = 7;

@Component({
  selector: 'app-bandeja-revision-compliance',
  standalone: true,
  imports: [DatePipe, MatButtonModule, MatIconModule, MatProgressSpinnerModule, MatSnackBarModule, MatDialogModule, StatusBadgeComponent],
  template: `
    <div class="p-6 max-w-6xl mx-auto">
      <h1 class="text-2xl font-bold text-gray-800 mb-6">Bandeja de Revisión — Compliance</h1>

      @if (cargando()) {
        <div class="flex justify-center py-16"><mat-spinner [diameter]="48" /></div>
      } @else if (formularios().length === 0) {
        <div class="text-center py-16 text-gray-400">
          <mat-icon class="text-5xl mb-4">inbox</mat-icon>
          <p class="text-lg">No hay formularios pendientes de revisión.</p>
        </div>
      } @else {
        <div class="overflow-hidden rounded-xl border border-gray-200 shadow-sm bg-white">
          <table class="w-full text-sm">
            <thead class="bg-gray-50 text-gray-600 uppercase text-xs">
              <tr>
                <th class="px-4 py-3 text-left">N.°</th>
                <th class="px-4 py-3 text-left">Nombre</th>
                <th class="px-4 py-3 text-left">Documento</th>
                <th class="px-4 py-3 text-left">Tipo</th>
                <th class="px-4 py-3 text-left">Fecha</th>
                <th class="px-4 py-3 text-left">Estado</th>
                <th class="px-4 py-3 text-right">Acciones</th>
              </tr>
            </thead>
            <tbody class="divide-y divide-gray-100">
              @for (f of formularios(); track f.idFormulario) {
                <tr class="hover:bg-gray-50 transition-colors">
                  <td class="px-4 py-3 font-mono text-gray-500">{{ f.idFormulario }}</td>
                  <td class="px-4 py-3 font-medium">{{ f.nombreCompleto }}</td>
                  <td class="px-4 py-3">{{ f.documento }}</td>
                  <td class="px-4 py-3">{{ f.tipoFormulario }}</td>
                  <td class="px-4 py-3 text-gray-500">{{ f.fechaUltimaModificacion | date:'dd/MM/yyyy' }}</td>
                  <td class="px-4 py-3"><app-status-badge [estado]="f.estado" /></td>
                  <td class="px-4 py-3">
                    <div class="flex justify-end gap-2">
                      <button mat-icon-button color="primary" title="Ver detalle"
                              (click)="verDetalle(f)">
                        <mat-icon>visibility</mat-icon>
                      </button>
                      <button mat-icon-button color="primary" title="Aprobar"
                              (click)="aprobar(f)">
                        <mat-icon>check_circle</mat-icon>
                      </button>
                      <button mat-icon-button color="warn" title="Devolver a contraparte"
                              (click)="devolver(f)">
                        <mat-icon>undo</mat-icon>
                      </button>
                      <button mat-icon-button color="warn" title="Rechazar"
                              (click)="rechazar(f)">
                        <mat-icon>cancel</mat-icon>
                      </button>
                    </div>
                  </td>
                </tr>
              }
            </tbody>
          </table>
        </div>
      }
    </div>
  `,
})
export class BandejaRevisionComplianceComponent implements OnInit {
  private readonly service  = inject(FormularioService);
  private readonly router   = inject(Router);
  private readonly snack    = inject(MatSnackBar);
  private readonly dialog   = inject(MatDialog);

  readonly formularios = signal<FormularioSummary[]>([]);
  readonly cargando    = signal(true);

  ngOnInit(): void {
    this.cargar();
  }

  cargar(): void {
    this.cargando.set(true);
    this.service.getFormularios(1, 50, ID_ESTADO_REVISION_COMPLIANCE).subscribe({
      next: res => {
        if (res.success && res.data) this.formularios.set(res.data ?? []);
        this.cargando.set(false);
      },
      error: () => this.cargando.set(false),
    });
  }

  verDetalle(f: FormularioSummary): void {
    void this.router.navigate(['/formularios', f.idFormulario, 'detalle']);
  }

  aprobar(f: FormularioSummary): void {
    this.service.aprobar(f.idFormulario).subscribe({
      next: () => {
        this.snack.open('Formulario aprobado exitosamente.', 'Cerrar', { duration: 4000 });
        this.cargar();
      },
    });
  }

  devolver(f: FormularioSummary): void {
    const ref = this.dialog.open<MotivoBandejaDialogComponent, MotivoBandeja, string>(
      MotivoBandejaDialogComponent,
      { data: { titulo: 'Devolver a contraparte', label: 'Observación de devolución', minLength: 20 }, width: '480px' },
    );
    ref.afterClosed().subscribe(obs => {
      if (!obs) return;
      this.service.devolverAContraparte(f.idFormulario, obs).subscribe({
        next: () => {
          this.snack.open('Formulario devuelto a la contraparte.', 'Cerrar', { duration: 4000 });
          this.cargar();
        },
      });
    });
  }

  rechazar(f: FormularioSummary): void {
    const ref = this.dialog.open<MotivoBandejaDialogComponent, MotivoBandeja, string>(
      MotivoBandejaDialogComponent,
      { data: { titulo: 'Rechazar formulario', label: 'Motivo de rechazo', minLength: 20 }, width: '480px' },
    );
    ref.afterClosed().subscribe(motivo => {
      if (!motivo) return;
      this.service.rechazar(f.idFormulario, motivo).subscribe({
        next: () => {
          this.snack.open('Formulario rechazado.', 'Cerrar', { duration: 4000 });
          this.cargar();
        },
      });
    });
  }
}
