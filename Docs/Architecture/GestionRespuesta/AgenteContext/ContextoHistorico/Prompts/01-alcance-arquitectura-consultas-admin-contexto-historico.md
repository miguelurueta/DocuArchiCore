# Prompt 01 - Alcance y arquitectura de consultas administrativas de Contexto Historico

## Integración obligatoria con núcleo OCR — 2026-10-23

Leer y aplicar [contrato común de administración](../Contrato-Administracion-Historica-Nucleo-OCR.md) antes de implementar. Forma parte de este prompt y debe acompañar cualquier traspaso o publicación en Jira.

Separar en la matriz de alcance consultas/operaciones históricas y servicios compartidos. BE-09–15 son proyecciones/diagnóstico; política por gabinete pertenece a 450/453. No generar otro núcleo para el histórico.

Cerrar esta entrega con pruebas de su frontera y documentación por SCRUM; distinguir contrato propuesto, código implementado y comportamiento probado. No cambiar APIs/consumidores ajenos ni certificar integración por una revisión textual.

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
| `ADM_CTX_HIST_CONSULTA` | Consulta administrativa general. |
| `ADM_CTX_HIST_DIAGNOSTICO` | Integridad, fallidos, eventos tecnicos y reprocesables. |
| `ADM_CTX_HIST_AUDITORIA` | Auditoria de operaciones, usuario, reason y parametros sanitizados. |
| `ADM_CTX_HIST_PREVIEW` | Preview adicional a consulta y ACL documental; no concede acceso a documentos ajenos. |

Regla inicial:

- Consulta general: `ADM_CTX_HIST_CONSULTA`.
- Diagnostico/integridad: `ADM_CTX_HIST_DIAGNOSTICO`.
- Auditoria: `ADM_CTX_HIST_AUDITORIA`.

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

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: documentacion.
Alcance: Definir arquitectura o documentar contratos administrativos; esta entrega no cambia por sí sola respuestas runtime. Las implementaciones derivadas aplican las obligaciones siguientes.

Aplicar ERR-01 a ERR-08 de `Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md` durante diseno, implementacion y pruebas. Incluir esta ruta en el traspaso a cada repo hermano: AGENTS del coordinador no se hereda alli. Reutilizar ErrorCatalog, ErrorDescriptor, ErrorResponseFactory y Sanitizacion existentes; no crear otro mecanismo por defecto ni ordenar migracion general de APIs.

ERR-01/02: Se debe publicar en la respuesta HTTP diagnostico sanitizado con etapa (Stage), operacion (Operation), codigo tecnico (TechnicalCode) y detalle (TechnicalDetail) disponibles, preferentemente en meta.Metadata. Separar errors[].Code estable y errors[].UserMessage funcional, conservar message y meta.RequestId. No inventar informacion desconocida.

ERR-03: Preservar la causa y cadena interna entre repositorio, servicio y frontera HTTP, incluso un resultado fallido (Success=false). Conservar la causa principal y distinguir fallos secundarios de compensacion o rollback. No descartar upstreamErrors sin extraer la causa segura disponible.

ERR-04: Exigir sanitizacion antes de truncar. No exponer ex.Message crudo, ex.ToString(), SQL, secretos, rutas absolutas, stack traces ni datos personales/documentales. Preferir descripciones controladas cuando no se pueda garantizar la limpieza del proveedor.

ERR-05: Correlacionar respuesta y logs por RequestId; registrar stage, operation, errorCode, metaStatus, durationMs y usuarioId cuando resuelto y pertinente. No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible.

ERR-06: Mantener diagnostico seguro disponible en Production, visible en Network sin depender de stdout ni Development. Console requiere comportamiento frontend y no se promete automaticamente.

ERR-07: Inspeccionar consumidores, serializadores y resolucion de HTTP status; conservar significado de message, codigos y estados existentes. Exigir evidencia y pruebas de compatibilidad. Si existe diagnostico equivalente, documentar contrato alternativo y evidencia de equivalencia sin migrarlo. Para API nueva registrar el contrato inicial y la compatibilidad de infraestructura compartida; justificar cualquier requisito no aplicable conforme a la norma.

ERR-08: Ejecutar pruebas de contrato, sanitizacion, propagacion de causa, compatibilidad y correlacion observable. Una aprobacion textual no demuestra cumplimiento runtime ni resuelve el incidente original.

Inspeccionar codigo y ejecutar pruebas de respuesta HTTP serializada: causa conocida/desconocida, resultado fallido sin excepcion, fallo secundario de compensacion cuando exista, secretos/rutas/datos personales, sanitizacion antes del truncado y configuracion Production. Registrar por requisito en architecture-review.json.apiErrorReview explicacion, referencias y hashes de codigo/prueba/resultado, comando ejecutado y resultado, con commits revisados. No declarar passed sin ejecutar y examinar las aserciones. En entregas internas de persistencia/configuracion, probar la propagacion interna y vincular la verificacion HTTP a la entrega de API dependiente; no inventar un controller para aprobar esta fase ni declarar cierre HTTP anticipado.


## Exploración E2E de esta entrega

Antes de implementar realizar inventario local E2E en Tools/e2e-agent/ y pruebas existentes de los repos afectados; registrar evidencia, cobertura, entorno y decisión de reutilizar/extender/crear. Ejecutar pruebas pertinentes al alcance, documentar bloqueos reales y no sustituir integración por regex o mocks. Para tareas internas/documentales declarar apiErrorReview.scope justificado sin atribuir verificación HTTP no ejecutada.
