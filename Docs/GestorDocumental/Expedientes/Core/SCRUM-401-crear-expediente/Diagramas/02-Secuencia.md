# Flujo técnico detallado de texto

Vigencia SCRUM-424: Cliente -> POST -> Controller -> Service(revalida jerarquía+scope) -> Repository(FOR UPDATE, expediente, consecutivo, log) -> XML -> commit -> 201; error -> rollback+compensación.

```plantuml
@startuml
actor "[EXTERNAL] Cliente" as Client
participant "[CODE] GestionExpedientesCreateModelController" as Controller
participant "[CODE] CrearExpedienteUseCase" as Service
participant "[CODE] IInstrumentoArchivisticoScopePolicy" as Scope
participant "[CODE] IInstrumentoArchivisticoRetencionRepository" as Retention
participant "[CODE] ExpedienteWriteRepository" as Repository
database "[EXTERNAL] DB" as DB
collections "[EXTERNAL] Filesystem" as FS
Client -> Controller: Create(request, cancellationToken)
Controller -> Service: ExecuteAsync(request, ipAddress, requestId, token)
Service -> Scope: ResolveAsync(alias)
Service -> Retention: GetInstrumentAsync(idInstrumento, alias)
Service -> Repository: ResolveLookupAsync(...)
Service -> Repository: CreateAsync(command, alias, callbacks, token)
Repository -> DB: lock + insert + counter + log
Repository -> FS: InitializeAsync(result, lookup, token)
alt éxito
  Repository -> DB: Commit
  Controller --> Client: 201 AppResponses
else fallo
  Repository -> DB: Rollback
  Repository -> FS: CompensateAsync(path, token)
  Controller --> Client: 400/403/404/422/500
end
@enduml
```

Convención: `[CODE]` clase/método real; `[EXTERNAL]` actor o infraestructura; `[CONCEPT]` decisión/estado.

```text
┌──────────────────────────────────────────────────────────────────────────────┐
│ [EXTERNAL] Cliente                                                          │
│ POST /api/gestion-expedientes                                               │
│ Body: CrearExpedienteRequestDto; no alias DB, scope, códigos ni consecutivo │
└───────────────────────────────────┬──────────────────────────────────────────┘
                                    ▼
┌──────────────────────────────────────────────────────────────────────────────┐
│ [CODE] GestionExpedientesCreateModelController.Create(request, token)       │
│ [Authorize]; obtiene IP y TraceIdentifier; delega al caso de uso            │
└───────────────────────────────────┬──────────────────────────────────────────┘
                                    ▼
┌──────────────────────────────────────────────────────────────────────────────┐
│ [CODE] CrearExpedienteUseCase.ExecuteAsync(request, ip, requestId, token)    │
│ Permiso GA_REGISTRA_EXPEDIENTES; claims uid, emp, login, defaulalias        │
│ Valida nombre/alias, IDs positivos, fechas y folios                         │
└───────────────────────────────────┬──────────────────────────────────────────┘
                                    ▼
                         ┌───────────────────────┐
                         │ [CONCEPT] ¿Autorizado?│
                         └───────────┬───────────┘
                              NO     │      SÍ
                         403 ◄───────┘       ▼
┌──────────────────────────────────────────────────────────────────────────────┐
│ [CODE] IInstrumentoArchivisticoScopePolicy.ResolveAsync(alias)              │
│ Manager: global. Otro rol: organigrama activo + áreas del usuario           │
│ idOrganigrama/idArea del request filtran; nunca amplían autoridad           │
└───────────────────────────────────┬──────────────────────────────────────────┘
                                    ▼
                   ┌─────────────────────────────────┐
                   │ [CONCEPT] ¿Área dentro de scope?│
                   └────────────────┬────────────────┘
                            NO: 403 │ SÍ
                                    ▼
┌──────────────────────────────────────────────────────────────────────────────┐
│ [CODE] IInstrumentoArchivisticoRetencionRepository                         │
│ GetInstrumentAsync / GetSeriesRetentionAsync / GetSubSeriesRetentionAsync  │
│ Instrumento activo; subserie prevalece; TRD/TVD calculado por Rules         │
└───────────────────────────────────┬──────────────────────────────────────────┘
                                    ▼
              ┌──────────────────────────────────────────┐
              │ [CONCEPT] ¿Clasificación/retención válida?│
              └────────────────────┬─────────────────────┘
                      NO: 404/422  │ SÍ
                                    ▼
┌──────────────────────────────────────────────────────────────────────────────┐
│ [CODE] IExpedienteWriteRepository.ResolveLookupAsync(...)                   │
│ Resuelve tipo y ciclo compatible (estado_ciclo_archivo = tipo instrumento),│
│ fondo, organigrama, área, serie/subserie y responsable                     │
│ unidad conservación, ruta, autor y empresa mediante QueryOptions            │
└───────────────────────────────────┬──────────────────────────────────────────┘
                                    ▼
┌──────────────────────────────────────────────────────────────────────────────┐
│ [CODE] IExpedienteWriteRepository.CreateAsync(command, alias, callbacks...) │
│ [CONCEPT] Begin ReadCommitted                                               │
│ 1 FOR UPDATE contador → 2 genera códigos → 3 INSERT expediente              │
│ 4 UPDATE contador → 5 INSERT log → 6 callback XML → 7 COMMIT                │
└───────────────────────────────────┬──────────────────────────────────────────┘
                                    ▼
                   ┌────────────────────────────────┐
                   │ [CONCEPT] ¿DB/XML completaron? │
                   └────────────────┬───────────────┘
                     NO             │              SÍ
                     ▼              │              ▼
┌───────────────────────────────┐    │  ┌───────────────────────────────────────┐
│ Rollback DB + compensar XML  │    │  │ 201 AppResponses<CrearExpediente...> │
│ 500 sanitizado               │    │  │ id, códigos, consecutivo y retención │
└───────────────────────────────┘    │  └───────────────────────────────────────┘
                                    ▼
```

