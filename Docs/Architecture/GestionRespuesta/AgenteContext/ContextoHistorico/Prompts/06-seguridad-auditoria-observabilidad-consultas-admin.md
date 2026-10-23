# Prompt 06 - Seguridad, auditoria y observabilidad de consultas administrativas

## Integración obligatoria con núcleo OCR — 2026-10-23

Leer y aplicar [contrato común de administración](../Contrato-Administracion-Historica-Nucleo-OCR.md) antes de implementar. Forma parte de este prompt y debe acompañar cualquier traspaso o publicación en Jira.

Implementar exclusivamente la matriz de permisos común. Reutilizar autorización actual para endpoints existentes y RBAC BE-16 para consultas nuevas. Verificar JWT real, acceso directo, revocación, ámbito/gabinete y ACL antes de conteos/previews. No aceptar index.operar como superpermiso de consultas nuevas.

Cerrar esta entrega con pruebas de su frontera y documentación por SCRUM; distinguir contrato propuesto, código implementado y comportamiento probado. No cambiar APIs/consumidores ajenos ni certificar integración por una revisión textual.

## ROL ESPERADO

Actua como arquitecto senior de seguridad backend .NET, especializado en claims JWT reales, permisos por perfil de produccion, auditoria administrativa, privacidad documental y observabilidad segura.

## CONTEXTO

Las APIs operativas existentes usan permisos como:

- `gcor.ctxhist.index.estado`;
- `gcor.ctxhist.index.reindexar`;
- `gcor.ctxhist.index.operar`.

Las consultas administrativas requieren lectura mas profunda que `GET /indexacion/estado`, por lo que deben tener permisos claros y auditarse sin exponer datos sensibles.

## OBJETIVO

Implementar seguridad y auditoria para:

- consulta general;
- diagnostico;
- auditoria de operaciones;
- acceso a fragment previews;
- acceso a metadata de artefactos.

## PERMISOS PROPUESTOS

Usar RBAC normalizado de BE-16. No agregar flags de consultas en perfiles legacy. Aplicar la matriz única del [contrato común](../Contrato-Administracion-Historica-Nucleo-OCR.md): ADM_CTX_HIST_CONSULTA, DIAGNOSTICO, PREVIEW, AUDITORIA y CONFIG. No emitir una segunda familia gcor.ctxhist.admin.*.

Preservar permisos gcor.ctxhist.index.* en operaciones existentes. No concederles acceso automático a nuevas consultas, configuración compartida o preview documental. La autorización documental se comprueba además del permiso administrativo.

## VALIDACION DE CLAIMS

El controller debe validar:

- `[Authorize]`;
- `defaulalias`;
- `usuarioid`;
- claims `perm`;
- permiso especifico por endpoint;
- permiso adicional para `includePreview=true`;
- permiso adicional para campos de auditoria.

No aceptar permisos por:

- query string;
- body;
- header custom;
- usuario hardcodeado;
- token manipulado manualmente.

## AUDITORIA

Cada consulta administrativa debe loguear:

- `requestId`;
- `usuarioId`;
- alias;
- endpoint;
- filtros principales;
- permiso usado o grupo de permiso;
- `operationId` si aplica;
- `documentContextId` si aplica;
- `pageSize`;
- `durationMs`;
- resultado: success/failure;
- `errorCode` si falla.

No loguear:

- token;
- password;
- connection string;
- texto documental;
- fragment preview;
- SQL;
- paths;
- payload raw completo.

## RESPUESTA SEGUN PERMISO

Si el usuario no tiene auditoria:

- omitir o enmascarar `usuarioId` ejecutor de operaciones;
- omitir `reason` completo y devolver version truncada si se aprueba;
- omitir parametros operativos sensibles.

Si no tiene preview:

- `includePreview=true` debe responder `403` o ignorarse explicitamente con warning segun decision de producto.
- Recomendacion: responder `403` para no crear ambiguedad.

## OBSERVABILIDAD

Logs estructurados:

```text
ctx_hist_admin_query_started
ctx_hist_admin_query_completed
ctx_hist_admin_query_forbidden
ctx_hist_admin_query_invalid
ctx_hist_admin_query_failed
```

Campos:

- `requestId`;
- `usuarioId`;
- `alias`;
- `endpoint`;
- `queryType`;
- `filtersHash`;
- `operationId`;
- `documentContextId`;
- `durationMs`;
- `rowCount`;
- `pageSize`;
- `errorCode`;
- `metaStatus`.

## ERRORES

Codigos:

- `CTX_HIST_ADMIN_QUERY_FORBIDDEN`;
- `CTX_HIST_ADMIN_QUERY_INVALID_CLAIM`;
- `CTX_HIST_ADMIN_QUERY_PREVIEW_FORBIDDEN`;
- `CTX_HIST_ADMIN_QUERY_AUDIT_FORBIDDEN`;
- `CTX_HIST_ADMIN_QUERY_LIMIT_EXCEEDED`;
- `CTX_HIST_ADMIN_QUERY_INVALID_FILTER`;
- `CTX_HIST_ADMIN_QUERY_INTERNAL_ERROR`.

Cada error debe tener:

- `Code`;
- `Message` tecnico sanitizado;
- `UserMessage`;
- `Field` si aplica;
- `requestId`.

## PRUEBAS OBLIGATORIAS

- Sin JWT responde `401`.
- Sin `defaulalias` responde error de claim.
- Sin `usuarioid` responde error de claim.
- Sin permiso responde `403`.
- `ADM_CTX_HIST_CONSULTA` no accede a `/integridad`.
- `ADM_CTX_HIST_DIAGNOSTICO` accede a `/fallidos`.
- `ADM_CTX_HIST_CONSULTA` sin preview no puede usar `includePreview=true`.
- `ADM_CTX_HIST_PREVIEW` junto con CONSULTA y ACL vigente habilita preview truncado.
- Sin `ADM_CTX_HIST_AUDITORIA` no se exponen campos de auditoria.
- Logs no contienen token, texto, paths ni SQL.
- Claims builder emite permisos nuevos si se agregan columnas.

## E2E

E2E real:

1. Usuario con `ADM_CTX_HIST_CONSULTA`.
2. Usuario con `ADM_CTX_HIST_DIAGNOSTICO`.
3. Usuario con `ADM_CTX_HIST_PREVIEW` si existe ambiente.
4. Usuario sin permisos.
5. Validar respuestas 200/403 por endpoint.
6. Validar que payload no contiene campos prohibidos.

Si el ambiente no tiene usuarios con permisos separados, documentar bloqueo de la prueba de autorización; no sustituirla por un operador con permisos distintos ni declarar cierre.

## CRITERIOS DE ACEPTACION

- Permisos separados y documentados.
- Claims reales emitidos por login.
- No hay permisos hardcodeados.
- No se exponen datos sensibles.
- Auditoria suficiente para soporte.
- Observabilidad incluye `requestId`, `usuarioId`, `durationMs`, `errorCode`, `metaStatus`.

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
