# Observabilidad

## Logs Permitidos

En rechazo por permisos se registra como maximo:

- `requestId`
- `usuarioId`
- `alias`
- `requiredPermissionGroup`

El grupo requerido puede ser:

- `estado`
- `reindexar`
- `operar`

## Logs Prohibidos

No se deben registrar:

- JWT completo.
- Header `Authorization`.
- Cookies.
- Passwords.
- Connection strings.
- SQL sensible.
- Rutas fisicas.
- URLs temporales.
- Contenido documental.
- Claims completos del usuario.

## Correlacion

Las operaciones existentes conservan:

- `requestId`
- `operationId`
- `mode`
- `dryRun`
- `force`
- `meta.status`

SCRUM-296 no cambia el modelo de auditoria operativa de SCRUM-293; solo endurece la autorizacion previa a la ejecucion.

## Tablas Operativas Relacionadas

- `ra_context_history_index_operation`
- `ra_context_history_context_events`
- `ra_context_history_context_checkpoint`
- `ra_context_history_context_index`
- `ra_context_history_document_index`
- `ra_context_history_document_fragment`

Las tablas anteriores no cambian de estructura por SCRUM-296.
