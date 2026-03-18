import { Component, inject, OnInit, signal, viewChild } from '@angular/core';
import { DatePipe } from '@angular/common';
import { ActivatedRoute } from '@angular/router';
import { Subject, EMPTY, switchMap } from 'rxjs';
import { catchError, debounceTime, distinctUntilChanged, tap } from 'rxjs/operators';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatStepperModule } from '@angular/material/stepper';

import { AutoGuardarRequest, FormularioDetalle } from '../../../core/models/formulario.model';
import { DeclaracionService } from '../../../core/services/declaracion.service';
import { FormularioService } from '../../../core/services/formulario.service';
import { PasoDatosGeneralesComponent } from './paso-datos-generales/paso-datos-generales.component';
import { PasoInfoFinancieraComponent } from './paso-info-financiera/paso-info-financiera.component';
import { PasoPepComponent } from './paso-pep/paso-pep.component';
import { PasoAccionistasComponent } from './paso-accionistas/paso-accionistas.component';
import { PasoDeclaracionesComponent } from './paso-declaraciones/paso-declaraciones.component';

@Component({
  selector: 'app-formulario-wizard',
  standalone: true,
  imports: [
    DatePipe,
    MatButtonModule,
    MatProgressSpinnerModule,
    MatSnackBarModule,
    MatStepperModule,
    PasoDatosGeneralesComponent,
    PasoInfoFinancieraComponent,
    PasoPepComponent,
    PasoAccionistasComponent,
    PasoDeclaracionesComponent,
  ],
  template: `
    <div class="flex flex-col min-h-screen bg-gray-50">

      <!-- Stepper visual -->
      <div class="bg-white shadow-sm px-6 pt-4">
        <mat-stepper [selectedIndex]="currentStep() - 1" [linear]="false">
          <mat-step label="Datos Generales" [completed]="currentStep() > 1" />
          <mat-step label="Info Financiera"  [completed]="currentStep() > 2" />
          <mat-step label="PEP"              [completed]="currentStep() > 3" />
          <mat-step label="Accionistas"      [completed]="currentStep() > 4" />
          <mat-step label="Declaraciones"    [completed]="false" />
        </mat-stepper>
      </div>

      <!-- Contenido del paso activo -->
      <div class="flex-1 overflow-auto p-6">
        @switch (currentStep()) {
          @case (1) {
            @if (formulario()) {
              <app-paso-datos-generales
                [formulario]="formulario()"
                (validChange)="pasoValido.set($event)"
                (autoGuardarEmit)="autoGuardarSubject$.next($event)"
              />
            }
          }
          @case (2) {
            @if (formulario()) {
              <app-paso-info-financiera
                [formulario]="formulario()"
                (validChange)="pasoValido.set($event)"
                (autoGuardarEmit)="autoGuardarSubject$.next($event)"
              />
            }
          }
          @case (3) {
            @if (formulario()) {
              <app-paso-pep
                [formulario]="formulario()"
                (validChange)="pasoValido.set($event)"
                (autoGuardarEmit)="autoGuardarSubject$.next($event)"
              />
            }
          }
          @case (4) {
            @if (formulario()) {
              <app-paso-accionistas
                [formulario]="formulario()"
                (validChange)="pasoValido.set($event)"
                (autoGuardarEmit)="autoGuardarSubject$.next($event)"
              />
            }
          }
          @case (5) {
            @if (formulario()) {
              <app-paso-declaraciones
                #pasoDeclaraciones
                [formulario]="formulario()"
                (validChange)="pasoValido.set($event)"
              />
            }
          }
        }
      </div>

      <!-- Footer: indicador de guardado + navegación -->
      <div class="sticky bottom-0 bg-white border-t px-6 py-4 flex items-center justify-between">

        <span class="text-sm text-gray-500 min-h-5">
          @if (guardandoAutomaticamente()) {
            <span class="flex items-center gap-2">
              <mat-spinner [diameter]="16" />
              Guardando...
            </span>
          } @else if (ultimoGuardado()) {
            Último guardado: {{ ultimoGuardado() | date:'HH:mm:ss' }}
          }
        </span>

        <div class="flex gap-3">
          <button mat-stroked-button
                  (click)="anterior()"
                  [disabled]="currentStep() === 1">
            Anterior
          </button>

          @if (currentStep() < totalSteps) {
            <button mat-flat-button
                    color="primary"
                    (click)="siguiente()"
                    [disabled]="!pasoValido()">
              Siguiente
            </button>
          } @else {
            <button mat-flat-button
                    color="primary"
                    (click)="enviarARevision()"
                    [disabled]="!pasoValido()">
              Enviar a Revisión
            </button>
          }
        </div>

      </div>
    </div>
  `,
})
export class FormularioWizardComponent implements OnInit {
  private readonly route               = inject(ActivatedRoute);
  private readonly formularioService   = inject(FormularioService);
  private readonly declaracionService  = inject(DeclaracionService);
  private readonly snackBar            = inject(MatSnackBar);

