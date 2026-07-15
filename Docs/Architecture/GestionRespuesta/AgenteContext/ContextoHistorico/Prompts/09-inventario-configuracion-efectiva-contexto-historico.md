# Prompt 09 - Inventario de configuracion efectiva de Contexto Historico

## ROL ESPERADO

Actua como arquitecto senior backend, especializado en configuracion operacional, seguridad de datos sensibles, diagnostico de runtime y APIs administrativas enterprise.

## CONTEXTO

Contexto Historico usa configuracion distribuida entre `web.config`, opciones `.NET`, tablas de perfiles/motores OCR y Office, workers de `DocumentProcessing` y constantes operativas. Actualmente existen APIs administrativas de operacion, pero no una API que permita consultar la configuracion efectiva que gobierna indexacion, extraccion documental, OCR, Office, artefactos, chunking y limites.

## OBJETIVO

Implementar una API administrativa de solo lectura para inventariar la configuracion efectiva de Contexto Historico, sin exponer secretos, rutas sensibles completas, SQL, contenido documental ni connection strings.

## ALCANCE FUNCIONAL

Crear endpoints bajo una ruta administrativa nueva, por ejemplo:

```text
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/configuracion
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/configuracion/efectiva
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/configuracion/secciones
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/configuracion/validacion
```

Debe cubrir como minimo:

- configuracion OCR efectiva;
- configuracion Office Extraction efectiva;
- workers `DocumentProcessing:OcrWorker` y `DocumentProcessing:OfficeWorker`;
- artifact storage OCR y Office;
- chunking OCR y Office;
- limites de indexacion, backfill, reconciliacion, retry y extraccion documental;
- origen de cada valor: `db-profile`, `db-engine`, `web.config`, `appsettings`, `default-code`, `hardcoded-limit`;
- estado de fallback y razon;
- fecha/hora de resolucion;
- indicadores de riesgo operacional.

## CONTRATOS ESPERADOS

Crear DTOs de respuesta:

- `RespuestaHistoricalConfigInventoryResponseDto`;
- `RespuestaHistoricalConfigSectionDto`;
- `RespuestaHistoricalConfigValueDto`;
- `RespuestaHistoricalConfigValidationResultDto`;
- `RespuestaHistoricalConfigRiskDto`.

Cada valor debe incluir:

- `key`;
- `category`;
- `effectiveValue`;
- `maskedValue`;
- `source`;
- `isSensitive`;
- `isMutable`;
- `requiresRestart`;
- `riskLevel`;
- `validationStatus`;
- `warnings`.

## REGLAS DE SEGURIDAD

No exponer:

- connection strings;
- passwords;
- tokens;
- rutas fisicas completas;
- SQL sensible;
- contenido documental;
- bytes/base64 de artefactos;
- argumentos completos de procesos externos si contienen paths sensibles.

Para rutas de binarios y roots, devolver solo:

- nombre de archivo;
- root key logico;
- indicador `configured`;
- hash corto o fingerprint no reversible si aplica;
- estado `exists` solo si no filtra ruta sensible.

## FUENTES A REVISAR

Revisar y mapear:

- `RespuestaHistoricalOcrOptions`;
- `RespuestaHistoricalOfficeExtractionOptions`;
- `OcrConfigurationResolver`;
- `OfficeConfigurationResolver`;
- tablas `ra_ocr_profile_config`, `ra_ocr_engine_config`;
- tablas `ra_office_profile_config`, `ra_office_engine_config`;
- workers `DocumentProcessing__OcrWorker__*`;
- workers `DocumentProcessing__OfficeWorker__*`;
- constantes operativas de servicios de indexacion y extraccion.

## CRITERIOS DE ACEPTACION

- La API retorna `AppResponses<T>`.
- La API requiere `[Authorize]`.
- La API valida claims `defaulalias` y `usuarioid`.
- La API usa permiso administrativo especifico de configuracion.
- La API es solo lectura.
- La respuesta esta sanitizada.
- Cada valor indica origen y riesgo.
- La validacion identifica configuraciones faltantes, fallback activo, duplicidad de prefijos y limites no externalizados.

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
