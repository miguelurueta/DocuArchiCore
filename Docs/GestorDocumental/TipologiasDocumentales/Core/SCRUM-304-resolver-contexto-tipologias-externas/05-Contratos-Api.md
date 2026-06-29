# Contratos API

## Endpoint

`GET /api/gestor-documental/tipologias-documentales`

## Headers

| Header | Obligatorio | Descripcion |
|---|---|---|
| `Authorization` | Si | Token Bearer valido |

## Claims

| Claim | Obligatorio | Uso |
|---|---|---|
| `defaulalias` | Si | Alias de base de datos |
| `usuarioid` | No | Observabilidad |

## Query parameters

| Parametro | Tipo | Obligatorio | Uso |
|---|---|---|---|
| `contexto` | string | Si | Uno de `PRODUCCION`, `RADICACION`, `WORKFLOW`, `TRD_SERIE`, `TRD_SUBSERIE`, `MIGRACION` |
| `idExpediente` | long | Condicional | Consulta directa/fallback `PRODUCCION` |
| `idTipoTramite` | long | Condicional | Consulta directa `RADICACION` o `WORKFLOW` |
| `tipoPlantillaTramite` | string | No | Define entrante/saliente |
| `idSerie` | long | Condicional | Consulta `TRD_SERIE` o `MIGRACION` |
| `idSubSerie` | long | Condicional | Consulta `TRD_SUBSERIE` o `MIGRACION` |
| `idTareaWf` | long | Condicional | Resolucion workflow |
| `idRutaWf` | int | Condicional | Resolucion workflow |
| `nombreRutaWorkflow` | string | Condicional | Tabla `dat_adic_tar{nombreRutaWorkflow}` |
| `radicado` | string | No | Trazabilidad o fuentes existentes |
| `radicadoExterno` | string | Condicional | Expediente por radicado externo |
| `matricula` | string | Condicional | SII/cache |
| `nombreGabinete` | string | Condicional | SII/cache |

## Respuesta exitosa

```json
{
  "success": true,
  "data": [
    {
      "id": 101,
      "descripcion": "Solicitud"
    }
  ],
  "message": "YES",
  "meta": {
    "status": "success",
    "requestId": "0H..."
  },
  "errors": []
}
```

## Respuesta error funcional

```json
{
  "success": false,
  "data": [],
  "message": "No fue posible resolver el contexto documental para consultar tipologias.",
  "meta": {
    "status": "validation_error",
    "requestId": "0H..."
  },
  "errors": [
    {
      "code": "TIPDOC-CTX-NOT-RESOLVED",
      "field": "contexto",
      "userMessage": "No fue posible resolver el contexto documental para consultar tipologias."
    }
  ]
}
```

## Compatibilidad

No se cambia el shape publico de `ResponseDropdownDto`. La metadata de resolucion (`contextoFinal`, `fuenteResolucion`) debe quedar en logs; solo puede incluirse en metadata interna si el contrato existente lo soporta sin romper clientes.
