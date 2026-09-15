# Documento técnico para integración frontend posterior

Este cambio no modifica ni certifica React.

## Principio de integración

La pantalla selecciona el endpoint por intención funcional, no cambiando únicamente `SourceModule`. Primero conserva el contexto visible de la pantalla y luego llama una sola ruta. Al cambiar radicado, tipo, ruta o tarea debe invalidar la respuesta previa y evitar que una respuesta tardía reemplace el estado actual.

Una futura integración debe seleccionar el endpoint por intención de pantalla:

| Consumidor conceptual | Endpoint previsto | Contexto requerido |
|---|---|---|
| Consulta Previa | `/ListaDocumentosRadicados/query` | RADICACION; lectura sin mutaciones |
| Radicación operacional | `/ListaDocumentosRadicadosOperacional/query` | `ResolutionSource=RADICACION`, radicado y tipo |
| Gestión de Respuesta | `/ListaDocumentosRadicadosOperacional/query` | `ResolutionSource=WORKFLOW`, radicado, ruta y tarea |

El navegador no envía identidad, alias ni permisos efectivos. `SourceModule`, gabinete, campo, radicado, ruta y tarea son datos no confiables y el backend los normaliza o contrasta. La UI sólo debe habilitar eliminación cuando `Meta.CanDelete=true`, aunque el DELETE especializado volverá a validar todas las restricciones.

El shape canónico actual es `data` como tabla directa (`DynamicUiTableDto`), no `data.Config`.

## Flujo y estados UI sugeridos

| Estado | Acción | Transición |
|---|---|---|
| `idle` | Sin contexto completo | validar entrada |
| `loading` | POST al endpoint seleccionado | `ready`, `empty` o `error` |
| `ready` | Renderizar tabla/filas y acciones por fila | paginar, filtrar o abrir documento |
| `empty` | HTTP 200 con cero filas | cambiar contexto o filtros |
| `error` | Mostrar mensaje seguro y conservar `requestId` | corregir o reintentar |

## Construcción del request

- Radicación operacional: `ResolutionSource=RADICACION`, `SourceModule=GD_PRODUCCION`, radicado y `Tipo` opcional; no enviar ruta/tarea.
- Gestión de Respuesta: `ResolutionSource=WORKFLOW`, `SourceModule=WORKFLOW`, radicado, ruta y tarea; no enviar `Tipo`.
- Consulta Previa: usar la ruta CONSULTA; no intentar activar capacidades enviando otro módulo.
- Enviar `DocumentRelationScope=documentsOnly`, paginación, filtros estructurados permitidos e `IncludeConfig` según el render requerido.
- No enviar claims, aliases, permisos ni confiar en gabinete/campo cacheados. Si se mantienen campos legacy, tratarlos sólo como eco sujeto a contraste del servidor.

## Interpretación de la respuesta

Con `IncludeConfig=true`, renderizar `data.Rows`, columnas y acciones desde la tabla directa. Con `false`, consumir la colección del DTO rows-only. Una fila sólo puede mostrar eliminar cuando `Meta.CanDelete === true` y existe la metadata entregada por backend; cualquier ausencia, error o valor desconocido debe ocultarla. La UI nunca debe asumir que una fila visible es eliminable.

## Manejo de errores

| HTTP | Comportamiento recomendado |
|---:|---|
| 400/422 | Marcar la entrada o combinación no soportada; no reintentar automáticamente. |
| 401 | Iniciar el flujo de sesión configurado. |
| 403 | Mostrar falta de acceso sin revelar si existen datos adicionales. |
| 404 | Mostrar recurso no encontrado para el contexto vigente. |
| 409 | Invalidar contexto cacheado y solicitar recarga. |
| 500 | Mensaje genérico, registrar `requestId` y permitir reintento controlado. |

## Checklist frontend futuro

- Endpoint elegido por pantalla; requests RADICACION y WORKFLOW mutuamente exclusivos.
- Cancelación o descarte de respuestas obsoletas.
- Estado vacío separado de error.
- `CanDelete` fail-closed y DELETE siempre delegado al endpoint especializado.
- Sin logs de JWT, aliases, radicado completo ni contenido documental.
- Pruebas de 200, vacío, 400, 401, 403, 404, 409, 422 y 500 antes de declarar integración terminada.
