# Tareas Pendientes — Migración RiskConsulting v2
> Actualizado: 2026-03-19 | Referencia: Informe FCC Cosméticos Samy (pantallas y botones)

---

## Estado general de la migración

| Área | Estado |
|------|--------|
| Auth (login, refresh, logout) | ✅ Completo |
| Registro de contraparte (URL pública) | ✅ Completo |
| Ciclo de vida del formulario (estados 1-9) | ✅ Completo |
| Guardar borrador / Auto-guardar | ✅ Completo |
| Devolver a contraparte + Corregir | ✅ Completo |
| Historial de estados | ✅ Completo |
| Notificaciones email básicas (a contraparte) | ✅ Completo |
| Adjuntos (upload/download individual) | ✅ Completo |
| Declaraciones | ✅ Completo |
| CRUD usuarios internos (Admin) | ✅ Completo |
| CRUD contrapartes (Admin) | ✅ Completo |
| Bandejas de revisión DM / Compliance | ✅ Completo (con bugs) |
| Scoring manual (SAGRILAFT + PTEE, 8 factores) | ✅ Completo |
| PDF del scoring | ✅ Completo |
| **Validación de roles en acciones de revisión** | ❌ Bug crítico |
| **Accionistas persistidos en backend** | ❌ Faltante |
| **BeneficiarioFinal** | ❌ Faltante |
| **Duplicar/Renovar formulario** | ❌ Faltante |
| **Scoring automático al aprobar DM** | ❌ Faltante |
| **Scoring visible para Compliance en revisión** | ❌ Faltante |
| **Integración API Inspektor** | ❌ Faltante |
| **PDF del formulario KYC completo** | ❌ Faltante |
| **Exportación Excel** | ❌ Faltante |
| **Descarga masiva de adjuntos (ZIP)** | ❌ Faltante |
| **Recuperación de contraseña** | ❌ En construcción |
| **Job de expiración automática (Vencido)** | ❌ Faltante |
| **Notificaciones email a verificadores internos** | ❌ Faltante |
| **Vista detalle completa del formulario** | ❌ Parcial |
| **Dashboard con gráficas** | ❌ Faltante |
| **Campos del formulario: género, ciudad, departamento** | ❌ Faltante |

---

## Orden de ejecución recomendado

```
Fase 1 — Seguridad (bloqueante para producción)
  TASK-01 → TASK-02 → TASK-03

Fase 2 — Modelo de datos (base para todo lo demás)
  TASK-04 (campos faltantes) → TASK-23 (ObservacionDevolucion)

Fase 3 — Persistencia faltante
  TASK-05 (Accionistas) → TASK-06 (BeneficiarioFinal) → TASK-07 (Duplicar)

Fase 4 — Flujo de revisión completo
  TASK-08 (Scoring auto) → TASK-09 (Inspektor) → TASK-15 (Emails verificadores)

Fase 5 — Frontend faltante
  TASK-16 (Detalle completo) → TASK-17 (Scoring en Compliance)
  → TASK-18 (Duplicar UI) → TASK-19 (Adjuntos wizard) → TASK-20 (Beneficiarios wizard)
  → TASK-21 (Gráficas) → TASK-22 (Recuperar contraseña UI)

Fase 6 — Exportaciones y utilidades
  TASK-10 (PDF KYC) → TASK-11 (Excel) → TASK-12 (ZIP adjuntos)

Fase 7 — Infraestructura
  TASK-13 (Recuperar contraseña backend) → TASK-14 (Job Vencido)
```

---

## BUGS CRÍTICOS

---

### TASK-01 · Bug: `RechazarFormulario` no restringe el rol + BandejaRevisionDM tiene botón incorrecto

**Problema**
Según el sistema original, **solo VerificadorCompliance puede rechazar terminalmente** (estado 8). VerificadorDM únicamente puede: Aprobar → RevisionCompliance, o Devolver → RevisionContraparte. En el sistema original la opción que DM ve como "Rechazado" en realidad transiciona a `RevisionContraparte (4)`, no a `Rechazado (8)`.

Bugs actuales:
1. `RechazarFormularioCommand` no tiene campo `IdRol`.
2. `RechazarFormularioCommandHandler` no verifica el rol del usuario.
3. `FormulariosController.Rechazar` descarta el idRol: `var (idUsuario, _) = ExtraerClaims()`.
4. `BandejaRevisionDmComponent` (frontend) tiene un botón "Rechazar" que llama al endpoint de rechazo terminal — debería solo tener "Aprobar" y "Devolver a contraparte".

**Archivos afectados**
- `Application/Formularios/Commands/RechazarFormulario/RechazarFormularioCommand.cs`
- `Application/Formularios/Commands/RechazarFormulario/RechazarFormularioCommandHandler.cs`
- `API/Controllers/v1/FormulariosController.cs`
- `risk-consulting-frontend/src/app/features/revisiones/bandeja-revision-dm/bandeja-revision-dm.component.ts`

**Prompt**
```
En el proyecto RiskConsulting_v2 hay un bug de seguridad en el flujo de rechazo de formularios KYC.

Lógica de negocio correcta:
- VerificadorDM (rol 2): SOLO puede Aprobar (→ RevisionCompliance) o Devolver (→ RevisionContraparte).
  NO puede rechazar terminalmente.
- VerificadorCompliance (rol 3): puede Aprobar (→ Aprobado) o Rechazar (→ Rechazado, terminal).

Correcciones backend:
1. Agregar `int IdRol` a `RechazarFormularioCommand`.
2. En `RechazarFormularioCommandHandler`, validar antes de cambiar el estado:
   - `IdRol` debe ser `RolEnum.VerificadorCompliance`. Si no → `AccesoNoAutorizadoException`.
   - Estado actual debe ser `RevisionCompliance`. Si no → `EstadoInvalidoException`.
3. En `FormulariosController.Rechazar`, extraer idRol del claim y pasarlo al command.

Corrección frontend:
4. En `bandeja-revision-dm.component.ts`, eliminar el botón "Rechazar" y su handler.
   La bandeja DM debe tener únicamente los botones "Aprobar" y "Devolver a contraparte".
   (La bandeja Compliance sí conserva el botón Rechazar porque ese rol sí puede rechazar.)

No cambiar nada más.
```

---

### TASK-02 · Bug: `EnviarARevision` no verifica que el usuario sea el dueño

**Problema**
`EnviarARevisionCommandHandler` no verifica que `request.IdUsuario` sea el creador del formulario (`formulario.IdUsuarioCreador`). Cualquier usuario externo puede enviar a revisión el formulario de otro.

**Archivos afectados**
- `Application/Formularios/Commands/EnviarARevision/EnviarARevisionCommandHandler.cs`

**Prompt**
```
En `EnviarARevisionCommandHandler` del proyecto RiskConsulting_v2, agregar validación de propiedad.

Después de obtener el formulario y antes de validar el estado, agregar:
  if (formulario.IdUsuarioCreador != request.IdUsuario)
      throw new AccesoNoAutorizadoException("No tiene permiso para enviar este formulario.");

Solo modificar ese archivo.
```

---

### TASK-03 · Bug: Endpoints de revisión sin restricción de rol en el controller

**Problema**
Los endpoints `aprobar`, `rechazar`, `devolver-contraparte`, `enviar-revision`, `auto-guardar` y `corregir` no tienen `[Authorize(Roles = "...")]`. Cualquier usuario autenticado puede llamarlos.

**Archivos afectados**
- `API/Controllers/v1/FormulariosController.cs`

