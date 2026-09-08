# Prompt 10 - Administracion de configuracion OCR de Contexto Historico

## ROL ESPERADO

Actua como arquitecto senior backend, especializado en OCR enterprise, perfiles de procesamiento, auditoria de configuracion y seguridad operacional.

## CONTEXTO

Contexto Historico depende de OCR para documentos PDF o imagenes. La configuracion OCR puede provenir de tablas `ra_ocr_profile_config` y `ra_ocr_engine_config`, o caer a fallback desde `RespuestaHistoricalOcrOptions`. Sin APIs administrativas, soporte no puede auditar que perfil se usa, que motor esta activo, que fallback se aplico ni que parametros gobiernan calidad y artefactos.

## OBJETIVO

Implementar APIs administrativas OCR para consultar perfiles, motores, configuracion efectiva, fallback y snapshots. La mutacion debe ser opcional y controlada; si se implementa, debe versionar, auditar y validar antes de activar.

## ENDPOINTS PROPUESTOS

Solo lectura obligatoria:

```text
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/configuracion/ocr
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/configuracion/ocr/perfiles
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/configuracion/ocr/perfiles/{profileKey}
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/configuracion/ocr/motores
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/configuracion/ocr/efectiva?extension=pdf&profileKey=...
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/configuracion/ocr/fallback
```

Mutacion condicionada a decision de seguridad:

```text
POST /api/GestionCorrespondencia/respuestas/contexto-historico/admin/configuracion/ocr/perfiles
PUT /api/GestionCorrespondencia/respuestas/contexto-historico/admin/configuracion/ocr/perfiles/{profileKey}
POST /api/GestionCorrespondencia/respuestas/contexto-historico/admin/configuracion/ocr/perfiles/{profileKey}/activar
POST /api/GestionCorrespondencia/respuestas/contexto-historico/admin/configuracion/ocr/perfiles/{profileKey}/desactivar
```

## CAMPOS ADMINISTRATIVOS OCR

Cubrir:

- `Enabled`;
- `Provider`;
- `Languages`;
- `TimeoutSeconds`;
- `MinMeanConfidence`;
- `MinTextLength`;
- `OcrMyPdfJobs`;
- `OcrMyPdfOptimize`;
- `OcrMyPdfDeskew`;
- `OcrMyPdfForceOcr`;
- `OcrMyPdfRedoOcr`;
- `OcrMyPdfSkipText`;
- `KeepArtifactsOnSuccess`;
- `KeepArtifactsOnFailure`;
- `SyncExecution.AllowSynchronousExecution`;
- `SyncExecution.MaxSyncFileBytes`;
- `SyncExecution.MaxSyncDurationSeconds`;
- `TextChunking.Enabled`;
- `TextChunking.MaxCharsPerChunk`;
- `TextChunking.OverlapChars`;
- `ArtifactStorage.Provider`;
- `ArtifactStorage.RootKey`;
- `ArtifactStorage.RelativeBasePath`;
- `ArtifactStorage.CreateDirectories`;
- `ArtifactStorage.WriteManifest`.

Rutas de binarios (`TesseractExecutablePath`, `OcrMyPdfExecutablePath`, `GhostscriptExecutablePath`) deben exponerse sanitizadas o como fingerprint.

## VALIDACIONES

Validar:

- perfil activo por extension;
- engine activo y compatible;
- extension soportada;
- timeout dentro de rango permitido;
- jobs dentro de limite operativo;
- umbrales de calidad coherentes;
- fallback activo por ausencia de perfil o engine;
- duplicidad de configuracion entre DB y entorno;
- parametros que requieren restart.

## CONTRATOS DTO

Crear:

- `RespuestaHistoricalOcrConfigSummaryDto`;
- `RespuestaHistoricalOcrProfileDto`;
- `RespuestaHistoricalOcrEngineDto`;
- `RespuestaHistoricalOcrEffectiveConfigDto`;
- `RespuestaHistoricalOcrConfigValidationDto`;
- `RespuestaHistoricalOcrConfigMutationRequestDto` si aplica mutacion.

## CRITERIOS DE ACEPTACION

- Consulta de perfil retorna configuracion sanitizada.
- Consulta efectiva indica `UsedFallback` y `FallbackReason`.
- Consulta de engine no expone rutas completas.
- Mutaciones, si se implementan, exigen `reason`, `force`, auditoria y version.
- No se permite activar perfil invalido.
- No se modifica `web.config` desde API.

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
