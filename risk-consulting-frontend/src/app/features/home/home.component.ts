import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { DatePipe } from '@angular/common';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';

import { AuthService } from '../../core/auth/auth.service';
import { FormularioService } from '../../core/services/formulario.service';
import { FormularioSummary } from '../../core/models/formulario.model';
import { RolUsuario } from '../../core/models/auth.model';

interface StatCard {
  label: string;
  value: number;
  icon: string;
  color: string;
  bg: string;
}

interface AccionRapida {
  label: string;
  descripcion: string;
  icon: string;
  route: string;
  roles: RolUsuario[];
}

const ACCIONES: AccionRapida[] = [
  {
    label: 'Formularios',
    descripcion: 'Gestionar formularios KYC de contrapartes',
    icon: 'description',
    route: '/formularios',
    roles: ['Administrador', 'VerificadorDM', 'VerificadorCompliance'],
  },
  {
    label: 'Revisiones',
    descripcion: 'Revisar y aprobar formularios pendientes',
    icon: 'rate_review',
    route: '/revisiones',
    roles: ['Administrador', 'VerificadorDM', 'VerificadorCompliance'],
  },
  {
    label: 'Scoring de Riesgo',
    descripcion: 'Calcular niveles de riesgo SARLAFT / PTEE',
    icon: 'analytics',
    route: '/scoring',
    roles: ['Administrador', 'VerificadorDM', 'VerificadorCompliance'],
  },
  {
    label: 'Contrapartes',
    descripcion: 'Administrar usuarios externos y contrapartes',
    icon: 'people',
    route: '/contrapartes',
    roles: ['Administrador'],
  },
  {
    label: 'Declaraciones',
    descripcion: 'Gestionar tipos de declaraciones',
    icon: 'gavel',
    route: '/declaraciones',
    roles: ['Administrador'],
  },
  {
    label: 'Usuarios',
    descripcion: 'Administrar usuarios internos del sistema',
    icon: 'manage_accounts',
    route: '/usuarios',
    roles: ['Administrador'],
  },
];

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [DatePipe, RouterLink, MatIconModule, MatButtonModule, MatProgressSpinnerModule],
  templateUrl: './home.component.html',
  styleUrl: './home.component.scss',
})
export class HomeComponent implements OnInit {
  private readonly auth        = inject(AuthService);
  private readonly formService = inject(FormularioService);
  private readonly router      = inject(Router);

  readonly perfil   = computed(() => this.auth.currentUser());
  readonly rol      = computed(() => this.auth.currentRol());
  readonly cargando = signal(true);
  readonly items    = signal<FormularioSummary[]>([]);
  readonly total    = signal(0);
  readonly hoy      = new Date();

  readonly primerNombre = computed(() => this.perfil()?.nombreCompleto?.split(' ')[0] ?? '');

  readonly saludo = computed(() => {
    const h = new Date().getHours();
    if (h < 12) return 'Buenos días';
    if (h < 18) return 'Buenas tardes';
    return 'Buenas noches';
  });

  readonly stats = computed<StatCard[]>(() => {
    const fs = this.items();
    return [
      {
        label: 'Total Formularios',
        value: this.total(),
        icon: 'folder_open',
        color: '#FF6600',
        bg: '#FFF3EA',
      },
      {
        label: 'En Revisión',
        value: fs.filter(f =>
          ['RevisionDM', 'RevisionCompliance', 'RevisionContraparte', 'EsperaFirma'].includes(f.estado),
        ).length,
        icon: 'pending_actions',
        color: '#F59E0B',
        bg: '#FFFBEB',
      },
      {
        label: 'Aprobados',
        value: fs.filter(f => f.estado === 'Aprobado').length,
        icon: 'check_circle',
        color: '#10B981',
        bg: '#ECFDF5',
      },
      {
        label: 'Rechazados / Vencidos',
        value: fs.filter(f => ['Rechazado', 'Vencido'].includes(f.estado)).length,
        icon: 'cancel',
        color: '#EF4444',
        bg: '#FEF2F2',
      },
    ];
  });

  readonly acciones = computed(() => {
    const r = this.rol();
    if (!r) return [];
    return ACCIONES.filter(a => a.roles.includes(r));
  });

  readonly recientes = computed(() => this.items().slice(0, 6));

  ngOnInit(): void {
    if (this.rol() === 'UsuarioExterno') {
      void this.router.navigate(['/contraparte/dashboard']);
      return;
    }
    this.cargar();
  }

  private cargar(): void {
    this.cargando.set(true);
    this.formService.getFormularios(1, 100).subscribe({
      next: res => {
        this.items.set(res.data ?? []);
        this.total.set(res.pagination?.totalCount ?? (res.data?.length ?? 0));
        this.cargando.set(false);
      },
      error: () => this.cargando.set(false),
    });
  }

  rolLabel(rol: RolUsuario | null): string {
    const map: Record<RolUsuario, string> = {
      Administrador:         'Administrador',
      VerificadorDM:         'Verificador DM',
      VerificadorCompliance: 'Verificador Compliance',
      UsuarioExterno:        'Usuario Externo',
    };
    return rol ? map[rol] : '';
  }

  estadoLabel(estado: string): string {
    const map: Record<string, string> = {
      Guardado:             'Guardado',
      RevisionDM:           'Revisión DM',
      Aprobado:             'Aprobado',
      RevisionContraparte:  'Rev. Contraparte',
      Vencido:              'Vencido',
      Corregido:            'Corregido',
      RevisionCompliance:   'Rev. Compliance',
      Rechazado:            'Rechazado',
      EsperaFirma:          'Espera de Firma',
    };
    return map[estado] ?? estado;
  }

  estadoColor(estado: string): string {
    const map: Record<string, string> = {
      Guardado:             '#64748B',
      RevisionDM:           '#F59E0B',
      Aprobado:             '#10B981',
      RevisionContraparte:  '#3B82F6',
      Vencido:              '#EF4444',
      Corregido:            '#8B5CF6',
      RevisionCompliance:   '#F59E0B',
      Rechazado:            '#EF4444',
      EsperaFirma:          '#F97316',
    };
    return map[estado] ?? '#64748B';
  }

  estadoBg(estado: string): string {
    const map: Record<string, string> = {
      Guardado:             '#F1F5F9',
      RevisionDM:           '#FFFBEB',
      Aprobado:             '#ECFDF5',
      RevisionContraparte:  '#EFF6FF',
      Vencido:              '#FEF2F2',
      Corregido:            '#F5F3FF',
      RevisionCompliance:   '#FFFBEB',
      Rechazado:            '#FEF2F2',
      EsperaFirma:          '#FFF7ED',
    };
    return map[estado] ?? '#F1F5F9';
  }
}
