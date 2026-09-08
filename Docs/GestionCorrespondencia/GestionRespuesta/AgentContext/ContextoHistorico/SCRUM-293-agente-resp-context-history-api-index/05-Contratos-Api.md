# Contratos API

## Seguridad comun

- `[Authorize]` obligatorio.
- Claims requeridos: `defaulalias`, `usuarioid`.
- Permiso tecnico por rol/claim: `ctx-hist-index-admin`, `contexto-historico-indexacion-admin`, `gestion-correspondencia-contexto-historico-indexacion` o `admin`.
- Respuesta comun: `AppResponses<T>`.

## POST backfill

Ruta: `POST api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/backfill`

Request:

```json
{
  "desdeIdRespuestaRadicado": 0,
  "hastaIdRespuestaRadicado": 0,
  "batchSize": 500,
  "tramiteDocumento": "ACCION_TUTELA_SALUD",
  "force": false,
  "dryRun": false,
  "reason": "Backfill inicial controlado"
}
```

## POST reindexar

Ruta: `POST api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/reindexar`

Request:

```json
{
  "idRespuestaRadicado": 88012,
  "force": true,
  "includeDocuments": true,
  "includeAttachments": true,
  "reason": "Cambio de documento o version de extractor"
}
```

## POST reconciliar

Ruta: `POST api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/reconciliar`

Request:

```json
{
  "desde": "2026-01-01T00:00:00Z",
  "hasta": "2026-06-21T23:59:59Z",
  "desdeIdRespuestaRadicado": 0,
  "hastaIdRespuestaRadicado": 0,
  "maxRegistros": 10000,
  "dryRun": true,
  "force": false,
  "reason": "Reconciliacion programada"
}
```

## GET estado

Ruta: `GET api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/estado`

Retorna checkpoint, modo, capacidad, operaciones recientes, pendientes, fallidos, stale, lag, errores sanitizados y duracion promedio.

## POST reintentar-fallidos

Ruta: `POST api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/reintentar-fallidos`

Request:

```json
{
  "maxRegistros": 500,
  "errorCode": "DOCUMENT_EXTRACTION_FAILED",
  "force": false,
  "reason": "Reintento operativo controlado"
}
```

## Respuesta operativa mutable

```json
{
  "requestId": "uuid",
  "operationId": "ctx-hist-index-backfill-20260624-...",
  "status": "completed",
  "mode": "backfill",
  "dryRun": false,
  "force": false,
  "processed": 0,
  "skipped": 0,
  "failed": 0,
  "stale": 0,
  "checkpoint": {
    "previous": "10",
    "current": "20"
  },
  "warnings": [],
  "errors": []
}
```

## Codigos HTTP

- `200`: operacion ejecutada o estado consultado.
- `400`: request invalido, claim invalido, limite invalido o regla `force/reason` incumplida.
- `403`: falta permiso tecnico.
- `500`: error no controlado por middleware/plataforma.
