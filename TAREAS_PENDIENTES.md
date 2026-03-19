# Tareas Pendientes — Migración RiskConsulting v2
> Generado: 2026-03-19 | Referencia: Informe FCC Cosméticos Samy

---

## Estado general

La migración cubre el núcleo del flujo KYC (registro, formulario, revisión de dos niveles, notificaciones email, scoring manual, adjuntos, declaraciones). Sin embargo, hay **bugs de seguridad críticos**, **funcionalidad faltante** y **desconexiones entre frontend y backend** que deben resolverse antes de ir a producción.

---

## Prioridad: BUGS CRÍTICOS

---

### TASK-01 · Bug: `RechazarFormulario` no restringe el rol

**Problema**
Según el sistema original, **solo VerificadorCompliance puede rechazar** (estado terminal). VerificadorDM únicamente puede Aprobar (→ RevisionCompliance) o Devolver (→ RevisionContraparte).
Sin embargo el handler actual valida solo el estado del formulario, no el rol del usuario. El command ni siquiera recibe `IdRol`. Cualquier usuario autenticado puede rechazar cualquier formulario en `RevisionDM` o `RevisionCompliance`.

**Archivos afectados**
- `RiskConsulting.Application/Formularios/Commands/RechazarFormulario/RechazarFormularioCommand.cs`
- `RiskConsulting.Application/Formularios/Commands/RechazarFormulario/RechazarFormularioCommandHandler.cs`
- `RiskConsulting.API/Controllers/v1/FormulariosController.cs` → acción `Rechazar`

**Prompt**
```
En el proyecto RiskConsulting_v2 (Clean Architecture .NET 9 con CQRS/MediatR) hay un bug de seguridad en el flujo de rechazo de formularios KYC.

Según la lógica de negocio del sistema:
- VerificadorDM (rol 2) SOLO puede: Aprobar → RevisionCompliance, o Devolver → RevisionContraparte.
  VerificadorDM NO puede rechazar.
- VerificadorCompliance (rol 3) puede: Aprobar → Aprobado, o Rechazar → Rechazado.
  Rechazado es estado terminal.

El problema actual:
1. `RechazarFormularioCommand` no tiene campo `IdRol`.
2. `RechazarFormularioCommandHandler` (línea 44) solo valida el estado del formulario, no verifica si el rol del usuario tiene permiso para rechazar.
3. `FormulariosController.Rechazar` descarta el IdRol del claim: `var (idUsuario, _) = ExtraerClaims()`.

Correcciones necesarias:
1. Agregar `int IdRol` a `RechazarFormularioCommand`.
2. En `RechazarFormularioCommandHandler`, antes de cambiar el estado, validar:
   - `IdRol` debe ser `RolEnum.VerificadorCompliance`. Si no, lanzar `AccesoNoAutorizadoException`.
   - El estado actual debe ser `RevisionCompliance`. Si no, lanzar `EstadoInvalidoException`.
   (VerificadorDM solo debería ver RevisionDM, y desde ahí no puede rechazar.)
3. En `FormulariosController.Rechazar`, extraer también el idRol del claim y pasarlo al command.

No cambiar nada más. Solo los tres archivos mencionados.
```

---

### TASK-02 · Bug: `EnviarARevision` no verifica que el usuario sea el dueño

**Problema**
`EnviarARevisionCommandHandler` valida el estado del formulario pero no verifica que `request.IdUsuario` sea el creador (`formulario.IdUsuarioCreador`). Un usuario externo puede enviar a revisión el formulario de otro si conoce el ID.

**Archivos afectados**
- `RiskConsulting.Application/Formularios/Commands/EnviarARevision/EnviarARevisionCommandHandler.cs`

**Prompt**
```
En el proyecto RiskConsulting_v2, el handler `EnviarARevisionCommandHandler` no valida que el usuario que hace la petición sea el propietario del formulario.

La entidad `FormularioDatosBasicos` tiene el campo `IdUsuarioCreador` que identifica al usuario externo dueño del formulario.

Corrección necesaria: en `EnviarARevisionCommandHandler.Handle`, después de obtener el formulario y antes de validar el estado, agregar la siguiente validación:

  Si `formulario.IdUsuarioCreador != request.IdUsuario`, lanzar `AccesoNoAutorizadoException("No tiene permiso para enviar este formulario.")`.

Solo modificar ese archivo. No cambiar tests ni otros handlers.
```

---

### TASK-03 · Bug: Endpoints de revisión sin restricción de rol en el controller

**Problema**
Los endpoints `PATCH /aprobar`, `PATCH /rechazar` y `PATCH /devolver-contraparte` en `FormulariosController` no tienen atributo `[Authorize(Roles = "...")]`. Cualquier usuario autenticado (incluido `UsuarioExterno`) puede llamarlos. La lógica de rol está solo en algunos handlers, no en todos.

Adicionalmente, `POST /formularios` (crear formulario manual) debería estar restringido a `UsuarioExterno`, ya que la creación en el registro automático es la ruta principal.

