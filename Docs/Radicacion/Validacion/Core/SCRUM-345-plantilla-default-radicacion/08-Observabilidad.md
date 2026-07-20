# Observabilidad

## RequestId

| Flujo | RequestId |
|---|---|
| `plantilla-default` | Se propaga desde `HttpContext.TraceIdentifier`. |
| Fallback unitario | Si no hay `HttpContext`, se genera GUID `N` para evitar excepcion secundaria. |

## Fase

| Fase | Dato observable |
|---|---|
| claims | Claim `defaulalias` validado o error controlado. |
| service | `meta.Status`, `meta.RequestId`, `message`. |
| repository | Resultado de `SolicitaEstructuraPlantillaRadicacionDefault`. |
| mapping | DTO publico con tres campos. |

## Error

| Error | Observabilidad |
|---|---|
| Claim requerido | `PLANTILLA_RADICACION_DEFAULT_CLAIM_REQUIRED`. |
| Default no encontrado | `PLANTILLA_RADICACION_DEFAULT_NOT_FOUND`. |
| Inesperado | `PLANTILLA_RADICACION_DEFAULT_UNEXPECTED`. |

## Evidencia E2E

| Elemento | Ubicacion |
|---|---|
| API stdout | `Tools/e2e-agent/reports/scrum-345-plantilla-default-radicacion-live/api.stdout.log` |
| API stderr | `Tools/e2e-agent/reports/scrum-345-plantilla-default-radicacion-live/api.stderr.log` |
| Summary JSON | `Tools/e2e-agent/reports/scrum-345-plantilla-default-radicacion-live/summary.json` |

## Datos sensibles

La E2E guarda el valor del campo asignado como `***redacted***` en la respuesta sanitizada. No persiste password, token JWT ni connection string.