  readonly pasoDeclaraciones = viewChild<PasoDeclaracionesComponent>('pasoDeclaraciones');

  readonly totalSteps               = 5;
  readonly currentStep              = signal<number>(1);
  readonly formulario               = signal<FormularioDetalle | null>(null);
  readonly guardandoAutomaticamente = signal<boolean>(false);
  readonly ultimoGuardado           = signal<Date | null>(null);
  readonly pasoValido               = signal<boolean>(true);

  readonly autoGuardarSubject$ = new Subject<Partial<AutoGuardarRequest>>();

  constructor() {
    this.autoGuardarSubject$.pipe(
      tap(() => this.guardandoAutomaticamente.set(true)),
      debounceTime(3000),
      distinctUntilChanged((a, b) => JSON.stringify(a) === JSON.stringify(b)),
      switchMap(datos => {
        const id = this.formulario()?.idFormulario;
        if (!id) return EMPTY;
        return this.formularioService.autoGuardar(id, datos).pipe(
          catchError(err => {
            console.error('Error al guardar automáticamente:', err);
            this.guardandoAutomaticamente.set(false);
            this.snackBar.open(
              'Error al guardar. Tus cambios no se han perdido, intenta manualmente.',
              'Cerrar',
              { duration: 6000 },
            );
            return EMPTY;
          }),
        );
      }),
      takeUntilDestroyed(),
    ).subscribe(res => {
      this.guardandoAutomaticamente.set(false);
      if (res.success) this.ultimoGuardado.set(new Date());
    });
  }

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (id) {
      this.formularioService.getFormulario(id).subscribe({
        next: res => {
          if (res.success && res.data) this.formulario.set(res.data);
        },
      });
    }
  }

  anterior(): void {
    if (this.currentStep() > 1) {
      this.currentStep.update(s => s - 1);
      this.pasoValido.set(true);
    }
  }

  siguiente(): void {
    if (this.currentStep() < this.totalSteps && this.pasoValido()) {
      this.currentStep.update(s => s + 1);
      this.pasoValido.set(true);
    }
  }

  enviarARevision(): void {
    const id = this.formulario()?.idFormulario;
    if (!id || !this.pasoValido()) return;

    const idsAceptados = this.pasoDeclaraciones()?.getIdsAceptados() ?? [];

    const enviar$ = this.formularioService.enviarARevision(id);

    const flujo$ = idsAceptados.length > 0
      ? this.declaracionService.aceptarDeclaraciones(id, idsAceptados).pipe(
          switchMap(() => enviar$),
        )
      : enviar$;

    flujo$.pipe(
      catchError(() => {
        this.snackBar.open('Error al procesar las declaraciones.', 'Cerrar', { duration: 5000 });
        return EMPTY;
      }),
    ).subscribe(() => {
      this.snackBar.open('Formulario enviado a revisión correctamente.', 'Cerrar', { duration: 4000 });
    });
  }
}