**Prompt**
```
En `FormulariosController` del proyecto RiskConsulting_v2, agregar atributos [Authorize(Roles)] a los siguientes endpoints:

1. `Aprobar`           → [Authorize(Roles = "VerificadorDM,VerificadorCompliance")]
2. `Rechazar`          → [Authorize(Roles = "VerificadorCompliance")]
3. `DevolverAContraparte` → [Authorize(Roles = "VerificadorDM,VerificadorCompliance")]
4. `EnviarARevision`   → [Authorize(Roles = "UsuarioExterno")]
5. `AutoGuardar`       → [Authorize(Roles = "UsuarioExterno")]
6. `Corregir`          → [Authorize(Roles = "UsuarioExterno")]

Los roles en el JWT usan el string del enum: "Administrador", "VerificadorDM", "VerificadorCompliance", "UsuarioExterno".
Solo modificar FormulariosController.cs.
```

---

## MODELO DE DATOS — Campos faltantes

---

### TASK-04 · Campos del formulario KYC faltantes en entidades

**Problema**
Comparando la estructura del FCC original con las entidades actuales, faltan los siguientes campos que el formulario debe capturar:

| Entidad | Campo faltante | Descripción |
|---------|---------------|-------------|
| `FormularioDatosBasicos` | `IdTipoSolicitud` | Nuevo registro o Actualización de datos |
| `FormularioDatosBasicos` | `IdClaseVinculacion` | Clase de vinculación con la empresa |
| `PersonaNatural` | `Genero` | Masculino / Femenino / Otro |
| `PersonaNatural` | `Ciudad` | Ciudad de residencia |
| `PersonaNatural` | `Departamento` | Departamento/estado de residencia |
| `PersonaNatural` | `IdPaisResidencia` | País de residencia actual |
| `PersonaJuridica` | `TamanoEmpresa` | Micro / Pequeña / Mediana / Grande |
| `PersonaJuridica` | `Ciudad` | Ciudad sede principal |
| `PersonaJuridica` | `Departamento` | Departamento sede principal |

**Archivos a modificar**
- `Domain/Entities/Formularios/FormularioDatosBasicos.cs`
- `Domain/Entities/Formularios/PersonaNatural.cs`
- `Domain/Entities/Formularios/PersonaJuridica.cs`
- `Infrastructure/Persistence/Configurations/` (3 configs)
- `Application/Formularios/Commands/AutoGuardarFormulario/AutoGuardarFormularioCommand.cs` y handler
- `Application/Formularios/Dtos/PersonaNaturalDto.cs`
- `Application/Formularios/Dtos/PersonaJuridicaDto.cs`
- Nueva migración EF Core

**Prompt**
```
En el proyecto RiskConsulting_v2, agregar los campos faltantes al modelo del formulario KYC.

Cambios en entidades de dominio:

1. `FormularioDatosBasicos`:
   - `public int? IdTipoSolicitud { get; set; }` (1=Nuevo, 2=Actualización)
   - `public int? IdClaseVinculacion { get; set; }` (catálogo a definir)

2. `PersonaNatural`:
   - `public string? Genero { get; set; }` (M/F/O)
   - `public string? Ciudad { get; set; }`
   - `public string? Departamento { get; set; }`
   - `public int? IdPaisResidencia { get; set; }`

3. `PersonaJuridica`:
   - `public string? TamanoEmpresa { get; set; }` (Micro/Pequeña/Mediana/Grande)
   - `public string? Ciudad { get; set; }`
   - `public string? Departamento { get; set; }`

Pasos:
1. Agregar los campos a las entidades de dominio.
2. Actualizar las configuraciones EF Core correspondientes (max length 100 para strings).
3. Agregar todos los nuevos campos como parámetros opcionales (nullable) a `AutoGuardarFormularioCommand` y su handler — mapear si el valor no es null.
4. Actualizar `PersonaNaturalDto` y `PersonaJuridicaDto` para incluir los nuevos campos con sus `FromEntity`.
5. Generar la migración EF Core:
   `dotnet ef migrations add AddCamposFaltantesFormulario --project RiskConsulting.Infrastructure --startup-project RiskConsulting.API`
6. NO actualizar el frontend en esta tarea.
```

---

## BACKEND — Funcionalidad faltante

---

### TASK-05 · Accionistas: CRUD en backend

**Problema**
La tabla `Accionista` existe en BD y el frontend tiene el paso "Accionistas" en el wizard, pero **no existe ningún endpoint ni command para persistirlos**. El componente `paso-accionistas.component.ts` tiene el comentario explícito confirmando que no hay backend. Los datos del paso nunca se guardan.

**Archivos a crear**
```
Application/Formularios/Commands/SincronizarAccionistas/
  ├── SincronizarAccionistasCommand.cs
  └── SincronizarAccionistasCommandHandler.cs
Domain/Interfaces/IAccionistaRepository.cs
Infrastructure/Persistence/Repositories/AccionistaRepository.cs
```

**Archivos a modificar**
- `API/Controllers/v1/FormulariosController.cs`
- `Infrastructure/DependencyInjection.cs`

**Prompt**
```
En el proyecto RiskConsulting_v2, implementar la persistencia de accionistas mediante un endpoint de sincronización (reemplazo completo de la lista).

La entidad `Accionista` ya existe en dominio y BD:
  IdAccionista, IdFormulario, NombreCompleto, Documento, IdTipoDocumento,
  PorcentajeParticipacion (decimal), EsRepresentanteLegal (bool), Cargo (string?)

1. Crear `IAccionistaRepository` en `Domain/Interfaces/`:
   - `Task<IReadOnlyList<Accionista>> GetByFormularioAsync(int idFormulario, CancellationToken ct)`
   - `Task SincronizarAsync(int idFormulario, IReadOnlyList<Accionista> nuevos, CancellationToken ct)`
   SincronizarAsync: dentro de una sola transacción, eliminar todos los accionistas del formulario e insertar los nuevos.

2. Implementar `AccionistaRepository` en Infrastructure usando `ApplicationDbContext`.

3. Crear `SincronizarAccionistasCommand(int IdFormulario, int IdUsuario, List<AccionistaInputDto> Accionistas)` y handler:
   - Verificar que el formulario existe.
   - Verificar que `IdUsuario == formulario.IdUsuarioCreador`.
   - Verificar que el estado es editable: Guardado(1), RevisionContraparte(4) o Corregido(6).
   - Mapear los DTOs a entidades y llamar a `SincronizarAsync`.
   - Retornar `FormularioSummaryDto`.

   `AccionistaInputDto` record: (string NombreCompleto, string Documento, int IdTipoDocumento,
    decimal PorcentajeParticipacion, bool EsRepresentanteLegal, string? Cargo)

4. En `FormulariosController`:
   `[HttpPut("{id:int}/accionistas")]`
   `[Authorize(Roles = "UsuarioExterno")]`
   Body: `[FromBody] List<AccionistaInputDto>`

5. Registrar en `Infrastructure/DependencyInjection.cs`.

Seguir el patrón de `DeclaracionRepository` y `FormularioRepository`.
```

---

### TASK-06 · BeneficiarioFinal: implementación completa

**Problema**
`BeneficiarioFinal` existe en dominio y BD pero no tiene Application layer, controller ni frontend. Los beneficiarios finales (personas con ≥25% de control real sobre una Persona Jurídica) son requeridos por el FCC original.

