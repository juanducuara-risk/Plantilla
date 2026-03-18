import { Component, inject, OnInit, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatTableModule } from '@angular/material/table';
import { MatTooltipModule } from '@angular/material/tooltip';
import { debounceTime, distinctUntilChanged, Subject } from 'rxjs';

import { ContraparteService } from '../../../core/services/contraparte.service';
import { Contraparte } from '../../../core/models/contraparte.model';
import { EditarContraparteDialogComponent } from '../editar-contraparte-dialog/editar-contraparte-dialog.component';
import { ResetearPasswordDialogComponent } from '../resetear-password-dialog/resetear-password-dialog.component';

@Component({
  selector: 'app-lista-contrapartes',
  standalone: true,
  imports: [
    DatePipe, ReactiveFormsModule,
    MatButtonModule, MatCardModule, MatDialogModule, MatFormFieldModule,
    MatIconModule, MatInputModule, MatPaginatorModule, MatProgressSpinnerModule,
    MatSnackBarModule, MatTableModule, MatTooltipModule,
  ],
  template: `
    <div class="p-6">
      <div class="flex items-center justify-between mb-6">
        <h1 class="text-2xl font-bold text-gray-800">Gestión de Contrapartes</h1>
      </div>

      <!-- Buscador -->
      <mat-card class="mb-4 shadow-sm">
        <mat-card-content class="py-3 px-4">
          <mat-form-field appearance="outline" class="w-full max-w-sm">
            <mat-label>Buscar</mat-label>
            <input matInput placeholder="Nombre, identificación o email..." (input)="onSearch($event)" />
            <mat-icon matSuffix>search</mat-icon>
          </mat-form-field>
        </mat-card-content>
      </mat-card>

      <!-- Tabla -->
      <mat-card class="shadow-sm">
        <mat-card-content class="p-0">
          @if (cargando()) {
            <div class="flex justify-center py-12">
              <mat-spinner [diameter]="40" />
            </div>
          } @else {
            <table mat-table [dataSource]="contrapartes()" class="w-full">

              <ng-container matColumnDef="identificacion">
                <th mat-header-cell *matHeaderCellDef class="font-semibold text-gray-600">Identificación</th>
                <td mat-cell *matCellDef="let c">{{ c.identificacion }}</td>
              </ng-container>

              <ng-container matColumnDef="nombre">
                <th mat-header-cell *matHeaderCellDef class="font-semibold text-gray-600">Nombre</th>
                <td mat-cell *matCellDef="let c">{{ c.nombres }} {{ c.apellidos }}</td>
              </ng-container>

              <ng-container matColumnDef="email">
                <th mat-header-cell *matHeaderCellDef class="font-semibold text-gray-600">Email</th>
                <td mat-cell *matCellDef="let c">{{ c.email }}</td>
              </ng-container>

              <ng-container matColumnDef="tipoPersona">
                <th mat-header-cell *matHeaderCellDef class="font-semibold text-gray-600">Tipo</th>
                <td mat-cell *matCellDef="let c">{{ c.tipoPersona }}</td>
              </ng-container>

              <ng-container matColumnDef="fechaCreacion">
                <th mat-header-cell *matHeaderCellDef class="font-semibold text-gray-600">Registro</th>
                <td mat-cell *matCellDef="let c">{{ c.fechaCreacion | date:'dd/MM/yyyy' }}</td>
              </ng-container>

              <ng-container matColumnDef="activo">
                <th mat-header-cell *matHeaderCellDef class="font-semibold text-gray-600">Estado</th>
                <td mat-cell *matCellDef="let c">
                  <span [class]="c.activo
                    ? 'px-2 py-0.5 text-xs rounded-full bg-green-100 text-green-800'
                    : 'px-2 py-0.5 text-xs rounded-full bg-red-100 text-red-700'">
                    {{ c.activo ? 'Activo' : 'Inactivo' }}
                  </span>
                </td>
              </ng-container>

              <ng-container matColumnDef="acciones">
                <th mat-header-cell *matHeaderCellDef class="font-semibold text-gray-600">Acciones</th>
                <td mat-cell *matCellDef="let c">
                  <div class="flex gap-1">
                    <button mat-icon-button matTooltip="Editar" (click)="abrirEditar(c)">
                      <mat-icon class="text-blue-600">edit</mat-icon>
                    </button>
                    <button mat-icon-button [matTooltip]="c.activo ? 'Desactivar' : 'Activar'" (click)="toggleActivo(c)">
                      <mat-icon [class]="c.activo ? 'text-orange-500' : 'text-green-600'">
                        {{ c.activo ? 'person_off' : 'person' }}
                      </mat-icon>
                    </button>
                    <button mat-icon-button matTooltip="Resetear contraseña" (click)="abrirResetearPassword(c)">
                      <mat-icon class="text-purple-600">lock_reset</mat-icon>
                    </button>
                  </div>
                </td>
              </ng-container>

              <tr mat-header-row *matHeaderRowDef="columnas"></tr>
              <tr mat-row *matRowDef="let row; columns: columnas;" class="hover:bg-gray-50"></tr>

              <tr class="mat-row" *matNoDataRow>
                <td class="mat-cell text-center text-gray-400 py-8" [attr.colspan]="columnas.length">
                  No se encontraron contrapartes.
                </td>
              </tr>
            </table>

            <mat-paginator
              [length]="totalCount()"
              [pageSize]="pageSize"
              [pageSizeOptions]="[10, 25, 50]"
              (page)="onPage($event)"
              showFirstLastButtons />
          }
        </mat-card-content>
      </mat-card>
    </div>
  `,
})
export class ListaContrapartesComponent implements OnInit {
  private readonly service  = inject(ContraparteService);
  private readonly dialog   = inject(MatDialog);
  private readonly snackBar = inject(MatSnackBar);
  private readonly fb       = inject(NonNullableFormBuilder);

