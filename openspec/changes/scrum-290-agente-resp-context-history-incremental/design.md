## Context

- Jira issue key: SCRUM-290
- Jira summary: AGENTE-RESP-CONTEXT-HISTORY-INCREMENTAL
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-290

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

# Prompt 04 - Indexacion incremental continua del contexto historico

## ROL ESPERADO

Actua como arquitecto senior .NET/C# especializado en workers incrementales, consistencia eventual, checkpoints y observabilidad.

## CONTEXTO

El backfill inicial no es suficiente porque `ra_respuesta_radicado` sigue creciendo. El sistema debe alimentar continuamente el contexto historico.

Actualmente no se confirma una fecha confiable de modificacion en `ra_respuesta_radicado`. Se requiere implementar o preparar soporte para una marca de modificacion.

Campo recomendado:

- `UPDATED_AT`
- o `FECHA_ACTUALIZACION_CONTEXTO`

Fallback inicial:

- `ID_RESPUESTA_RADICADO > ultimo_id_procesado`
- reconciliacion periodica de registros antiguos.

Precision arquitectonica:

Sin `UPDATED_AT` o `FECHA_ACTUALIZACION_CONTEXTO`, el proceso no debe presentarse como incrementalidad completa. En esa fase solo detecta inserciones nuevas por ID y cambios antiguos mediante reconciliacion programada.

## OBJETIVO

Implementar la estrategia incremental:

- detectar nuevos registros;
- detectar cambios solo cuando exista campo confiable de actualizacion;
- procesar anexos/documentos nuevos;
- actualizar read model;
- reconciliar registros antiguos.
- soportar disparo por worker/job y, si se aprueba, por APIs administrativas internas de reindexacion, reconciliacion y reintentos.

## RESTRICCIONES CRITICAS

- No depender exclusivamente de `TRAMITE_DOCUMENTO`.
- No hacer scans completos frecuentes.
- No bloquear escritura operativa.
- No reprocesar documentos sin cambios.
- No borrar contexto antiguo sin politica de retencion.
- No asumir que todos los cambios llegan por el mismo flujo.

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

Services:

- `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Incremental/`

Repository:

- `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/`

SQL:

- scripts para campo de modificacion si se aprueba.

API operativa administrativa:

- No crear tool del agente para indexacion.
- No mezclar estas operaciones con `POST api/GestionCorrespondencia/respuestas/contexto-historico`, que es solo consulta.
- Si se habilita control HTTP, implementar segun el prompt `09-api-operativa-indexacion-contexto-historico.md`.
- Endpoints administrativos esperados:

```text
POST api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/reindexar
POST api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/reconciliar
POST api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/reintentar-fallidos
GET  api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/estado
```

- El controller administrativo debe estar en `DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/`, usar `[ApiController]`, `[Authorize]`, `AppResponses<T>`, Swagger/OpenAPI, no SQL, no acceso directo a repositorios y delegar a service/use case.

Repository:

- Usar `IDapperCrudEngine`, `DapperCrudEngine` y `QueryOptions`.
- Toda consulta debe ser parametrizada.
- No introducir Entity Framework.

## FLUJO OFICIAL

```text
IncrementalWorker
  -> lee checkpoint
  -> busca nuevos por ID si no existe UPDATED_AT
  -> busca nuevos/modificados por UPDATED_AT cuando el campo exista
  -> procesa lote
  -> guarda read model
  -> registra evento
  -> actualiza checkpoint

ReconciliationWorker
  -> toma ventana antigua
  -> recalcula hash/fuente
  -> actualiza si cambio
```

## REQUERIMIENTO DE CAMPO DE MODIFICACION

Si se implementa:

- agregar campo `UPDATED_AT` o `FECHA_ACTUALIZACION_CONTEXTO`.
- debe actualizarse cuando cambien:
  - estado;
  - aprobacion;
  - fecha respuesta;
  - documento respuesta;
  - anexos asociados;
  - metadata que afecte contexto.

Si no se implementa:

- usar checkpoint por `ID_RESPUESTA_RADICADO`.
- ejecutar reconciliacion programada.
- marcar esta modalidad como `by_id_plus_reconciliation`, no como incrementalidad completa por modificacion.

## OBSERVABILIDAD OBLIGATORIA

Logs:

