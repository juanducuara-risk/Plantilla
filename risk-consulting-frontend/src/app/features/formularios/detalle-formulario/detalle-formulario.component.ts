import { Component, inject, OnInit, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';

import { FormularioService } from '../../../core/services/formulario.service';
import { FormularioDetalle, HistorialEstado } from '../../../core/models/formulario.model';
import { StatusBadgeComponent } from '../../../shared/components/status-badge/status-badge.component';

@Component({
  selector: 'app-detalle-formulario',
  standalone: true,
  imports: [DatePipe, MatButtonModule, MatIconModule, MatProgressSpinnerModule, StatusBadgeComponent],
  template: `
    <div class="p-6 max-w-4xl mx-auto">
      <div class="flex items-center gap-3 mb-6">
        <button mat-icon-button (click)="router.navigate(['/formularios'])">
          <mat-icon>arrow_back</mat-icon>
        </button>
        <h1 class="text-2xl font-bold text-gray-800">Detalle del Formulario</h1>
      </div>

      @if (cargando()) {
        <div class="flex justify-center py-16"><mat-spinner [diameter]="48" /></div>
      } @else if (formulario()) {
        <div class="space-y-6">

          <!-- Datos generales -->
          <section class="bg-white rounded-xl border border-gray-200 shadow-sm p-6">
            <div class="flex items-center justify-between mb-4">
              <h2 class="text-lg font-semibold text-gray-700">Información General</h2>
              <app-status-badge [estado]="formulario()!.estado" />
            </div>
            <dl class="grid grid-cols-2 gap-4 text-sm">
              <div>
                <dt class="text-gray-500">N.° Formulario</dt>
                <dd class="font-medium">{{ formulario()!.idFormulario }}</dd>
              </div>
              <div>
                <dt class="text-gray-500">Tipo de formulario</dt>
                <dd class="font-medium">{{ formulario()!.tipoFormulario }}</dd>
              </div>
              <div>
                <dt class="text-gray-500">Tipo de persona</dt>
                <dd class="font-medium">{{ formulario()!.tipoPersona }}</dd>
              </div>
              <div>
                <dt class="text-gray-500">Documento</dt>
                <dd class="font-medium">{{ formulario()!.documento }}</dd>
              </div>
              <div>
                <dt class="text-gray-500">Fecha de creación</dt>
                <dd class="font-medium">{{ formulario()!.fechaCreacion | date:'dd/MM/yyyy' }}</dd>
              </div>
              <div>
                <dt class="text-gray-500">Última modificación</dt>
                <dd class="font-medium">{{ formulario()!.fechaUltimaModificacion | date:'dd/MM/yyyy HH:mm' }}</dd>
              </div>
              @if (formulario()!.motivoRechazo) {
                <div class="col-span-2">
                  <dt class="text-gray-500">Observación / Motivo</dt>
                  <dd class="font-medium text-red-600">{{ formulario()!.motivoRechazo }}</dd>
                </div>
              }
            </dl>

            @if (formulario()!.esEditable) {
              <div class="mt-4 pt-4 border-t border-gray-100">
                <button mat-flat-button color="primary"
                        (click)="router.navigate(['/formularios', formulario()!.idFormulario, 'wizard'])">
                  <mat-icon>edit</mat-icon> Completar formulario
                </button>
              </div>
            }
          </section>

          <!-- Persona Natural -->
          @if (formulario()!.personaNatural) {
            <section class="bg-white rounded-xl border border-gray-200 shadow-sm p-6">
              <h2 class="text-lg font-semibold text-gray-700 mb-4">Datos de la Persona</h2>
              <dl class="grid grid-cols-2 gap-4 text-sm">
                <div>
                  <dt class="text-gray-500">Nombre completo</dt>
                  <dd class="font-medium">{{ formulario()!.personaNatural!.nombreCompleto }}</dd>
                </div>
                <div>
                  <dt class="text-gray-500">Fecha de nacimiento</dt>
                  <dd class="font-medium">{{ formulario()!.personaNatural!.fechaNacimiento | date:'dd/MM/yyyy' }}</dd>
                </div>
                @if (formulario()!.personaNatural!.email) {
                  <div>
                    <dt class="text-gray-500">Correo</dt>
                    <dd class="font-medium">{{ formulario()!.personaNatural!.email }}</dd>
                  </div>
                }
                @if (formulario()!.personaNatural!.telefono) {
                  <div>
                    <dt class="text-gray-500">Teléfono</dt>
                    <dd class="font-medium">{{ formulario()!.personaNatural!.telefono }}</dd>
                  </div>
                }
              </dl>
            </section>
          }

          <!-- Persona Jurídica -->
          @if (formulario()!.personaJuridica) {
            <section class="bg-white rounded-xl border border-gray-200 shadow-sm p-6">
              <h2 class="text-lg font-semibold text-gray-700 mb-4">Datos de la Empresa</h2>
              <dl class="grid grid-cols-2 gap-4 text-sm">
                <div class="col-span-2">
                  <dt class="text-gray-500">Razón social</dt>
                  <dd class="font-medium">{{ formulario()!.personaJuridica!.razonSocial }}</dd>
                </div>
                @if (formulario()!.personaJuridica!.nombreComercial) {
                  <div>
                    <dt class="text-gray-500">Nombre comercial</dt>
                    <dd class="font-medium">{{ formulario()!.personaJuridica!.nombreComercial }}</dd>
                  </div>
                }
                @if (formulario()!.personaJuridica!.email) {
                  <div>
                    <dt class="text-gray-500">Correo</dt>
                    <dd class="font-medium">{{ formulario()!.personaJuridica!.email }}</dd>
                  </div>
                }
              </dl>
            </section>
          }

          <!-- Historial -->
          @if (historial().length > 0) {
            <section class="bg-white rounded-xl border border-gray-200 shadow-sm p-6">
              <h2 class="text-lg font-semibold text-gray-700 mb-4">Historial de estados</h2>
              <ol class="relative border-l border-gray-200 pl-6 space-y-4">
                @for (h of historial(); track h.fechaCambio) {
                  <li class="relative">
                    <span class="absolute -left-[1.5rem] w-3 h-3 rounded-full bg-blue-500 ring-2 ring-white top-1.5"></span>
                    <div class="text-sm">
                      <span class="font-medium text-gray-800">{{ h.estadoLabel }}</span>
                      <span class="text-gray-400 ml-2">{{ h.fechaCambio | date:'dd/MM/yyyy HH:mm' }}</span>
                      @if (h.observacion) {
                        <p class="text-gray-500 mt-0.5 italic">{{ h.observacion }}</p>
                      }
                    </div>
                  </li>
                }
              </ol>
            </section>
          }

        </div>
      }
    </div>
  `,
})
export class DetalleFormularioComponent implements OnInit {
  private readonly service = inject(FormularioService);
  protected readonly router  = inject(Router);
  private readonly route   = inject(ActivatedRoute);

  readonly formulario = signal<FormularioDetalle | null>(null);
  readonly historial  = signal<HistorialEstado[]>([]);
  readonly cargando   = signal(true);

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (!id) return;

    this.service.getFormulario(id).subscribe({
      next: res => {
        if (res.success && res.data) this.formulario.set(res.data);
        this.cargando.set(false);
      },
      error: () => this.cargando.set(false),
    });

    this.service.getHistorial(id).subscribe({
      next: res => {
        if (res.success && res.data) this.historial.set(res.data);
      },
    });
  }
}