**Archivos a crear**
```
Application/Formularios/Commands/SincronizarBeneficiarios/
  ├── SincronizarBeneficiariosCommand.cs
  └── SincronizarBeneficiariosCommandHandler.cs
Application/Formularios/Dtos/BeneficiarioFinalDto.cs
Domain/Interfaces/IBeneficiarioFinalRepository.cs
Infrastructure/Persistence/Repositories/BeneficiarioFinalRepository.cs
```

**Archivos a modificar**
- `Application/Formularios/Dtos/FormularioDetalleDto.cs`
- `Application/Formularios/Queries/GetFormularioPorId/GetFormularioPorIdQueryHandler.cs`
- `API/Controllers/v1/FormulariosController.cs`
- `Infrastructure/DependencyInjection.cs`

**Prompt**
```
En el proyecto RiskConsulting_v2, implementar la capa completa para BeneficiarioFinal.

Entidad existente:
  IdBeneficiario, IdFormulario, NombreCompleto, Documento, IdTipoDocumento, PorcentajeControl (decimal)

Seguir exactamente el mismo patrón que TASK-05 (Accionistas):

1. `IBeneficiarioFinalRepository` con `GetByFormularioAsync` y `SincronizarAsync`.
2. `BeneficiarioFinalRepository` en Infrastructure.
3. `BeneficiarioFinalDto` record: (int IdBeneficiario, string NombreCompleto, string Documento,
   int IdTipoDocumento, decimal PorcentajeControl) con `FromEntity`.
4. `SincronizarBeneficiariosCommand` y handler con las mismas validaciones que Accionistas.
5. Agregar `IReadOnlyList<BeneficiarioFinalDto> BeneficiariosFinal` a `FormularioDetalleDto`
   y popularlo en `GetFormularioPorIdQueryHandler` (incluir BeneficiarioFinal en el Include de EF).
6. Endpoint en FormulariosController:
   `[HttpPut("{id:int}/beneficiarios")]`
   `[Authorize(Roles = "UsuarioExterno")]`
7. Registrar en DependencyInjection.
```

---

### TASK-07 · Duplicar / Renovar formulario

**Problema**
En el sistema original, cuando una contraparte tiene un formulario en estado **Aprobado** o **Vencido**, puede crear un nuevo formulario pre-rellenado con todos los datos del anterior (para renovar periódicamente o actualizar datos). Este es el flujo `Home/Duplicate`.

El sistema nuevo no tiene este endpoint ni la lógica de copia.

**Archivos a crear**
```
Application/Formularios/Commands/DuplicarFormulario/
  ├── DuplicarFormularioCommand.cs
  └── DuplicarFormularioCommandHandler.cs
```

**Archivos a modificar**
- `API/Controllers/v1/FormulariosController.cs`

**Prompt**
```
En el proyecto RiskConsulting_v2, implementar el endpoint de duplicación de formularios.

Caso de uso: una contraparte con un formulario en estado Aprobado(3) o Vencido(5) quiere iniciar
un nuevo ciclo KYC. Se crea un nuevo formulario en estado Guardado(1) copiando todos los datos del
formulario origen (PersonaNatural/PersonaJuridica/InformacionFinanciera/InformacionPep/Accionistas/
BeneficiariosFinal), pero con nueva fecha y sin historial.

Implementar `DuplicarFormularioCommand(int IdFormularioOrigen, int IdUsuario)` y handler:

1. Obtener el formulario origen con todos sus includes (PersonaNatural, PersonaJuridica,
   InformacionFinanciera, InformacionPep con FamiliaresPep, Accionistas, BeneficiariosFinal).
2. Validar que el estado es Aprobado(3) o Vencido(5). Si no → EstadoInvalidoException.
3. Validar que `IdUsuario == formulario.IdUsuarioCreador`. Si no → AccesoNoAutorizadoException.
4. Crear un nuevo `FormularioDatosBasicos` con:
   - Mismo IdTipoFormulario, IdTipoPersona, Documento, IdTipoDocumento, IdUsuarioCreador.
   - IdEstado = Guardado(1), FechaCreacion = DateTime.UtcNow.
5. Si el origen tiene PersonaNatural, crear una nueva copia (sin Id) vinculada al nuevo formulario.
6. Lo mismo para PersonaJuridica, InformacionFinanciera, InformacionPep, FamiliaresPep,
   Accionistas y BeneficiariosFinal.
7. Guardar todo usando IUnitOfWork en una sola transacción.
8. Registrar en HistorialEstadoFormulario el estado inicial Guardado.
9. Retornar FormularioSummaryDto del nuevo formulario.

En FormulariosController:
  `[HttpPost("{id:int}/duplicar")]`
  `[Authorize(Roles = "UsuarioExterno")]`
  Retornar 201 Created con la URL del nuevo formulario.
```

---

### TASK-08 · Scoring automático al aprobar VerificadorDM

**Problema**
En el sistema original, el scoring se calcula **automáticamente** cuando VerificadorDM aprueba (RevisionDM → RevisionCompliance). El VerificadorCompliance **ya encuentra el scoring calculado** al revisar el formulario.

Actualmente el scoring del nuevo sistema:
1. Solo se puede calcular manualmente desde el módulo `/scoring`.
2. Solo muestra formularios en estado **Aprobado** — lo cual significa que Compliance no puede ver el scoring antes de aprobar.

**Archivos a modificar**
- `Application/Formularios/Commands/AprobarFormulario/AprobarFormularioCommandHandler.cs`

**Prompt**
```
En el proyecto RiskConsulting_v2, cuando VerificadorDM aprueba (RevisionDM → RevisionCompliance),
el scoring debe calcularse automáticamente para que VerificadorCompliance lo encuentre al revisar.

Modificar `AprobarFormularioCommandHandler`:
1. Inyectar `ISender` (MediatR).
2. En el case `RolEnum.VerificadorDM when estadoActual == RevisionDM`, después de actualizar el
   estado y antes del log, disparar `CalcularScoringCommand` con valores derivados del formulario:
   - Asegurarse de que el formulario se cargó con sus includes (PersonaNatural, PersonaJuridica,
     InformacionFinanciera, InformacionPep). Si no vienen incluidos, cargarlos explícitamente.
   - `AnalisisPEP`: Si `InformacionPep?.EsPep == true` → Dim(Critico=4, Critico=4), else Dim(Bajo=1, Bajo=1).
   - `Nacionalidad`: Si el país de la persona no es Colombia (IdPaisNacionalidad/IdPaisConstitucion ≠ 1)
     → Dim(Alto=3, Alto=3), else Dim(Bajo=1, Bajo=1). Si es null → Dim(Bajo=1, Bajo=1).
   - `ListasInternacionales`: Dim(Bajo=1, Bajo=1) por defecto (Inspektor lo actualizará en TASK-09).
   - `PrensaNegativa`: Dim(Bajo=1, Bajo=1) por defecto.
   - `ActividadEconomica`: Dim(Bajo=1, Bajo=1) por defecto.
   - `MesesMercado`: 0 si no hay FechaConstitucion; sino `(DateTime.UtcNow - FechaConstitucion.Value).Days / 30`.
   - `TipoSociedad`: Dim(Bajo=1, Bajo=1) si es PersonaNatural o TipoSociedad es null; Dim(Medio=2, Medio=2) si tiene TipoSociedad.
   - `Ciudad`: Dim(Bajo=1, Bajo=1) por defecto.
3. Envolver el Send en try/catch — un fallo de scoring NO debe bloquear la aprobación. Solo loggear.

ScoringDimensionDto es el record existente con (int Sagrilaft, int Ptee).
Ver `CalcularScoringCommandHandler` para la firma completa del command.
```

