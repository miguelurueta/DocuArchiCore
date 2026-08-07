## Context

- Jira issue key: SCRUM-365
- Jira summary: CORRECION-ESTADO-ID-RUTA
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-365

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

# PROMPT-07-BE-CORRECCION-ESTADO-ACTIVO-RUTA-WORKFLOW

## Rol esperado

Actua como arquitecto backend .NET senior del dominio de Radicacion y Workflow. Aplica la arquitectura por capas `Controller -> Service -> Repository`, consultas parametrizadas mediante `DapperCrudEngine` y `QueryOptions`, contratos `AppResponses<T>`, aislamiento por alias y pruebas focales.

## Antecedentes

Este prompt corrige y continua la implementacion de:

- `Docs/Architecture/Radicacion/Core/PROMPT-02-BE-ESTADO-ACTIVO-CONTEXTO-DOCUMENTAL.md`.
- `Docs/Architecture/Radicacion/Core/PROMPT-05-BE-TOMAR-PENDIENTE-CONTEXTO-WORKFLOW.md`.
- `Docs/Radicacion/Tramite/Core/SCRUM-319-api-estado-radicado-activo-contexto/`.

El endpoint existente es:

```txt
GET /api/radicacion/pendientes/estado-activo
```

Actualmente consulta `ra_rad_estados_modulo_radicacion`, obtiene `id_tarea_workflow` y une `tipo_doc_entrante`, pero no retorna la ruta Workflow asociada al tramite activo.

## RESTRICCIONES CRITICAS

- Este cambio es una actualizacion/FIX: ubicar documentacion existente y actualizar documentacion existente de `SCRUM-319`; si no se encuentra, solicitar ruta al usuario antes de continuar.
- No crear otro controller. La ruta fisica canonica requerida es `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`; para este caso es `DocuArchi.Api/Controllers/Radicacion/Tramite/RadicacionPendientesController.cs`.
- El controller conserva `[ApiController]`, `[Authorize]`, `AppResponses<T>`, XML comments y `ProducesResponseType` para Swagger/OpenAPI.
- No SQL en controller, no acceso directo a repositorios y delegar a service/use case.
- Prohibido concatenar SQL o interpolar claims, ids, aliases o filtros. Usar `DapperCrudEngine`, `QueryOptions` y parametros.
- No ex.Message crudo hacia frontend; los errores tecnicos requieren Sanitizacion.
- La API critica debe usar o adaptar `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory` y `Sanitizacion`, incluyendo `Code`, `UserMessage` y `requestId`.
- No crear tareas Workflow, no cambiar estados y no aceptar usuario, aliases o ruta desde body/query.
- Los campos nuevos son opcionales y no pueden romper consumidores existentes.

## Objetivo

Extender el contexto documental de `GET /api/radicacion/pendientes/estado-activo` para exponer, sin ambiguedad:

- `idRutaWorkflow`: ruta efectiva de la tarea Workflow activa.
- `idRutaWorkflowConfigurada`: ruta configurada en el tipo documental.

La implementacion no debe crear acoplamiento entre Radicacion y el repositorio de Tipologias Documentales.

## Regla de fuente canonica

1. Si `id_tarea_workflow > 0`, resolver `idRutaWorkflow` desde la tarea real:

   ```txt
   INICIO_TAREAS_WORKFLOW.ID_TAREA
   -> INICIO_TAREAS_WORKFLOW.Rutas_Workflow_id_Ruta
   ```

   Esta es la fuente de verdad de ejecucion.

2. Obtener `idRutaWorkflowConfigurada` desde `tipo_doc_entrante.id_ruta` para el tipo documental del estado de radicacion.

3. Si existe tarea pero no se puede resolver su ruta, retornar `idRutaWorkflow = null`. No sustituirla silenciosamente con la ruta configurada.

4. Si no existe tarea (`null` o `0`), `idRutaWorkflow` debe ser `null`; se permite informar solamente `idRutaWorkflowConfigurada`.

5. Nunca retornar `0` como una ruta valida.

## Diseno obligatorio sin deuda tecnica

