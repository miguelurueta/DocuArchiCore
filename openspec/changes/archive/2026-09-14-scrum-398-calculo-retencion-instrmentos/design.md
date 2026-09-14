## Context

- Jira issue key: SCRUM-398
- Jira summary: CALCULO-RETENCION-INSTRMENTOS
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-398

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md
- openspec/changes/scrum-398-calculo-retencion-instrmentos/implementation-guide.md

## Problem Statement

# PROMPT-05-BE-INSTRUMENTOS-CALCULO-RETENCION

## Objetivo

Implementar calculo de retencion archivistica por instrumento, serie/subserie y fecha base.

Endpoint:

```http
GET /api/instrumentos-archivisticos/{idInstrumento}/retencion?idSerie=20&idSubSerie=30&fechaBase=2026-07-28
```

Wrapper:

```text
AppResponses<InstrumentoArchivisticoRetencionDto>
```

## Rol Esperado

Actua como arquitecto backend senior .NET. Aplicar `AppResponses<T>`, `[ApiController]`, `[Authorize]`, Swagger/OpenAPI, ErrorCatalog, ErrorDescriptor, ErrorResponseFactory, Sanitizacion, `DapperCrudEngine`, `QueryOptions`, DI modular, pruebas unitarias/focales y documentacion tecnica.

## CONTEXTO

Depende de PROMPT-02 y puede consumir series/ciclos si ya existen. Retencion es calculo de negocio, no catalogo plano.

Legacy obligatorio:

```text
ClassGaExpediente.Retorna_tiempos_de_retencion_tablas_retencion
ClassGaExpediente.Retorna_tiempos_de_retencion_tablas_de_valoracion
```

## Contrato Del Controller

Ruta:

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/
DocuArchi.Api/Controllers/GestionDocumental/InstrumentosArchivisticos/InstrumentosArchivisticosController.cs
```

Exigir `[ApiController]`, `[Authorize]`, `ActionResult<AppResponses<T>>`, Swagger/OpenAPI. No SQL, no acceso directo a repositories, delegar a service/use case.

## Contrato De Errores

Usar ErrorCatalog, ErrorDescriptor, ErrorResponseFactory, Tests y Sanitizacion. Errores con `requestId`, `Code`, `UserMessage`, `metaStatus`.

## Inyeccion De Dependencias

Registrar servicios solo mediante extension method modular:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
DocuArchi.Api/Infrastructure/DependencyInjection/InstrumentosArchivisticosServiceCollectionExtensions.cs
```

`Program.cs` debe limitarse a llamada de alto nivel:

```csharp
builder.Services.Add<Modulo>(builder.Configuration)
builder.Services.AddInstrumentosArchivisticos(builder.Configuration)
```

## Rutas Canonicas Esperadas

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/
MiApp.DTOs/DTOs/<Dominio>/<Componente>/
MiApp.Services/Service/<Dominio>/<Componente>/
MiApp.Repository/Repositorio/<Dominio>/<Componente>/
```

```text
MiApp.DTOs/DTOs/GestionDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoRetencionDtos.cs
MiApp.Services/Service/GestorDocumental/InstrumentosArchivisticos/IInstrumentoArchivisticoRetencionService.cs
MiApp.Services/Service/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoRetencionService.cs
MiApp.Services/Service/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoRetencionRules.cs
MiApp.Repository/Repositorio/GestorDocumental/InstrumentosArchivisticos/IInstrumentoArchivisticoRetencionRepository.cs
MiApp.Repository/Repositorio/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoRetencionRepository.cs
```

## DTO

```csharp
public sealed class InstrumentoArchivisticoRetencionDto
{
    public int IdInstrumento { get; set; }
    public int IdTipoInstrumento { get; set; }
    public string TipoInstrumento { get; set; } = string.Empty;
    public int IdSerie { get; set; }
    public int? IdSubSerie { get; set; }
    public DateTime FechaBase { get; set; }
    public DateTime? FechaRetencionGestion { get; set; }
    public DateTime? FechaRetencionCentral { get; set; }
    public List<string> Warnings { get; set; } = new();
}
```

## Reglas Funcionales

- Validar `idInstrumento > 0`, `idSerie > 0`.
- Resolver tipo de instrumento desde backend.
- `TRD` calcula retencion gestion y central si existe configuracion.
- `TVD` calcula retencion central; gestion puede quedar `null` segun legacy.
- No hardcodear retencion.
- No inventar fechas si no hay configuracion.
- `fechaBase` debe validarse y normalizarse.

## Acceso A Datos

Usar `DapperCrudEngine`, `QueryOptions`, parametros y `DefaultAlias` backend. Prohibido concatenar SQL con input del usuario.

## RESTRICCIONES CRITICAS

- No implementar listado/detalle, series ni ciclos en este prompt.
- No hardcodear retencion.
- No inventar fechas si no existe configuracion.
- No aceptar alias de base de datos desde frontend.
- No acceder a repositories desde controller.
- No consumir ASMX legacy ni usar Session.
- Prohibido concatenar SQL.

## Pruebas Obligatorias

- Prueba unit: regla TRD calcula gestion y central desde configuracion.
- TRD calcula gestion y central.
- TVD no fuerza gestion cuando legacy no la calcula.
- Falta configuracion retorna warning/error documentado.
- `fechaBase` invalida retorna error funcional.
- Serie inexistente retorna error funcional.
- Repository sanitiza errores.

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "InstrumentoArchivisticoRetencion"
dotnet build DocuArchiCore.sln
```