**Archivos afectados**
- `RiskConsulting.API/Controllers/v1/FormulariosController.cs`

**Prompt**
```
En `FormulariosController` del proyecto RiskConsulting_v2, agregar restricciones de rol a nivel de atributo `[Authorize]` en los siguientes endpoints:

1. `Aprobar` (PATCH {id}/aprobar):
   Agregar `[Authorize(Roles = "VerificadorDM,VerificadorCompliance")]`

2. `Rechazar` (PATCH {id}/rechazar):
   Agregar `[Authorize(Roles = "VerificadorCompliance")]`
   (Solo Compliance puede rechazar terminalmente — ver TASK-01)

3. `DevolverAContraparte` (PATCH {id}/devolver-contraparte):
   Agregar `[Authorize(Roles = "VerificadorDM,VerificadorCompliance")]`

4. `EnviarARevision` (PATCH {id}/enviar-revision):
   Agregar `[Authorize(Roles = "UsuarioExterno")]`

5. `AutoGuardar` (PATCH {id}/auto-guardar):
   Agregar `[Authorize(Roles = "UsuarioExterno")]`

6. `Corregir` (PATCH {id}/corregir):
   Agregar `[Authorize(Roles = "UsuarioExterno")]`

Los roles disponibles están en `RolEnum`: Administrador(1), VerificadorDM(2), VerificadorCompliance(3), UsuarioExterno(4).
Los claims de rol en el JWT usan el string del enum (ej: "VerificadorDM").

Solo modificar `FormulariosController.cs`. No tocar handlers ni otros archivos.
```

---

## Funcionalidad faltante — Backend

---

### TASK-04 · Accionistas: CRUD en backend

**Problema**
La tabla `Accionista` existe en la base de datos y el frontend tiene el paso "Accionistas" en el wizard, pero **no existe ningún endpoint ni command para persistir accionistas**. El propio componente `paso-accionistas.component.ts` tiene el comentario:
> "El backend no tiene endpoint de auto-guardado para accionistas individual, se envían al guardar el formulario completo."

`AutoGuardarFormularioCommand` no incluye accionistas. Los datos del paso nunca se guardan.

**Archivos a crear**
```
Application/Formularios/Commands/SincronizarAccionistas/
  ├── SincronizarAccionistasCommand.cs
  └── SincronizarAccionistasCommandHandler.cs
Domain/Interfaces/IAccionistaRepository.cs
Infrastructure/Persistence/Repositories/AccionistaRepository.cs
```
**Archivos a modificar**
- `FormulariosController.cs` → nuevo endpoint
- `DependencyInjection.cs` (Infrastructure) → registrar repositorio

**Prompt**
```
En el proyecto RiskConsulting_v2 (Clean Architecture .NET 9, CQRS con MediatR, EF Core) falta la persistencia de accionistas. La entidad `Accionista` ya existe en el dominio:

  public class Accionista {
    public int IdAccionista { get; set; }
    public int IdFormulario { get; set; }
    public string NombreCompleto { get; set; }
    public string Documento { get; set; }
    public int IdTipoDocumento { get; set; }
    public decimal PorcentajeParticipacion { get; set; }
    public bool EsRepresentanteLegal { get; set; }
    public string? Cargo { get; set; }
    public FormularioDatosBasicos Formulario { get; set; }
  }

La tabla existe en la BD (migración `AddDeclaraciones`). El frontend envía una lista completa de accionistas para guardar (enfoque de reemplazo completo, no edición individual).

Implementar un endpoint de "sincronización" (upsert + eliminación de los que ya no están):

1. Crear `IAccionistaRepository` en `Domain/Interfaces/` con métodos:
   - `Task<IReadOnlyList<Accionista>> GetByFormularioAsync(int idFormulario, CancellationToken ct)`
   - `Task SincronizarAsync(int idFormulario, IReadOnlyList<Accionista> accionistas, CancellationToken ct)`
   (SincronizarAsync elimina los existentes del formulario e inserta los nuevos en una sola transacción)

2. Implementar `AccionistaRepository` en `Infrastructure/Persistence/Repositories/` usando `ApplicationDbContext`.

3. Crear `SincronizarAccionistasCommand(int IdFormulario, int IdUsuario, List<AccionistaDto> Accionistas)` y su handler:
   - Verificar que el formulario existe y que `IdUsuario == formulario.IdUsuarioCreador`
   - Verificar que el estado del formulario es editable (Guardado, RevisionContraparte, Corregido)
   - Llamar a `IAccionistaRepository.SincronizarAsync`
   - Retornar `FormularioSummaryDto`

4. En `FormulariosController`, agregar:
   `[HttpPut("{id:int}/accionistas")]`
   `[Authorize(Roles = "UsuarioExterno")]`
   que reciba `[FromBody] List<AccionistaRequest>` y llame al command.

5. Crear `AccionistaRequest` en `Controllers/v1/Requests/` con los campos del DTO.

6. Registrar el repositorio en `Infrastructure/DependencyInjection.cs`.

Seguir el patrón existente del proyecto (ver `DeclaracionRepository`, `FormularioRepository` como referencia).
```