- `requestId` o `correlationId`.
- checkpoint anterior/nuevo.
- modo: `by_id`, `by_updated_at`, `reconciliation`.
- capacidad: `insert_only`, `updated_at_incremental`, `reconciliation`.
- cantidad detectada.
- cantidad actualizada.
- cantidad omitida por hash igual.
- errores por etapa.
- `durationMs`.
- `errorCode`.
- `metaStatus`.

No loguear:

- contenido documental.
- paths fisicos.
- tokens.
- passwords.
- connection strings.
- SQL sensible.

Metricas sugeridas:

- lag incremental.
- registros pendientes.
- documentos pendientes.
- errores por tipo.

## PRUEBAS OBLIGATORIAS

Unit tests:

- detecta nuevos por ID.
- detecta actualizados por fecha si existe.
- no promete deteccion de modificaciones sin `UPDATED_AT`.
- no reprocesa hash igual.
- procesa cambios de anexos.
- reconciliacion detecta cambio antiguo.
- checkpoint no avanza si falla lote completo.

Integration tests:

- tabla fuente + read model con casos incremental.

Pruebas de impacto obligatorias:

- Ejecutar `dotnet build` del proyecto/solucion impactada.
- Ejecutar pruebas unitarias relacionadas.
- Ejecutar prueba focal de indexacion incremental.
- Ejecutar prueba focal de repositorios con `DapperCrudEngine` y `QueryOptions`.
- Si algun test existente falla por causa no relacionada, reportarlo con evidencia.

## E2E

En `Tools/e2e-agent`:

- ejecutar backfill inicial.
- insertar/simular nueva respuesta.
- ejecutar incremental.
- verificar contexto actualizado.
- simular cambio antiguo.
- ejecutar reconciliacion.
- verificar actualizacion.

## DOCUMENTACION TECNICA OBLIGATORIA

Ubicar documentacion existente, actualizar documentacion existente y solicitar ruta al usuario si no se encuentra la documentacion canonica.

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
- `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/Indexacion-Incremental-Contexto-Respuestas.md`

Incluir:

- estrategia por ID.
- estrategia por fecha.
- reconciliacion.
- limites.
- riesgos.
- plan de migracion para campo `UPDATED_AT`.
- Swagger/OpenAPI esperado solo si se habilita API administrativa.
- funciones, parametros, retorno y errores.
- impacto en API/tool calling.

## CRITERIOS DE ACEPTACION

- Existe estrategia incremental para alimentar el contexto historico despues del backfill.
- El proceso detecta nuevos registros por `ID_RESPUESTA_RADICADO` en fase inicial.
- El proceso declara explicitamente que, sin `UPDATED_AT`, no detecta todos los cambios antiguos salvo por reconciliacion.
- El proceso soporta deteccion real de modificaciones por `UPDATED_AT` o `FECHA_ACTUALIZACION_CONTEXTO` solo cuando el campo sea aprobado e implementado.
- Existe reconciliacion periodica para cubrir cambios antiguos o fuentes sin fecha confiable.
- No se hacen scans completos frecuentes sobre `ra_respuesta_radicado`.
- No se bloquea la escritura operativa.
- No se reprocesan documentos cuando el hash/fuente no cambia.
- Los checkpoints evitan duplicados y permiten reintentos.
- Los repositorios usan `IDapperCrudEngine`, `DapperCrudEngine` y `QueryOptions`.
- Las consultas quedan parametrizadas y no se introduce Entity Framework.
- Si se crea API administrativa, mantiene `[ApiController]`, `[Authorize]`, `AppResponses<T>`, Swagger/OpenAPI, no SQL, no acceso directo a repositorios y delegar a service/use case.
- La observabilidad incluye `requestId`/`correlationId`, `durationMs`, `errorCode` y `metaStatus`.
- Los logs no exponen contenido documental, paths fisicos, tokens, passwords, connection strings ni SQL sensible.
- Pasan build, unit tests, prueba focal y E2E.

## ENTREGABLE FINAL

Entregar:

- Archivos creados/modificados.
- Resumen de estrategia incremental.
- Resumen de checkpoint y reconciliacion.
- Resultado de `dotnet build`.
- Resultado de pruebas unitarias, focales y E2E.
- Ruta de documentacion tecnica actualizada.
- Riesgos residuales.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-290-agente-resp-context-history-incremental.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: DocuArchiCore PR #383

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Models | implementation | repo_build | n/a | required |
| 2 | MiApp.Repository | implementation | repo_build | MiApp.Models | required |
| 3 | MiApp.Services | implementation | repo_build | MiApp.Repository | required |
| 4 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Models, MiApp.Repository, MiApp.Services | required |
