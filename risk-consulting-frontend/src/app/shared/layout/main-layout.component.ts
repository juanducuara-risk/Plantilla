import { Component, computed, inject, signal } from '@angular/core';
import { RouterOutlet, RouterLink, RouterLinkActive } from '@angular/router';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatListModule } from '@angular/material/list';
import { MatMenuModule } from '@angular/material/menu';
import { MatDividerModule } from '@angular/material/divider';
import { MatTooltipModule } from '@angular/material/tooltip';
import { BreakpointObserver, Breakpoints } from '@angular/cdk/layout';
import { toSignal } from '@angular/core/rxjs-interop';
import { map } from 'rxjs';

import { AuthService } from '../../core/auth/auth.service';
import { RolUsuario } from '../../core/models/auth.model';

interface NavItem {
  label: string;
  icon: string;
  route: string;
  roles: RolUsuario[] | 'all';
}

const NAV_ITEMS: NavItem[] = [
  {
    label: 'Inicio',
    icon: 'home',
    route: '/home',
    roles: ['Administrador', 'VerificadorDM', 'VerificadorCompliance'],
  },
  {
    label: 'Formularios',
    icon: 'description',
    route: '/formularios',
    roles: ['Administrador', 'VerificadorDM', 'VerificadorCompliance'],
  },
  {
    label: 'Mi Formulario',
    icon: 'assignment_ind',
    route: '/contraparte/dashboard',
    roles: ['UsuarioExterno'],
  },
  {
    label: 'Revisiones',
    icon: 'rate_review',
    route: '/revisiones',
    roles: ['Administrador', 'VerificadorDM', 'VerificadorCompliance'],
  },
  {
    label: 'Scoring',
    icon: 'analytics',
    route: '/scoring',
    roles: ['Administrador', 'VerificadorDM', 'VerificadorCompliance'],
  },
  {
    label: 'Contrapartes',
    icon: 'people',
    route: '/contrapartes',
    roles: ['Administrador'],
  },
  {
    label: 'Declaraciones',
    icon: 'gavel',
    route: '/declaraciones',
    roles: ['Administrador'],
  },
  {
    label: 'Usuarios',
    icon: 'manage_accounts',
    route: '/usuarios',
    roles: ['Administrador'],
  },
];

@Component({
  selector: 'app-main-layout',
  standalone: true,
  imports: [
    RouterOutlet,
    RouterLink,
    RouterLinkActive,
    MatSidenavModule,
    MatToolbarModule,
    MatIconModule,
    MatButtonModule,
    MatListModule,
    MatMenuModule,
    MatDividerModule,
    MatTooltipModule,
  ],
  templateUrl: './main-layout.component.html',
  styleUrl: './main-layout.component.scss',
})
export class MainLayoutComponent {
  private readonly auth = inject(AuthService);
  private readonly breakpoint = inject(BreakpointObserver);

  sidebarOpen = signal(true);

  readonly isMobile = toSignal(
    this.breakpoint.observe(Breakpoints.Handset).pipe(map(r => r.matches)),
    { initialValue: false },
  );

  readonly perfil = computed(() => this.auth.currentUser());

  readonly navItems = computed(() => {
    const rol = this.auth.currentRol();
    if (!rol) return [];
    return NAV_ITEMS.filter(item =>
      item.roles === 'all' || item.roles.includes(rol),
    );
  });

  toggleSidebar(): void {
    this.sidebarOpen.update(v => !v);
  }

  logout(): void {
    this.auth.logout();
  }
}
