# Contratos API

## POST extraer-documentos

```http
POST /api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/extraer-documentos
Authorization: Bearer <jwt>
Content-Type: application/json
```

Request por respuesta:

```json
{
  "idRespuestaRadicado": 615,
  "estados": ["pending", "failed"],
  "maxDocumentos": 20,
  "batchSize": 20,
  "maxFileBytes": 10485760,
  "maxExtractedChars": 120000,
  "fragmentMaxChars": 2000,
  "maxFragments": 80,
  "dryRun": false,
  "force": false,
  "reason": "SCRUM-297 extraccion controlada respuesta 615"
}
```

Request por rango:

```json
{
  "desdeIdRespuestaRadicado": 600,
  "hastaIdRespuestaRadicado": 700,
  "estados": ["pending", "failed"],
  "maxDocumentos": 20,
  "batchSize": 20,
  "dryRun": false,
  "force": false,
  "reason": "SCRUM-297 extraccion controlada rango 600-700"
}
```

Request por fuentes estables:

```json
{
  "stableSourceIds": [
    "historico:principal:615:CORRESPO:9705",
    "historico:anexo:615:109:CORRESPO:9739"
  ],
  "estados": ["pending", "failed"],
  "maxDocumentos": 20,
  "batchSize": 20,
  "dryRun": false,
  "force": false,
  "reason": "SCRUM-297 extraccion controlada por stableSourceIds"
}
```

Response:

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "requestId": "0HM...",
    "operationId": "ctx-hist-index-doc-extract-20260625120000-abc",
    "status": "completed",
    "mode": "document_extraction",
    "dryRun": false,
    "force": false,
    "requested": 2,
    "processed": 2,
    "ready": 1,
    "pendingOcr": 1,
    "unsupported": 0,
    "failed": 0,
    "skipped": 0,
    "fragmentCount": 4,
    "items": [
      {
        "stableSourceId": "historico:principal:615:CORRESPO:9705",
        "idRespuestaRadicado": 615,
        "idDocumento": 9705,
        "gabinete": "CORRESPO",
        "extension": ".pdf",
        "extractionStatus": "ready",
        "fragmentCount": 4
      }
    ],
    "warnings": []
  },
  "meta": {
    "status": "success",
    "requestId": "0HM..."
  },
  "errors": []
}
```

## GET estado

```http
GET /api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/estado?idRespuestaRadicado=615&maxDocumentos=20
```

Filtros:

- `idRespuestaRadicado`
- `desdeIdRespuestaRadicado`
- `hastaIdRespuestaRadicado`
- `stableSourceIds`
- `estados`
- `maxDocumentos`

Campos documentales agregados:

- `documentos`
- `documentosPendientes`
- `documentosListos`
- `documentosFallidos`
- `documentosPendientesOcr`
- `documentosNoSoportados`
- `documentosOmitidos`
- `fragmentos`
- `fragmentosPersistidos`
- `documentosPorEstado`

`fragmentos` corresponde al contador agregado en `ra_context_history_document_index.fragment_count`.
`fragmentosPersistidos` corresponde al conteo real de filas en `ra_context_history_document_fragment` para los `document_context_id` seleccionados.

## POST reintentar-fallidos

Reintento de extraccion documental:

```json
{
  "scope": "document_extraction",
  "desdeIdRespuestaRadicado": 615,
  "hastaIdRespuestaRadicado": 615,
  "maxRegistros": 1,
  "force": false,
  "reason": "SCRUM-297 reintento documental"
}
```

Con `scope=document_extraction`, el servicio selecciona documentos `failed` y delega a `extraer-documentos`.

## Validaciones

- `force=true` exige `reason`.
- Debe venir una seleccion: `idRespuestaRadicado`, rango o `stableSourceIds`.
- Si vienen varias selecciones y existe `stableSourceIds`, se prioriza esa lista y se retorna warning.
- `maxDocumentos` y `batchSize` deben estar entre `1` y `20`.
- `dryRun=true` no persiste estados, fragmentos, eventos ni operaciones.
- No se retornan fragmentos completos, texto documental completo, paths, bytes ni URLs.