---

### TASK-05 · BeneficiarioFinal: implementación completa

**Problema**
La entidad `BeneficiarioFinal` existe en el dominio y la migración, pero no hay ninguna capa de aplicación ni endpoint para gestionarla. No aparece en `FormularioDetalleDto`. El informe del sistema original exige registrar beneficiarios finales (personas con control real sobre la entidad).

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
- `FormularioDetalleDto.cs` → agregar `IReadOnlyList<BeneficiarioFinalDto> BeneficiariosFinal`
- `GetFormularioPorIdQueryHandler.cs` → cargar beneficiarios del formulario
- `FormulariosController.cs` → nuevo endpoint `PUT {id}/beneficiarios`
- `Infrastructure/DependencyInjection.cs`

**Prompt**
```
En el proyecto RiskConsulting_v2, la entidad `BeneficiarioFinal` existe en el dominio y en la base de datos pero no tiene ninguna implementación en la capa Application ni en la API.

La entidad es:
  public class BeneficiarioFinal {
    public int IdBeneficiario { get; set; }
    public int IdFormulario { get; set; }
    public string NombreCompleto { get; set; }
    public string Documento { get; set; }
    public int IdTipoDocumento { get; set; }
    public decimal PorcentajeControl { get; set; }
    public FormularioDatosBasicos Formulario { get; set; }
  }

Los beneficiarios finales son las personas naturales que tienen control real (≥25%) sobre una persona jurídica.

Implementar lo siguiente siguiendo el patrón ya existente de `Accionista` (tras completar TASK-04):

1. `IBeneficiarioFinalRepository` en `Domain/Interfaces/` con:
   - `Task<IReadOnlyList<BeneficiarioFinal>> GetByFormularioAsync(int idFormulario, CancellationToken ct)`
   - `Task SincronizarAsync(int idFormulario, IReadOnlyList<BeneficiarioFinal> beneficiarios, CancellationToken ct)`

2. `BeneficiarioFinalRepository` en Infrastructure.

3. `BeneficiarioFinalDto` record en `Application/Formularios/Dtos/`:
   `(int IdBeneficiario, string NombreCompleto, string Documento, int IdTipoDocumento, decimal PorcentajeControl)`
   Con `static BeneficiarioFinalDto FromEntity(BeneficiarioFinal b)`.

4. `SincronizarBeneficiariosCommand(int IdFormulario, int IdUsuario, List<BeneficiarioFinalDto> Beneficiarios)` y handler:
   - Validar ownership y estado editable (igual que accionistas).
   - Llamar a `SincronizarAsync`.
   - Retornar `FormularioSummaryDto`.

5. Agregar `IReadOnlyList<BeneficiarioFinalDto> BeneficiariosFinal` a `FormularioDetalleDto` y popularlo en `GetFormularioPorIdQueryHandler`.

6. En `FormulariosController`:
   `[HttpPut("{id:int}/beneficiarios")]`
   `[Authorize(Roles = "UsuarioExterno")]`

7. Registrar en `Infrastructure/DependencyInjection.cs`.
```

---

### TASK-06 · Scoring automático al aprobar VerificadorDM

**Problema**
En el sistema original, cuando VerificadorDM aprueba un formulario (transición `RevisionDM → RevisionCompliance`), **se ejecuta automáticamente el scoring de riesgo**. Actualmente el scoring es completamente manual: el verificador debe entrar al módulo Scoring y calcular manualmente, lo que puede dejarse sin hacer antes de que Compliance lo revise.

**Archivos afectados**
- `AprobarFormularioCommandHandler.cs`
- `CalcularScoringCommand.cs` / `CalcularScoringCommandHandler.cs`

**Prompt**
```
En el proyecto RiskConsulting_v2, cuando VerificadorDM aprueba un formulario (transición RevisionDM → RevisionCompliance), el scoring de riesgo debe calcularse automáticamente.

Actualmente `AprobarFormularioCommandHandler` solo cambia el estado y envía email. El scoring (`CalcularScoringCommand`) es manual.

El scoring requiere 8 dimensiones (Nacionalidad, AnalisisPEP, ListasInternacionales, PrensaNegativa, ActividadEconomica, MesesMercado, TipoSociedad, Ciudad) que deben derivarse de los datos del formulario cuando sea posible, con valores por defecto (RiesgoEnum.Bajo = 1) para los que aún no tienen fuente automática (Prensa Negativa, Listas Internacionales — esos los actualizará Compliance manualmente después de Inspektor).

Implementar:
1. En `AprobarFormularioCommandHandler`, inyectar `ISender` (MediatR).
2. En el bloque `case RolEnum.VerificadorDM when estadoActual == RevisionDM`:
   Después de actualizar el estado y antes del log, disparar `CalcularScoringCommand` con los valores derivados del formulario:
   - `Nacionalidad`: Bajo(1) si el país de la PersonaJuridica/PersonaNatural es Colombia, Alto(3) si es otro país. Si no hay dato, Bajo(1).
   - `AnalisisPEP`: Si `InformacionPep.EsPep == true` → Crítico(4), else Bajo(1).
   - `ListasInternacionales`: Bajo(1) por defecto (se actualizará con Inspektor en TASK-07).
   - `PrensaNegativa`: Bajo(1) por defecto (ídem).
   - `ActividadEconomica`: Bajo(1) por defecto (sin CIIU mapping automático aún).
   - `MesesMercado`: 0 si no hay FechaConstitucion, o los meses transcurridos desde FechaConstitucion.
   - `TipoSociedad`: Bajo(1) si es PersonaNatural o si TipoSociedad es null, Medio(2) si tiene TipoSociedad.
   - `Ciudad`: Bajo(1) por defecto.

3. Envolver el `_sender.Send(new CalcularScoringCommand(...))` en try/catch para que un fallo del scoring no bloquee la aprobación — solo loggear el error.

4. El CalcularScoringCommand y handler no deben modificarse; solo se llaman desde AprobarFormularioCommandHandler.

Referencia: ver `CalcularScoringCommandHandler` para la firma del command.
```

