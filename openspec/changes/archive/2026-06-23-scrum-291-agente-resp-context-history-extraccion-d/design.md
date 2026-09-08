## Context

- Jira issue key: SCRUM-291
- Jira summary: AGENTE-RESP-CONTEXT-HISTORY-EXTRACCION-DOCUMENTAL
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-291

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

# Prompt 05 - Extraccion documental para contexto historico

## ROL ESPERADO

Actua como arquitecto senior .NET/C# especializado en procesamiento documental, extraccion de texto, seguridad de archivos y aplicaciones de IA generativa.

## CONTEXTO

El componente de contexto historico debe alimentar evidencia documental. Los documentos pueden venir de:

- documento principal de respuesta: `ID_IMAGEN_RESPUESTA` en gabinete `IMP03GESTIONTMP`;
- anexos de respuesta: `ra_anexos_respuesta`;
- documentos de solicitud usando funciones existentes.

La extraccion no debe ocurrir masivamente en la API online.

## OBJETIVO

Implementar un servicio de extraccion documental controlado para worker/indexacion:

- resolver archivo fisico mediante abstraccion interna;
- extraer texto cuando sea posible;
- fragmentar;
- calcular hash;
- guardar resultado en `ra_context_history_document_index`;
- manejar errores por documento sin detener lote.

## RESTRICCIONES CRITICAS

- No devolver bytes.
- No guardar paths fisicos en read model publico.
- No guardar URLs temporales de visualizacion.
- No extraer archivos gigantes sin limite.
- No bloquear API online.
- No OCR en esta fase salvo decision explicita.
- No agregar dependencias externas pesadas sin aprobacion.
- Sanitizar nombres/gabinetes.
- No registrar texto completo en logs.
- No depender del contrato publico de `VisualizacionDocumentoService`; reutilizar solo repositorios internos de ubicacion/rutas cuando aplique.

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

- `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/`

Repository:

- `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/`

DTO/Models:

- `MiApp.Models/Models/GestionCorrespondencia/AgentContext/ContextoHistorico/`

API/Tool administrativo:

- No crear endpoint publico salvo autorizacion explicita.
- Si se crea controller administrativo en tarea separada, debe estar en `DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/`, usar `[ApiController]`, `[Authorize]`, `AppResponses<T>`, Swagger/OpenAPI, no SQL, no acceso directo a repositorios y delegar a service/use case.
- Los errores expuestos por API deben usar `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory` y `Sanitizacion`.
- Todo error funcional debe incluir `requestId`, `Code` y `UserMessage`.

Repository:

- Usar `IDapperCrudEngine`, `DapperCrudEngine` y `QueryOptions`.
- Toda consulta debe ser parametrizada.
- No introducir Entity Framework.

## FLUJO OFICIAL

```text
DocumentExtractionService
  -> recibe referencia documental
  -> resuelve ubicacion con repositorios internos existentes
  -> valida tipo/tamano
  -> extrae texto
  -> divide en fragmentos
  -> calcula hash
  -> persiste estado ready|failed|unsupported|pending
```

Tipos iniciales:

- PDF si ya existe libreria o capacidad local.
- TXT.
- DOCX solo si hay dependencia existente.
- Imagen/TIF queda `pending_ocr` o `unsupported` si no hay OCR.

Persistencia de fragmentos:

- Si existe tabla `ra_context_history_document_fragment`, guardar fragmentos alli con `fragment_id` estable.
- Si se usa `fragments_json` como MVP, debe mantenerse limitado, sanitizado y con IDs de fragmento trazables.
- `extracted_text` completo solo puede guardarse si esta limitado, sanitizado y clasificado como campo interno; el contrato de API no debe devolver texto completo.

## OBSERVABILIDAD OBLIGATORIA

Logs por documento:

- `requestId` o `correlationId`
- `usuarioId` si existe contexto autenticado
- `documentSourceType`
- `idRespuestaRadicado`
- `idDocumento`
- `gabinete`
- extension
- estado extraccion
- cantidad fragmentos
- `stableSourceId`
- `fragmentId` cuando aplique
- `durationMs`
- `errorCode`
- `metaStatus`

No loguear:

- tokens.
- passwords.
- connection strings.
- contenido documental.
- SQL sensible.
- texto extraido completo.
- path fisico.
- bytes.