CODE-REF: DocuArchi.Api.Controllers.GestorDocumental.Expedientes.GestionExpedientesCreateModelController.Create(MiApp.DTOs.DTOs.GestorDocumental.Expedientes.CrearExpedienteRequestDto,System.Threading.CancellationToken) : System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestorDocumental.Expedientes.CrearExpedienteResponseDto>>>

CODE-REF: MiApp.Services.Service.GestorDocumental.Expedientes.ICrearExpedienteUseCase.ExecuteAsync(MiApp.DTOs.DTOs.GestorDocumental.Expedientes.CrearExpedienteRequestDto,System.String,System.String,System.Threading.CancellationToken) : System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestorDocumental.Expedientes.CrearExpedienteResponseDto>>

CODE-REF: MiApp.Repository.Repositorio.GestorDocumental.Expedientes.IExpedienteWriteRepository.CreateAsync(MiApp.Repository.Repositorio.GestorDocumental.Expedientes.ExpedienteWriteCommand,System.String,System.Func<MiApp.Repository.Repositorio.GestorDocumental.Expedientes.ExpedienteWriteResult,System.Threading.CancellationToken,System.Threading.Tasks.Task<System.String>>,System.Func<System.String,System.Threading.CancellationToken,System.Threading.Tasks.Task>,System.Threading.CancellationToken) : System.Threading.Tasks.Task<MiApp.Repository.Repositorio.GestorDocumental.Expedientes.ExpedienteWriteResult>

## SCRUM-426 — diagnóstico seguro

```mermaid
sequenceDiagram
  participant C as Cliente
  participant U as CrearExpedienteUseCase
  participant R as ExpedienteWriteRepository
  participant F as ErrorResponseFactory
  participant L as Logger
  C->>U: POST autorizado
  U->>R: CreateAsync
  R->>R: Capturar operación y causa principal
  opt Fallo con recursos adquiridos
    R->>R: Intentar rollback, compensación y liberación
    Note over R: Conservar fallos secundarios; commit puede ser incierto
  end
  R-->>U: ExpedienteWriteException interna
  U->>U: Proyectar contexto seguro
  U->>L: Campos seguros y RequestId, sin Exception
  U->>F: Build con diagnóstico opcional
  F-->>C: Código público estable, UserMessage y Metadata
```
