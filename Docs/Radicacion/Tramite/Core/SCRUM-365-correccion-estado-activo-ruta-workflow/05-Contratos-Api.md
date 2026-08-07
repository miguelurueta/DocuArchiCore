# Contratos API

## Endpoint y Autenticacion

`GET /api/radicacion/pendientes/estado-activo`

Requiere autenticación Bearer. No acepta parámetros de ruta, query ni cuerpo.
Mantiene `AppResponses<RadicacionPendienteEstadoActivoDto>` y los códigos `200`, `400`
y `500` descritos por Swagger mediante `ProducesResponseType`.

## Claims

- `defaulalias`: consulta de estado y tipo documental.
- `usuarioid`: identidad de la consulta.
- `defaulaliaswf`: búsqueda de ruta efectiva en Workflow; si falta, se controla sin exponer
  detalles internos.

## Request

No tiene body, query ni parámetros de ruta. Los aliases nunca se reciben del frontend.

## Response

```json
{
  "success": true,
  "data": {
    "IdTareaWorkflow": 789,
    "IdRutaWorkflow": 34,
    "ContextoDocumental": {
      "IdGabinete": 10,
      "IdRutaWorkflow": 34,
      "IdRutaWorkflowConfigurada": 12
    }
  },
  "meta": { "status": "ok", "requestId": "..." }
}
```

| Campo | Tipo | Fuente | Significado |
|---|---|---|---|
| `IdRutaWorkflow` | `int?` | `INICIO_TAREAS_WORKFLOW.Rutas_Workflow_id_Ruta` | Ruta efectiva de la tarea activa; campo canónico para consumidores nuevos. |
| `ContextoDocumental.IdRutaWorkflowConfigurada` | `int?` | `tipo_doc_entrante.id_ruta` | Metadato de configuración documental. |
| `ContextoDocumental.IdRutaWorkflow` | `int?` | Misma fuente y valor de `data.IdRutaWorkflow` | Alias legado de compatibilidad, deprecado; no usar en integraciones nuevas. |

Cuando la tarea no tiene ruta o falta el alias Workflow, `data.IdRutaWorkflow` y su alias
legado son `null`.
Los estados de metadatos controlados son `workflow-route-unresolved` y
`workflow-alias-unavailable`; no sustituyen la ruta configurada.

## Codigos HTTP

| Código | Caso |
|---|---|
| `200` | Consulta realizada, incluso si la ruta efectiva es `null`. |
| `400` | Claims documentales o usuario inválidos. |
| `500` | Fallo inesperado sanitizado. |

## Codigos Funcionales

`RADICACION_ACTIVO_VALIDATION`, `RADICACION_ACTIVO_REPOSITORY_ERROR`,
`RADICACION_ACTIVO_UNEXPECTED`, `RADICACION_ACTIVO_WORKFLOW_ALIAS_UNAVAILABLE` y
`RADICACION_ACTIVO_WORKFLOW_ROUTE_UNRESOLVED`.

## Compatibilidad

`data.IdRutaWorkflow` es aditivo. La ruta anidada ya publicada se mantiene como alias
deprecado para preservar consumidores existentes; su eliminación requiere una versión de
contrato o aprobación explícita de breaking change. La API conserva los nombres de las
propiedades C# en PascalCase dentro de `data`.

## Sanitizacion

Los errores mantienen `success = false`, `errors[].Code`, `errors[].UserMessage` y
`meta.requestId`, sin SQL, secretos, tokens ni trazas de pila.
