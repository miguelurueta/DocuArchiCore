# Prompt 01 - Alcance y arquitectura de consultas administrativas de Contexto Historico

## ESTANDAR ENTERPRISE OPSXJ OBLIGATORIO

Este prompt debe cumplir `opsxj prompt-review`.

Si crea o modifica API/controller debe exigir:

- `[ApiController]`.
- `[Authorize]`.
- `AppResponses<T>`.
- Swagger/OpenAPI con request, response success/error y codigos HTTP.
- Controller sin SQL.
- Controller sin acceso directo a repositories.
- Delegar a service/use case.
- Patron de errores con `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory` y sanitizacion.
- Errores con `requestId`, `usuarioId`, `errorCode`, `metaStatus`, `Code` y `UserMessage`.

Repository:

- Usar `DapperCrudEngine`.
- Usar `QueryOptions`.
- Prohibir Entity Framework.
- Prohibir SQL concatenado.
- Consultas parametrizadas.

DI:

- Registrar servicios por extension method modular.
- `Program.cs` debe limitarse a una llamada de alto nivel.
- Prohibido registrar servicios uno a uno en `Program.cs`.

Documentacion tecnica obligatoria:

```text
Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/SCRUM-000-consultas-administrativas-contexto-historico/
```

Archivos minimos:

- `01-Resumen.md`
- `02-Modelo-De-Requerimientos.md`
- `03-Cambios-Tecnicos.md`
- `04-Funciones.md`
- `05-Contratos-Api.md`
- `06-Documento-Tecnico-Frontend.md`
- `07-Pruebas.md`
- `08-Observabilidad.md`
- `09-Riesgos-Y-Compatibilidad.md`
- `Diagramas/01-Casos-De-Uso.md`
- `Diagramas/02-Secuencia.md`
- `Diagramas/03-Estados.md`
- `Diagramas/04-Clases.md`

## ROL ESPERADO

Actua como arquitecto senior backend .NET/C# especializado en APIs administrativas, observabilidad, soporte operativo, auditoria, seguridad por claims JWT, diagnostico documental y consistencia entre read models.

## CONTEXTO

Contexto Historico ya cuenta con APIs administrativas de operacion bajo:

```text
api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/*
```

Endpoints existentes:

```text
GET  /estado
POST /backfill
POST /reconciliar
POST /reindexar
POST /reintentar-fallidos
POST /extraer-documentos
```

SCRUM-325 valido esas APIs con E2E real. Sin embargo, la evidencia detallada de operaciones, documentos, fragmentos, jobs DocProc/OCR/Office y eventos se obtuvo por SQL directo en la prueba, no por endpoints administrativos de consulta.

Este prompt inicia la implementacion de una superficie HTTP de consulta administrativa para que soporte, auditoria tecnica y operacion puedan diagnosticar el pipeline sin consultar directamente la base de datos.

## OBJETIVO

Definir e implementar una API administrativa de solo lectura para consultar:

- operaciones de indexacion;
- detalle de una operacion por `operationId`;
- documentos indexados por respuesta/rango/estado;
- fragmentos sanitizados por documento;
- eventos de contexto historico;
- fallidos y reprocesables;
- diagnostico de integridad;
- resumen operativo;
- metadatos sanitizados de artefactos DocProc/OCR/Office.

## NO ALCANCE

No implementar en este prompt:

- backfill;
- reindexacion;
- reconciliacion;
- retry;
- extraccion documental;
- borrado fisico o logico;
- regeneracion de fragmentos;
- exposicion de contenido documental completo;
- exposicion de rutas fisicas;
- tool-calling para agente redactor.

Las operaciones mutables siguen en:

```text
RespuestaHistoricalContextIndexacionController
```

## RUTA API PROPUESTA

Crear una superficie separada:

```text
api/GestionCorrespondencia/respuestas/contexto-historico/admin/consultas/*
```

Razon:

- evita mezclar consultas con operaciones mutables bajo `/indexacion`;
- mantiene clara la frontera de lectura administrativa;
- evita que la API de tool-calling `POST /contexto-historico` sea contaminada con diagnostico operativo.

Controller sugerido:

```text
DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/RespuestaHistoricalContextAdminConsultasController.cs
```

Service sugerido:

```text
MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/AdminConsultas/IRespuestaHistoricalContextAdminConsultaService.cs
MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/AdminConsultas/RespuestaHistoricalContextAdminConsultaService.cs
```

DTOs sugeridos:

```text
MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/AdminConsultas/
```

Repositories sugeridos:

```text
MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/AdminConsultas/
```

## ENDPOINTS ENTERPRISE OBJETIVO

```http
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/consultas/resumen
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/consultas/operaciones
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/consultas/operaciones/{operationId}
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/consultas/documentos
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/consultas/documentos/{documentContextId}
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/consultas/documentos/{documentContextId}/fragmentos
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/consultas/eventos
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/consultas/fallidos
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/consultas/integridad
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/consultas/artefactos
```

## RESTRICCIONES CRITICAS

- Todos los endpoints son solo lectura.
- No ejecutar operaciones mutables desde consultas.
- No devolver texto documental completo.
- No devolver bytes.
- No devolver rutas fisicas.
- No devolver connection strings.
- No devolver SQL.
- No devolver Authorization header, token ni claims completos.
- No consultar repositories desde controller.
- No usar Entity Framework.
- No hacer `SELECT *` en repositorios finales.
- No hacer busquedas sin limite.
- No permitir `pageSize` sin maximo interno.
- No permitir filtros temporales abiertos para endpoints pesados.
- No exponer `fragment_text` completo; devolver preview truncado, hash, longitud y metadatos.
- No exponer `InternalPath`; devolver `artifactId`, tipo, hash, tamano, estado y flags sanitizados.
- No mezclar permisos de operacion con permisos de consulta si se definen permisos nuevos.

## PERMISOS PROPUESTOS

Permisos nuevos o reutilizables:

| Permiso | Uso |
|---|---|
| `gcor.ctxhist.admin.consulta` | Consulta administrativa general. |
| `gcor.ctxhist.admin.diagnostico` | Integridad, fallidos, eventos tecnicos y reprocesables. |
| `gcor.ctxhist.admin.auditoria` | Auditoria de operaciones, usuario, reason y parametros sanitizados. |
| `gcor.ctxhist.index.operar` | Puede consultar todo por ser operador tecnico existente. |

Regla inicial:

- Consulta general: `admin.consulta` o `index.operar`.
- Diagnostico/integridad: `admin.diagnostico` o `index.operar`.
- Auditoria: `admin.auditoria` o `index.operar`.

## CRITERIOS DE ACEPTACION

- La API administrativa de consulta queda separada de la API operativa.
- Los endpoints son solo lectura.
- Los controllers cumplen frontera enterprise.
- Los servicios encapsulan reglas de sanitizacion, permisos y limites.
- Los repositories usan `DapperCrudEngine` y `QueryOptions`.
- Existen filtros, paginacion y ordenamiento controlados.
- No se expone contenido documental completo, rutas fisicas, tokens ni SQL.
- Hay permisos por nivel de consulta.
- Hay documentacion tecnica y Swagger/OpenAPI.
- Hay pruebas unitarias, contract, repository y E2E real.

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