## PRUEBAS OBLIGATORIAS

Unit tests:

- documento inexistente -> `failed`.
- extension no soportada -> `unsupported`.
- texto grande -> fragmenta y limita.
- genera `fragment_id` estable.
- hash igual -> no reprocesa.
- error de lector -> no rompe lote.

Integration tests:

- archivo TXT real.
- PDF real solo si el repo ya soporta lectura.

Pruebas de impacto obligatorias:

- Ejecutar `dotnet build` del proyecto/solucion impactada.
- Ejecutar pruebas unitarias relacionadas.
- Ejecutar prueba focal de extraccion documental.
- Ejecutar prueba focal de persistencia con `DapperCrudEngine` y `QueryOptions`.
- Si algun test existente falla por causa no relacionada, reportarlo con evidencia.

## E2E

En `Tools/e2e-agent`:

- documento simulado con texto.
- ejecutar extraccion.
- verificar fragmentos y resumen.
- verificar que la API de contexto no devuelve path fisico.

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
- `Docs/GestionCorrespondencia/Respuestas/AgentContext/ContextoHistorico/Extraccion-Documental-Contexto-Historico.md`

Debe incluir:

- formatos soportados.
- limites.
- estados.
- estrategia de hash.
- seguridad.
- futuras extensiones OCR.
- Swagger/OpenAPI esperado solo si se habilita API administrativa.
- funciones, parametros, retorno y errores.
- impacto en API/tool calling.

## CRITERIOS DE ACEPTACION

- Existe servicio de extraccion documental controlado para workers/indexacion.
- La extraccion no ocurre masivamente dentro de la API online.
- Se resuelve el documento principal de respuesta desde `ID_IMAGEN_RESPUESTA` y gabinete `IMP03GESTIONTMP`.
- Se soportan anexos de respuesta y documentos de solicitud mediante funciones existentes.
- No se devuelven bytes.
- No se guardan paths fisicos en el read model publico.
- Se aplican limites de tamano, formatos y fragmentos.
- Los fragmentos quedan trazables con `fragment_id`.
- Los errores por documento no detienen el lote completo.
- Se calcula hash para evitar reproceso innecesario.
- Los estados `ready`, `failed`, `unsupported`, `pending` y `pending_ocr` quedan definidos.
- Los repositorios usan `IDapperCrudEngine`, `DapperCrudEngine` y `QueryOptions`.
- Las consultas quedan parametrizadas y no se introduce Entity Framework.
- Si se crea API administrativa, mantiene `[ApiController]`, `[Authorize]`, `AppResponses<T>`, Swagger/OpenAPI, no SQL, no acceso directo a repositorios y delegar a service/use case.
- Los errores usan `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory`, `Sanitizacion`, `requestId`, `Code` y `UserMessage`.
- La observabilidad incluye `requestId`, `usuarioId`, `durationMs`, `errorCode` y `metaStatus`.
- Los logs no exponen tokens, passwords, connection strings, contenido documental, SQL sensible, texto extraido completo, path fisico ni bytes.
- Pasan build, unit tests, prueba focal y E2E.

## ENTREGABLE FINAL

Entregar:

- Archivos creados/modificados.
- Formatos soportados y limites aplicados.
- Estados de extraccion y manejo de errores.
- Resultado de `dotnet build`.
- Resultado de pruebas unitarias, focales y E2E.
- Ruta de documentacion tecnica actualizada.
- Riesgos residuales.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-291-agente-resp-context-history-extraccion-d.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: https://github.com/miguelurueta/DocuArchiCore/pull/384

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Models | implementation | full_reconstruct | none | https://github.com/miguelurueta/MiApp.Models/pull/86 merged |
| 2 | MiApp.Repository | implementation | full_reconstruct | MiApp.Models | https://github.com/miguelurueta/MiApp.Repository/pull/113 merged |
| 3 | MiApp.Services | implementation | full_reconstruct | MiApp.Models, MiApp.Repository | https://github.com/miguelurueta/MiApp.Services/pull/195 merged |
| 4 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Models, MiApp.Repository, MiApp.Services | https://github.com/miguelurueta/DocuArchiCore/pull/384 merged |
