## Context

- Jira issue key: SCRUM-289
- Jira summary: AGENTE-RESP-CONTEXT-HISTORY-BACKFIL
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-289

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

# Prompt 03 - Backfill historico del contexto de respuestas

## ROL ESPERADO

Actua como arquitecto senior .NET/C# especializado en procesos batch, indexacion documental y aplicaciones de IA generativa. Debes implementar un proceso seguro, reentrante y observable.

## CONTEXTO

`ra_respuesta_radicado` tiene aproximadamente 500.000 registros y sigue creciendo. El componente requiere un backfill inicial para poblar el read model sin bloquear APIs.

Reglas funcionales:

- `TRAMITE_DOCUMENTO` agrupa por tipo de tramite.
- `FECHA_RESPUESTA != NULL` identifica respuestas efectivas.
- Respuestas efectivas tienen documento de respuesta.
- Documento de respuesta se resuelve con `ID_IMAGEN_RESPUESTA` sobre gabinete `IMP03GESTIONTMP` por `ID`.

Funciones reutilizables:

- `IReemplazoPdfDocumentLocationRepository.GetLocationByIdAsync("IMP03GESTIONTMP", idImagenRespuesta, alias)`
- `SolicitaDocumentosAdjuntosRespuestaRadicadoRepository`
- `ListaDocumentosRadicadosRepository.SolicitaDocumentosRelacionadosAsync(...)` si aplica para documentos de solicitud.

## OBJETIVO

Crear un worker/proceso de backfill inicial que:

- lea respuestas por lotes;
- identifique respuestas efectivas;
- ubique documentos principales;
- ubique anexos;
- cree/actualice registros del read model;
- cree `stable_source_id` deterministico para documento principal y anexos;
- cree `fragment_id` estable si hay fragmentacion disponible;
- deje eventos/checkpoints;
- no extraiga OCR ni texto pesado salvo que ya exista extractor disponible y sea configurado.
- pueda ser disparado por worker/job y, si se aprueba, por API administrativa interna.

## RESTRICCIONES CRITICAS

- No ejecutar backfill dentro de una request HTTP.
- No leer todos los documentos en memoria.
- No bloquear tablas fuente.
- No reprocesar documentos si hash/fuente no cambio.
- No fallar todo el lote por un registro defectuoso.
- No devolver bytes ni guardar paths fisicos.
- No guardar URLs temporales de visualizacion.
- No crear dependencia fuerte con servicios HTTP internos.
- Reutilizar repositorios/servicios, no llamar endpoints REST internos.
- No depender del contrato publico de `VisualizacionDocumentoService`; reutilizar repositorios internos de ubicacion/rutas.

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

- `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Backfill/`

Repository:

- `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/`

Models:

- `MiApp.Models/Models/GestionCorrespondencia/AgentContext/ContextoHistorico/`

API operativa administrativa:

- no exponer el backfill como tool del agente.
- no ejecutar backfill desde `POST api/GestionCorrespondencia/respuestas/contexto-historico`.
- si se habilita control HTTP, usar el prompt `09-api-operativa-indexacion-contexto-historico.md`.
- endpoint administrativo esperado:

```text
POST api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/backfill
```

- el controller administrativo debe estar en `DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/`, usar `[ApiController]`, `[Authorize]`, `AppResponses<T>`, Swagger/OpenAPI, no SQL, no acceso directo a repositorios y delegar a service/use case.

Repository:

- Usar `IDapperCrudEngine`, `DapperCrudEngine` y `QueryOptions`.
- Toda consulta debe ser parametrizada.
- SQL parametrizado obligatorio.
- No introducir Entity Framework.

## RUTA ESPERADA

- `IRespuestaHistoricalBackfillService`
- `RespuestaHistoricalBackfillService`
- `RespuestaHistoricalBackfillOptions`
- `RespuestaHistoricalBackfillCheckpoint`

## FLUJO OFICIAL

```text
BackfillService
  -> lee checkpoint
  -> lee lote de ra_respuesta_radicado
  -> filtra/identifica FECHA_RESPUESTA != NULL
  -> resuelve documento principal con IMP03GESTIONTMP + ID_IMAGEN_RESPUESTA
  -> consulta anexos por IdRespuestaRadicado
  -> construye stable_source_id por documento
  -> guarda read model
  -> guarda eventos
  -> actualiza checkpoint
```

Reglas de identidad documental:

```text
documento principal:
  historico:principal:{idRespuestaRadicado}:{gabinete}:{idDocumento}

anexo:
  historico:anexo:{idRespuestaRadicado}:{idAnexoRespuesta}:{gabinete}:{idDocumento}
```