---

### TASK-09 · Integración API Inspektor

**Problema**
El sistema original consulta automáticamente la API Inspektor al aprobar DM, obteniendo resultados de listas internacionales (OFAC, ONU), prensa negativa y análisis PEP. Estos resultados alimentan el scoring y son visibles para VerificadorCompliance.

Actualmente estas dimensiones se ingresan manualmente con valor Bajo=1.

**Archivos a crear**
```
Application/Common/Interfaces/IInspektorService.cs
Application/Common/Dtos/InspektorResultDto.cs
Infrastructure/Services/InspektorService.cs
```

**Archivos a modificar**
- `Infrastructure/DependencyInjection.cs`
- `Application/Formularios/Commands/AprobarFormulario/AprobarFormularioCommandHandler.cs`
- `appsettings.Development.json`

**Prompt**
````
En el proyecto RiskConsulting_v2, implementar la integración con la API Inspektor.

1. `IInspektorService` en `Application/Common/Interfaces/`:
   ```csharp
   public interface IInspektorService
   {
       Task<InspektorResultDto> ConsultarAsync(string identificacion, string nombre, CancellationToken ct);
   }
   ```

2. `InspektorResultDto` en `Application/Common/Dtos/`:
   ```csharp
   public record InspektorResultDto(
       int ListasInternacionalesSagrilaft, int ListasInternacionalesPtee,
       int PrensaNegativaSagrilaft,       int PrensaNegativaPtee,
       int AnalisisPEPSagrilaft,          int AnalisisPEPPtee,
       bool HayCoincidencias,
       int NumeroConsulta);
   ```
   Valores usan RiesgoEnum: Bajo=1, Medio=2, Alto=3, Critico=4.

3. `InspektorService` en Infrastructure:
   - HttpClient named "Inspektor" con base URL y API key desde configuración.
   - Si falla → retornar InspektorResultDto con todos en Bajo(1), HayCoincidencias=false,
     NumeroConsulta=0. NO propagar excepción. Loggear warning.

4. Registrar en DependencyInjection:
   ```csharp
   services.AddHttpClient("Inspektor", client => {
       client.BaseAddress = new Uri(configuration["Inspektor:BaseUrl"]!);
       client.DefaultRequestHeaders.Add("Authorization", $"Bearer {configuration["Inspektor:ApiKey"]}");
   });
   services.AddScoped<IInspektorService, InspektorService>();
   ```

5. En `AprobarFormularioCommandHandler`, inyectar `IInspektorService`.
   En la transición DM→RevisionCompliance, antes de calcular scoring:
   - Llamar `_inspektorService.ConsultarAsync(formulario.Documento, nombreContraparte, ct)`.
   - Usar los valores retornados para ListasInternacionales, PrensaNegativa y AnalisisPEP
     en lugar de los Bajo=1 por defecto del TASK-08.
   - Guardar también `HayCoincidencias` y `NumeroConsulta` en `ScoringRiesgo` si el modelo lo soporta.
     Si no lo soporta, loggear los valores para auditoría.

6. En `appsettings.Development.json`:
   ```json
   "Inspektor": { "BaseUrl": "https://api.inspektor.io", "ApiKey": "" }
   ```
````

---

### TASK-10 · PDF del formulario KYC completo

**Problema**
El sistema original tiene `Home/PrintPdf` que genera el formulario KYC completo en PDF. El sistema nuevo solo genera PDF del scoring. La contraparte necesita poder descargar el PDF de su FCC, y los verificadores también necesitan imprimirlo.

**Archivos a crear**
```
Application/Formularios/Queries/GenerarPdfFormulario/
  ├── GenerarPdfFormularioQuery.cs
  └── GenerarPdfFormularioQueryHandler.cs
```

**Archivos a modificar**
- `API/Controllers/v1/FormulariosController.cs`
- `RiskConsulting.API.csproj` → agregar paquete PDF (QuestPDF o iTextSharp)

**Prompt**
```
En el proyecto RiskConsulting_v2, implementar la generación de PDF del formulario KYC completo.

Usar el paquete QuestPDF (QuestPDF NuGet, licencia community para uso no comercial) o
iTextSharp 7 si ya está referenciado.

1. Crear `GenerarPdfFormularioQuery(int IdFormulario, int IdUsuario, int IdRol)` y handler:
   - Cargar el formulario completo (todos los includes: PersonaNatural, PersonaJuridica,
     InformacionFinanciera, InformacionPep + FamiliaresPep, Accionistas, BeneficiariosFinal,
     DeclaracionesFormulario, ScoringRiesgo si existe).
   - Validar acceso: el usuario debe ser el dueño (si UsuarioExterno) o un usuario interno.
   - Generar PDF con las siguientes secciones (encabezado + logo + cada sección del FCC):
     · Datos Generales (tipo formulario, tipo persona, estado, fecha)
     · Información de la Persona (documento, nombre, email, teléfono)
     · Datos Persona Natural o Jurídica (según tipo)
     · Información Financiera
     · Información PEP (si aplica)
     · Accionistas y Representante Legal (si aplica)
     · Beneficiarios Finales (si aplica)
     · Declaraciones aceptadas
     · Scoring de Riesgo (si existe)
   - Retornar `byte[]` con el PDF generado.

2. En `FormulariosController`:
   `[HttpGet("{id:int}/pdf")]`
   `[Authorize]`
   Retornar `File(bytes, "application/pdf", $"formulario-kyc-{id}.pdf")`.

Seguir el estilo del `ScoringPdfQueryHandler` existente como referencia de estructura.
```

---

### TASK-11 · Exportación Excel de formularios

**Problema**
El sistema original tiene dos reportes Excel: `ExcelReportFormById` (formulario individual) y `ExcelReportForm` (consolidado de todos los formularios del panel de búsqueda). Los verificadores usan estos reportes para análisis.

**Archivos a crear**
```
Application/Formularios/Queries/ExportarExcelFormularios/
  ├── ExportarExcelFormulariosQuery.cs
  └── ExportarExcelFormulariosQueryHandler.cs
```

**Archivos a modificar**
- `API/Controllers/v1/FormulariosController.cs`
- `RiskConsulting.API.csproj` o `RiskConsulting.Infrastructure.csproj` → ClosedXML o EPPlus

**Prompt**
```
En el proyecto RiskConsulting_v2, implementar exportación Excel de formularios usando ClosedXML.

Instalar paquete NuGet: `ClosedXML` en el proyecto Infrastructure.

1. Crear `ExportarExcelFormulariosQuery(int? IdUsuario, int? IdRol, int? IdEstadoFiltro)`
   y handler:
   - Reutilizar la misma lógica de filtrado de `GetFormulariosUsuarioQueryHandler`
     (usuarios externos ven solo los suyos; internos ven todos).
   - Obtener todos los formularios que apliquen (sin paginación).
   - Generar un archivo .xlsx con ClosedXML con las siguientes columnas:
     ID | Tipo Formulario | Tipo Persona | Documento | Nombre/Razón Social |
     Estado | Fecha Creación | Fecha Modificación | Motivo Rechazo
   - Aplicar estilo básico: encabezados en bold, autofit de columnas, primera fila fija.
   - Retornar `byte[]`.

2. En `FormulariosController`:
   `[HttpGet("exportar-excel")]`
   `[Authorize(Roles = "Administrador,VerificadorDM,VerificadorCompliance")]`
   Query param: `idEstadoFiltro` (opcional).
   Retornar `File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "formularios.xlsx")`.
```