---

### TASK-07 · Integración API Inspektor

**Problema**
El sistema original consume la API Inspektor para verificar automáticamente a cada contraparte contra listas internacionales (OFAC, ONU), prensa negativa y análisis PEP. Actualmente estas dimensiones del scoring se ingresan manualmente con valor Bajo por defecto (ver TASK-06).

**Archivos a crear**
```
Application/Common/Interfaces/IInspektorService.cs
Application/Common/Dtos/InspektorResultDto.cs
Infrastructure/Services/InspektorService.cs
```
**Archivos a modificar**
- `appsettings.json` / `appsettings.Development.json` → configuración Inspektor
- `Infrastructure/DependencyInjection.cs` → registrar HttpClient + servicio
- `AprobarFormularioCommandHandler.cs` → consumir resultado de Inspektor en scoring automático

**Prompt**
````
En el proyecto RiskConsulting_v2, implementar la integración con la API Inspektor para la consulta automática de contrapartes.

La API Inspektor recibe un nombre/identificación y retorna:
- Coincidencias en listas internacionales (OFAC, ONU, etc.) → bool + nivel de riesgo
- Prensa negativa → bool + nivel de riesgo
- Análisis PEP → bool + nivel de riesgo

Implementar:

1. `IInspektorService` en `Application/Common/Interfaces/`:
   ```csharp
   public interface IInspektorService
   {
       Task<InspektorResultDto> ConsultarAsync(string nombreOIdentificacion, CancellationToken ct);
   }
   ```

2. `InspektorResultDto` en `Application/Common/Dtos/`:
   ```csharp
   public record InspektorResultDto(
       int ListasInternacionalesSagrilaft,
       int ListasInternacionalesPtee,
       int PrensaNegativaSagrilaft,
       int PrensaNegativaPtee,
       int AnalisisPEPSagrilaft,
       int AnalisisPEPPtee,
       bool HayCoincidencias);
   ```
   Los valores de riesgo usan `RiesgoEnum` (Bajo=1, Medio=2, Alto=3, Critico=4).

3. `InspektorService` en `Infrastructure/Services/`:
   - Inyectar `HttpClient` (named client "Inspektor")
   - Leer de configuración: `Inspektor:BaseUrl`, `Inspektor:ApiKey`
   - Si la llamada falla o el API key no está configurado, retornar `InspektorResultDto` con todos los valores en Bajo(1) y `HayCoincidencias = false` (fail-safe, no bloquear el flujo)
   - Loggear errores

4. Registrar en `Infrastructure/DependencyInjection.cs`:
   ```csharp
   services.AddHttpClient("Inspektor", client => {
       client.BaseAddress = new Uri(configuration["Inspektor:BaseUrl"]!);
       client.DefaultRequestHeaders.Add("Authorization", $"Bearer {configuration["Inspektor:ApiKey"]}");
   });
   services.AddScoped<IInspektorService, InspektorService>();
   ```

5. Modificar `AprobarFormularioCommandHandler`:
   - Inyectar `IInspektorService`
   - En la transición DM→Compliance, llamar `_inspektorService.ConsultarAsync(formulario.Documento, ct)` y usar el resultado en el scoring automático (TASK-06), reemplazando los valores por defecto de ListasInternacionales, PrensaNegativa y AnalisisPEP.

6. Agregar en `appsettings.Development.json`:
   ```json
   "Inspektor": {
     "BaseUrl": "https://api.inspektor.io",
     "ApiKey": ""
   }
   ```
````

---

### TASK-08 · Recuperación de contraseña (forgot password)

**Problema**
El frontend tiene el componente `recuperar-contrasenia.component.ts` pero muestra "Módulo en construcción". No existe ningún backend para este flujo. Los usuarios externos (contrapartes) no tienen forma de recuperar su contraseña sin contactar al administrador.