Estas claves son obligatorias para evitar duplicados y soportar trazabilidad/citacion posterior.

## OBSERVABILIDAD OBLIGATORIA

Logs por lote:

- `batchId`
- `fromId`
- `toId`
- `requestId` o `correlationId`
- cantidad leida
- cantidad indexada
- cantidad con error
- cantidad con documento principal
- cantidad con anexos
- `durationMs`
- `metaStatus`

Logs por error:

- `idRespuestaRadicado`
- `errorCode`
- etapa

No loguear:

- contenido documental.
- paths fisicos.
- tokens.
- passwords.
- connection strings.
- SQL sensible.

## PRUEBAS OBLIGATORIAS

Unit tests:

- procesa lote vacio.
- procesa respuesta sin `FECHA_RESPUESTA`.
- procesa respuesta con `FECHA_RESPUESTA` y `ID_IMAGEN_RESPUESTA`.
- usa gabinete `IMP03GESTIONTMP`.
- continua si un documento falla.
- actualiza checkpoint.
- construye `stable_source_id` esperado.
- no reprocesa si ya existe hash/fuente.

Integration tests:

- lectura controlada de `ra_respuesta_radicado` mock/DB test.
- persistencia en read model.

Pruebas de impacto obligatorias:

- Ejecutar `dotnet build` del proyecto/solucion impactada.
- Ejecutar pruebas unitarias relacionadas.
- Ejecutar prueba focal del backfill.
- Ejecutar prueba focal de repositorios con `DapperCrudEngine` y `QueryOptions`.
- Si algun test existente falla por causa no relacionada, reportarlo con evidencia.

## E2E

En `Tools/e2e-agent` crear flujo que simule:

- 3 respuestas historicas.
- 1 con documento.
- 1 con anexos.
- 1 sin respuesta efectiva.
- ejecutar backfill.
- consultar read model.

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
- `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/Backfill-Historico-Contexto-Respuestas.md`

Debe incluir:

- algoritmo.
- checkpoints.
- manejo de errores.
- funciones, parametros, retorno y errores.
- limites de lote.
- recuperacion/reintentos.
- regla `FECHA_RESPUESTA`.
- regla `IMP03GESTIONTMP`.
- Swagger/OpenAPI esperado solo si se habilita API administrativa.
- impacto esperado sobre API/tool calling.

## CRITERIOS DE ACEPTACION

- Existe servicio de backfill reentrante y observable.
- El backfill no se ejecuta dentro de una request HTTP.
- El backfill procesa por lotes y usa checkpoint.
- Solo considera respuestas efectivas con `FECHA_RESPUESTA != NULL`.
- El documento principal se resuelve con `ID_IMAGEN_RESPUESTA` contra gabinete `IMP03GESTIONTMP`.
- Los anexos se consultan reutilizando repositorios existentes.
- Cada documento historico queda persistido con `stable_source_id` no nullable.
- El proceso no lee todos los documentos en memoria.
- Un registro defectuoso no detiene todo el lote.
- No se guardan bytes documentales ni paths fisicos.
- Los repositorios usan `IDapperCrudEngine`, `DapperCrudEngine` y `QueryOptions`.
- Las consultas quedan parametrizadas y no se introduce Entity Framework.
- Si se crea API administrativa, mantiene `[ApiController]`, `[Authorize]`, `AppResponses<T>`, Swagger/OpenAPI, no SQL, no acceso directo a repositorios y delegar a service/use case.
- La observabilidad incluye `batchId`, `requestId`/`correlationId`, `durationMs`, `errorCode` y `metaStatus`.
- Los logs no exponen contenido documental, paths fisicos, tokens, passwords, connection strings ni SQL sensible.
- Pasan build, unit tests, prueba focal y E2E.

## ENTREGABLE FINAL

Entregar:

- Archivos creados/modificados.
- Resumen del algoritmo de backfill.
- Estrategia de checkpoint y reintentos.
- Resultado de `dotnet build`.
- Resultado de pruebas unitarias, focales y E2E.
- Ruta de documentacion tecnica actualizada.
- Riesgos residuales.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-289-agente-resp-context-history-backfil.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: DocuArchiCore PR #382

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Models | implementation | repo_build | n/a | required |
| 2 | MiApp.Repository | implementation | repo_build | MiApp.Models | required |
| 3 | MiApp.Services | implementation | repo_build | MiApp.Repository | required |
| 4 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Models, MiApp.Repository, MiApp.Services | required |
