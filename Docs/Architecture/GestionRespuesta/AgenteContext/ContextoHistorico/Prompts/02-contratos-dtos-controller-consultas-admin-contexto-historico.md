# Prompt 02 - Contratos DTO y controller de consultas administrativas de Contexto Historico

## ROL ESPERADO

Actua como arquitecto senior .NET/C# especializado en contratos HTTP, DTOs enterprise, `AppResponses<T>`, Swagger/OpenAPI, seguridad por claims y control de exposicion de datos sensibles.

## CONTEXTO

Este prompt depende del alcance definido en el Prompt 01. Debe crear la superficie HTTP de consultas administrativas de Contexto Historico y los DTOs asociados, tomando como referencia el controller existente:

```text
DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/RespuestaHistoricalContextIndexacionController.cs
```

El nuevo controller debe ser de solo lectura y no debe invocar operaciones mutables.

## OBJETIVO

Crear:

```text
RespuestaHistoricalContextAdminConsultasController
```

y los DTOs de request/response para:

- resumen;
- operaciones;
- detalle de operacion;
- documentos;
- detalle de documento;
- fragmentos;
- eventos;
- fallidos;
- integridad;
- artefactos sanitizados.

## RUTAS CANONICAS

Controller:

```text
DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/RespuestaHistoricalContextAdminConsultasController.cs
```

DTOs:

```text
MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/AdminConsultas/
```

Service:

```text
MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/AdminConsultas/
```

## ENDPOINTS Y CONTRATOS

### 1. Resumen operativo

```http
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/consultas/resumen?desde=2026-07-01T00:00:00Z&hasta=2026-07-15T23:59:59Z
```

Debe retornar:

- totales por `extractionStatus`;
- totales por `processorType`;
- operaciones recientes;
- fallidos recientes;
- jobs no terminales;
- documentos sin fragmentos por causa;
- errores frecuentes;
- ultima operacion exitosa;
- ultima operacion fallida.

DTO sugerido:

```csharp
RespuestaHistoricalAdminResumenRequestDto
RespuestaHistoricalAdminResumenResponseDto
RespuestaHistoricalAdminStatusCountDto
RespuestaHistoricalAdminProcessorCountDto
RespuestaHistoricalAdminErrorCountDto
```

### 2. Listado de operaciones

```http
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/consultas/operaciones?mode=reindex&page=1&pageSize=50
```

Filtros:

- `operationId`;
- `mode`;
- `status`;
- `usuarioId`;
- `desde`;
- `hasta`;
- `dryRun`;
- `force`;
- `idRespuestaRadicado`;
- `page`;
- `pageSize`.

Respuesta:

- lista paginada;
- total;
- `page`;
- `pageSize`;
- orden aplicado;
- items con parametros sanitizados.

### 3. Detalle de operacion

```http
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/consultas/operaciones/{operationId}
```

Debe incluir:

- cabecera de operacion;
- conteos por estado;
- documentos afectados resumidos;
- eventos asociados;
- jobs DocProc asociados;
- errores sanitizados;
- parametros sanitizados.

No incluir texto documental completo.

### 4. Documentos

```http
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/consultas/documentos?idRespuestaRadicado=615&status=ready&page=1&pageSize=50
```

Filtros:

- `idRespuestaRadicado`;
- `idDocumento`;
- `idAnexoRespuesta`;
- `stableSourceId`;
- `stableSourceHash`;
- `operationId`;
- `processorType`;
- `extractionStatus`;
- `errorCode`;
- `desde`;
- `hasta`;
- `page`;
- `pageSize`.

Item minimo:

- `documentContextId`;
- `idRespuestaRadicado`;
- `idAnexoRespuesta`;
- `idDocumento`;
- `sourceType`;
- `gabinete`;
- `stableSourceId`;
- `stableSourceHash`;
- `operationId`;
- `docprocJobId`;
- `processorType`;
- `extractionStatus`;
- `fragmentCount`;
- `errorCode`;
- `createdAt`;
- `updatedAt`.

### 5. Detalle de documento

```http
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/consultas/documentos/{documentContextId}
```

Debe incluir:

- documento index;
- ultimo estado;
- resumen de fragmentos;
- jobs asociados;
- eventos asociados;
- artefactos sanitizados asociados;
- errores sanitizados.

### 6. Fragmentos

```http
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/consultas/documentos/{documentContextId}/fragmentos?page=1&pageSize=20&includePreview=true
```

