# API Contexto Historico Tool Calling

## Endpoint

`POST api/GestionCorrespondencia/respuestas/contexto-historico`

Consulta contexto historico preparado para agentes y tool calling. La API no construye contexto, no reindexa, no reconcilia, no ejecuta OCR y no lee documentos fisicos durante la request.

## Autenticacion

- Requiere `[Authorize]`.
- Claims requeridos: `defaulalias` y `usuarioid`.
- `usuarioid` debe ser numerico y mayor que cero.
- Header opcional: `X-Request-Id`.

## Request

```json
{
  "tramiteDocumento": "ACCION_TUTELA",
  "radicado": "2026-000001",
  "idTareaWf": 10,
  "idRespuestaRadicado": 100,
  "maxRespuestas": 10,
  "maxDocumentos": 20,
  "incluirResumen": true,
  "incluirFragmentos": true,
  "incluirUrlsTemporales": false,
  "modo": "contexto"
}
```

`TRAMITE_DOCUMENTO` es clasificador de tipo de tramite, no identificador unico. Si es el unico filtro, el servicio aplica limites mas estrictos.

## Response

Retorna `AppResponses<RespuestaHistoricalContextResponseDto>` con:

- `requestId`
- `contextStatus`: `ready`, `partial`, `empty`, `stale`
- `clasificacion.posibleMalaClasificacion`
- `fuentes[]`
- `respuestas[]`
- `documentos[]`
- `datosFaltantes[]`
- `warnings[]`
- `limits`
- `sourceCoverage`

## Reglas

- `IncluirResumen=false` omite resumenes.
- `IncluirFragmentos=false` omite fragmentos.
- `IncluirUrlsTemporales=false` no devuelve URLs temporales.
- No se devuelven bytes, paths fisicos ni URLs temporales por defecto.
- Toda fuente expuesta debe tener `sourceId` y `stableSourceId`; los documentos pueden incluir `fragmentId`.

## Advertencia Obligatoria

El contexto historico es referencia institucional/precedente operativo. No prueba los hechos del caso actual. No debe usarse como unica fuente para afirmaciones facticas del borrador.

## Errores

Los errores funcionales usan `RespuestaHistoricalContextErrorCatalog`, descriptor y factory del modulo. Deben incluir `requestId`, `Code`, `UserMessage` y `meta.Status`, sin exponer SQL sensible, secretos, paths fisicos, bytes ni texto documental completo.