No inyectar `IContextoTipologiaResolverRepository` ni otro repositorio de Gestor Documental en el servicio de Radicacion. Aunque contiene una consulta similar, esa dependencia cruzaria dominios y dejaria una abstraccion incorrecta.

Crear una capacidad neutral de Workflow:

```txt
MiApp.Repository/Repositorio/Workflow/RutaTrabajo/IWorkflowRouteLookupRepository.cs
MiApp.Repository/Repositorio/Workflow/RutaTrabajo/WorkflowRouteLookupRepository.cs
MiApp.Services/Service/Workflow/RutaTrabajo/IWorkflowRouteLookupService.cs
MiApp.Services/Service/Workflow/RutaTrabajo/WorkflowRouteLookupService.cs
```

Contrato minimo:

```csharp
Task<int?> ResolveByTaskAsync(
    long idTareaWorkflow,
    string workflowAlias,
    string requestId);
```

El repositorio debe usar `DapperCrudEngine` y `QueryOptions`, con `ID_TAREA` como parametro y con proyeccion explicita de `Rutas_Workflow_id_Ruta`. Debe normalizar a `null` los valores ausentes, cero o negativos.

## Alias, seguridad y errores

- La consulta del estado y de `tipo_doc_entrante` usa el claim `defaulalias`.
- La consulta de la tarea Workflow usa exclusivamente el claim `defaulaliaswf`.
- El frontend no envia aliases, usuario ni ruta como parametro de la API.
- El controller valida claims y delega al service; no ejecuta SQL ni consulta repositorios directamente.
- No registrar JWT, headers de autorizacion, passwords, connection strings, SQL ni contenido documental.
- Toda respuesta de error debe ser sanitizada, incluir `Code`, `UserMessage` y `requestId`.
- El error al resolver una ruta no debe cambiar estados ni crear tareas Workflow.

## Observabilidad obligatoria

Registrar logs estructurados con `requestId`, `usuarioId`, `durationMs`, `errorCode` y `metaStatus`.

Prohibido registrar tokens, JWT, header `Authorization`, passwords, connection strings, SQL sensible, contenido documental o excepciones sin sanitizar.

## Cambio de contrato

Extender `RadicacionPendienteContextoDocumentalDto` sin retirar campos existentes:

```json
{
  "idGabinete": 10,
  "nombreGabinete": "Gabinete principal",
  "idTipoTramite": 5,
  "nombreTramite": "Solicitud general",
  "utilEstadoPendienteRad": true,
  "idRutaWorkflow": 34,
  "idRutaWorkflowConfigurada": 12
}
```

Semantica:

- `idRutaWorkflow`: nullable; ruta efectiva recuperada desde la tarea Workflow.
- `idRutaWorkflowConfigurada`: nullable; ruta definida para el tipo documental.
- Si no existe estado activo, `contextoDocumental` conserva el valor `null` actual.
- La compatibilidad hacia atras se mantiene al agregar campos opcionales.

## Archivos esperados

Actualizar solo los artefactos necesarios:

```txt
DocuArchi.Api/Controllers/Radicacion/Tramite/RadicacionPendientesController.cs
DocuArchi.Api/Infrastructure/DependencyInjection/RadicacionPendientesServiceCollectionExtensions.cs
MiApp.DTOs/DTOs/Radicacion/Tramite/RadicacionPendienteEstadoActivoDto.cs
MiApp.Models/Models/Radicacion/Tramite/RadicacionPendienteEstadoActivoRow.cs
MiApp.Services/Service/Radicacion/Tramite/RadicacionPendienteEstadoActivoService.cs
MiApp.Repository/Repositorio/Radicador/Tramite/RadicacionPendienteEstadoActivoRepository.cs
MiApp.Repository/Repositorio/Workflow/RutaTrabajo/IWorkflowRouteLookupRepository.cs
MiApp.Repository/Repositorio/Workflow/RutaTrabajo/WorkflowRouteLookupRepository.cs
MiApp.Services/Service/Workflow/RutaTrabajo/IWorkflowRouteLookupService.cs
MiApp.Services/Service/Workflow/RutaTrabajo/WorkflowRouteLookupService.cs
```

