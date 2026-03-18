import { Component, inject, OnInit, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';

import { UsuarioService } from '../../../core/services/usuario.service';
import { UsuarioSummary } from '../../../core/models/usuario.model';

@Component({
  selector: 'app-lista-usuarios',
  standalone: true,
  imports: [DatePipe, FormsModule, MatButtonModule, MatIconModule, MatProgressSpinnerModule,
            MatInputModule, MatFormFieldModule, MatPaginatorModule, MatSnackBarModule],
  template: `
    <div class="p-6 max-w-6xl mx-auto">
      <div class="flex items-center justify-between mb-6">
        <h1 class="text-2xl font-bold text-gray-800">Gestión de Usuarios</h1>
        <button mat-flat-button color="primary" (click)="router.navigate(['/usuarios/crear'])">
          <mat-icon>add</mat-icon> Nuevo usuario
        </button>
      </div>

      <!-- Filtro -->
      <mat-form-field appearance="outline" class="w-full mb-4">
        <mat-label>Buscar</mat-label>
        <input matInput [(ngModel)]="filtro" (ngModelChange)="buscar()" placeholder="Nombre, email, usuario..." />
        <mat-icon matSuffix>search</mat-icon>
      </mat-form-field>

      @if (cargando()) {
        <div class="flex justify-center py-16"><mat-spinner [diameter]="48" /></div>
      } @else if (usuarios().length === 0) {
        <div class="text-center py-12 text-gray-400">No se encontraron usuarios.</div>
      } @else {
        <div class="overflow-hidden rounded-xl border border-gray-200 shadow-sm bg-white">
          <table class="w-full text-sm">
            <thead class="bg-gray-50 text-gray-600 uppercase text-xs">
              <tr>
                <th class="px-4 py-3 text-left">Nombre</th>
                <th class="px-4 py-3 text-left">Usuario</th>
                <th class="px-4 py-3 text-left">Email</th>
                <th class="px-4 py-3 text-left">Rol</th>
                <th class="px-4 py-3 text-left">Estado</th>
                <th class="px-4 py-3 text-left">Creación</th>
                <th class="px-4 py-3"></th>
              </tr>
            </thead>
            <tbody class="divide-y divide-gray-100">
              @for (u of usuarios(); track u.idUsuario) {
                <tr class="hover:bg-gray-50 transition-colors">
                  <td class="px-4 py-3 font-medium">{{ u.nombreCompleto }}</td>
                  <td class="px-4 py-3 font-mono text-gray-500">{{ u.usuario }}</td>
                  <td class="px-4 py-3">{{ u.email }}</td>
                  <td class="px-4 py-3">{{ u.rol }}</td>
                  <td class="px-4 py-3">
                    <span [class]="u.activo
                      ? 'inline-flex items-center rounded-full px-2 py-0.5 text-xs font-medium bg-green-100 text-green-700'
                      : 'inline-flex items-center rounded-full px-2 py-0.5 text-xs font-medium bg-red-100 text-red-700'">
                      {{ u.activo ? 'Activo' : 'Inactivo' }}
                    </span>
                  </td>
                  <td class="px-4 py-3 text-gray-500">{{ u.fechaCreacion | date:'dd/MM/yyyy' }}</td>
                  <td class="px-4 py-3">
                    <button mat-icon-button [color]="u.activo ? 'warn' : 'primary'"
                            [title]="u.activo ? 'Desactivar' : 'Activar'"
                            (click)="toggleActivo(u)">
                      <mat-icon>{{ u.activo ? 'person_off' : 'person' }}</mat-icon>
                    </button>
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
export class ListaUsuariosComponent implements OnInit {
  private readonly service = inject(UsuarioService);
  protected readonly router = inject(Router);
  private readonly snack   = inject(MatSnackBar);

  readonly usuarios    = signal<UsuarioSummary[]>([]);
  readonly cargando    = signal(true);
  readonly totalCount  = signal(0);
  readonly pageSize    = signal(10);
  readonly page        = signal(1);

  filtro = '';
  private buscarTimeout?: ReturnType<typeof setTimeout>;

  ngOnInit(): void {
    this.cargar();
  }

  buscar(): void {
    clearTimeout(this.buscarTimeout);
    this.buscarTimeout = setTimeout(() => {
      this.page.set(1);
      this.cargar();
    }, 400);
  }

  cargar(): void {
    this.cargando.set(true);
    this.service.getUsuarios(this.page(), this.pageSize(), this.filtro || undefined).subscribe({
      next: res => {
        if (res.success && res.data) {
          this.usuarios.set(res.data.items);
          this.totalCount.set(res.data.totalCount);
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

  toggleActivo(u: UsuarioSummary): void {
    this.service.toggleActivo(u.idUsuario).subscribe({
      next: () => {
        this.snack.open(`Usuario ${u.activo ? 'desactivado' : 'activado'}.`, 'Cerrar', { duration: 3000 });
        this.cargar();
      },
    });
  }
}