**Archivos a crear**
```
Application/Auth/Commands/SolicitarRecuperacion/
  ├── SolicitarRecuperacionCommand.cs
  └── SolicitarRecuperacionCommandHandler.cs
Application/Auth/Commands/ConfirmarRecuperacion/
  ├── ConfirmarRecuperacionCommand.cs
  └── ConfirmarRecuperacionCommandHandler.cs
Domain/Entities/Usuarios/TokenRecuperacion.cs (o agregar campo a UsuarioExterno)
Infrastructure/Migrations/ (nueva migración)
API/Controllers/v1/Requests/SolicitarRecuperacionRequest.cs
API/Controllers/v1/Requests/ConfirmarRecuperacionRequest.cs
```
**Archivos a modificar**
- `AuthController.cs` → dos nuevos endpoints anónimos
- `IUsuarioRepository` → método para buscar por email y gestionar token

**Prompt**
```
En el proyecto RiskConsulting_v2, implementar el flujo de recuperación de contraseña para usuarios externos (UsuarioExterno).

El flujo es:
1. El usuario ingresa su email → se genera un token seguro de un solo uso con expiración de 1 hora → se envía por email.
2. El usuario hace click en el link del email (con el token) → ingresa nueva contraseña → se actualiza.

Implementar:

1. Agregar a la entidad `UsuarioExterno`:
   - `string? TokenRecuperacion`
   - `DateTime? TokenRecuperacionExpira`
   (agregar migración EF Core correspondiente)

2. Agregar a `IUsuarioRepository`:
   - `Task<UsuarioExterno?> GetExternoByEmailAsync(string email, CancellationToken ct)`
   - `Task<UsuarioExterno?> GetExternoByTokenRecuperacionAsync(string token, CancellationToken ct)`

3. Implementar los métodos en `UsuarioRepository`.

4. Crear `SolicitarRecuperacionCommand(string Email)` y handler:
   - Buscar UsuarioExterno por email.
   - Si no existe, retornar OK igualmente (no revelar si el email existe).
   - Generar token = `Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))` sanitizado para URL.
   - Guardar token hasheado (usando `IPasswordHasher`) + expiración en `UsuarioExterno`.
   - Enviar email con link: `{FrontendBaseUrl}/auth/recuperar-contrasenia/confirmar?token={token}`
   - Leer `FrontendBaseUrl` de configuración.

5. Crear `ConfirmarRecuperacionCommand(string Token, string NuevaContrasenia)` y handler:
   - Buscar usuario por token.
   - Validar que no haya expirado.
   - Validar que la nueva contraseña tenga al menos 8 caracteres.
   - Actualizar `PasswordHash` con `IPasswordHasher.Hashear(NuevaContrasenia)`.
   - Limpiar `TokenRecuperacion` y `TokenRecuperacionExpira`.
   - Revocar todos los refresh tokens del usuario llamando a `IRefreshTokenRepository`.

6. En `AuthController`, agregar:
   - `POST /api/v1/auth/recuperar-contrasenia` → `SolicitarRecuperacionCommand`
   - `POST /api/v1/auth/confirmar-recuperacion` → `ConfirmarRecuperacionCommand`
   Ambos `[AllowAnonymous]`.

7. Agregar en `appsettings.Development.json`:
   `"FrontendBaseUrl": "http://localhost:4200"`
```

---

### TASK-09 · Job automático de expiración de formularios (estado Vencido)

**Problema**
`EstadoFormularioEnum.Vencido = 5` existe en el dominio, pero no hay ningún proceso que lo aplique. El sistema original indica que cualquier formulario sin aprobación después de 365 días pasa automáticamente a estado Vencido.

**Archivos a crear**
```
Infrastructure/BackgroundJobs/FormularioVencimientoJob.cs
```
**Archivos a modificar**
- `Infrastructure/DependencyInjection.cs` → registrar como `IHostedService`
- `IFormularioRepository` → agregar `GetVencidosCandidatosAsync`
- `FormularioRepository` → implementar el método

**Prompt**
```
En el proyecto RiskConsulting_v2 implementar un servicio de fondo (IHostedService) que diariamente marque como Vencidos los formularios que llevan más de 365 días sin ser aprobados.

Reglas:
- Un formulario es candidato a Vencido si:
  - Su estado actual NO es Aprobado(3), Rechazado(8) o Vencido(5) (no tocar estados terminales).
  - Su `FechaCreacion` es hace más de 365 días.
- Al vencerlo: actualizar `IdEstado = 5`, `FechaModificacion = DateTime.UtcNow`, y registrar en `HistorialEstadoFormulario`.

Implementar:

1. Agregar a `IFormularioRepository`:
   `Task<IReadOnlyList<FormularioDatosBasicos>> GetVencidosCandidatosAsync(DateTime fechaLimite, CancellationToken ct)`
   (retorna formularios donde `FechaCreacion < fechaLimite` y `IdEstado NOT IN (3, 5, 8)`)

2. Implementar en `FormularioRepository`.

3. Crear `FormularioVencimientoJob : BackgroundService` en `Infrastructure/BackgroundJobs/`:
   - En `ExecuteAsync`, ejecutar ciclo con `PeriodicTimer` de 24 horas.
   - En cada iteración:
     a. Llamar `GetVencidosCandidatosAsync(DateTime.UtcNow.AddDays(-365))`.
     b. Por cada formulario, actualizar estado a Vencido(5) e insertar historial.
     c. Loggear cuántos formularios se vencieron.
   - Capturar excepciones para que el job no muera silenciosamente.

4. Registrar en `Infrastructure/DependencyInjection.cs`:
   `services.AddHostedService<FormularioVencimientoJob>();`

Seguir el patrón de inyección de repositorios usando `IServiceScopeFactory` ya que BackgroundService es singleton pero los repositorios son scoped.
```

