# Contratos API finales

## Autenticación y claims

Todas las operaciones requieren autenticación Bearer. Los claims resuelven usuario, empresa/tenant y alias de conexión; el request nunca puede sustituirlos ni ampliar el alcance.

| API | Entrada/semántica | Resultado principal |
|---|---|---|
| `GET /api/gestion-expedientes/create-model` | JWT/tenant | capacidades, catálogos, contexto y nueve defaults compatibles |
| `GET /api/estructura-organica/areas?organigramaId={id}` | organigrama | áreas activas dentro del alcance |
| `GET /api/instrumentos-archivisticos` | modo global o `soloActivos+organigramaId+areaId` | instrumentos globales o seleccionables para creación |
| `GET .../{idInstrumento}/series?areaId={idArea}` | instrumento+área | series públicas de la tupla autorizada |
| `GET .../{idInstrumento}/series/{idSerie}/subseries` | instrumento+serie | subseries activas/públicas; ajena → 404 contextual |
| `GET .../{idInstrumento}/ciclos` | instrumento | ciclos del tipo real TRD/TVD |
| `POST /api/gestion-expedientes/campos/autocomplete` | `{campo,texto,limite}` | `{campo,items,hasMore}`; enum de 4 campos, texto 2..120, límite 1..20 |
| `POST /api/gestion-expedientes` | jerarquía+textos | `201`; `400/403/404/422/500` según causa |

`defaults`: `idOrganigrama`, `idArea`, `idInstrumento`, `idCiclo`, `idTipoExpediente`, `idTipoUnidadDocumental`, `idFondo`, `idUnidadConservacion`, `fechaExtremaInicial`. No existe `idResponsable`.

## Seguridad y transporte

- Bearer JWT obligatorio; identidad, empresa y alias provienen de claims, nunca del body.
- Permiso de creación requerido para create-model, autocomplete y POST; alcance global depende de permiso manager.
- `Content-Type: application/json` para ambos POST. Sin feature flag nuevo ni headers especiales.
- Toda respuesta de dominio usa `AppResponses<T>` con `meta.RequestId`; model binding puede producir `ValidationProblemDetails`.

## Request y response

Los GET reciben únicamente los identificadores contextuales indicados en la tabla. Los POST aceptan los JSON cerrados ejemplificados abajo. La response normal es `AppResponses<T>`; no expone tabla, columna, alias de conexión ni detalle SQL.

## Codigos HTTP y Codigos Funcionales

`200` corresponde a consultas/autocomplete válidos y `201` a creación. `400` identifica request inválido, `403` permiso o alcance, `404` referencia no visible/inexistente, `422` jerarquía incompatible y `500` infraestructura. Los códigos funcionales incluyen `EXPEDIENTE_REQUEST_INVALID`, `EXPEDIENTE_SCOPE_FORBIDDEN`, `INSTRUMENTO_*_NOT_FOUND`, `EXPEDIENTE_CLASSIFICATION_INVALID` y `*_FAILED`.

## Sanitizacion

Errores y logs omiten credenciales, claims sensibles, texto de autocomplete, responsable, SQL y cadenas de conexión. Al cliente solo se entrega mensaje seguro, código funcional y `RequestId`.

## Ejemplo de autocomplete

```json
{ "campo": "nombreResponsable", "texto": "Re", "limite": 10 }
```

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "campo": "nombreResponsable",
    "items": [{ "valor": "Responsable", "etiqueta": "Responsable — DOC", "nombreResponsable": "Responsable", "identificacionResponsable": "DOC" }],
    "hasMore": false
  },
  "meta": { "requestId": "...", "status": "success" },
  "errors": []
}
```

## Ejemplo de creación

```json
{
  "nombreExpediente": "Contrato 2026",
  "aliasExpediente": "Contrato",
  "idTipoExpediente": 7,
  "idTipoUnidadDocumental": 1,
  "idInstrumento": 3,
  "idCiclo": 4,
  "idFondo": 1,
  "idOrganigrama": 1,
  "idArea": 45,
  "idSerie": 1,
  "idSubSerie": null,
  "fechaExtremaInicial": "2026-10-16",
  "fechaExtremaFinal": null,
  "numeroFolios": 1,
  "nombreResponsable": "Responsable contractual",
  "identificacionResponsable": "DOC-001",
  "idUnidadConservacion": null
}
```

Respuesta exitosa: `201` con `idExpediente`, `codigoUnico`, `codigoCorto`, `consecutivo`, alias y fechas de retención. Error de ejemplo:

```json
{
  "success": false,
  "message": "EXPEDIENTE_SCOPE_FORBIDDEN",
  "data": null,
  "meta": { "requestId": "...", "status": "forbidden" },
  "errors": [{ "code": "EXPEDIENTE_SCOPE_FORBIDDEN", "userMessage": "El área no está autorizada." }]
}
```

## Validaciones y compatibilidad

Las longitudes son 120 para nombre/alias/identificación y 255 para nombre del responsable; autocomplete exige 2..120 caracteres y límite 1..20. Unidad es obligatoria únicamente cuando el tipo la requiere. Las rutas previas se conservan salvo el catálogo relacional de responsables, retirado por no tener consumidores; el modo global de instrumentos permanece compatible.
