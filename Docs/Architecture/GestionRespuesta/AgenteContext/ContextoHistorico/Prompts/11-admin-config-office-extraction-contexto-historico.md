# Prompt 11 - Administracion de configuracion Office Extraction de Contexto Historico

## ROL ESPERADO

Actua como arquitecto senior backend, especializado en extraccion documental Office, conversion headless, configuracion administrable y trazabilidad operacional.

## CONTEXTO

Contexto Historico procesa documentos Office mediante extraccion directa o conversion con LibreOffice. La configuracion se resuelve desde perfiles/motores `ra_office_profile_config` y `ra_office_engine_config`, con fallback a `RespuestaHistoricalOfficeExtractionOptions`. No existe una API administrativa dedicada para consultar perfiles, motores, fallback ni validaciones de conversion.

## OBJETIVO

Implementar APIs administrativas para consultar y, si se aprueba, administrar configuracion Office Extraction usada por Contexto Historico.

## ENDPOINTS PROPUESTOS

Solo lectura obligatoria:

```text
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/configuracion/office
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/configuracion/office/perfiles
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/configuracion/office/perfiles/{profileKey}
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/configuracion/office/motores
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/configuracion/office/efectiva?extension=docx&profileKey=...
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/configuracion/office/fallback
```

Mutacion condicionada:

```text
POST /api/GestionCorrespondencia/respuestas/contexto-historico/admin/configuracion/office/perfiles
PUT /api/GestionCorrespondencia/respuestas/contexto-historico/admin/configuracion/office/perfiles/{profileKey}
POST /api/GestionCorrespondencia/respuestas/contexto-historico/admin/configuracion/office/perfiles/{profileKey}/activar
POST /api/GestionCorrespondencia/respuestas/contexto-historico/admin/configuracion/office/perfiles/{profileKey}/desactivar
```

## CAMPOS ADMINISTRATIVOS OFFICE

Cubrir:

- `EnableDocxExtraction`;
- `EnableXlsxExtraction`;
- `EnableLegacyDocConversion`;
- `LibreOfficeExecutablePath`;
- `ArtifactsRoot`;
- `ConversionTimeoutSeconds`;
- `MaxConvertedFileBytes`;
- `CleanupArtifacts`;
- `ArtifactStorage.Provider`;
- `ArtifactStorage.RootKey`;
- `ArtifactStorage.RelativeBasePath`;
- `ArtifactStorage.CreateDirectories`;
- `TextChunking.Enabled`;
- `TextChunking.MaxCharsPerChunk`;
- `TextChunking.OverlapChars`;
- `PdfaValidation.ExecutablePath`;
- `PdfaValidation.TimeoutSeconds`;
- `OutputDocumentMode`;
- `ConversionFailureAction`;
- `ArtifactPolicy`;
- extensiones soportadas.

Rutas de LibreOffice, PDF/A validator y artifacts root deben retornar sanitizadas.

## VALIDACIONES

Validar:

- extension soportada por perfil activo;
- engine activo;
- parametros de conversion coherentes;
- limites de archivo razonables;
- cleanup y artifact policy consistentes;
- PDF/A validation configurada o explicitamente deshabilitada;
- fallback activo por ausencia de perfil o engine;
- riesgos de conversion legacy.

## CONTRATOS DTO

Crear:

- `RespuestaHistoricalOfficeConfigSummaryDto`;
- `RespuestaHistoricalOfficeProfileDto`;
- `RespuestaHistoricalOfficeEngineDto`;
- `RespuestaHistoricalOfficeEffectiveConfigDto`;
- `RespuestaHistoricalOfficeConfigValidationDto`;
- `RespuestaHistoricalOfficeConfigMutationRequestDto` si aplica.

## CRITERIOS DE ACEPTACION

- Consulta de configuracion efectiva indica perfil, engine, origen y fallback.
- Rutas sensibles aparecen enmascaradas.
- Mutacion requiere `reason`, version y auditoria.
- No se permite activar perfil que apunte a engine inexistente.
- No se modifica `web.config` desde API.
- Se documenta claramente que conversion legacy implica riesgo operacional.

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