---

### TASK-10 · Notificaciones email a verificadores internos

**Problema**
El sistema original especifica dos notificaciones internas que faltan:
1. Cuando la contraparte envía un formulario → notificar a los **VerificadorDM** para que lo revisen.
2. Cuando VerificadorDM aprueba → notificar al **VerificadorCompliance** de que hay un formulario esperando revisión.

Actualmente solo se notifica a la contraparte.

**Archivos afectados**
- `EnviarARevisionCommandHandler.cs` → agregar notificación a VerificadorDM
- `AprobarFormularioCommandHandler.cs` → agregar notificación a VerificadorCompliance
- `IUsuarioRepository` → método para obtener usuarios internos por rol

**Prompt**
```
En el proyecto RiskConsulting_v2, las notificaciones email a los verificadores internos están incompletas.

Según el informe del sistema original:
- Cuando la contraparte envía un formulario (→ RevisionDM): notificar a TODOS los usuarios con rol VerificadorDM.
- Cuando VerificadorDM aprueba (→ RevisionCompliance): notificar a TODOS los usuarios con rol VerificadorCompliance.

Implementar:

1. Agregar a `IUsuarioRepository`:
   `Task<IReadOnlyList<Usuario>> GetActivosByRolAsync(RolEnum rol, CancellationToken ct)`

2. Implementar en `UsuarioRepository` con EF Core:
   `.Where(u => u.IdRol == (int)rol && u.Activo)`

3. En `EnviarARevisionCommandHandler`:
   - Después de enviar el email a la contraparte, obtener todos los VerificadorDM activos.
   - Enviar email a cada uno con asunto: "Nuevo formulario KYC pendiente de revisión"
   - Cuerpo: nombre de la contraparte, número de formulario, tipo de formulario, link al sistema.

4. En `AprobarFormularioCommandHandler`, en el bloque `case RolEnum.VerificadorDM → RevisionCompliance`:
   - Obtener todos los VerificadorCompliance activos.
   - Enviar email a cada uno con asunto: "Formulario KYC listo para revisión de Compliance"
   - Cuerpo: número de formulario, nombre de contraparte, resultado de scoring si ya se calculó.

Usar el `IEmailService` existente. Enviar emails en paralelo con `Task.WhenAll` para no bloquear.
Capturar excepciones de envío de email por separado para que un fallo no bloquee la transición.
```

---

## Funcionalidad faltante — Frontend

---

### TASK-11 · Paso Adjuntos en el wizard del formulario

**Problema**
El backend tiene `AdjuntosController` completo (`POST` upload, `GET` download), pero el wizard del formulario no incluye ningún paso de adjuntos. Los documentos son parte obligatoria del FCC según el informe original.

Documentos requeridos:
- Documento de identidad (todos)
- Cámara de comercio (solo Persona Jurídica)
- Certificado DIAN (solo Persona Jurídica)
- Otros documentos adicionales

**Archivos a crear**
```
features/formularios/formulario-wizard/paso-adjuntos/
  ├── paso-adjuntos.component.ts
  └── index.ts
```
**Archivos a modificar**
- `formulario-wizard.component.ts` → agregar paso 6
- `core/services/adjunto.service.ts` (si no existe, crearlo)
- `core/models/formulario.model.ts` → agregar `AdjuntoDto`

**Prompt**
```
En el proyecto Angular `risk-consulting-frontend`, agregar un paso "Adjuntos" al wizard del formulario KYC.

El wizard actual tiene 5 pasos (Datos Generales, Info Financiera, PEP, Accionistas, Declaraciones). Agregar el paso 6: Adjuntos.

El backend ya tiene los endpoints:
- `POST /api/v1/formularios/{idFormulario}/adjuntos` → multipart/form-data con el archivo
- `GET /api/v1/formularios/{idFormulario}/adjuntos/{nombreArchivo}` → descarga el archivo

Implementar:

1. `AdjuntoService` en `core/services/adjunto.service.ts`:
   - `subirAdjunto(idFormulario: number, archivo: File): Observable<any>`
   - `getAdjuntos(idFormulario: number): Observable<string[]>` (retorna lista de nombres de archivo)
   Usar el `HttpClient` existente con el interceptor de auth ya configurado.

2. Agregar `adjuntos?: string[]` a `FormularioDetalle` model si no existe.

3. Crear `paso-adjuntos.component.ts` (standalone, Angular Material):
   - Mostrar lista de adjuntos actuales (descargables).
   - Botón "Subir archivo" que abre un file input (acepta PDF, JPG, PNG, max 35MB).
   - Al seleccionar archivo, llamar a `AdjuntoService.subirAdjunto`.
   - Mostrar chips/badges con los archivos subidos y botón para descargar cada uno.
   - Si `formulario.tipoPersona === 'Natural'`: mostrar etiquetas "Documento de identidad", "Otros".
   - Si `formulario.tipoPersona === 'Jurídica'`: mostrar "Cámara de comercio", "Certificado DIAN", "Documento identidad Rep. Legal", "Otros".
   - Emitir `validChange` y `autoGuardarEmit` igual que los otros pasos.

4. En `formulario-wizard.component.ts`:
   - Agregar `mat-step label="Adjuntos"` al stepper visual.
   - Agregar `@case (6)` con `<app-paso-adjuntos>` al switch del contenido.
   - Importar `PasoAdjuntosComponent`.

Seguir el patrón de los componentes existentes (standalone, Angular Material, signals para estado).
```

