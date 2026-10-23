# Prompt 05 - Consultas de integridad, diagnostico y fallidos de Contexto Historico

## Integración obligatoria con núcleo OCR — 2026-10-23

Leer y aplicar [contrato común de administración](../Contrato-Administracion-Historica-Nucleo-OCR.md) antes de implementar. Forma parte de este prompt y debe acompañar cualquier traspaso o publicación en Jira.

Distinguir fallo real, pendiente, pausado, excluido por política, obsoleto y no soportado mediante mapping publicado. No contar excluidos como fallos ni marcar sano un documento sin resultado. Diagnóstico read-only; reintento explícito por API operativa autorizada.

Cerrar esta entrega con pruebas de su frontera y documentación por SCRUM; distinguir contrato propuesto, código implementado y comportamiento probado. No cambiar APIs/consumidores ajenos ni certificar integración por una revisión textual.

## ROL ESPERADO

Actua como arquitecto senior de confiabilidad backend, especializado en diagnostico de read models, integridad de hashes, reprocesamiento seguro, colas documentales y soporte operativo.

## CONTEXTO

Las operaciones de Contexto Historico pueden terminar con documentos:

- `ready`;
- `failed`;
- `pending`;
- `pending_ocr`;
- `unsupported`;
- `low_quality`;
- `skipped_duplicate`;
- `stale`.

SCRUM-325 valido que los estados se persisten, pero las consultas de diagnostico quedaron implícitas en SQL. Este prompt implementa endpoints para encontrar problemas sin mutar datos.

## OBJETIVO

Crear endpoints administrativos de diagnostico:

```http
GET /fallidos
GET /integridad
GET /resumen
GET /artefactos
```

con recomendaciones de accion, pero sin ejecutar reparaciones.

## ENDPOINT: FALLIDOS

```http
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/consultas/fallidos
```

Filtros:

- `idRespuestaRadicado`;
- `operationId`;
- `errorCode`;
- `processorType`;
- `sourceType`;
- `recuperable`;
- `retryDisponible`;
- `desde`;
- `hasta`;
- `page`;
- `pageSize`.

Debe clasificar:

| Categoria | Criterio |
|---|---|
| `recoverable` | Puede ser reintentado por endpoint operativo. |
| `external_dependency` | Depende de OCR, Office, storage o binario externo. |
| `unsupported` | Extension o tipo no soportado. |
| `source_missing` | Documento fuente no existe o no es resoluble. |
| `quality_rejected` | Baja calidad o texto inutilizable. |
| `retry_exhausted` | Supero politica de reintentos. |
| `data_integrity` | Hash, fragmento o correlacion inconsistente. |

No ejecutar retry. Solo sugerir accion:

- `retry_failed`;
- `reindex`;
- `review_source`;
- `enable_dependency`;
- `mark_unsupported_policy`;
- `manual_review`.

## ENDPOINT: INTEGRIDAD

```http
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/consultas/integridad
```

Filtros:

- `scope=hashes|fragmentos|docproc|eventos|duplicados|todos`;
- `idRespuestaRadicado`;
- `operationId`;
- `desde`;
- `hasta`;
- `page`;
- `pageSize`;
- `severity`.

Validaciones obligatorias:

### Hashes

- documentos ready sin `stable_source_hash`;
- fragmentos sin `fragment_hash`;
- fragmentos sin `stable_source_hash`;
- duplicados por `fragment_hash` dentro del mismo documento;
- duplicados globales no explicados.

### Fragmentos

- ready sin fragmentos;
- no-ready con fragmentos;
- `sequence` duplicado por documento;
- `sequence` que no inicia en 1;
- fragmentos vacios;
- fragmentos corruptos por longitud cero.

### DocProc

- documentos con `docprocJobId` inexistente;
- `ra_docproc_job` no terminal por mas de N minutos;
- `processor_type=OCR` sin `ra_ocr_job` cuando aplica;
- `processor_type=OFFICE` sin `ra_office_job` cuando aplica.

### Eventos

- operationId sin eventos;
- documento con estado final sin evento de cierre;
- errores sin `errorCode`;
- eventos con metadata no sanitizada detectada por heuristica.

### Duplicados

- `stableSourceId` duplicado para misma respuesta sin `skipped_duplicate`;
- mismo `idDocumento` indexado multiples veces sin operationId distinto justificado.

## ENDPOINT: RESUMEN

```http
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/consultas/resumen
```

Debe retornar:

- total documentos;
- total fragmentos;
- total operaciones por modo;
- total documentos por estado;
- total por processorType;
- total por errorCode;
- fallidos recuperables;
- jobs no terminales;
- documentos con problemas de integridad;
- ultima operacion por modo;
- duracion promedio por modo.

## ENDPOINT: ARTEFACTOS

```http
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/consultas/artefactos
```

Filtros:

- `operationId`;
- `docprocJobId`;
- `documentContextId`;
- `processorType`;
- `artifactType`;
- `status`;
- `page`;
- `pageSize`.

Respuesta sanitizada:

- `artifactId`;
- `docprocJobId`;
- `processorType`;
- `artifactType`;
- `mimeType`;
- `sizeBytes`;
- `hash`;
- `status`;
- `createdAt`;
- `storageProvider` si no revela path;
- `available=true|false`.

Prohibido:

- `InternalPath`;
- path absoluto;
- URL temporal;
- contenido;
- bytes.

## SEVERIDAD DE HALLAZGOS

Usar severidades:

- `info`;
- `warning`;
- `error`;
- `critical`.

Reglas:

- `critical`: inconsistencia que invalida busqueda o puede ocultar fallo.
- `error`: dato inconsistente pero acotado.
- `warning`: requiere revision pero no bloquea consulta.
- `info`: dato operativo normal.

## PRUEBAS OBLIGATORIAS

- Detecta ready sin fragmentos.
- Detecta no-ready con fragmentos.
- Detecta hash faltante.
- Detecta sequence duplicado.
- Detecta DocProc no terminal.
- Detecta processor job faltante.
- Clasifica fallido recuperable.
- Clasifica unsupported.
- Clasifica dependencia externa.
- Artefactos no exponen paths.
- Resumen coincide con SQL.

## E2E REAL

El E2E debe:

1. Ejecutar login real.
2. Consultar `/resumen`.
3. Consultar `/fallidos` aunque devuelva cero items.
4. Consultar `/integridad?scope=todos&idRespuestaRadicado=615`.
5. Consultar `/artefactos` por operationId real.
6. Comparar conteos clave contra SQL.
7. Validar que no existen campos prohibidos en payload JSON.

## CRITERIOS DE ACEPTACION

- Soporte puede identificar fallidos y causa sin SQL directo.
- Integridad detecta inconsistencias clave.
- Resumen permite triage operativo.
- Artefactos son visibles solo como metadata sanitizada.
- Ningun endpoint ejecuta reparaciones o retries.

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

Tipo: API nueva.
Alcance: Implementar las APIs administrativas nuevas descritas en este prompt y verificar sus productores internos.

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
