# Prompt 14 - Politicas de chunking, calidad y limites de Contexto Historico

## ROL ESPERADO

Actua como arquitecto senior backend, especializado en procesamiento de texto, calidad de extraccion, limites operativos, seguridad de payloads y APIs administrativas.

## CONTEXTO

Contexto Historico aplica limites y politicas en varias capas: consulta del contexto, indexacion, backfill, reconciliacion, retry, extraccion documental, OCR, Office, fragmentacion y guardas de calidad. Algunos valores son configurables y otros estan hardcoded. Estos limites son administrativos porque controlan carga, calidad y alcance de procesamiento.

## OBJETIVO

Crear APIs administrativas para consultar y validar politicas efectivas de chunking, calidad y limites. La externalizacion/mutacion de limites hardcoded debe evaluarse explicitamente y no hacerse de forma implicita.

## ENDPOINTS PROPUESTOS

```text
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/politicas
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/politicas/chunking
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/politicas/calidad
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/politicas/limites
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/politicas/validacion
```

## POLITICAS A CUBRIR

Consulta de contexto:

- `DefaultMaxRespuestas`;
- `DefaultMaxDocumentos`;
- `MaxRespuestas`;
- `MaxDocumentos`;
- limites para busqueda solo por tramite.

Indexacion y operacion:

- `MaxBatchSize`;
- `MaxReconcileRecords`;
- `MaxRetryRecords`;
- maximo retry de extraccion documental;
- requerimiento `reason` cuando `force=true`;
- `dryRun`;
- limites por rango.

Extraccion documental:

- `MaxSynchronousDocuments`;
- `MaxRangeWidth`;
- `MaxDocumentos`;
- `BatchSize`;
- `MaxFileBytes`;
- `MaxExtractedChars`;
- `FragmentMaxChars`;
- `MaxFragments`.

OCR/Office:

- `TextChunking.Enabled`;
- `MaxCharsPerChunk`;
- `OverlapChars`;
- `MinTextLength`;
- `MinMeanConfidence`;
- timeout y file size.

Calidad:

- texto vacio;
- texto menor a umbral;
- caracteres binarios;
- ratio de caracteres invalidos;
- ruido repetitivo;
- fragmentos sin hash.

## CONTRATOS DTO

Crear:

- `RespuestaHistoricalPolicySummaryDto`;
- `RespuestaHistoricalChunkingPolicyDto`;
- `RespuestaHistoricalQualityPolicyDto`;
- `RespuestaHistoricalOperationalLimitDto`;
- `RespuestaHistoricalPolicyValidationDto`;
- `RespuestaHistoricalPolicyRecommendationDto`.

## REGLAS

- Cada limite debe indicar `source`: `code-default`, `options`, `db-profile`, `request`, `effective-clamp`.
- Cada limite debe indicar si es mutable.
- Limites hardcoded deben identificarse como deuda tecnica o decision deliberada.
- No permitir que API de politicas modifique valores sin prompt de mutacion separado.
- Si se decide mutacion, exigir version, auditoria, `reason`, pruebas de regresion y rollback.

## CRITERIOS DE ACEPTACION

- API devuelve matriz completa de politicas.
- Identifica limites duplicados o inconsistentes.
- Identifica valores hardcoded relevantes.
- Documenta impacto operacional de subir/bajar cada limite.
- No retorna contenido documental.
- No permite payloads sin paginacion.

## ANEXO OPSXJ OBLIGATORIO

Rutas canonicas por repo:

- `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`
- `MiApp.DTOs/DTOs/<Dominio>/<Componente>/`
- `MiApp.Models/Models/<Dominio>/<Componente>/`
- `MiApp.Services/Service/<Dominio>/<Componente>/`
- `MiApp.Repository/Repositorio/<Dominio>/<Componente>/`
- `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`

DI obligatorio:

- Usar extension method modular.
- `Program.cs` debe limitarse a `builder.Services.Add<Modulo>(builder.Configuration)`.
- Prohibido registrar servicios uno a uno en `Program.cs`.

Documentacion tecnica obligatoria:

```text
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
01-Resumen.md
02-Cambios-Tecnicos.md
03-Funciones.md
04-Contratos.md
05-Pruebas.md
06-Observabilidad.md
02-Modelo-De-Requerimientos.md
05-Contratos-Api.md
06-Documento-Tecnico-Frontend.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md
```

Documentar funciones, parametros, retorno y errores. Si el cambio es FIX, actualizacion, refactor o deuda tecnica, ubicar documentacion existente, actualizar documentacion existente y solicitar ruta al usuario si no se encuentra.

## PRUEBAS OBLIGATORIAS

Ejecutar y reportar comandos exactos de build, unit tests, pruebas focales, contract tests, DI tests, repository tests y E2E real en `Tools/e2e-agent/` o justificacion formal si no aplica.

Observabilidad y sanitizacion obligatorias:

- Incluir `requestId`, `usuarioId`, `durationMs`, `errorCode`, `metaStatus`, `Code` y `UserMessage`.
- No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible.

## ENTREGABLE FINAL

Reportar archivos modificados, contratos API, documentacion tecnica, pruebas ejecutadas, evidencia E2E, riesgos residuales y estado de `opsxj prompt-review`.

## RESTRICCIONES CRITICAS COMPLEMENTARIAS

- Todo controller nuevo debe usar `[ApiController]`, `[Authorize]`, `AppResponses<T>` y Swagger/OpenAPI con request, response success/error y codigos HTTP.
- Controller sin SQL, no acceso directo a repositories desde controller y delegar a service/use case.
- API critica debe usar `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory`, Tests y `Sanitizacion`.
- Repository debe usar `DapperCrudEngine` + `QueryOptions`.