---

### TASK-12 · Paso BeneficiarioFinal en el wizard

**Problema**
Tras completar TASK-05 (backend BeneficiarioFinal), falta el paso correspondiente en el wizard del frontend. Aplica solo a Personas Jurídicas.

**Requiere:** TASK-05 completado.

**Archivos a crear**
```
features/formularios/formulario-wizard/paso-beneficiarios/
  ├── paso-beneficiarios.component.ts
  └── index.ts
```
**Archivos a modificar**
- `formulario-wizard.component.ts` → insertar paso entre Accionistas y Declaraciones
- `core/services/formulario.service.ts` → agregar llamada al endpoint `PUT {id}/beneficiarios`

**Prompt**
```
En el proyecto Angular `risk-consulting-frontend`, agregar el paso "Beneficiarios Finales" al wizard del formulario KYC.

Este paso aplica solo a Personas Jurídicas. Un beneficiario final es la persona natural con control real sobre la entidad (≥25%).

El backend tendrá el endpoint: `PUT /api/v1/formularios/{id}/beneficiarios` (array de beneficiarios).

Estructura de un beneficiario:
  { nombreCompleto: string, documento: string, idTipoDocumento: number, porcentajeControl: number }

Crear `paso-beneficiarios.component.ts` (standalone, Angular Material) siguiendo el mismo patrón que `paso-accionistas.component.ts`:
- Si `formulario.tipoPersona !== 'Jurídica'`: mostrar mensaje informativo.
- Lista dinámica de beneficiarios (agregar/eliminar).
- Campos: Nombre completo, Tipo documento (CC/NIT/Pasaporte/CE), Número documento, % de control.
- Validar que la suma de porcentajes no supere 100%.
- Al cambiar la lista, emitir `autoGuardarEmit` con la lista completa (el wizard la envía al endpoint de sincronización).
- Emitir `validChange`: siempre true si es Persona Natural, o si la lista es válida para Jurídica.

En `formulario-wizard.component.ts`:
- Insertar el nuevo paso entre "Accionistas" (paso 4) y "Declaraciones" (que pasa a ser paso 6).
- Actualizar el stepper y el switch del contenido.
- En `FormularioService`, agregar `sincronizarBeneficiarios(idFormulario, beneficiarios)`.
```

---

### TASK-13 · Completar módulo recuperación de contraseña (frontend)

**Problema**
El componente `recuperar-contrasenia.component.ts` muestra "Módulo en construcción". Debe implementarse el flujo completo de dos pantallas: solicitud de email y confirmación con el token.

**Requiere:** TASK-08 completado.

**Archivos a modificar**
- `features/auth/recuperar-contrasenia/recuperar-contrasenia.component.ts` → pantalla de solicitud
**Archivos a crear**
- `features/auth/confirmar-recuperacion/confirmar-recuperacion.component.ts`
**Archivos a modificar**
- `app.routes.ts` → agregar ruta `/auth/confirmar-recuperacion`
- `core/services/auth.service.ts` → agregar métodos para los dos endpoints

**Prompt**
```
En el proyecto Angular `risk-consulting-frontend`, implementar el flujo completo de recuperación de contraseña.

El backend tendrá los endpoints (tras completar TASK-08):
- `POST /api/v1/auth/recuperar-contrasenia` → body: `{ email: string }`
- `POST /api/v1/auth/confirmar-recuperacion` → body: `{ token: string, nuevaContrasenia: string }`

Paso 1 - Reemplazar el componente `recuperar-contrasenia.component.ts` actual ("Módulo en construcción"):
- Formulario con campo de email.
- Al enviar, llama a `AuthService.solicitarRecuperacion(email)`.
- Independientemente de la respuesta (success o error), mostrar: "Si el email existe recibirás las instrucciones en breve."
- Usar Angular Material `MatFormField`, `MatInput`, `MatButton`.
- Link de vuelta a login.

Paso 2 - Crear `confirmar-recuperacion.component.ts`:
- Leer el `token` del query param `?token=xxx` con `ActivatedRoute`.
- Formulario con: nueva contraseña + confirmar contraseña.
- Validar que ambos campos coincidan (custom validator).
- Al enviar, llama a `AuthService.confirmarRecuperacion(token, nuevaContrasenia)`.
- Si success: navegar a `/auth/login` con mensaje de éxito via `MatSnackBar`.
- Si error (token inválido/expirado): mostrar mensaje de error.

Agregar en `AuthService`:
- `solicitarRecuperacion(email: string): Observable<void>`
- `confirmarRecuperacion(token: string, nuevaContrasenia: string): Observable<void>`

Agregar en `app.routes.ts`:
- `/auth/confirmar-recuperacion` → `ConfirmarRecuperacionComponent` (lazy load, sin authGuard)

Seguir el patrón visual del `login.component.ts` existente.
```

