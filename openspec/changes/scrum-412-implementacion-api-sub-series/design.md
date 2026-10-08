## Context

SCRUM-412 cierra el contrato frontend de subseries y edición de expedientes. Series ya sigue `Controller → QueryService → Repository`; subseries solo se usa internamente para retención. El esquema contiene las columnas requeridas y el legacy carga subseries por serie sin API pública.

Referencias: `openspec/context/multi-repo-context.md`, `openspec/context/OPSXJ_BACKEND_RULES.md`, `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md` y `Docs/Architecture/Expediente/PROMPT-11-BE-SUBSERIES-Y-CIERRE-CONTRATO-FRONTEND.md`.

## Goals / Non-Goals

**Goals:** catálogo dependiente con alcance; responsable seguro en edición; visibilidad uniforme; pruebas, observabilidad y documentación consumible.

**Non-Goals:** no crear `/api/trd/*`, migraciones, columnas o modelos; no hacer `idSubSerie` obligatorio; no incluir catálogos masivos; no exponer retención/disposición/tipologías; no cambiar el alcance de responsables sin evidencia.

## Decisions

### D-01 Extender el vertical existente
Se extenderán controller, `IInstrumentoArchivisticoQueryService`, query service, `IInstrumentoArchivisticoRepository` y repository. El DTO irá en `InstrumentoArchivisticoSerieDtos.cs`. No se requieren registros DI nuevos.

### D-02 Validación en dos niveles
El servicio resolverá scope y visibilidad del instrumento. El repositorio validará la serie por instrumento y áreas autorizadas antes de listar subseries por `idSerie` e `idInstrumento`. Relación/área inválida produce el mismo 404.

### D-03 Código y estado
El legacy distingue `Estado_SubSerie` (activación) de `Estado_Publico_Sub_Serie` (publicación). `codigoSubSerie` usa `Codigo_Arbitrario` no vacío y `Consecutivo_Subserie` como fallback. `seleccionable` requiere ambos estados en 1; los no seleccionables pueden listarse para conservar trazabilidad.

La lista de subseries se ordena por `Nombre_Subserie ASC` y usa `Id_SubSeries ASC` como desempate estable.

### D-04 Responsable inequívoco
El esquema actual de `expediente_archivo` conserva nombre e identificación, no ID. `GetForEditAsync` consultará `remit_dest_interno` por `IDENTIFICACION` y `Estado_Usuario=1`, límite 2. Solo una coincidencia asigna ID; cero o varias dejan null. `DefaultAlias` delimita tenant.

### D-05 Scope dependiente y responsables
Ciclos y retención reutilizarán `IInstrumentoArchivisticoScopePolicy` e `IInstrumentoArchivisticoRepository` antes de leer configuración. Responsables permanece tenant-wide por demanda: legacy y repositorio actual consultan usuarios del alias sin autoridad de área del frontend.

### D-06 Errores y telemetría
Se añaden `INSTRUMENTO_SERIE_ID_INVALID`, `INSTRUMENTO_SERIE_NOT_FOUND` e `INSTRUMENTO_SUBSERIES_LIST_FAILED`. El controller usa el resolvedor HTTP/factory existentes y registra requestId, usuarioId, IDs, etapa, duración, cantidad, código y HTTP.

### D-07 Topología multi-repo
Estrategia `multi_repo_compatible_sequence`, plantilla `dto-service-api-core`: DTO → Repository → Services → API → coordinador/documentación. `MiApp.Models` no cambia. El PR final exige reconstrucción completa.

### D-08 Validación
Se cubrirán repository/query/controller/error/serialización/DI/OpenAPI y E2E con IDs descubiertos. Si el ambiente real falta, se documentará bloqueo reproducible; mocks no sustituyen E2E.

## Risks / Trade-offs

- La regla combinada de estados es más restrictiva que el dropdown legacy, que no filtraba estados; evita seleccionar registros desactivados.
- Identificaciones históricas duplicadas dejan `idResponsable:null`; es preferible a una asociación incorrecta.
- Ciclos/retención suman lecturas de seguridad antes del cálculo.

## Migration Plan

Sin migración de datos. Publicar DTO → Repository → Services → API. Rollback en orden inverso; las ampliaciones son compatibles y el endpoint es nuevo.

## PR Composition Strategy

Strategy: `multi_repo_compatible_sequence`

Topology template: `dto-service-api-core`

Final integration PR: `DocuArchi.Api`

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | none | serialization tests |
| 2 | MiApp.Repository | implementation | repo_build | none | repository tests |
| 3 | MiApp.Services | implementation | repo_build | none | service tests |
| 4 | DocuArchi.Api | final_integration | full_reconstruct | none | build, contract, DI, Swagger, E2E evidence |
| 5 | DocuArchiCore | coordinator | architecture_guard | none | OpenSpec, docs and review |

## Open Questions

No hay decisión funcional bloqueante. La disponibilidad del ambiente E2E se comprobará en validación.