---

### TASK-12 · Descarga masiva de adjuntos (ZIP)

**Problema**
El sistema original tiene `Adjuntos/DescargaMasiva` que descarga todos los adjuntos de un formulario en un archivo ZIP. Los verificadores usan esto para revisar documentos offline.

**Archivos a modificar**
- `API/Controllers/v1/AdjuntosController.cs`
- `Application/Adjuntos/` (si existe) o crear query correspondiente

**Prompt**
```
En el proyecto RiskConsulting_v2, agregar un endpoint de descarga masiva de adjuntos de un formulario.

El `AdjuntosController` ya tiene:
- `POST /api/v1/formularios/{idFormulario}/adjuntos` → subir archivo
- `GET  /api/v1/formularios/{idFormulario}/adjuntos/{nombreArchivo}` → descargar uno

Agregar:
`GET /api/v1/formularios/{idFormulario}/adjuntos/descargar-todos`
`[Authorize]`

Implementación en el controller (sin capa adicional, dado que es puramente I/O):
1. Obtener la ruta base de adjuntos del formulario (igual que en la descarga individual).
2. Verificar que el usuario tiene acceso al formulario (propietario o usuario interno).
3. Listar todos los archivos en el directorio del formulario.
4. Si no hay archivos → retornar 404 con mensaje "No hay adjuntos".
5. Crear un MemoryStream con un ZipArchive (System.IO.Compression).
6. Agregar cada archivo al ZIP con su nombre original.
7. Retornar `File(memoryStream, "application/zip", $"adjuntos-formulario-{idFormulario}.zip")`.

Usar `System.IO.Compression` que ya está disponible en .NET sin paquetes adicionales.
```

---

### TASK-13 · Recuperación de contraseña (backend)

**Problema**
El frontend tiene `recuperar-contrasenia.component.ts` en "Módulo en construcción". No existe ningún backend. Las contrapartes no pueden recuperar su contraseña sin contactar al administrador.

**Archivos a crear**
```
Application/Auth/Commands/SolicitarRecuperacion/
  ├── SolicitarRecuperacionCommand.cs
  └── SolicitarRecuperacionCommandHandler.cs
Application/Auth/Commands/ConfirmarRecuperacion/
  ├── ConfirmarRecuperacionCommand.cs
  └── ConfirmarRecuperacionCommandHandler.cs
```

**Archivos a modificar**
- `Domain/Entities/Usuarios/UsuarioExterno.cs` → agregar `TokenRecuperacion`, `TokenRecuperacionExpira`
- `Domain/Interfaces/IUsuarioRepository.cs`
- `Infrastructure/Persistence/Repositories/UsuarioRepository.cs`
- `API/Controllers/v1/AuthController.cs`
- Nueva migración EF Core

**Prompt**
```
En el proyecto RiskConsulting_v2, implementar recuperación de contraseña para UsuarioExterno.

Flujo:
1. Usuario solicita recuperación por email → se genera token seguro → se envía link por email.
2. Usuario hace click en link → ingresa nueva contraseña → se actualiza.

Pasos:
1. Agregar a `UsuarioExterno`:
   `public string? TokenRecuperacion { get; set; }`
   `public DateTime? TokenRecuperacionExpira { get; set; }`
   Crear migración: `AddRecuperacionContrasenia`.

2. Agregar a `IUsuarioRepository`:
   - `Task<UsuarioExterno?> GetExternoByEmailAsync(string email, CancellationToken ct)`
   - `Task<UsuarioExterno?> GetExternoByTokenRecuperacionAsync(string token, CancellationToken ct)`
   Implementar en UsuarioRepository.

3. `SolicitarRecuperacionCommand(string Email)` y handler:
   - Buscar UsuarioExterno por email.
   - Si no existe → retornar OK (no revelar si el email existe — seguridad).
   - Generar token = `Convert.ToHexString(RandomNumberGenerator.GetBytes(32))`.
   - Guardar hash del token (`IPasswordHasher.Hashear(token)`) + expiración en 1 hora.
   - Enviar email con link: `{FrontendBaseUrl}/auth/confirmar-recuperacion?token={token}`.
   - Leer `FrontendBaseUrl` de `IConfiguration["FrontendBaseUrl"]`.

4. `ConfirmarRecuperacionCommand(string Token, string NuevaContrasenia)` y handler:
   - Buscar usuario por token (buscar todos los no-null y verificar con IPasswordHasher.Verificar).
   - Si no encuentra o expiró → NotFoundException con mensaje claro.
   - Validar que NuevaContrasenia.Length >= 8.
   - Actualizar PasswordHash + limpiar TokenRecuperacion y TokenRecuperacionExpira.
   - Revocar todos los RefreshTokens del usuario.

5. En `AuthController`:
   - `POST /api/v1/auth/recuperar-contrasenia` → SolicitarRecuperacionCommand [AllowAnonymous]
   - `POST /api/v1/auth/confirmar-recuperacion` → ConfirmarRecuperacionCommand [AllowAnonymous]

6. Agregar en appsettings.Development.json: `"FrontendBaseUrl": "http://localhost:4200"`
```

---

### TASK-14 · Job automático de expiración de formularios (estado Vencido)

**Problema**
`EstadoFormularioEnum.Vencido = 5` existe pero ningún proceso lo aplica. El sistema original indica que formularios sin aprobación después de 365 días pasan automáticamente a Vencido.

**Archivos a crear**
```
Infrastructure/BackgroundJobs/FormularioVencimientoJob.cs
```

**Archivos a modificar**
- `Domain/Interfaces/IFormularioRepository.cs`
- `Infrastructure/Persistence/Repositories/FormularioRepository.cs`
- `Infrastructure/DependencyInjection.cs`

**Prompt**
```
En el proyecto RiskConsulting_v2, implementar un BackgroundService que diariamente expire
formularios con más de 365 días sin aprobación.

1. Agregar a `IFormularioRepository`:
   `Task<IReadOnlyList<FormularioDatosBasicos>> GetVencidosCandidatosAsync(DateTime fechaLimite, CancellationToken ct)`
   Retorna formularios donde `FechaCreacion < fechaLimite` y `IdEstado NOT IN (3, 5, 8)`
   (no tocar Aprobado, Vencido ni Rechazado).

2. Implementar en `FormularioRepository`.

3. Crear `FormularioVencimientoJob : BackgroundService` en `Infrastructure/BackgroundJobs/`:
   - PeriodicTimer de 24 horas.
   - En cada iteración:
     a. Crear scope → resolver IFormularioRepository, IHistorialFormularioRepository.
     b. Llamar GetVencidosCandidatosAsync(DateTime.UtcNow.AddDays(-365)).
     c. Por cada formulario: IdEstado = 5, FechaModificacion = now + insertar historial.
     d. Loggear cantidad de formularios vencidos.
   - try/catch en la iteración para que el job no muera silenciosamente.

4. Registrar en DependencyInjection: `services.AddHostedService<FormularioVencimientoJob>();`

Usar IServiceScopeFactory para resolver repositorios scoped desde el singleton BackgroundService.
```

---

### TASK-15 · Notificaciones email a verificadores internos

**Problema**
Según el sistema original, hay dos notificaciones internas que no están implementadas:
1. Cuando contraparte envía formulario → email a todos los **VerificadorDM** activos.
2. Cuando DM aprueba → email a todos los **VerificadorCompliance** activos.

Actualmente solo se notifica a la contraparte.