---

## Deuda técnica / Mejoras

---

### TASK-14 · Separar campo `ObservacionDevolucion` de `MotivoRechazo`

**Problema**
En `DevolverAContraparteCommandHandler.cs` (línea 55) hay un comentario explícito:
```csharp
formulario.MotivoRechazo = request.ObservacionDevolucion; // campo reaprovechado para observaciones
```
Esto genera dos problemas:
1. Si un formulario es primero devuelto y luego rechazado, el `MotivoRechazo` sobrescribe la observación previa.
2. El `FormularioDetalleDto` solo tiene `MotivoRechazo`, lo que confunde si el estado actual es `RevisionContraparte` (la contraparte ve "motivo de rechazo" cuando en realidad son observaciones de corrección).

**Prompt**
```
En el proyecto RiskConsulting_v2, separar semánticamente el campo `MotivoRechazo` del campo de observaciones de devolución.

Cambios necesarios:

1. Agregar a la entidad `FormularioDatosBasicos`:
   `public string? ObservacionDevolucion { get; set; }`
   Crear la migración EF Core correspondiente.

2. Actualizar `FormularioDatosBasicosConfiguration.cs` si es necesario.

3. Modificar `DevolverAContraparteCommandHandler`:
   - Cambiar `formulario.MotivoRechazo = request.ObservacionDevolucion`
   - Por `formulario.ObservacionDevolucion = request.ObservacionDevolucion`
   - `formulario.MotivoRechazo` no se toca en este handler.

4. Agregar `ObservacionDevolucion` a `FormularioDetalleDto` (nuevo parámetro en el record).
   Popularlo en `FormularioDetalleDto.FromEntity` con `f.ObservacionDevolucion`.

5. El `DashboardContraparteComponent` en el frontend ya usa `MotivoRechazo` para mostrar observaciones.
   Actualizar el modelo `FormularioDetalle` del frontend para usar `observacionDevolucion` cuando el estado es `RevisionContraparte`, y `motivoRechazo` cuando el estado es `Rechazado`.

No modificar `RechazarFormularioCommandHandler` (ese sigue usando `MotivoRechazo` correctamente).
```

---

## Resumen de tareas

| ID | Tipo | Área | Título |
|----|------|------|--------|
| TASK-01 | 🔴 Bug Crítico | Backend | `RechazarFormulario` no restringe el rol |
| TASK-02 | 🔴 Bug Crítico | Backend | `EnviarARevision` sin validación de propiedad |
| TASK-03 | 🔴 Bug Crítico | Backend | Endpoints de revisión sin `[Authorize(Roles)]` |
| TASK-04 | 🟠 Faltante | Backend | Accionistas CRUD en backend |
| TASK-05 | 🟠 Faltante | Backend | BeneficiarioFinal implementación completa |
| TASK-06 | 🟠 Faltante | Backend | Scoring automático al aprobar VerificadorDM |
| TASK-07 | 🟡 Faltante | Backend | Integración API Inspektor |
| TASK-08 | 🟡 Faltante | Backend | Recuperación de contraseña |
| TASK-09 | 🟡 Faltante | Backend | Job automático expiración formularios |
| TASK-10 | 🟡 Faltante | Backend | Notificaciones email a verificadores internos |
| TASK-11 | 🟠 Faltante | Frontend | Paso Adjuntos en wizard |
| TASK-12 | 🟡 Faltante | Frontend | Paso BeneficiarioFinal en wizard |
| TASK-13 | 🟡 Faltante | Frontend | Completar módulo recuperación de contraseña |
| TASK-14 | 🔵 Deuda técnica | Full-stack | Separar `ObservacionDevolucion` de `MotivoRechazo` |

### Orden de ejecución recomendado

```
Fase 1 — Seguridad (bloqueante para producción):
  TASK-01 → TASK-02 → TASK-03

Fase 2 — Persistencia de datos faltante:
  TASK-14 → TASK-04 → TASK-05

Fase 3 — Flujo de revisión completo:
  TASK-06 → TASK-10 → TASK-07 (si hay acceso a Inspektor)

Fase 4 — Frontend pendiente:
  TASK-11 → TASK-12 (requiere TASK-05) → TASK-13 (requiere TASK-08)

Fase 5 — Infraestructura:
  TASK-08 → TASK-09
```
