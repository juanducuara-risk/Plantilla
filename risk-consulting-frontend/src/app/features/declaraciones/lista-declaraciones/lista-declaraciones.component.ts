import { Component, inject, OnInit, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatTableModule } from '@angular/material/table';
import { MatTooltipModule } from '@angular/material/tooltip';

import { DeclaracionService } from '../../../core/services/declaracion.service';
import { TipoDeclaracion } from '../../../core/models/declaracion.model';
import { DeclaracionFormDialogComponent } from '../declaracion-form-dialog/declaracion-form-dialog.component';

@Component({
  selector: 'app-lista-declaraciones',
  standalone: true,
  imports: [
    DatePipe, ReactiveFormsModule,
    MatButtonModule, MatCardModule, MatDialogModule, MatFormFieldModule,
    MatIconModule, MatInputModule, MatProgressSpinnerModule,
    MatSnackBarModule, MatTableModule, MatTooltipModule,
  ],
  template: `
    <div class="p-6">
      <div class="flex items-center justify-between mb-6">
        <h1 class="text-2xl font-bold text-gray-800">Tipos de Declaración</h1>
        <button mat-flat-button color="primary" (click)="abrirCrear()">
          <mat-icon>add</mat-icon> Nueva declaración
        </button>
      </div>

      <mat-card class="shadow-sm">
        <mat-card-content class="p-0">
          @if (cargando()) {
            <div class="flex justify-center py-12">
              <mat-spinner [diameter]="40" />
            </div>
          } @else {
            <table mat-table [dataSource]="declaraciones()" class="w-full">

              <ng-container matColumnDef="nombre">
                <th mat-header-cell *matHeaderCellDef class="font-semibold text-gray-600">Nombre</th>
                <td mat-cell *matCellDef="let d" class="font-medium">{{ d.nombre }}</td>
              </ng-container>

              <ng-container matColumnDef="descripcion">
                <th mat-header-cell *matHeaderCellDef class="font-semibold text-gray-600">Descripción</th>
                <td mat-cell *matCellDef="let d" class="text-gray-600 max-w-md truncate">{{ d.descripcion }}</td>
              </ng-container>

              <ng-container matColumnDef="activa">
                <th mat-header-cell *matHeaderCellDef class="font-semibold text-gray-600">Estado</th>
                <td mat-cell *matCellDef="let d">
                  <span [class]="d.activa
                    ? 'px-2 py-0.5 text-xs rounded-full bg-green-100 text-green-800'
                    : 'px-2 py-0.5 text-xs rounded-full bg-gray-100 text-gray-600'">
                    {{ d.activa ? 'Activa' : 'Inactiva' }}
                  </span>
                </td>
              </ng-container>

              <ng-container matColumnDef="fechaCreacion">
                <th mat-header-cell *matHeaderCellDef class="font-semibold text-gray-600">Creación</th>
                <td mat-cell *matCellDef="let d">{{ d.fechaCreacion | date:'dd/MM/yyyy' }}</td>
              </ng-container>

              <ng-container matColumnDef="acciones">
                <th mat-header-cell *matHeaderCellDef class="font-semibold text-gray-600">Acciones</th>
                <td mat-cell *matCellDef="let d">
                  <button mat-icon-button matTooltip="Editar" (click)="abrirEditar(d)">
                    <mat-icon class="text-blue-600">edit</mat-icon>
                  </button>
                </td>
              </ng-container>

              <tr mat-header-row *matHeaderRowDef="columnas"></tr>
              <tr mat-row *matRowDef="let row; columns: columnas;" class="hover:bg-gray-50"></tr>

              <tr class="mat-row" *matNoDataRow>
                <td class="mat-cell text-center text-gray-400 py-8" [attr.colspan]="columnas.length">
                  No hay declaraciones registradas.
                </td>
              </tr>
            </table>
          }
        </mat-card-content>
      </mat-card>
    </div>
  `,
})
export class ListaDeclaracionesComponent implements OnInit {
  private readonly service  = inject(DeclaracionService);
  private readonly dialog   = inject(MatDialog);
  private readonly snackBar = inject(MatSnackBar);

  readonly columnas     = ['nombre', 'descripcion', 'activa', 'fechaCreacion', 'acciones'];
  readonly cargando     = signal(false);
  readonly declaraciones = signal<TipoDeclaracion[]>([]);

  ngOnInit(): void {
    this.cargar();
  }

  private cargar(): void {
    this.cargando.set(true);
    this.service.getDeclaraciones().subscribe({
      next: res => {
        if (res.success && res.data) this.declaraciones.set(res.data);
        this.cargando.set(false);
      },
      error: () => this.cargando.set(false),
    });
  }

  abrirCrear(): void {
    const ref = this.dialog.open(DeclaracionFormDialogComponent, { data: null, width: '480px' });
    ref.afterClosed().subscribe(ok => {
      if (ok) {
        this.snackBar.open('Declaración creada.', 'OK', { duration: 3000 });
        this.cargar();
      }
    });
  }

  abrirEditar(d: TipoDeclaracion): void {
    const ref = this.dialog.open(DeclaracionFormDialogComponent, { data: d, width: '480px' });
    ref.afterClosed().subscribe(ok => {
      if (ok) {
        this.snackBar.open('Declaración actualizada.', 'OK', { duration: 3000 });
        this.cargar();
      }
    });
  }
}