**Archivos a modificar**
- `Domain/Interfaces/IUsuarioRepository.cs`
- `Infrastructure/Persistence/Repositories/UsuarioRepository.cs`
- `Application/Formularios/Commands/EnviarARevision/EnviarARevisionCommandHandler.cs`
- `Application/Formularios/Commands/AprobarFormulario/AprobarFormularioCommandHandler.cs`

**Prompt**
```
En el proyecto RiskConsulting_v2, agregar notificaciones email a verificadores internos.

1. Agregar a `IUsuarioRepository`:
   `Task<IReadOnlyList<Usuario>> GetActivosByRolAsync(RolEnum rol, CancellationToken ct)`
   Implementar en UsuarioRepository: `.Where(u => u.IdRol == (int)rol && u.Activo)`.

2. En `EnviarARevisionCommandHandler`, después del email a la contraparte:
   - Obtener todos los VerificadorDM activos.
   - Enviar email con `Task.WhenAll` (en paralelo):
     Asunto: "Nuevo formulario KYC pendiente de revisión"
     Cuerpo: nombre contraparte, N° formulario, tipo formulario, fecha envío.
   - Capturar excepciones por separado — fallo de email no bloquea la transición.

3. En `AprobarFormularioCommandHandler`, en el bloque `VerificadorDM → RevisionCompliance`:
   - Obtener todos los VerificadorCompliance activos.
   - Enviar email con Task.WhenAll:
     Asunto: "Formulario KYC listo para revisión de Compliance"
     Cuerpo: N° formulario, nombre contraparte, nivel de riesgo si el scoring ya se calculó.
   - Misma captura de excepciones.
```

---

## FRONTEND — Funcionalidad faltante

---

### TASK-16 · Vista de detalle completa del formulario

**Problema**
El componente `DetallleFormularioComponent` muestra solo:
- Información básica (ID, tipo, estado, fechas, motivo rechazo)
- Solo nombre, fecha nacimiento, email y teléfono de PersonaNatural
- Solo RazonSocial, NombreComercial y email de PersonaJuridica

Faltan completamente:
- Sección Información Financiera
- Sección PEP (con familiares PEP)
- Sección Accionistas y Representante Legal
- Sección Beneficiarios Finales
- Sección Declaraciones aceptadas
- Sección Adjuntos del formulario
- Todos los campos nuevos de TASK-04 (ciudad, departamento, género, etc.)

Los verificadores necesitan ver el formulario completo para tomar su decisión.

**Archivos a modificar**
- `risk-consulting-frontend/src/app/features/formularios/detalle-formulario/detalle-formulario.component.ts`
- `risk-consulting-frontend/src/app/core/models/formulario.model.ts` → completar interfaces

**Prompt**
```
En el proyecto Angular `risk-consulting-frontend`, completar el componente `DetallleFormularioComponent`
para mostrar todas las secciones del formulario KYC.

El modelo `FormularioDetalle` de la API ya incluye (o incluirá tras TASK-05 y TASK-06):
PersonaNatural, PersonaJuridica, InformacionFinanciera, InformacionPep (con familiaresPep),
Accionistas, BeneficiariosFinal, Declaraciones, MotivoRechazo, ObservacionDevolucion.

1. Actualizar `FormularioDetalle` en `core/models/formulario.model.ts` para incluir:
   - `informacionFinanciera?: InformacionFinanciera`
   - `informacionPep?: InformacionPep`
   - `accionistas: Accionista[]`
   - `beneficiariosFinal: BeneficiarioFinal[]`
   - `declaraciones: DeclaracionFormulario[]`
   - `observacionDevolucion?: string`
   Con las interfaces correspondientes para cada tipo.

2. En `detalle-formulario.component.ts`, agregar secciones con expansión (MatExpansionPanel) para:
   - **Información Financiera**: ingresos, egresos, activos, pasivos, patrimonio, actividad económica,
     fuente ingresos, operaciones en moneda extranjera, operaciones en efectivo.
   - **Información PEP**: esPep flag, cargoPep, entidadPep, tieneFamiliaresPep.
     Si tieneFamiliaresPep: tabla con familiares (nombre, documento, parentesco, cargo).
   - **Accionistas**: tabla con NombreCompleto, Documento, TipoDoc, Participación%, EsRepresentanteLegal, Cargo.
     Solo mostrar si tipoPersona == 'Juridica'.
   - **Beneficiarios Finales**: tabla con NombreCompleto, Documento, TipoDoc, %Control.
     Solo mostrar si tipoPersona == 'Juridica'.
   - **Declaraciones**: lista de declaraciones con título y si fue aceptada (✓/✗).
   - **Adjuntos**: lista de nombres de archivo del formulario (llamar AdjuntoService si existe).

3. El banner de observación de devolución debe usar `observacionDevolucion` (no `motivoRechazo`)
   cuando el estado es `RevisionContraparte`.

Usar Angular Material MatExpansionPanel para cada sección. Mantener el estilo visual existente.
```

---

### TASK-17 · Scoring visible para VerificadorCompliance durante la revisión

**Problema**
El dashboard de scoring actual (`/scoring`) solo carga formularios en estado **Aprobado** (estado 3). Pero el scoring se calcula cuando DM aprueba (→ estado 7 RevisionCompliance). El VerificadorCompliance necesita ver el scoring **antes** de aprobar o rechazar.

Actualmente Compliance no puede ver el scoring durante su revisión.

**Archivos a modificar**
- `risk-consulting-frontend/src/app/features/scoring/dashboard-scoring/dashboard-scoring.component.ts`
- `risk-consulting-frontend/src/app/features/revisiones/bandeja-revision-compliance/bandeja-revision-compliance.component.ts`

**Prompt**
```
En el proyecto Angular `risk-consulting-frontend`, hacer visible el scoring de riesgo durante
la revisión de VerificadorCompliance.

Problema: `DashboardScoringComponent` filtra por estado 3 (Aprobado). Debe incluir estado 7
(RevisionCompliance) para que Compliance vea el scoring antes de decidir.

Cambios:

1. En `DashboardScoringComponent`, cambiar la carga de formularios:
   - Actualmente carga solo `idEstadoFiltro = 3` (Aprobado).
   - Cambiar para cargar también estado 7 (RevisionCompliance) si el rol del usuario es
     VerificadorCompliance o Administrador.
   - Leer el rol del usuario desde `AuthService` (ya disponible).
   - Si rol es VerificadorCompliance: cargar estados [3, 7] → mostrar ambos grupos.
   - Si rol es Administrador/VerificadorDM: mantener solo [3].

2. En `BandejaRevisionComplianceComponent`, en la acción "Ver detalle":
   - Además de navegar al detalle del formulario, mostrar un badge/indicador del nivel de riesgo
     si el scoring ya fue calculado.
   - Llamar a `ScoringService.getScoringPorFormulario(id)` (crear si no existe) y mostrar
     el resultado como chip de color (verde=Bajo, amarillo=Medio, naranja=Alto, rojo=MuyAlto)
     junto al nombre del formulario en la tabla.

Añadir a `core/services/scoring.service.ts` (crear si no existe):
  `getScoringPorFormulario(idFormulario: number): Observable<ScoringResult | null>`
  que llame a `GET /api/v1/scoring/{idFormulario}` y retorne null en caso de 404.
```

---

### TASK-18 · Duplicar/Renovar formulario en dashboard contraparte

**Problema**
El `DashboardContraparteComponent` no tiene el flujo de duplicar/renovar formulario cuando el estado es Aprobado o Vencido. En el sistema original es el botón [🔄] con modal de confirmación.