## Observabilidad

Registrar `requestId`, `usuarioId`, `fase/stage`, `durationMs`, `errorCode`, `metaStatus`. No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible.

## CRITERIOS DE ACEPTACION

- Endpoint retorna `AppResponses<InstrumentoArchivisticoRetencionDto>`.
- Reglas TRD/TVD quedan cubiertas por pruebas.
- Controller no contiene SQL.
- Retencion no se hardcodea.
- Pruebas focales pasan.
- Documentacion tecnica actualizada.

## DOCUMENTACION TECNICA

Ruta:

```text
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/GestionDocumental/InstrumentosArchivisticos/Core/SCRUM-000-instrumentos-calculo-retencion/
```

Debe contener `01-Resumen.md`, `02-Cambios-Tecnicos.md`, `03-Flujo-Tecnico-Detallado.md`, `04-Funciones.md`, `05-Pruebas.md`, `05-Contratos-Api.md`, `06-Documento-Tecnico-Frontend.md`, `Diagramas/01-Casos-De-Uso.md`, `Diagramas/02-Secuencia.md`, `Diagramas/03-Estados.md`, `Diagramas/04-Clases.md`. `03-Flujo-Tecnico-Detallado.md` debe publicar como documentacion tecnica final el contenido aprobado en `implementation-guide.md`, actualizado con las firmas, filtros, tablas, reglas y codigos realmente implementados. Documentar funciones, parametros, retorno y errores.

## Entregable Final

Endpoint de retencion, DTO, service, rules, repository, pruebas individualizadas y documentacion.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-398-calculo-retencion-instrmentos.

## Decisions

### D-01: E2E vivo obligatorio para el endpoint de retencion

La aceptacion del cambio requiere un runner versionado
`Tools/e2e-agent/test/scrum398RetencionInstrumentos.live.e2e.test.js` que se
autentique mediante el mecanismo JWT real del ambiente autorizado y consuma
`GET /api/instrumentos-archivisticos/{idInstrumento}/retencion` sobre una
instancia viva de `DocuArchi.Api`. El inventario, el dry-run, las pruebas de
controller en memoria y los mocks no sustituyen esta ejecucion.

### D-02: Datos E2E descubiertos desde configuracion real

El runner debe resolver casos existentes y no destructivos para TRD, TVD,
ausencia de configuracion y serie inexistente. Los identificadores y las fechas
esperadas no se hardcodean como reglas de negocio: deben provenir de fixtures
locales no versionados o del descubrimiento controlado de la configuracion del
ambiente. Si falta una precondicion, el runner debe fallar con diagnostico
accionable; no puede aprobar mediante `skip`.

### D-03: Evidencia E2E sanitizada y reproducible

La ejecucion debe producir evidencia JSON/HTML sanitizada con escenario,
requestId, estado HTTP, `Code`, `metaStatus`, duracion y aserciones, sin JWT,
credenciales, connection strings ni SQL sensible. La evidencia y el comando
ejecutado deben quedar referenciados en `05-Pruebas.md`.

### D-04: Contexto de implementacion obligatorio

La implementacion debe seguir `implementation-guide.md` como mapa tecnico de
fronteras, firmas objetivo, validaciones, correlacion, consumo interno, seguridad,
acceso a datos, bifurcaciones y errores. Cualquier desviacion debe actualizar
primero el diseño y la especificacion para evitar divergencia documental.

### D-05: Autenticacion sin permiso manager y servicio reutilizable

La frontera HTTP exige `[Authorize]`, pero el calculo no depende de
`GA_MANAGER_GESTION` ni bifurca por alcance global/areas. El caso de uso se
expone mediante `IInstrumentoArchivisticoRetencionService` para consumo tanto
desde el controller como desde servicios internos con contexto ya resuelto.

### D-06: Correlacion resuelta transversalmente

El requestId se obtiene de una abstraccion transversal que valida el correlation
ID entrante, usa `Activity.TraceId` o genera un valor seguro y sincroniza header,
logs, `HttpContext.TraceIdentifier` y `AppResponses.meta.RequestId`. El controller
no adopta directamente un header sin validar ni usa `TraceIdentifier` como unica
estrategia de correlacion.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Topology template: dto-service-api-core

Allowed topology templates:
- none
- dto-service-api-core

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: required in `DocuArchiCore` after satellite PRs merge.

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | none | DTO y contract tests aprobados |
| 2 | MiApp.Repository | implementation | repo_build | none | repository tests y consultas parametrizadas aprobados |
| 3 | MiApp.Services | implementation | repo_build | MiApp.DTOs, MiApp.Repository | reglas TRD/TVD, errores y consumo interno aprobados |
| 4 | DocuArchi.Api | implementation | repo_build | MiApp.DTOs, MiApp.Repository, MiApp.Services | contrato, autorizacion, correlacion, DI y Swagger aprobados |
| 5 | DocuArchiCore | final_integration | full_reconstruct | todos los anteriores | suite focal, E2E real, documentacion final y reconstruccion completa aprobadas |
