import { Component, computed, effect, inject, input, OnInit, output, signal } from '@angular/core';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';

import { TipoDeclaracion } from '../../../../core/models/declaracion.model';
import { FormularioDetalle } from '../../../../core/models/formulario.model';
import { DeclaracionService } from '../../../../core/services/declaracion.service';

interface DeclaracionEstado {
  tipoDeclaracion: TipoDeclaracion;
  aceptada: boolean;
}

@Component({
  selector: 'app-paso-declaraciones',
  standalone: true,
  imports: [MatCheckboxModule, MatProgressSpinnerModule],
  template: `
    <div class="max-w-2xl mx-auto">
      <h2 class="text-xl font-semibold mb-2 text-gray-800">Declaraciones</h2>
      <p class="text-sm text-gray-500 mb-6">
        Lea y acepte las siguientes declaraciones. Las marcadas con <span class="text-red-500">*</span>
        son obligatorias para enviar el formulario.
      </p>

      @if (cargando()) {
        <div class="flex justify-center py-12">
          <mat-spinner [diameter]="40" />
        </div>
      } @else if (declaraciones().length === 0) {
        <p class="text-center text-gray-400 py-12">No hay declaraciones activas configuradas.</p>
      } @else {
        <div class="flex flex-col gap-4">
          @for (item of declaraciones(); track item.tipoDeclaracion.idTipoDeclaracion) {
            <div class="border rounded-lg p-4"
                 [class.border-red-300]="item.tipoDeclaracion.esObligatoria && !item.aceptada"
                 [class.border-green-300]="item.aceptada"
                 [class.bg-green-50]="item.aceptada">

              <mat-checkbox
                [checked]="item.aceptada"
                (change)="toggleDeclaracion(item.tipoDeclaracion.idTipoDeclaracion, $event.checked)">
                <span class="font-medium text-gray-800">
                  {{ item.tipoDeclaracion.titulo }}
                  @if (item.tipoDeclaracion.esObligatoria) {
                    <span class="text-red-500 ml-1">*</span>
                  }
                </span>
              </mat-checkbox>

              @if (item.tipoDeclaracion.descripcion) {
                <p class="mt-2 ml-7 text-sm text-gray-600 leading-relaxed">
                  {{ item.tipoDeclaracion.descripcion }}
                </p>
              }
            </div>
          }
        </div>

        @if (!todasObligatoriasAceptadas()) {
          <p class="mt-4 text-sm text-amber-700 bg-amber-50 border border-amber-200 rounded p-3">
            Debe aceptar todas las declaraciones obligatorias (*) para poder enviar el formulario.
          </p>
        }
      }
    </div>
  `,
})
export class PasoDeclaracionesComponent implements OnInit {
  private readonly declaracionService = inject(DeclaracionService);

  readonly formulario  = input<FormularioDetalle | null>(null);
  readonly validChange = output<boolean>();

  readonly cargando     = signal(false);
  readonly declaraciones = signal<DeclaracionEstado[]>([]);

  readonly todasObligatoriasAceptadas = computed(() =>
    this.declaraciones()
      .filter(d => d.tipoDeclaracion.esObligatoria)
      .every(d => d.aceptada),
  );

  constructor() {
    effect(() => this.validChange.emit(this.todasObligatoriasAceptadas()));
  }

  ngOnInit(): void {
    this.cargando.set(true);
    this.declaracionService.getDeclaraciones().subscribe({
      next: res => {
        if (!res.success || !res.data) return;
        const declaracionesFormulario = this.formulario()?.declaraciones ?? [];
        this.declaraciones.set(
          res.data.map(td => {
            const existente = declaracionesFormulario.find(
              df => df.idTipoDeclaracion === td.idTipoDeclaracion,
            );
            return { tipoDeclaracion: td, aceptada: existente?.aceptada ?? false };
          }),
        );
      },
      complete: () => this.cargando.set(false),
    });
  }

  toggleDeclaracion(idTipoDeclaracion: number, aceptada: boolean): void {
    this.declaraciones.update(lista =>
      lista.map(d =>
        d.tipoDeclaracion.idTipoDeclaracion === idTipoDeclaracion
          ? { ...d, aceptada }
          : d,
      ),
    );
  }

  /** Devuelve los IDs aceptados — el wizard llama esto antes de enviar a revisión. */
  getIdsAceptados(): number[] {
    return this.declaraciones()
      .filter(d => d.aceptada)
      .map(d => d.tipoDeclaracion.idTipoDeclaracion);
  }
}
