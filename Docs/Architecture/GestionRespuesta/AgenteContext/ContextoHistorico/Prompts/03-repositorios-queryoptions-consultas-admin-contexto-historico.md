# Prompt 03 - Repositorios y QueryOptions para consultas administrativas de Contexto Historico

## ROL ESPERADO

Actua como arquitecto senior backend especializado en repositories Dapper, MySQL/MariaDB, `DapperCrudEngine`, `QueryOptions`, paginacion segura, performance e integridad de datos.

## CONTEXTO

Las APIs administrativas de consulta deben leer de las tablas ya pobladas por Contexto Historico, Document Processing, OCR y Office. SCRUM-325 valido evidencia SQL sobre:

- `ra_context_history_index_operation`;
- `ra_context_history_document_index`;
- `ra_context_history_document_fragment`;
- `ra_context_history_context_events`;
- `ra_docproc_job`;
- `ra_docproc_event`;
- `ra_docproc_artifact`;
- `ra_ocr_job`;
- `ra_office_job`.

Este prompt implementa la capa repository de solo lectura para exponer esa evidencia via APIs administrativas.

## OBJETIVO

Crear repositories de consulta:

```text
IRespuestaHistoricalAdminConsultaRepository
RespuestaHistoricalAdminConsultaRepository

IRespuestaHistoricalAdminOperacionRepository
RespuestaHistoricalAdminOperacionRepository

IRespuestaHistoricalAdminDocumentoRepository
RespuestaHistoricalAdminDocumentoRepository

IRespuestaHistoricalAdminDiagnosticoRepository
RespuestaHistoricalAdminDiagnosticoRepository
```

Si el codigo existente favorece menos clases, se permite consolidar, pero mantener separacion interna de responsabilidades.

## RUTA ESPERADA

```text
MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/AdminConsultas/
```

Modelos de lectura si aplican:

```text
MiApp.Models/Models/GestionCorrespondencia/AgentContext/ContextoHistorico/AdminConsultas/
```

## REGLAS OBLIGATORIAS

- Usar `IDapperCrudEngine`.
- Usar `DapperCrudEngine`.
- Usar `QueryOptions`.
- No introducir Entity Framework.
- No concatenar valores en SQL.
- Todo filtro debe ser parametrizado.
- No usar `SELECT *`.
- No devolver columnas sensibles.
- No devolver `fragment_text` completo.
- No devolver `internal_path`.
- No devolver paths de artefactos.
- No devolver payload raw sin sanitizar.
- Aplicar `LIMIT/OFFSET`.
- Aplicar maximos internos aunque el request intente excederlos.
- Orden por columnas whitelisted, nunca por string libre.

## CONSULTAS REQUERIDAS

### Operaciones

Leer desde `ra_context_history_index_operation`:

- listado paginado;
- detalle por `operation_id`;
- conteos por `mode`, `status`, `dry_run`, `force`;
- operaciones recientes;
- operaciones fallidas.

Filtros:

- `operationId`;
- `mode`;
- `status`;
- `usuarioId`;
- `desde`;
- `hasta`;
- `idRespuestaRadicado` si existe metadata;
- `dryRun`;
- `force`.

### Documentos

Leer desde `ra_context_history_document_index`:

- listado paginado;
- detalle por `id`;
- filtros por respuesta, anexo, documento, estado, procesador, error, hash y operationId;
- conteos por estado;
- documentos sin fragmentos por causa.

### Fragmentos

Leer desde `ra_context_history_document_fragment`:

- listado paginado por `document_context_id`;
- validar `sequence`;
- validar hashes;
- devolver preview truncado opcional.

No retornar texto completo.

### Eventos

Leer desde `ra_context_history_context_events`:

- eventos por operationId;
- eventos por documento;
- eventos por tipo;
- eventos por errorCode;
- rango temporal.

Sanitizar metadata.

### Document Processing

Leer desde `ra_docproc_job`, `ra_docproc_event`, `ra_docproc_artifact`:

- jobs por operationId;
- jobs por estado;
- jobs no terminales;
- eventos asociados;
- artefactos sanitizados.

### OCR/Office

Leer desde `ra_ocr_job` y `ra_office_job`:

- estado especializado;
- processor job id;
- errorCode;
- tiempos;
- provider/engine si existe;
- sin paths.

## INDICES Y PERFORMANCE

Antes de cerrar, revisar si existen indices adecuados para:

- `operation_id`;
- `id_respuesta_radicado`;
- `document_context_id`;
- `stable_source_id`;
- `stable_source_hash`;
- `fragment_hash`;
- `extraction_status`;
- `processor_type`;
- `error_code`;
- `created_at`;
- `updated_at`.

Si faltan indices, crear SQL documentado bajo:

```text
Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/SCRUM-000-consultas-administrativas-contexto-historico/Sql/
```

El SQL debe ser compatible con MySQL/MariaDB real del proyecto y no debe ejecutarse automaticamente sin aprobacion.

## SANITIZACION OBLIGATORIA

Campos prohibidos:

- contenido documental completo;
- `fragment_text` completo;
- bytes;
- paths fisicos;
- URLs temporales;
- connection strings;
- SQL;
- payloads raw que contengan texto documental;
- headers de autenticacion;
- claims completos.

Campos permitidos:

- ids tecnicos;
- hashes;
- conteos;
- estados;
- errorCode;
- UserMessage sanitizado;
- duraciones;
- timestamps;
- preview truncado si el endpoint lo permite.

## PRUEBAS OBLIGATORIAS

Repository tests:

- aplica filtros parametrizados;
- pagina correctamente;
- respeta `pageSize` maximo;
- no retorna paths;
- no retorna texto completo;
- ordena solo por columnas permitidas;
- consulta operaciones por `operationId`;
- consulta documentos por `idRespuestaRadicado`;
- consulta fragmentos por `documentContextId`;
- consulta fallidos por `errorCode`;
- consulta eventos por rango;
- detecta integridad de hashes faltantes.

Static/focal tests:

- `rg` debe demostrar que no hay SQL en controller.
- `rg` debe demostrar que los endpoints no devuelven `InternalPath`.
- `rg` debe demostrar que no se introdujo Entity Framework.

## CRITERIOS DE ACEPTACION

- Repositories de solo lectura creados.
- `DapperCrudEngine` y `QueryOptions` usados.
- Filtros seguros y parametrizados.
- Paginacion obligatoria.
- Sin `SELECT *` en consultas finales.
- Sin contenido sensible en resultados.
- Tests repository/focal pasan.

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
