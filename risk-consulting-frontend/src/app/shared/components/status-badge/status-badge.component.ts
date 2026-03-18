import { Component, computed, input } from '@angular/core';
import { EstadoFormulario } from '../../../core/models/formulario.model';

const ESTADO_CONFIG: Record<EstadoFormulario, { label: string; clases: string }> = {
  Guardado:             { label: 'Guardado',              clases: 'bg-gray-100 text-gray-700 ring-gray-300' },
  RevisionDM:           { label: 'Revisión DM',           clases: 'bg-blue-100 text-blue-700 ring-blue-300' },
  RevisionCompliance:   { label: 'Revisión Compliance',   clases: 'bg-orange-100 text-orange-700 ring-orange-300' },
  Aprobado:             { label: 'Aprobado',              clases: 'bg-green-100 text-green-700 ring-green-300' },
  Rechazado:            { label: 'Rechazado',             clases: 'bg-red-100 text-red-700 ring-red-300' },
  Corregido:            { label: 'Corregido',             clases: 'bg-yellow-100 text-yellow-700 ring-yellow-300' },
  RevisionContraparte:  { label: 'Pendiente corrección',  clases: 'bg-purple-100 text-purple-700 ring-purple-300' },
  Vencido:              { label: 'Vencido',               clases: 'bg-red-50 text-red-500 ring-red-200' },
  EsperaFirma:          { label: 'Espera firma',          clases: 'bg-indigo-100 text-indigo-700 ring-indigo-300' },
};

@Component({
  selector: 'app-status-badge',
  standalone: true,
  template: `
    <span class="inline-flex items-center rounded-full px-2.5 py-0.5 text-xs font-medium ring-1 ring-inset {{ config().clases }}">
      {{ config().label }}
    </span>
  `,
})
export class StatusBadgeComponent {
  readonly estado = input.required<EstadoFormulario>();

  readonly config = computed(() => ESTADO_CONFIG[this.estado()]
    ?? { label: this.estado(), clases: 'bg-gray-100 text-gray-700 ring-gray-300' });
}
