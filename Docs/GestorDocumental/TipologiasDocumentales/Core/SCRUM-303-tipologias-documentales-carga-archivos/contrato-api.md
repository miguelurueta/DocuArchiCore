# SCRUM-303 - Contrato API

## Endpoint

`GET /api/gestor-documental/tipologias-documentales`

## Query

| Campo | Tipo | Requerido |
| --- | --- | --- |
| `contexto` | string | Si |
| `idExpediente` | long | Solo `PRODUCCION` |
| `idTipoTramite` | long | Solo `RADICACION` y `WORKFLOW` |
| `tipoPlantillaTramite` | string | Opcional |
| `idSerie` | long | Solo `TRD_SERIE`; opcional en `MIGRACION` |
| `idSubSerie` | long | Solo `TRD_SUBSERIE`; opcional en `MIGRACION` |

## Ejemplo

```http
GET /api/gestor-documental/tipologias-documentales?contexto=TRD_SERIE&idSerie=10
```

## Respuesta exitosa

```json
{
  "success": true,
  "message": "YES",
  "data": [
    {
      "id": 15,
      "descripcion": "Acta"
    }
  ],
  "meta": {
    "status": "success",
    "total": 1
  },
  "errors": []
}
```

## Errores

| Codigo | Causa | Estado |
| --- | --- | --- |
| `TIPDOC-AUTH-ALIAS-REQUIRED` | Falta `defaulalias` | 400 |
| `TIPDOC-VAL-CONTEXT-REQUIRED` | Falta `contexto` | 400 |
| `TIPDOC-VAL-CONTEXT-INVALID` | Contexto no soportado | 400 |
| `TIPDOC-VAL-PARAM-REQUIRED` | Falta parametro por contexto | 400 |
| `TIPDOC-DB-QUERY-FAILED` | Falla de consulta | 500 |
| `TIPDOC-UNEXPECTED-ERROR` | Falla no controlada | 500 |

Los errores no deben incluir SQL, stack traces, rutas locales ni secretos.
