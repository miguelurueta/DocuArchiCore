## Context

- Jira issue key: SCRUM-288
- Jira summary: AGENTE-RESP-CONTEXT-HISTORY-PERSISTENCIA
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-288

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

# Prompt 02 - Persistencia y read model del contexto historico

## ROL ESPERADO

Actua como arquitecto senior .NET/C#, especialista en persistencia MySQL/MariaDB y diseno de componentes para IA generativa. Debes respetar la arquitectura multi-repo DocuArchiCore, DocuArchi.Api, MiApp.Services, MiApp.Repository, MiApp.DTOs y MiApp.Models.

## CONTEXTO

El componente de contexto historico necesita consultar rapidamente contexto ya preparado. La tabla fuente `ra_respuesta_radicado` tiene aproximadamente 500.000 registros y sigue creciendo. No es aceptable que la API online recorra todo el historico ni lea documentos masivamente.

Se requiere un read model/cache propio para contexto historico.

## OBJETIVO

Implementar la persistencia base del read model:

- `ra_context_history_context_index`
- `ra_context_history_document_index`
- `ra_context_history_document_fragment`
- `ra_context_history_context_events`
- `ra_context_history_index_operation`
- `ra_context_history_context_checkpoint`

Crear modelos/DTOs internos si aplica, repositorios de lectura/escritura y scripts SQL de instalacion.

## RESTRICCIONES CRITICAS

- No modificar datos fuente salvo que se implemente explicitamente campo de modificacion en una tarea separada.
- No almacenar bytes de documentos.
- No almacenar paths fisicos.
- No almacenar secretos.
- No guardar decisiones finales ni respuestas generadas por IA en estas tablas.
- No usar claves unicas compuestas por columnas nullable como identidad principal.
- No usar Entity Framework.
- Usar patrones actuales del repo: `IDapperCrudEngine`, `QueryOptions`, repositorios.
- Toda consulta debe ser parametrizada.
- No SQL en controller/service.

## ESTRUCTURA AFECTADA

Rutas canonicas enterprise que deben respetarse:

- `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`
- `MiApp.DTOs/DTOs/<Dominio>/<Componente>/`
- `MiApp.Models/Models/<Dominio>/<Componente>/`
- `MiApp.Services/Service/<Dominio>/<Componente>/`
- `MiApp.Repository/Repositorio/<Dominio>/<Componente>/`
- `Tools/e2e-agent/`

Para este cambio:

- `<Dominio>`: `GestionCorrespondencia`
- `<Componente>`: `GestionRespuesta/AgentContext`

Repository:

- `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/`

Models:

- `MiApp.Models/Models/GestionCorrespondencia/AgentContext/`

Docs/SQL:

- `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/Sql/`

Tests:

- `DocuArchiCore/tests/TramiteDiasVencimiento.Tests/`

Aunque este prompt se concentra en persistencia, debe mantener compatibilidad con el contrato API definido en:

- `DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/RespuestaHistoricalContextController.cs`

Ese controller, cuando sea implementado o actualizado por tareas dependientes, debe conservar:

- `[ApiController]`
- `[Authorize]`
- `AppResponses<T>`
- Swagger/OpenAPI
- sin SQL
- sin acceso directo a repositorios
- delegacion a service/use case

## RUTA ESPERADA DE NUEVOS REPOSITORIOS

- `IRespuestaHistoricalContextIndexRepository`
- `RespuestaHistoricalContextIndexRepository`
- `IRespuestaHistoricalDocumentIndexRepository`
- `RespuestaHistoricalDocumentIndexRepository`
- `IRespuestaHistoricalContextEventRepository`
- `RespuestaHistoricalContextEventRepository`
- `IRespuestaHistoricalIndexOperationRepository`
- `RespuestaHistoricalIndexOperationRepository`

## FLUJO OFICIAL