Reglas:

- `includePreview=false` por defecto si el riesgo legal lo exige.
- Si se permite preview, truncar a maximo interno configurable.
- Nunca devolver texto completo.
- Devolver `fragmentId`, `sequence`, `fragmentHash`, `stableSourceHash`, `textLength`, `preview`, `createdAt`.

### 7. Eventos

```http
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/consultas/eventos?operationId=...&page=1&pageSize=100
```

Filtros:

- `operationId`;
- `documentContextId`;
- `stableSourceId`;
- `eventType`;
- `errorCode`;
- `desde`;
- `hasta`.

No incluir payload raw si contiene contenido sensible; devolver metadata sanitizada.

### 8. Fallidos

```http
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/consultas/fallidos?errorCode=DOCUMENT_EXTRACTION_FAILED&page=1&pageSize=50
```

Debe diferenciar:

- recuperable;
- no recuperable;
- requiere dependencia externa;
- unsupported;
- baja calidad;
- pendiente OCR;
- retry agotado;
- datos fuente no encontrados.

### 9. Integridad

```http
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/consultas/integridad?idRespuestaRadicado=615&scope=hashes
```

Scopes:

- `hashes`;
- `fragmentos`;
- `docproc`;
- `eventos`;
- `duplicados`;
- `todos`.

Debe retornar hallazgos, severidad, conteos y recomendaciones de accion, sin ejecutar reparaciones.

### 10. Artefactos sanitizados

```http
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/consultas/artefactos?operationId=...&documentContextId=...
```

Debe retornar:

- `artifactId`;
- `docprocJobId`;
- `processorType`;
- `artifactType`;
- `mimeType`;
- `sizeBytes`;
- `hash`;
- `status`;
- `createdAt`;
- flags de disponibilidad.

No retornar:

- path fisico;
- URL temporal;
- bytes;
- contenido;
- storage key sensible si revela ruta interna.

## FRONTERA DEL CONTROLLER

El controller puede:

- resolver `requestId`;
- validar `[Authorize]`;
- validar claims `defaulalias` y `usuarioid`;
- validar permisos;
- validar shape basico de request;
- delegar a service;
- mapear `AppResponses<T>` a HTTP.

El controller no puede:

- ejecutar SQL;
- acceder a repositories;
- construir queries;
- consultar tablas;
- transformar payloads raw;
- abrir archivos;
- leer artefactos;
- ejecutar mutaciones.

## VALIDACION DE REQUEST

Reglas comunes:

- `page >= 1`.
- `pageSize` con maximo interno, sugerido 100.
- Endpoints pesados exigen rango temporal, `operationId`, `idRespuestaRadicado` o `documentContextId`.
- Fechas deben validar `desde <= hasta`.
- No permitir busqueda global sin limite.
- `operationId` debe tener longitud maxima y patron esperado.
- `stableSourceId` debe validarse por longitud.

## RESPUESTA COMUN

Todos los endpoints deben responder:

```csharp
AppResponses<T>
```

`meta` debe incluir:

- `Status`;
- `RequestId`;
- paginacion cuando aplique;
- `durationMs` si el patron local lo soporta.

Errores:

- `CTX_HIST_ADMIN_QUERY_INVALID_REQUEST`;
- `CTX_HIST_ADMIN_QUERY_FORBIDDEN`;
- `CTX_HIST_ADMIN_QUERY_NOT_FOUND`;
- `CTX_HIST_ADMIN_QUERY_LIMIT_EXCEEDED`;
- `CTX_HIST_ADMIN_QUERY_INTERNAL_ERROR`.

## PRUEBAS OBLIGATORIAS

- Controller devuelve `401/403` sin autorizacion/permisos.
- Controller valida `defaulalias` y `usuarioid`.
- Controller rechaza `pageSize` excesivo.
- Controller rechaza consulta pesada sin filtro.
- Controller retorna `AppResponses<T>`.
- Controller no contiene SQL ni repositories.
- Swagger/OpenAPI documenta todos los endpoints.
- Contract tests validan shape JSON de cada endpoint.

## CRITERIOS DE ACEPTACION

- Existen DTOs separados para request/response.
- Los endpoints estan documentados con `ProducesResponseType`.
- Las respuestas no contienen contenido documental completo.
- Las respuestas no contienen rutas fisicas ni bytes.
- Las consultas tienen paginacion y filtros.
- El controller es delgado y delega al service.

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
