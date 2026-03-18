import { Component, inject, OnInit, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { Router } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';

import { FormularioService } from '../../../core/services/formulario.service';
import { FormularioSummary, HistorialEstado } from '../../../core/models/formulario.model';
import { StatusBadgeComponent } from '../../../shared/components/status-badge/status-badge.component';

@Component({
  selector: 'app-dashboard-contraparte',
  standalone: true,
  imports: [DatePipe, MatButtonModule, MatIconModule, MatProgressSpinnerModule, StatusBadgeComponent],
  template: `
    <div class="min-h-screen bg-gray-50 p-6">
      <div class="max-w-3xl mx-auto">

        <h1 class="text-2xl font-bold text-gray-800 mb-6">Mi Formulario KYC</h1>

        @if (cargando()) {
          <div class="flex justify-center py-16"><mat-spinner [diameter]="48" /></div>
        } @else if (!formulario()) {
          <!-- Sin formulario -->
          <div class="bg-white rounded-xl border border-gray-200 shadow-sm p-8 text-center">
            <mat-icon class="text-5xl text-gray-300">description</mat-icon>
            <p class="mt-3 text-gray-600">No tienes un formulario activo.</p>
            <p class="text-sm text-gray-400 mt-1">Contacta al administrador para que te asigne uno.</p>
          </div>
        } @else {

          <!-- Banner RevisionContraparte -->
          @if (formulario()!.estado === 'RevisionContraparte') {
            <div class="mb-4 flex gap-3 rounded-lg border border-amber-300 bg-amber-50 p-4">
              <mat-icon class="text-amber-600 shrink-0 mt-0.5">warning</mat-icon>
              <div>
                <p class="font-semibold text-amber-800">Tu formulario requiere correcciones</p>
                @if (motivoDevolucion()) {
                  <p class="text-sm text-amber-700 mt-1">{{ motivoDevolucion() }}</p>
                }
                <button mat-stroked-button class="mt-3"
                        (click)="irAFormulario()">
                  Corregir formulario
                </button>
              </div>
            </div>
          }

          <!-- Tarjeta principal -->
          <div class="bg-white rounded-xl border border-gray-200 shadow-sm p-6 mb-6">
            <div class="flex items-start justify-between">
              <div>
                <p class="text-sm text-gray-500 mb-1">Estado actual</p>
                <app-status-badge [estado]="formulario()!.estado" />
              </div>
              @if (formulario()!.estado === 'Guardado' || formulario()!.estado === 'RevisionContraparte' || formulario()!.estado === 'Corregido') {
                <button mat-flat-button color="primary" (click)="irAFormulario()">
                  <mat-icon>edit</mat-icon>
                  {{ formulario()!.estado === 'RevisionContraparte' ? 'Corregir' : 'Continuar' }}
                </button>
              }
            </div>

            <dl class="mt-5 grid grid-cols-2 gap-4 text-sm">
              <div>
                <dt class="text-gray-500">N.° Formulario</dt>
                <dd class="font-medium">{{ formulario()!.idFormulario }}</dd>
              </div>
              <div>
                <dt class="text-gray-500">Tipo</dt>
                <dd class="font-medium">{{ formulario()!.tipoFormulario }}</dd>
              </div>
              <div>
                <dt class="text-gray-500">Documento</dt>
                <dd class="font-medium">{{ formulario()!.documento }}</dd>
              </div>
              <div>
                <dt class="text-gray-500">Última modificación</dt>
                <dd class="font-medium">{{ formulario()!.fechaUltimaModificacion | date:'dd/MM/yyyy HH:mm' }}</dd>
              </div>
            </dl>
          </div>

          <!-- Historial de estados -->
          <div class="bg-white rounded-xl border border-gray-200 shadow-sm p-6">
            <h2 class="text-lg font-semibold text-gray-700 mb-5">Historial de estados</h2>

            @if (cargandoHistorial()) {
              <div class="flex justify-center py-8"><mat-spinner [diameter]="32" /></div>
            } @else if (historial().length === 0) {
              <p class="text-center text-gray-400 py-6 text-sm">Sin historial registrado.</p>
            } @else {
              <ol class="relative border-l border-gray-200 ml-3">
                @for (evento of historial(); track $index) {
                  <li class="mb-6 ml-6">
                    <span class="absolute -left-3 flex h-6 w-6 items-center justify-center rounded-full
                                 ring-4 ring-white bg-blue-100">
                      <mat-icon class="text-blue-600" style="font-size:14px; width:14px; height:14px;">
                        swap_horiz
                      </mat-icon>
                    </span>

                    <div class="rounded-lg border border-gray-100 bg-gray-50 p-3">
                      <div class="flex items-center justify-between mb-1">
                        <span class="text-sm font-medium text-gray-800">
                          @if (evento.estadoAnterior) {
                            {{ evento.estadoAnterior }} → {{ evento.estadoNuevo }}
                          } @else {
                            Formulario creado · {{ evento.estadoNuevo }}
                          }
                        </span>
                        <time class="text-xs text-gray-400">
                          {{ evento.fechaCambio | date:'dd/MM/yyyy HH:mm' }}
                        </time>
                      </div>
                      @if (evento.observacion) {
                        <p class="text-xs text-gray-600 mt-1">{{ evento.observacion }}</p>
                      }
                    </div>
                  </li>
                }
              </ol>
            }
          </div>

        }
      </div>
    </div>
  `,
})
export class DashboardContraparteComponent implements OnInit {
  private readonly formularioService = inject(FormularioService);
  private readonly router            = inject(Router);

  readonly cargando         = signal(false);
  readonly cargandoHistorial = signal(false);
  readonly formulario        = signal<FormularioSummary | null>(null);
  readonly motivoDevolucion  = signal<string | null>(null);
  readonly historial         = signal<HistorialEstado[]>([]);

  ngOnInit(): void {
    this.cargando.set(true);
    this.formularioService.getFormularios(1, 1).subscribe({
      next: res => {
        if (res.success && res.data?.length) {
          const f = res.data[0];
          this.formulario.set(f);
          this.cargarHistorial(f.idFormulario);
        }
      },
      complete: () => this.cargando.set(false),
    });
  }

  private cargarHistorial(idFormulario: number): void {
    this.cargandoHistorial.set(true);
    this.formularioService.getHistorial(idFormulario).subscribe({
      next: res => {
        if (res.success && res.data) {
          this.historial.set([...res.data].reverse());
          // El último evento de RevisionContraparte tiene la observación del DM
          const ultimaDevolucion = res.data.find(h => h.estadoNuevo === 'RevisionContraparte');
          if (ultimaDevolucion?.observacion) {
            this.motivoDevolucion.set(ultimaDevolucion.observacion);
          }
        }
      },
      complete: () => this.cargandoHistorial.set(false),
    });
  }

  irAFormulario(): void {
    const id = this.formulario()?.idFormulario;
    if (id) void this.router.navigate(['/formularios', id]);
  }
}
