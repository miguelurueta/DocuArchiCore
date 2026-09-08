# SCRUM-241 - Entrega Final

## Estado

Cierre documental local revisado el 2026-09-07. La publicacion, revision arquitectonica ligada a commit y estados PR consignados abajo son evidencia historica de la fase inicial; no acreditan publicacion ni aprobacion de la ampliacion del servicio o de este cierre.

Se alinearon propuesta, especificacion, dependencias (incluido MiApp.Services), arquitectura, tareas y documentacion operativa con el registro atomico ya existente. Se revisaron consumidores sin encontrar llamadas individuales de produccion que migrar. La suite en MySQL 8.0.45 temporal paso 29/29 sin omisiones y la API compilo sin errores. Evidencia reproducible y TRX en `Docs/EmailDispatch/SCRUMCORE-EMAIL-02/05-Pruebas.md`.

- OpenSpec change: `scrum-241-dapper-repositorio-email-service`
- Estado OpenSpec: validado con `openspec.cmd validate scrum-241-dapper-repositorio-email-service --strict`
- Progreso funcional: implementacion, documentacion, build y revision arquitectonica completadas
- Publicacion opsxj: ejecutada con `npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:publish -- SCRUM-241 -NonInteractive -ForceIncompleteTasks`

## PRs

| Repo | PR | Estado |
|---|---|---|
| MiApp.Models | https://github.com/miguelurueta/MiApp.Models/pull/79 | abierto |
| MiApp.DTOs | https://github.com/miguelurueta/MiApp.DTOs/pull/96 | abierto |
| MiApp.Repository | https://github.com/miguelurueta/MiApp.Repository/pull/107 | abierto |
| DocuArchi.Api | https://github.com/miguelurueta/DocuArchi.Api/pull/144 | abierto |
| DocuArchiCore | https://github.com/miguelurueta/DocuArchiCore/pull/375 | abierto |

## Archivos Implementados

### MiApp.Models

- `MiApp.Models/Models/Email/RaEmailProveedor.cs`
- `MiApp.Models/Models/Email/RaEmailTipoEnvio.cs`
- `MiApp.Models/Models/Email/RaEmailEstadoCatalogo.cs`
- `MiApp.Models/Models/Email/RaEmailProceso.cs`
- `MiApp.Models/Models/Email/RaEmailOutbox.cs`
- `MiApp.Models/Models/Email/RaEmailIdempotencia.cs`
- `MiApp.Models/Models/Email/RaEmailEstado.cs`
- `MiApp.Models/Models/Email/RaEmailDlq.cs`
- `MiApp.Models/Models/Email/RaEmailEvidenciaCertificada.cs`
- `MiApp.Models/Models/Email/RaEmailWebhookEvento.cs`

### MiApp.Repository

- `MiApp.Repository/Repositorio/Email/IRepositorioCorreo.cs`
- `MiApp.Repository/Repositorio/Email/RepositorioCorreo.cs`
- `MiApp.Repository/Repositorio/Email/RepositorioCorreoHealthCheck.cs`
- `MiApp.Repository/Repositorio/Email/RepositorioCorreo.Transactions.cs`
- `MiApp.Repository/Repositorio/DataAccess/DapperCrudEngine.Transactions.cs`

### MiApp.Services

- `MiApp.Services/Service/Email/ServicioCorreo.cs` (incluye IServicioCorreo)

### DocuArchi.Api

- `DocuArchi.Api/Infrastructure/DependencyInjection/EmailServiceCollectionExtensions.cs`
- `DocuArchi.Api/Program.cs`

### DocuArchiCore

- `Docs/EmailDispatch/SCRUMCORE-EMAIL-02/01-Resumen.md`
- `Docs/EmailDispatch/SCRUMCORE-EMAIL-02/02-Cambios-Tecnicos.md`
- `Docs/EmailDispatch/SCRUMCORE-EMAIL-02/03-Arquitectura.md`
- `Docs/EmailDispatch/SCRUMCORE-EMAIL-02/04-Operacion-Observabilidad.md`
- `Docs/EmailDispatch/SCRUMCORE-EMAIL-02/05-Pruebas.md`
- `Docs/EmailDispatch/SCRUMCORE-EMAIL-02/05-Contratos-Api.md`
- `Docs/EmailDispatch/SCRUMCORE-EMAIL-02/06-Documento-Tecnico-Frontend.md`
- `Docs/EmailDispatch/SCRUMCORE-EMAIL-02/METADATA.md`
- `openspec/changes/scrum-241-dapper-repositorio-email-service/architecture-review.json`
- `openspec/changes/scrum-241-dapper-repositorio-email-service/sync.md`
- `openspec/changes/scrum-241-dapper-repositorio-email-service/tasks.md`

## Validaciones Ejecutadas

- `dotnet build MiApp.Models.csproj --no-restore` - 0 errores
- `dotnet build MiApp.Repository.csproj --no-restore` - 0 errores
- `dotnet build DocuArchi.Api.csproj --no-restore` - 0 errores
- `openspec.cmd validate scrum-241-dapper-repositorio-email-service --strict` - valido
- Busqueda de Dapper directo y SQL manual en `MiApp.Repository/Repositorio/Email` - sin hallazgos prohibidos
- Revision de DI modular - `Program.cs` solo llama `builder.Services.AddEmailDispatchEngine(builder.Configuration)`

## Confirmaciones

- No se agrego controller/API.
- Se agrego ServicioCorreo mediante la ampliacion autorizada: registro atomico e idempotente, sin entrega externa.
- No se agrego worker, queue, webhook, Azure ACS ni Certimail.
- No se modificaron tablas desplegadas. Los fixtures de integracion crean y alteran exclusivamente el esquema desechable.
- No se modificaron contratos globales `AppResponses<T>`, `AppError`, `AppMeta`, `ErrorCatalog`, `ErrorDescriptor` ni `ErrorResponseFactory`.
- El repository usa `DapperCrudEngine` + `QueryOptions`.
- No hay SQL manual en el repository nuevo.
- No hay logs de secretos, connection strings, payload documental completo, HTML completo ni evidencias sensibles.

## Riesgos Residuales

- La cancelacion durante IO sigue limitada en metodos historicos; InsertRelatedAtomicAsync ya propaga el token a comandos y commit, con rollback no cancelable.
- La suite focal EmailRepository.Tests cubre servicio, repositorio, contratos, DI e integracion MySQL. Persiste NU1903 en SSH.NET transitivo de pruebas; su actualizacion requiere seguimiento separado.
- Base desplegada no identificada ni verificada: comprobar InnoDB/UNIQUE antes del despliegue. El motor verifica estas condiciones antes de cada registro atomico; el health check de proveedor no las certifica.
- Pendientes de entrega externa: verificar publicacion de la ampliacion en todos los repos afectados, revision arquitectonica vigente y full reconstruct antes de integracion final. Este cierre no archiva OpenSpec ni cambia Jira.
- `opsxj:orchestrate:publish` no es un cmdlet directo de PowerShell; debe invocarse mediante `npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:publish -- <ISSUE>`.