Actualizar la extension DI modular correspondiente. `Program.cs` debe limitarse a invocar extensiones de alto nivel ya existentes.

## Pruebas obligatorias

- Estado activo con `id_tarea_workflow`: retorna la ruta efectiva de `INICIO_TAREAS_WORKFLOW`.
- Estado activo sin tarea: retorna `idRutaWorkflow = null` y la ruta configurada, si existe.
- Ruta efectiva distinta de la configurada: retorna ambas sin intercambiarlas.
- Tarea existente sin ruta: retorna ruta efectiva `null`, sin fallback silencioso.
- Claim `defaulaliaswf` ausente o invalido cuando hay tarea: comportamiento controlado, sanitizado y trazable.
- Sin estado activo: conserva `contextoDocumental = null`.
- Repository, service, controller, contrato OpenAPI y DI.
- Build de los repositorios impactados y de la API.
- Pruebas unitarias, de contrato y E2E en `Tools/e2e-agent/` cuando exista ambiente viable; si no aplica, documentar justificacion formal verificable.

## Documentacion tecnica requerida

El nuevo ticket debe crear su propia evidencia en:

```txt
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/Radicacion/Tramite/Core/SCRUM-XXX-correccion-estado-activo-ruta-workflow/
```

Incluir como minimo:

```txt
01-Resumen.md
02-Cambios-Tecnicos.md
04-Funciones.md
05-Contratos-Api.md
05-Pruebas.md
06-Documento-Tecnico-Frontend.md
07-Observabilidad.md
08-Despliegue-Y-Rollback.md
09-Riesgos-Y-Compatibilidad.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md
```

Documentar funciones, parametros, retorno, errores, aliases y fuentes de datos. Referenciar `SCRUM-319` como antecedente, sin reescribir su historia.

## DI obligatoria

Registrar contratos nuevos mediante extension method modular en `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`. `Program.cs` solo puede invocar una extension de alto nivel: `builder.Services.Add<Modulo>(builder.Configuration)`; no registrar servicios individuales directamente en `Program.cs`.

## ENTREGABLE FINAL

Entregar codigo por capa, DI modular, contrato API actualizado, documentacion tecnica completa, resultados de build/pruebas y riesgos residuales. Confirmar que la ruta efectiva viene de la tarea Workflow, que la ruta configurada no la suplanta y que no se agrego acoplamiento de Radicacion con Tipologias Documentales.

## Criterios de aceptacion

- El endpoint devuelve la ruta Workflow efectiva cuando existe tarea.
- La ruta configurada y la efectiva no se confunden.
- No hay dependencia de Radicacion sobre Tipologias Documentales.
- No se crean tareas ni se cambian estados durante la consulta.
- Todos los accesos a datos conservan alias correcto y parametros seguros.
- El contrato nuevo es compatible con consumidores existentes.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-365-correcion-estado-id-ruta.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: DocuArchiCore

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | none | DTO build passes |
| 2 | MiApp.Models | implementation | repo_build | MiApp.DTOs merged | Model build passes |
| 3 | MiApp.Repository | implementation | repo_build | MiApp.Models merged | Repository tests pass |
| 4 | MiApp.Services | implementation | repo_build | MiApp.Repository merged | Service tests pass |
| 5 | DocuArchi.Api | implementation | architecture_guard | MiApp.Services merged | Controller and DI tests pass |
| 6 | DocuArchiCore | final_integration | full_reconstruct | component PRs merged | Full reconstruction passes |

## Decision: canonical workflow route resolution

`ra_rad_estados_modulo_radicacion.id_tarea_workflow` identifies the executing task. When it is positive, the effective route MUST be obtained from `INICIO_TAREAS_WORKFLOW.Rutas_Workflow_id_Ruta` with the server-resolved `defaulaliaswf` alias. `tipo_doc_entrante.id_ruta` is exposed separately as configured route metadata and MUST NOT replace an unresolved effective route.

The lookup is implemented as a neutral Workflow capability in Repository and Services. Radicacion MUST depend on its service interface, not on a Gestor Documental/Tipologias repository.
