# Prompt 06 - Seguridad, auditoria y observabilidad de consultas administrativas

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

Agregar columnas en `remit_dest_interno_perfil_produccion` si el flujo de permisos lo requiere:

| Columna BD | Claim `perm` | Alcance |
|---|---|---|
| `UTIL_GCOR_CTX_HIST_ADMIN_CONSULTA` | `gcor.ctxhist.admin.consulta` | Resumen, operaciones, documentos. |
| `UTIL_GCOR_CTX_HIST_ADMIN_DIAGNOSTICO` | `gcor.ctxhist.admin.diagnostico` | Fallidos, integridad, eventos tecnicos. |
| `UTIL_GCOR_CTX_HIST_ADMIN_AUDITORIA` | `gcor.ctxhist.admin.auditoria` | Usuario, reason, parametros sanitizados. |
| `UTIL_GCOR_CTX_HIST_ADMIN_PREVIEW` | `gcor.ctxhist.admin.preview` | Preview truncado de fragmentos si se aprueba. |

Regla de compatibilidad:

- `gcor.ctxhist.index.operar` puede actuar como superpermiso tecnico para consultas administrativas.
- No usar `admin`, `role`, `esadmin`, `permission` ni claims no emitidos por login.

## ENDPOINTS POR PERMISO

| Endpoint | Permiso minimo |
|---|---|
| `/resumen` | `admin.consulta` o `index.operar` |
| `/operaciones` | `admin.consulta` o `index.operar` |
| `/operaciones/{operationId}` | `admin.consulta` o `index.operar` |
| `/documentos` | `admin.consulta` o `index.operar` |
| `/documentos/{id}` | `admin.consulta` o `index.operar` |
| `/documentos/{id}/fragmentos` sin preview | `admin.consulta` o `index.operar` |
| `/documentos/{id}/fragmentos?includePreview=true` | `admin.preview` o `index.operar` |
| `/eventos` | `admin.diagnostico` o `index.operar` |
| `/fallidos` | `admin.diagnostico` o `index.operar` |
| `/integridad` | `admin.diagnostico` o `index.operar` |
| `/artefactos` | `admin.diagnostico` o `index.operar` |
| campos de auditoria usuario/reason/parametros | `admin.auditoria` o `index.operar` |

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
- `admin.consulta` no accede a `/integridad`.
- `admin.diagnostico` accede a `/fallidos`.
- `admin.consulta` sin preview no puede usar `includePreview=true`.
- `admin.preview` habilita preview truncado.
- Sin `admin.auditoria` no se exponen campos de auditoria.
- Logs no contienen token, texto, paths ni SQL.
- Claims builder emite permisos nuevos si se agregan columnas.

## E2E

E2E real:

1. Usuario con `admin.consulta`.
2. Usuario con `admin.diagnostico`.
3. Usuario con `admin.preview` si existe ambiente.
4. Usuario sin permisos.
5. Validar respuestas 200/403 por endpoint.
6. Validar que payload no contiene campos prohibidos.

Si el ambiente no tiene usuarios separados, documentar bloqueo y ejecutar al menos usuario operador con `index.operar`.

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
