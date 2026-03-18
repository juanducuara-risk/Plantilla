import { Component, inject, OnInit, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { Router } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';

import { FormularioService } from '../../../core/services/formulario.service';
import { CrearFormularioRequest, EstadoFormulario, FormularioSummary } from '../../../core/models/formulario.model';
import { StatusBadgeComponent } from '../../../shared/components/status-badge/status-badge.component';
import { NuevoFormularioDialogComponent } from '../nuevo-formulario-dialog/nuevo-formulario-dialog.component';

const ESTADOS_EDITABLES: ReadonlySet<EstadoFormulario> = new Set([
  'Guardado', 'RevisionContraparte', 'Corregido',
]);

@Component({
  selector: 'app-lista-formularios',
  standalone: true,
  imports: [DatePipe, MatButtonModule, MatIconModule, MatProgressSpinnerModule, MatPaginatorModule, MatTooltipModule, MatSnackBarModule, MatDialogModule, StatusBadgeComponent],
  template: `
    <div class="p-6 max-w-6xl mx-auto">
      <div class="flex items-center justify-between mb-6">
        <h1 class="text-2xl font-bold text-gray-800">Mis Formularios</h1>
      </div>
      <button mat-flat-button color="primary" (click)="nuevoFormulario()">
        <mat-icon>add</mat-icon>
        Nuevo formulario
      </button>

      @if (cargando()) {
        <div class="flex justify-center py-16">
          <mat-spinner [diameter]="48" />
        </div>
      } @else if (formularios().length === 0) {
        <div class="text-center py-16 text-gray-400">
          <mat-icon class="text-5xl mb-4">description</mat-icon>
          <p class="text-lg">No tienes formularios activos.</p>
        </div>
      } @else {
        <div class="overflow-hidden rounded-xl border border-gray-200 shadow-sm bg-white">
          <table class="w-full text-sm">
            <thead class="bg-gray-50 text-gray-600 uppercase text-xs">
              <tr>
                <th class="px-4 py-3 text-left">N.°</th>
                <th class="px-4 py-3 text-left">Tipo</th>
                <th class="px-4 py-3 text-left">Persona</th>
                <th class="px-4 py-3 text-left">Documento</th>
                <th class="px-4 py-3 text-left">Estado</th>
                <th class="px-4 py-3 text-left">Última modificación</th>
                <th class="px-4 py-3"></th>
              </tr>
            </thead>
            <tbody class="divide-y divide-gray-100">
              @for (f of formularios(); track f.idFormulario) {
                <tr class="hover:bg-gray-50 transition-colors">
                  <td class="px-4 py-3 font-mono text-gray-500">{{ f.idFormulario }}</td>
                  <td class="px-4 py-3">{{ f.tipoFormulario }}</td>
                  <td class="px-4 py-3">{{ f.tipoPersona }}</td>
                  <td class="px-4 py-3 font-medium">{{ f.documento }}</td>
                  <td class="px-4 py-3">
                    <app-status-badge [estado]="f.estado" />
                  </td>
                  <td class="px-4 py-3 text-gray-500">{{ f.fechaUltimaModificacion | date:'dd/MM/yyyy HH:mm' }}</td>
                  <td class="px-4 py-3">
                    <div class="flex gap-2">
                      <button mat-icon-button matTooltip="Ver detalle" (click)="irAlDetalle(f)">
                        <mat-icon class="text-gray-600">visibility</mat-icon>
                      </button>
                      @if (esEditable(f)) {
                        <button mat-stroked-button color="primary" (click)="irAlWizard(f)">
                          <mat-icon>edit</mat-icon> Completar
                        </button>
                      }
                    </div>
                  </td>
                </tr>
              }
            </tbody>
          </table>
        </div>

        <mat-paginator
          [length]="totalCount()"
          [pageSize]="pageSize()"
          [pageSizeOptions]="[10, 25, 50]"
          (page)="onPage($event)"
          showFirstLastButtons
          class="mt-4"
        />
      }
    </div>
  `,
})
export class ListaFormulariosComponent implements OnInit {
  private readonly service = inject(FormularioService);
  private readonly router  = inject(Router);
  private readonly snack   = inject(MatSnackBar);
  private readonly dialog  = inject(MatDialog);

  readonly formularios = signal<FormularioSummary[]>([]);
  readonly cargando    = signal(true);
  readonly totalCount  = signal(0);
  readonly pageSize    = signal(10);
  readonly page        = signal(1);

  ngOnInit(): void {
    this.cargar();
  }

  cargar(): void {
    this.cargando.set(true);
    this.service.getFormularios(this.page(), this.pageSize()).subscribe({
      next: res => {
        if (res.success && res.data) {
          this.formularios.set(res.data ?? []);
          this.totalCount.set(res.data.length);
        }
        this.cargando.set(false);
      },
      error: () => this.cargando.set(false),
    });
  }

  onPage(e: PageEvent): void {
    this.page.set(e.pageIndex + 1);
    this.pageSize.set(e.pageSize);
    this.cargar();
  }

  esEditable(f: FormularioSummary): boolean {
    return ESTADOS_EDITABLES.has(f.estado);
  }

  irAlDetalle(f: FormularioSummary): void {
    void this.router.navigate(['/formularios', f.idFormulario, 'detalle']);
  }

  irAlWizard(f: FormularioSummary): void {
    void this.router.navigate(['/formularios', f.idFormulario, 'wizard']);
  }

  nuevoFormulario(): void {
    const ref = this.dialog.open<NuevoFormularioDialogComponent, void, CrearFormularioRequest>(
      NuevoFormularioDialogComponent,
      { width: '560px' },
    );
    ref.afterClosed().subscribe(request => {
      if (!request) return;
      this.service.crearFormulario(request).subscribe({
        next: res => {
          if (res.success && res.data) {
            void this.router.navigate(['/formularios', res.data.idFormulario, 'wizard']);
          }
        },
        error: (err) => {
          const msg = err?.error?.error?.message ?? 'Error al crear el formulario.';
          this.snack.open(msg, 'Cerrar', { duration: 5000 });
        },
      });
    });
  }
}