**Requiere:** TASK-07 completado.

**Archivos a modificar**
- `risk-consulting-frontend/src/app/features/contraparte/dashboard/dashboard-contraparte.component.ts`
- `risk-consulting-frontend/src/app/core/services/formulario.service.ts`

**Prompt**
```
En `DashboardContraparteComponent` del proyecto Angular, agregar el flujo de duplicar formulario.

Cuando el formulario está en estado Aprobado(3) o Vencido(5), mostrar:
1. Un banner informativo: "Su formulario está [aprobado/vencido]. ¿Desea iniciar un nuevo
   registro con sus datos actuales?"
2. Botón [Renovar formulario] (color primario).
3. Al hacer click: abrir `MatDialog` de confirmación:
   - Título: "Renovar formulario"
   - Mensaje: "Se creará un nuevo formulario con sus datos actuales en estado Borrador.
     Podrá modificar la información antes de enviarlo."
   - Botones: [Cancelar] y [Confirmar]
4. Al confirmar: llamar a `FormularioService.duplicarFormulario(id)` que llama al endpoint
   `POST /api/v1/formularios/{id}/duplicar`.
5. Si éxito: navegar automáticamente al wizard del nuevo formulario (`/formularios/{nuevoId}/wizard`).
6. Si error: mostrar `MatSnackBar` con el mensaje de error.

En `FormularioService`:
  `duplicarFormulario(idFormulario: number): Observable<FormularioSummary>`
  que llama a `POST /api/v1/formularios/${idFormulario}/duplicar`.
```

---

### TASK-19 · Paso Adjuntos en el wizard del formulario

**Problema**
El backend tiene `AdjuntosController` completo (upload/download), pero el wizard no incluye el paso de adjuntos. Los documentos son obligatorios para enviar el FCC.

**Archivos a crear**
```
features/formularios/formulario-wizard/paso-adjuntos/
  ├── paso-adjuntos.component.ts
  └── index.ts
core/services/adjunto.service.ts
```

**Archivos a modificar**
- `features/formularios/formulario-wizard/formulario-wizard.component.ts`

**Prompt**
```
En el proyecto Angular, agregar el paso "Adjuntos" al wizard (como paso 6, antes de Declaraciones).

El backend ya tiene:
- `POST /api/v1/formularios/{id}/adjuntos` → multipart/form-data
- `GET  /api/v1/formularios/{id}/adjuntos/{nombreArchivo}` → descarga individual
- `GET  /api/v1/formularios/{id}/adjuntos/descargar-todos` → ZIP (tras TASK-12)

1. Crear `AdjuntoService` en `core/services/`:
   - `subirAdjunto(idFormulario: number, archivo: File): Observable<void>`
   - `listarAdjuntos(idFormulario: number): Observable<string[]>`
   - `descargarAdjunto(idFormulario: number, nombre: string): Observable<Blob>`

2. Crear `PasoAdjuntosComponent` (standalone, Angular Material):
   - Al inicializar, cargar lista de adjuntos existentes con `listarAdjuntos`.
   - Botón "Subir archivo" → input type=file oculto (acepta .pdf,.jpg,.jpeg,.png, max 35MB).
   - Al seleccionar: validar tamaño → mostrar spinner → llamar `subirAdjunto` → refrescar lista.
   - Lista de archivos subidos: chips con nombre + botón descargar (MatIcon download).
   - Sección "Documentos sugeridos" según tipo de persona:
     · Natural: "Documento de identidad", "Otros"
     · Jurídica: "Cámara de comercio", "Certificado DIAN", "Doc. identidad Rep. Legal", "Otros"
   - `validChange` emite siempre true (adjuntos no son bloqueantes para el wizard).

3. En `formulario-wizard.component.ts`:
   - Insertar paso "Adjuntos" entre "Accionistas" (paso 4) y "Declaraciones" (pasa a ser paso 6).
   - Declaraciones queda como el último paso (paso 6 → el envío del formulario ocurre allí).
   - Actualizar stepper, switch de contenido e imports.
```

---

### TASK-20 · Paso BeneficiarioFinal en el wizard

**Requiere:** TASK-06 completado.

**Archivos a crear**
```
features/formularios/formulario-wizard/paso-beneficiarios/
  ├── paso-beneficiarios.component.ts
  └── index.ts
```

**Archivos a modificar**
- `features/formularios/formulario-wizard/formulario-wizard.component.ts`
- `core/services/formulario.service.ts`

**Prompt**
```
En el proyecto Angular, agregar el paso "Beneficiarios Finales" entre "Accionistas" (paso 4) y
"Adjuntos" (paso 5, tras TASK-19). Solo aplica a Personas Jurídicas.

Endpoint backend: `PUT /api/v1/formularios/{id}/beneficiarios` (array completo).

Estructura: `{ nombreCompleto, documento, idTipoDocumento, porcentajeControl }`

Crear `PasoBeneficiariosComponent` siguiendo exactamente el patrón de `PasoAccionistasComponent`:
- Si tipoPersona !== 'Jurídica': mensaje informativo, componente válido.
- Lista dinámica (agregar/eliminar).
- Campos: Nombre completo*, Tipo doc*, Número doc*, % Control* (0-100).
- Validar que suma de % no supere 100%.
- Al cambiar: emitir via `autoGuardarEmit` con los datos (el wizard llamará a
  `FormularioService.sincronizarBeneficiarios(id, beneficiarios)`).

En `FormularioService`:
  `sincronizarBeneficiarios(idFormulario: number, beneficiarios: BeneficiarioInput[]): Observable<FormularioSummary>`

En el wizard, los pasos quedan: 1-DatosGenerales, 2-InfoFinanciera, 3-PEP,
4-Accionistas, 5-Beneficiarios, 6-Adjuntos, 7-Declaraciones.
```

---

### TASK-21 · Dashboard con gráficas para verificadores y admin

**Problema**
El sistema original tiene un panel con 4 gráficas para verificadores/admin:
1. **Bar** — Formularios por tipo (Cliente/Proveedor × Natural/Jurídica)
2. **Line** — Formularios por fecha de registro
3. **Pie** — Formularios por estado
4. **Doughnut** — Formularios aprobados vs rechazados

El `HomeComponent` actual muestra 4 tarjetas de conteo pero no tiene gráficas.

**Archivos a modificar**
- `risk-consulting-frontend/src/app/features/home/home.component.ts`
- `risk-consulting-frontend/src/app/features/home/home.component.html`
- `package.json` → agregar Chart.js o ngx-charts

**Prompt**
```
En el proyecto Angular, agregar gráficas al HomeComponent para roles Administrador, VerificadorDM
y VerificadorCompliance. (UsuarioExterno sigue siendo redirigido a su dashboard.)

Instalar: `npm install chart.js ng2-charts` (o `ngx-charts` si se prefiere).

Usando los datos ya cargados (formularios) en HomeComponent (la lista de hasta 100 formularios),
agregar 4 gráficas usando Chart.js via ng2-charts:

1. **Gráfica de barras** — Formularios por tipo:
   Grupos: Cliente-Natural, Cliente-Jurídica, Proveedor-Natural, Proveedor-Jurídica,
   Colaboradores, Accionistas.
   Calcular conteos desde el array de formularios ya cargado.

2. **Gráfica de líneas** — Formularios registrados en los últimos 30 días:
   Eje X: fechas (últimos 30 días agrupados por día).
   Eje Y: cantidad de formularios.

3. **Gráfica de torta (Pie)** — Distribución por estado actual:
   Colores según el sistema original:
   Guardado=#98aaff, RevisionDM/RevisionCompliance=#fbbf24, Aprobado=#07a351,
   Rechazado=#da281b, Vencido=#202020, RevisionContraparte=#3b82f6, Corregido=#fe6b00.

4. **Gráfica de dona (Doughnut)** — Aprobados vs Rechazados:
   Dos segmentos: Aprobado (verde) y Rechazado (rojo).

Ubicar las gráficas debajo de las tarjetas de conteo existentes, en una grilla de 2×2.
Las tarjetas de conteo existentes no deben modificarse.
Hacer las gráficas responsive (max-width 100%).
```