```text
Worker / Service
  -> Repository write
     -> ra_context_history_context_index
     -> ra_context_history_document_index
     -> ra_context_history_context_events
     -> ra_context_history_index_operation
     -> ra_context_history_context_checkpoint

API Contexto
  -> Repository read
     -> read model
```

## REQUERIMIENTO DE TABLAS

Usar el archivo SQL:

- `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/Sql/estructura-tablas-contexto-historico-respuestas.sql`

Validar que tenga indices para:

- `stable_source_id`
- `tramite_documento`
- `radicado`
- `id_tarea_wf`
- `id_respuesta_radicado`
- `context_status`
- `indexed_at`
- `source_updated_at`
- `content_hash`
- `extraction_status`
- `operation_id`
- `operation_type`
- `operation_status`
- `request_id`

Reglas obligatorias de operacion:

- `ra_context_history_index_operation.operation_id` debe ser no nullable y unico.
- `ra_context_history_index_operation` agrupa una ejecucion administrativa completa: `backfill`, `reindex`, `reconciliation`, `retry_failed` o `status`.
- `ra_context_history_context_events.operation_id` debe permitir relacionar eventos detallados con la ejecucion operativa.
- `dry_run=true` no debe avanzar checkpoints ni modificar read model.
- `force=true` exige `reason`.
- No guardar texto documental completo, paths, bytes ni URLs temporales en `payload_json`.

Reglas obligatorias de identidad:

- `ra_context_history_document_index.stable_source_id` debe ser no nullable y unico.
- El `stable_source_id` debe ser deterministico:
  - `historico:principal:{idRespuestaRadicado}:{gabinete}:{idDocumento}`
  - `historico:anexo:{idRespuestaRadicado}:{idAnexoRespuesta}:{gabinete}:{idDocumento}`
- No depender de `UNIQUE(source_type, id_respuesta_radicado, id_anexo_respuesta, id_documento, gabinete)` porque MySQL/MariaDB permite duplicados cuando `id_anexo_respuesta` es `NULL`.
- Si se persisten fragmentos, cada fragmento debe tener `fragment_id` estable para citacion y auditoria.

## OBSERVABILIDAD OBLIGATORIA

Logs:

- insercion/actualizacion por tabla.
- conteo de filas afectadas.
- `durationMs`.
- errores por constraint.
- hash usado para evitar reproceso.
- `requestId` o `correlationId`.
- `errorCode`.
- `metaStatus`.

No loguear:

- texto completo.
- contenido documental.
- paths fisicos.
- tokens.
- passwords.
- connection strings.
- SQL sensible.

## PRUEBAS OBLIGATORIAS

Unit tests repository:

- inserta contexto.
- actualiza contexto existente por clave unica.
- consulta por `tramiteDocumento + radicado`.
- consulta por `idTareaWf`.
- consulta por `idRespuestaRadicado`.
- no retorna documentos con `extraction_status=failed` salvo que se pida explicitamente.

Integration tests si el repo ya tiene patron:

- validar scripts SQL contra MySQL/Testcontainers si aplica.
- validar indices/constraints minimos.

Pruebas de impacto obligatorias:

- Ejecutar `dotnet build` del proyecto/solucion impactada.
- Ejecutar pruebas unitarias relacionadas.
- Ejecutar prueba focal de repositorios/read model.
- Si algun test existente falla por causa no relacionada, reportarlo claramente con evidencia.

## E2E

Crear o extender una prueba E2E/smoke en:

- `Tools/e2e-agent/`

Escenario minimo:

- preparar dataset controlado del read model.
- insertar contexto historico.
- insertar documentos indexados.
- insertar fragmentos historicos con `fragment_id`.
- consultar por `idRespuestaRadicado` o `idTareaWf`.
- validar que no se exponen bytes ni paths fisicos.
- validar que el resultado queda listo para consumo por la API de contexto.

## DOCUMENTACION TECNICA OBLIGATORIA

Ubicar documentacion existente, actualizar documentacion existente y solicitar ruta al usuario si no se encuentra la documentacion canonica.

Actualizar:

- `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/Diseno-Componente-Contexto-Historico-Respuestas-IA.md`

Crear:

- `Docs/<Dominio>/<Componente>/ContextoHistorico/SCRUM-000-resumen-del-asunto/01-Resumen.md`
- `Docs/<Dominio>/<Componente>/ContextoHistorico/SCRUM-000-resumen-del-asunto/02-Cambios-Tecnicos.md`
- `Docs/<Dominio>/<Componente>/ContextoHistorico/SCRUM-000-resumen-del-asunto/05-Pruebas.md`
- `Docs/<Dominio>/<Componente>/ContextoHistorico/SCRUM-000-resumen-del-asunto/05-Contratos-Api.md`
- `Docs/<Dominio>/<Componente>/ContextoHistorico/SCRUM-000-resumen-del-asunto/06-Documento-Tecnico-Frontend.md`
- `Docs/<Dominio>/<Componente>/ContextoHistorico/SCRUM-000-resumen-del-asunto/Diagramas/01-Casos-De-Uso.md`
- `Docs/<Dominio>/<Componente>/ContextoHistorico/SCRUM-000-resumen-del-asunto/Diagramas/02-Secuencia.md`
- `Docs/<Dominio>/<Componente>/ContextoHistorico/SCRUM-000-resumen-del-asunto/Diagramas/03-Estados.md`
- `Docs/<Dominio>/<Componente>/ContextoHistorico/SCRUM-000-resumen-del-asunto/Diagramas/04-Clases.md`
- `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/Persistencia-ReadModel-Contexto-Historico.md`

Debe explicar:

- por que existe read model.
- claves.
- `stable_source_id` y `fragment_id`.
- indices.
- estrategia de crecimiento.
- estrategia de limpieza/retencion.
- no almacenar bytes ni paths fisicos.
- Swagger/OpenAPI esperado por el contrato consumidor.
- funciones, parametros, retorno y errores de repositorios.
- impacto en frontend/tool calling.

## CRITERIOS DE ACEPTACION

- Existen estructuras de persistencia para contexto, documentos y eventos.
- Las tablas tienen claves, constraints e indices para consultas por `tramite_documento`, `radicado`, `id_tarea_wf`, `id_respuesta_radicado`, `context_status`, `indexed_at`, `source_updated_at`, `content_hash` y `extraction_status`.
- Los repositorios usan `IDapperCrudEngine`, `DapperCrudEngine` y `QueryOptions`.
- No se introduce Entity Framework.
- No existe SQL concatenado.
- No se almacenan bytes documentales, paths fisicos, secretos ni respuestas generadas por IA.
- Las claves estables no nullable evitan duplicados por columnas nullable en MySQL/MariaDB.
- El read model permite citacion por fuente y fragmento.
- El read model soporta crecimiento de `ra_respuesta_radicado` sin obligar a escanear 500.000 registros en tiempo online.
- La documentacion tecnica canonica queda actualizada.
- El contrato de integracion API preserva `[ApiController]`, `[Authorize]`, `AppResponses<T>` y Swagger/OpenAPI.
- Pasan build, unit tests, prueba focal y E2E/smoke definido.

## ENTREGABLE FINAL

Entregar:

- Archivos SQL creados/modificados.
- Repositorios/modelos creados o ajustados.
- Resumen de indices y constraints.
- Resumen de estrategia de crecimiento y retencion.
- Resultado de `dotnet build`.
- Resultado de pruebas unitarias, focales y E2E/smoke.
- Ruta de documentacion tecnica actualizada.
- Riesgos residuales.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-288-agente-resp-context-history-persistencia.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: https://github.com/miguelurueta/DocuArchiCore/pull/381

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Models | implementation | repo_build | n/a | required |
| 2 | MiApp.Repository | implementation | repo_build | MiApp.Models | required |
| 3 | DocuArchi.Api | implementation | repo_build | MiApp.Repository | required |
| 4 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Models, MiApp.Repository, DocuArchi.Api | required |
