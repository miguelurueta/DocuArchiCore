# Contratos API

## API publica nueva

No aplica. SCRUM-325 no crea ni cambia endpoints publicos.

SCRUM-294 queda fuera de este cierre. No se debe asumir implementada la API tool-calling `POST /api/GestionCorrespondencia/respuestas/contexto-historico` dentro de la prueba SCRUM-325.

## API administrativa existente validada

```http
POST /api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/extraer-documentos
```

La prueba envia una solicitud operativa con:

```json
{
  "idRespuestaRadicado": 615,
  "estados": ["pending", "failed", "ready", "unsupported", "pending_ocr", "low_quality", "skipped_duplicate"],
  "maxDocumentos": 20,
  "batchSize": 20,
  "includeOcr": false,
  "dryRun": false,
  "force": true,
  "reason": "SCRUM-325 live E2E cierre docproc id=615"
}
```

## Seguridad

Requiere autenticacion real y permiso `gcor.ctxhist.index.operar`. El frontend no es fuente de autorizacion.

## Respuesta esperada

La prueba captura al menos:

- `operationId`
- `processed`
- `ready`
- `pendingOcr`
- `unsupported`
- `failed`