---

### TASK-22 · Completar módulo recuperación de contraseña (frontend)

**Requiere:** TASK-13 completado.

**Archivos a modificar**
- `features/auth/recuperar-contrasenia/recuperar-contrasenia.component.ts`

**Archivos a crear**
- `features/auth/confirmar-recuperacion/confirmar-recuperacion.component.ts`

**Archivos a modificar**
- `app.routes.ts`
- `core/services/auth.service.ts`

**Prompt**
```
En el proyecto Angular, implementar el flujo completo de recuperación de contraseña.

Endpoints backend (tras TASK-13):
- POST /api/v1/auth/recuperar-contrasenia  → body: { email }
- POST /api/v1/auth/confirmar-recuperacion → body: { token, nuevaContrasenia }

1. Reemplazar `recuperar-contrasenia.component.ts` ("Módulo en construcción"):
   - Formulario con campo email (MatFormField + MatInput).
   - Al enviar: llamar AuthService.solicitarRecuperacion(email).
   - Independientemente del resultado: mostrar mensaje neutral
     "Si el email existe recibirás instrucciones en breve."
   - Link "Volver al login" → /auth/login.

2. Crear `confirmar-recuperacion.component.ts`:
   - Leer `token` del query param via ActivatedRoute.
   - Formulario: nueva contraseña + confirmar contraseña.
   - Validator personalizado que ambas coincidan.
   - Al enviar: AuthService.confirmarRecuperacion(token, nuevaContrasenia).
   - Éxito: MatSnackBar "Contraseña actualizada" → navegar a /auth/login.
   - Error: mostrar mensaje de error en el formulario.

3. En AuthService agregar:
   - `solicitarRecuperacion(email: string): Observable<void>`
   - `confirmarRecuperacion(token: string, nuevaContrasenia: string): Observable<void>`

4. En app.routes.ts agregar:
   `/auth/confirmar-recuperacion` → ConfirmarRecuperacionComponent (sin authGuard).

Seguir el patrón visual de LoginComponent.
```

---

## DEUDA TÉCNICA

---

### TASK-23 · Separar campo `ObservacionDevolucion` de `MotivoRechazo`

**Problema**
En `DevolverAContraparteCommandHandler.cs` línea 55 hay un comentario explícito:
```csharp
formulario.MotivoRechazo = request.ObservacionDevolucion; // campo reaprovechado para observaciones
```
Si un formulario primero es devuelto (RevisionContraparte) y luego rechazado (Rechazado), el `MotivoRechazo` sobrescribe la observación previa. Además, el frontend `DashboardContraparteComponent` muestra este campo como "motivo de rechazo" cuando en estado RevisionContraparte son observaciones de corrección.

**Archivos a modificar**
- `Domain/Entities/Formularios/FormularioDatosBasicos.cs`
- `Infrastructure/Persistence/Configurations/FormularioDatosBasicosConfiguration.cs`
- `Application/Formularios/Commands/DevolverAContraparte/DevolverAContraparteCommandHandler.cs`
- `Application/Formularios/Dtos/FormularioDetalleDto.cs`
- `risk-consulting-frontend/src/app/core/models/formulario.model.ts`
- `risk-consulting-frontend/src/app/features/contraparte/dashboard/dashboard-contraparte.component.ts`
- Nueva migración EF Core

**Prompt**
```
En el proyecto RiskConsulting_v2, separar los campos MotivoRechazo y ObservacionDevolucion.

Backend:
1. Agregar `public string? ObservacionDevolucion { get; set; }` a `FormularioDatosBasicos`.
2. Crear migración: `AddObservacionDevolucion`.
3. En `DevolverAContraparteCommandHandler`:
   Cambiar `formulario.MotivoRechazo = request.ObservacionDevolucion`
   por     `formulario.ObservacionDevolucion = request.ObservacionDevolucion`.
4. Agregar `string? ObservacionDevolucion` a `FormularioDetalleDto` y popularlo en `FromEntity`.

Frontend:
5. Agregar `observacionDevolucion?: string` a la interfaz `FormularioDetalle` en
   `core/models/formulario.model.ts`.
6. En `DashboardContraparteComponent`:
   - El banner de "Tu formulario requiere correcciones" debe usar `observacionDevolucion`
     (no `motivoRechazo`).
   - El texto del rechazo (cuando estado = Rechazado) sigue usando `motivoRechazo`.
```

---

## Resumen de tareas

| ID | Tipo | Área | Título |
|----|------|------|--------|
| TASK-01 | 🔴 Bug | Back+Front | `RechazarFormulario` sin rol + botón Rechazar en bandeja DM |
| TASK-02 | 🔴 Bug | Backend | `EnviarARevision` sin validación de propiedad |
| TASK-03 | 🔴 Bug | Backend | Endpoints sin `[Authorize(Roles)]` |
| TASK-04 | 🟠 Datos | Back+Front | Campos faltantes: género, ciudad, depto, tipo solicitud, clase vinculación |
| TASK-05 | 🟠 Faltante | Backend | Accionistas CRUD (persistencia) |
| TASK-06 | 🟠 Faltante | Backend | BeneficiarioFinal completo |
| TASK-07 | 🟠 Faltante | Backend | Duplicar / Renovar formulario |
| TASK-08 | 🟠 Faltante | Backend | Scoring automático al aprobar VerificadorDM |
| TASK-09 | 🟡 Faltante | Backend | Integración API Inspektor |
| TASK-10 | 🟡 Faltante | Backend | PDF del formulario KYC completo |
| TASK-11 | 🟡 Faltante | Backend | Exportación Excel de formularios |
| TASK-12 | 🟡 Faltante | Backend | Descarga masiva de adjuntos (ZIP) |
| TASK-13 | 🟡 Faltante | Backend | Recuperación de contraseña |
| TASK-14 | 🟡 Faltante | Backend | Job automático expiración (Vencido) |
| TASK-15 | 🟡 Faltante | Backend | Notificaciones email a verificadores internos |
| TASK-16 | 🟠 Faltante | Frontend | Vista detalle completa del formulario |
| TASK-17 | 🟠 Faltante | Frontend | Scoring visible para VerificadorCompliance en revisión |
| TASK-18 | 🟠 Faltante | Frontend | Duplicar/Renovar en dashboard contraparte |
| TASK-19 | 🟠 Faltante | Frontend | Paso Adjuntos en wizard |
| TASK-20 | 🟡 Faltante | Frontend | Paso BeneficiarioFinal en wizard |
| TASK-21 | 🟡 Faltante | Frontend | Dashboard con gráficas (verificadores/admin) |
| TASK-22 | 🟡 Faltante | Frontend | Módulo recuperación de contraseña |
| TASK-23 | 🔵 Deuda técnica | Full-stack | Separar `ObservacionDevolucion` de `MotivoRechazo` |