  readonly columnas = ['identificacion', 'nombre', 'email', 'tipoPersona', 'fechaCreacion', 'activo', 'acciones'];
  readonly cargando     = signal(false);
  readonly contrapartes = signal<Contraparte[]>([]);
  readonly totalCount   = signal(0);

  pageSize = 10;
  private page = 1;
  private filtro = '';
  private search$ = new Subject<string>();

  ngOnInit(): void {
    this.search$.pipe(debounceTime(400), distinctUntilChanged()).subscribe(v => {
      this.filtro = v;
      this.page = 1;
      this.cargar();
    });
    this.cargar();
  }

  onSearch(event: Event): void {
    this.search$.next((event.target as HTMLInputElement).value.trim());
  }

  onPage(e: PageEvent): void {
    this.page     = e.pageIndex + 1;
    this.pageSize = e.pageSize;
    this.cargar();
  }

  private cargar(): void {
    this.cargando.set(true);
    this.service.getContrapartes(this.page, this.pageSize, this.filtro || undefined).subscribe({
      next: res => {
        if (res.success && res.data) {
          this.contrapartes.set(res.data.items);
          this.totalCount.set(res.data.totalCount);
        }
        this.cargando.set(false);
      },
      error: () => this.cargando.set(false),
    });
  }

  abrirEditar(c: Contraparte): void {
    const ref = this.dialog.open(EditarContraparteDialogComponent, { data: c, width: '440px' });
    ref.afterClosed().subscribe(ok => { if (ok) this.cargar(); });
  }

  toggleActivo(c: Contraparte): void {
    this.service.toggleActivo(c.idUsuarioExterno).subscribe({
      next: () => {
        this.snackBar.open(`Contraparte ${c.activo ? 'desactivada' : 'activada'}.`, 'OK', { duration: 3000 });
        this.cargar();
      },
      error: () => this.snackBar.open('Error al cambiar estado.', 'OK', { duration: 3000 }),
    });
  }

  abrirResetearPassword(c: Contraparte): void {
    const ref = this.dialog.open(ResetearPasswordDialogComponent, { data: c, width: '400px' });
    ref.afterClosed().subscribe(ok => { if (ok) this.snackBar.open('Contraseña reseteada.', 'OK', { duration: 3000 }); });
  }
}
